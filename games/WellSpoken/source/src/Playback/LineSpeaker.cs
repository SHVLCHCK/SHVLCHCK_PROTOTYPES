// 261228_code
// 261228_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Scenes;
using Shvlchck.Voices;

namespace Shvlchck.Games.WellSpoken.Playback;

/// <summary>Lets people say their lines, with the right voice, feeling and echo, and plays the sounds of the stage.</summary>
internal sealed class LineSpeaker : ILineSpeaker
{
    private readonly GameFiles files;
    private readonly SoundMixer mixer;
    private readonly SpeechPlayer speech;
    private readonly Dictionary<string, SoundEcho> echoes;
    private readonly Dictionary<string, (Sound Sound, float Volume)> sounds;

    /// <exception cref="ShvlchckException">Thrown when a sound is missing or damaged.</exception>
    public LineSpeaker(GameData data, GameFiles files, SoundMixer mixer)
    {
        this.files = files;
        this.mixer = mixer;
        speech = new SpeechPlayer(mixer, files.Bank);
        echoes = files.Sounds.Echoes.ToDictionary(echo => echo.Key, echo => new SoundEcho(echo.Value), StringComparer.Ordinal);
        sounds = files.Sounds.Sounds.ToDictionary(
            sound => sound.Key, sound => (Sound.Load(data, sound.Value.File), sound.Value.Volume), StringComparer.Ordinal);
    }

    /// <summary>
    /// Goes on with the echoes of the speaker before, with the settings of this one. The mixer hears only a few different ones at once, and the
    /// old ones can still be heard after the data was read again.
    /// </summary>
    public void TakeOverEchoes(LineSpeaker before)
    {
        foreach ((string name, SoundEcho echo) in before.echoes)
        {
            if (echoes.TryGetValue(name, out SoundEcho? own))
            {
                echo.Settings = own.Settings;
            }

            echoes[name] = echo;
        }
    }

    /// <summary>What the player hears when somebody speaks, from the next line on.</summary>
    public VoiceMode Mode
    {
        get => speech.Mode;
        set => speech.Mode = value;
    }

    public bool IsSpeaking => speech.IsSpeaking;

    /// <summary>How many characters of the line have begun, for showing its words together with the voice.</summary>
    public int CharactersBegun => speech.CharactersBegun;

    /// <summary>How open the mouth of the speaker is, from 0 to 1.</summary>
    public float MouthOpenness => speech.MouthOpenness;

    /// <summary>
    /// Says a line in place of the one before. A line without a voice stays silent, and so does everybody while the player has switched the
    /// voices off. Then the words show with their own speed.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="place">Where it is said, for its echo.</param>
    /// <returns>True when a voice begins.</returns>
    public bool Say(StoryLine line, string? place)
    {
        speech.Stop(files.Sounds.SecondsOfVoiceFade);

        if ((line.Voice ?? line.Who) is not string voice || !IsHeard)
        {
            return false;
        }

        speech.Say(
            voice,
            line.Says,
            line.Feeling is string feeling ? files.Feelings.Feelings[feeling] : null,
            echo: FindEcho(line.Who, place),
            musicDip: FindDip(line.Who, voice));
        return true;
    }

    /// <summary>Says a sentence outside of the story, such as the example of the first screen.</summary>
    /// <returns>True when a voice begins.</returns>
    public bool SayExample(string voice, string words, string echo)
    {
        speech.Stop(files.Sounds.SecondsOfVoiceFade);

        if (!IsHeard)
        {
            return false;
        }

        speech.Say(voice, words, echo: echoes[echo], musicDip: files.Sounds.JarDip);
        return true;
    }

    /// <summary>Fades the voice out.</summary>
    public void Stop()
    {
        speech.Stop(files.Sounds.SecondsOfVoiceFade);
    }

    /// <summary>Plays a sound of the stage.</summary>
    /// <param name="name">Its name in <c>sounds.json</c>.</param>
    /// <param name="place">Where it is heard, for its echo.</param>
    public void PlaySound(string name, string? place)
    {
        (Sound sound, float volume) = sounds[name];
        mixer.PlayEffect(sound, volume, echo: FindEcho(who: null, place));
    }

    /// <summary>With the volume at 0 or everybody silent, nobody speaks and the words have their own speed.</summary>
    private bool IsHeard => mixer.VoicesVolume > 0f && speech.Mode != VoiceMode.Silent;

    /// <summary>The music almost stops for a jar, gets quiet for words, and a little quieter for murmuring.</summary>
    private MusicDip FindDip(string? who, string voice)
    {
        if (who is not null && files.Cast.People[who].Jar is not null)
        {
            return files.Sounds.JarDip;
        }

        bool saysWords = files.Bank.SaysWords(voice) && speech.Mode != VoiceMode.OnlyMurmurs;
        return saysWords ? files.Sounds.WordsDip : files.Sounds.MurmurDip;
    }

    /// <summary>A jar has its echo with it wherever it is. Everybody else sounds like the place.</summary>
    private SoundEcho? FindEcho(string? who, string? place)
    {
        string? name = who is not null && files.Cast.People[who].Echo is string own ? own
            : place is not null ? files.Places.Places[place].Echo
            : null;
        return name is null ? null : echoes[name];
    }
}

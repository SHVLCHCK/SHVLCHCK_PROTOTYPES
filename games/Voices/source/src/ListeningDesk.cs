// 261228_code
// 261228_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Voices;

namespace Shvlchck.Games.Voices;

/// <summary>
/// Knows who speaks, what and how, and lets them speak. Every change says the line again, so that it can be heard at once.
/// </summary>
internal sealed class ListeningDesk
{
    private readonly SpeechPlayer speech;

    /// <summary>
    /// Every echo that was ever there, by its name. The mixer hears only a few different ones at once, so reading the files again changes these
    /// and makes no new ones.
    /// </summary>
    private readonly Dictionary<string, SoundEcho> echoes = [];
    private ProgramFiles files;
    private int pitchPresses;
    private int speedPresses;
    private bool saysAll;
    private float secondsUntilNext;

    public ListeningDesk(SoundMixer mixer, ProgramFiles files)
    {
        this.files = files;
        speech = new SpeechPlayer(mixer, files.Bank);
        Speaker = files.Cast.Speakers[0];
        Echo = Speaker.Echo;
        UpdateEchoes();
    }

    /// <summary>The voice, with how far it is.</summary>
    public SpeechPlayer Speech => speech;

    public Speaker Speaker { get; private set; }

    /// <summary>The number of the line, from 0.</summary>
    public int Line { get; private set; }

    /// <summary>The text that is spoken or was spoken last. It is empty at the start.</summary>
    public string Text { get; private set; } = "";

    /// <summary>The name of the feeling, or null for none.</summary>
    public string? FeelingName { get; private set; }

    /// <summary>The name of the echo.</summary>
    public string Echo { get; private set; }

    public float Pitch => GetFactor(files.Listening.Pitch, pitchPresses);

    public float Speed => GetFactor(files.Listening.Speed, speedPresses);

    /// <summary>Chooses somebody, who says the first line in the place where that voice belongs.</summary>
    public void Choose(Speaker speaker)
    {
        Speaker = speaker;
        Echo = speaker.Echo;
        Say(0);
    }

    /// <summary>Says a line of the speaker.</summary>
    /// <param name="line">Its number, from 0.</param>
    public void Say(int line)
    {
        saysAll = false;
        Speak(line);
    }

    /// <summary>Says the line again.</summary>
    public void SayAgain()
    {
        Say(Line);
    }

    /// <summary>Says all lines of the speaker, one after another.</summary>
    public void SayAll()
    {
        Speak(0);
        saysAll = true;
    }

    public void Stop()
    {
        saysAll = false;
        speech.Stop();
    }

    public void ChooseFeeling(string? name)
    {
        FeelingName = name;
        SayAgain();
    }

    public void ChooseEcho(string name)
    {
        Echo = name;
        SayAgain();
    }

    public void ChooseMode(VoiceMode mode)
    {
        speech.Mode = mode;
        SayAgain();
    }

    /// <summary>Makes the voices higher or lower.</summary>
    /// <param name="presses">1 for one step higher, and -1 for one step lower.</param>
    public void ChangePitch(int presses)
    {
        pitchPresses = Limit(files.Listening.Pitch, pitchPresses + presses);
        SayAgain();
    }

    /// <summary>Makes the voices faster or slower.</summary>
    /// <param name="presses">1 for one step faster, and -1 for one step slower.</param>
    public void ChangeSpeed(int presses)
    {
        speedPresses = Limit(files.Listening.Speed, speedPresses + presses);
        SayAgain();
    }

    /// <summary>Uses files that were read again. The choices stay where they still exist, and the line is said again.</summary>
    public void Use(ProgramFiles newFiles)
    {
        files = newFiles;
        speech.Bank = newFiles.Bank;
        Speaker = newFiles.Cast.Speakers.FirstOrDefault(speaker => speaker.Name == Speaker.Name) ?? newFiles.Cast.Speakers[0];
        Line = Math.Min(Line, Speaker.Lines.Count - 1);
        FeelingName = FeelingName is not null && newFiles.Feelings.Feelings.ContainsKey(FeelingName) ? FeelingName : null;
        Echo = newFiles.Listening.Echoes.Any(echo => echo.Name == Echo) ? Echo : Speaker.Echo;
        pitchPresses = Limit(newFiles.Listening.Pitch, pitchPresses);
        speedPresses = Limit(newFiles.Listening.Speed, speedPresses);
        UpdateEchoes();
        SayAgain();
    }

    /// <summary>Goes on to the next line when all of them are wanted.</summary>
    public void Step(float stepSeconds)
    {
        if (!saysAll || speech.IsSpeaking)
        {
            return;
        }

        secondsUntilNext -= stepSeconds;

        if (secondsUntilNext > 0f)
        {
            return;
        }

        if (Line + 1 < Speaker.Lines.Count)
        {
            Speak(Line + 1);
        }
        else
        {
            saysAll = false;
        }
    }

    private void Speak(int line)
    {
        Line = line;
        Text = Speaker.Lines[line];
        secondsUntilNext = files.Listening.SecondsBetweenLines;
        bool saysWords = speech.Mode == VoiceMode.WordsAndMurmurs && files.Bank.SaysWords(Speaker.Voice);

        // Murmuring has no words that the music could cover.
        speech.Say(
            Speaker.Voice,
            Text,
            CreateFeeling(),
            echo: FindEcho(),
            musicDip: saysWords ? files.Listening.MusicDip : null);
    }

    /// <summary>Puts the buttons for pitch and speed on top of the feeling.</summary>
    private Feeling CreateFeeling()
    {
        Feeling feeling = FeelingName is null ? new Feeling() : files.Feelings.Feelings[FeelingName];
        return feeling with
        {
            Pitch = Math.Clamp((feeling.Pitch ?? 1f) * Pitch, 0.25f, 4f),
            Speed = Math.Clamp((feeling.Speed ?? 1f) * Speed, 0.25f, 4f),
        };
    }

    private void UpdateEchoes()
    {
        foreach (NamedEcho named in files.Listening.Echoes)
        {
            if (named.Echo is not EchoSettings settings)
            {
                continue;
            }

            if (echoes.TryGetValue(named.Name, out SoundEcho? echo))
            {
                echo.Settings = settings;
            }
            else
            {
                echoes.Add(named.Name, new SoundEcho(settings));
            }
        }
    }

    /// <summary>Finds the chosen echo, or null when the file gives that name none.</summary>
    private SoundEcho? FindEcho()
    {
        return files.Listening.Echoes.Any(named => named.Name == Echo && named.Echo is not null) ? echoes[Echo] : null;
    }

    private static float GetFactor(ChangeRange range, int presses)
    {
        return Math.Clamp(1f + (presses * range.Step), range.Least, range.Most);
    }

    /// <summary>Counts no presses beyond the limits, because the player would have to take them back.</summary>
    private static int Limit(ChangeRange range, int presses)
    {
        int least = (int)MathF.Ceiling(((range.Least - 1f) / range.Step) - 0.001f);
        int most = (int)MathF.Floor(((range.Most - 1f) / range.Step) + 0.001f);
        return Math.Clamp(presses, least, most);
    }
}

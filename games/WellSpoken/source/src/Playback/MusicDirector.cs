// 261230_code
// 261230_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Music;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Playback;

/// <summary>
/// Chooses what goes on in the background: what the music follows, and which quiet sound belongs to the place. The music follows the place and
/// who is there, and not who says a line. How it sounds is in <c>music.json</c>.
/// </summary>
internal sealed class MusicDirector
{
    public const string FileName = "music.json";

    private const string OpenJar = "openJar";

    private const string Menus = "menus";
    private const string Village = "village";
    private const string Well = "well";
    private const string Badger = "badger";

    private readonly GameData data;
    private readonly SoundMixer mixer;
    private readonly int stepsPerSecond;
    private readonly Dictionary<string, Sound> loadedSounds = new(StringComparer.Ordinal);

    private GameFiles files;
    private SoundLoop? ambient;
    private string? ambientName;

    /// <summary>What was in <c>music.json</c> when the song began.</summary>
    private byte[] contents;

    /// <summary>Reads the song and begins it.</summary>
    /// <exception cref="ShvlchckException">Thrown when the file or the song has a mistake, or lacks a tune that a scene asks for.</exception>
    public MusicDirector(GameData data, GameFiles files, SoundMixer mixer, int stepsPerSecond)
    {
        this.data = data;
        this.files = files;
        this.mixer = mixer;
        this.stepsPerSecond = stepsPerSecond;
        (Music, contents) = ReadMusic(files);

        // The song begins with the title, before the first step of the game.
        Music.Step(Menus);
    }

    /// <summary>What plays the song.</summary>
    public GameMusic Music { get; private set; }

    /// <summary>The quiet sound of the place, or null when there is none.</summary>
    public string? Ambient => ambientName;

    /// <summary>Reads the music for files that were read again. Nothing changes before <see cref="Use"/>.</summary>
    /// <exception cref="ShvlchckException">Thrown when the file or the song has a mistake, or lacks a tune that a scene asks for.</exception>
    public (GameMusic Music, byte[] Contents) ReadMusic(GameFiles newFiles)
    {
        GameMusicNames names = new()
        {
            Moods = [OpenJar],
            Places = [Menus, Village, Well, Badger],
            Tunes = [.. ListTunes(newFiles.Story)],
        };
        return (GameMusic.Load(data, FileName, mixer, stepsPerSecond, names), data.ReadBytes(FileName));
    }

    /// <summary>Uses files that were read again. The song goes on, unless its file has changed.</summary>
    public void Use(GameFiles newFiles, (GameMusic Music, byte[] Contents) read)
    {
        if (!read.Contents.AsSpan().SequenceEqual(contents))
        {
            (Music, contents) = read;
        }

        files = newFiles;
        StopAmbient();
        loadedSounds.Clear();
    }

    /// <summary>Follows the game for one step.</summary>
    /// <param name="stage">Where the story is, or what is behind the title.</param>
    /// <param name="isInMenu">Whether a menu is open.</param>
    /// <param name="isSpeaking">Whether somebody speaks now.</param>
    /// <param name="tunes">The tunes that the scenes asked for. They are taken away.</param>
    public void Step(Stage stage, bool isInMenu, bool isSpeaking, Queue<string>? tunes)
    {
        while (tunes is not null && tunes.TryDequeue(out string? tune))
        {
            Music.Play(tune);
        }

        if (!isInMenu)
        {
            Music.SetMood(OpenJar, stage.People.Any(person => WellSpokenDirection.IsOpen(stage, person.Name)));
        }

        Music.Step(isInMenu ? Menus : FindPlace(stage), isGoingOn: !isInMenu);
        StepAmbient(stage, isSpeaking);
    }

    private static IEnumerable<string> ListTunes(Story story)
    {
        return story.Scenes.Values
            .SelectMany(scene => scene.Conversation.Parts.Keys.SelectMany(scene.GetLines))
            .SelectMany(line => line.Directions.OfType<WellSpokenDirection>())
            .Select(direction => direction.PlayStinger)
            .OfType<string>()
            .Distinct(StringComparer.Ordinal);
    }

    private string FindPlace(Stage stage)
    {
        if (stage.Has(files.Sounds.Cues.Badger))
        {
            return Badger;
        }

        PlaceMusic music = stage.Place is string place ? files.Places.Places[place].Music : PlaceMusic.Village;
        return music switch
        {
            PlaceMusic.Well => Well,
            PlaceMusic.Badger => Badger,
            _ => Village,
        };
    }

    /// <summary>A sound that goes on is not begun again when the next place has the same one.</summary>
    private void StepAmbient(Stage stage, bool isSpeaking)
    {
        string? wanted = stage.Place is string place ? files.Places.Places[place].Sound : null;

        if (wanted != ambientName)
        {
            StopAmbient();

            if (wanted is not null)
            {
                SoundEntry entry = files.Sounds.Sounds[wanted];
                ambient = mixer.PlayLoop(Load(entry.File), entry.Volume);
                ambientName = wanted;
            }
        }

        if (ambient is not null && ambientName is not null)
        {
            float volume = files.Sounds.Sounds[ambientName].Volume;
            ambient.Volume = isSpeaking ? volume * files.Sounds.AmbientWhileSpeaking : volume;
        }
    }

    private Sound Load(string file)
    {
        if (!loadedSounds.TryGetValue(file, out Sound? sound))
        {
            sound = Sound.Load(data, file);
            loadedSounds.Add(file, sound);
        }

        return sound;
    }

    private void StopAmbient()
    {
        ambient?.Stop();
        ambient = null;
        ambientName = null;
    }
}

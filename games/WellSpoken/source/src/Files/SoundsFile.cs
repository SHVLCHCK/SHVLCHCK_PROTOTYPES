// 261230_code
// 261230_documentation
using Shvlchck.Audio;
using Shvlchck.Core;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>Sounds that the game plays by itself, without a direction in a scene.</summary>
internal sealed record SoundCues
{
    [DataValue("Somebody comes in who is a jar.")]
    public required string JarArrives { get; init; }

    [DataValue("The wax of a jar gets loose.")]
    public required string WaxLoose { get; init; }

    [DataValue("The wax comes off.")]
    public required string WaxOff { get; init; }

    [DataValue("A line of a menu is selected.")]
    public required string MenuMove { get; init; }

    [DataValue("A line of a menu is chosen.")]
    public required string MenuSelect { get; init; }

    [DataValue("The person who counts as the badger for the music, by the name in cast.json.")]
    public required string Badger { get; init; }
}

/// <summary>The contents of <c>sounds.json</c>: sounds and echoes, and how quiet the music gets for a voice.</summary>
internal sealed record SoundsFile
{
    public const string FileName = "sounds.json";

    public static DataFormat<SoundsFile> Format { get; } = new(
        "sounds", version: 1, "The sounds and the echoes, and how quiet the music gets for a voice.", WellSpokenJson.Default.SoundsFile);

    [DataValue("The sounds that a scene can play, by names of your own.")]
    public required IReadOnlyDictionary<string, SoundEntry> Sounds { get; init; }

    [DataValue("The echoes of places and jars, by names of your own.")]
    public required IReadOnlyDictionary<string, EchoSettings> Echoes { get; init; }

    [DataValue("Which sounds play on their own, and who the badger is.")]
    public required SoundCues Cues { get; init; }

    [DataValue("How the music gets quieter while somebody says real words.")]
    public required MusicDip WordsDip { get; init; }

    [DataValue("How the music gets quieter while a jar speaks. It almost stops.")]
    public required MusicDip JarDip { get; init; }

    [DataValue("How the music gets quieter while somebody murmurs.")]
    public required MusicDip MurmurDip { get; init; }

    [DataValue("Which part of the volume of the sound that goes on is left while somebody speaks.", Minimum = 0, Maximum = 1)]
    public required float AmbientWhileSpeaking { get; init; }

    [DataValue("How long a voice takes to fade out when the player does not wait for its end, in seconds.", Minimum = 0, Maximum = 5)]
    public required float SecondsOfVoiceFade { get; init; }
}

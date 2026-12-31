// 261227_code
// 261227_documentation
using Shvlchck.Audio;
using Shvlchck.Core;

namespace Shvlchck.Games.Voices;

/// <summary>The contents of <c>listening.json</c>: what can be changed while listening, and the music.</summary>
internal sealed record ListeningFile
{
    public const string FileName = "listening.json";

    public static DataFormat<ListeningFile> Format { get; } = new(
        "listening", version: 1, "What can be changed while listening to the voices, and the music.", VoicesJson.Default.ListeningFile);

    [DataValue("The echoes, in the order of their buttons.")]
    public required IReadOnlyList<NamedEcho> Echoes { get; init; }

    [DataValue("How far the buttons change the pitch.")]
    public required ChangeRange Pitch { get; init; }

    [DataValue("How far the buttons change the speed.")]
    public required ChangeRange Speed { get; init; }

    [DataValue("The pause between two lines when all of them are heard, in seconds.", Minimum = 0, Maximum = 10)]
    public required float SecondsBetweenLines { get; init; }

    [DataValue("The song that can play behind the voices.", FileExtension = ".song")]
    public required string Song { get; init; }

    [DataValue("The state of the song.")]
    public required string SongState { get; init; }

    [DataValue("How the music gets quieter while somebody says real words.")]
    public required MusicDip MusicDip { get; init; }
}

/// <summary>An echo with the text on its button.</summary>
internal sealed record NamedEcho
{
    [DataValue("The text on the button.")]
    public required string Name { get; init; }

    [DataValue("The echo. Leave it out for none.")]
    public EchoSettings? Echo { get; init; }
}

/// <summary>How far two buttons can change something. 1 leaves it as it is.</summary>
internal sealed record ChangeRange
{
    [DataValue("The least it can be multiplied with.", Minimum = 0.25, Maximum = 1)]
    public required float Least { get; init; }

    [DataValue("The most it can be multiplied with.", Minimum = 1, Maximum = 4)]
    public required float Most { get; init; }

    [DataValue("How much one press changes.", Minimum = 0.01, Maximum = 1)]
    public required float Step { get; init; }
}

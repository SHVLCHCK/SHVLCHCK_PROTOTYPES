// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>watching.json</c>: how the player watches what the computer does.</summary>
internal sealed record WatchingFile
{
    public const string FileName = "watching.json";

    public static DataFormat<WatchingFile> Format { get; } = new(
        "watching", version: 1, "How the player watches the turn of the computer.", TurnedEarthJson.Default.WatchingFile);

    [DataValue("How many tiles somebody of the computer goes in a second in the picture.", Minimum = 0.1, Maximum = 1000)]
    public required float TilesPerSecond { get; init; }

    [DataValue("How many seconds the picture waits after somebody went.", Minimum = 0, Maximum = 10)]
    public required float SecondsAfterWay { get; init; }

    [DataValue("How many seconds the picture waits after somebody did something else, such as strike. It is time to read what happened.", Minimum = 0, Maximum = 10)]
    public required float SecondsAfterBlow { get; init; }

    [DataValue("How many times faster everything goes while the player holds the key or the mouse button for it.", Minimum = 1, Maximum = 100)]
    public required float FasterFactor { get; init; }

    [DataValue("True when a list of what happened opens by itself after the turn of the computer. A key opens it at any time.")]
    public required bool OpensHistory { get; init; }
}

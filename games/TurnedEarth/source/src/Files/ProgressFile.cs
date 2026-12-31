// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Opponent;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>What the game remembers about the player: which battles are won, how well the computer plays, and whether effects are calm.</summary>
internal sealed record ProgressFile
{
    public const string FileName = "progress.json";

    public static DataFormat<ProgressFile> Format { get; } = new(
        "turned-earth-progress", version: 1, "The battles that the player has won, and two choices.", TurnedEarthJson.Default.ProgressFile);

    [DataValue("The files of the battles that have been won.")]
    public required IReadOnlyList<string> Won { get; init; }

    [DataValue("How well the computer plays, or nothing for the level in planning.json.")]
    public ComputerLevel? Level { get; init; }

    [DataValue("True when nothing flickers, flashes or shakes.")]
    public required bool IsCalm { get; init; }
}

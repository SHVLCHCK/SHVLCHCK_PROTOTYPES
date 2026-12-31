// 261226_code
// 261226_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>The contents of <c>finding.json</c>: how she digs and opens things.</summary>
internal sealed record FindingRules
{
    public const string FileName = "finding.json";

    public static DataFormat<FindingRules> Format { get; } = new(
        "finding",
        version: 1,
        "How the hero digs and opens things. Distances are in tiles, and times in seconds.",
        Files.DeepSettJson.Default.FindingRules);

    [DataValue(
        "How far from a chest or a door she can open it, in tiles between the edge of its tile and the box at her feet.",
        Minimum = 0.05,
        Maximum = 5)]
    public required float OpensWithinTiles { get; init; }

    [DataValue(
        "How far ahead of the middle of her box she digs. When nothing there can be dug, she digs the tile below her.",
        Minimum = 0,
        Maximum = 3)]
    public required float TilesAheadToDig { get; init; }

    [DataValue(
        "How long it takes from the button until the hole is there. Being hit meanwhile stops her, and a roll does too.",
        Minimum = 0.02,
        Maximum = 5)]
    public required float SecondsBeforeDug { get; init; }

    [DataValue("How long she needs after that until she can walk again.", Minimum = 0, Maximum = 5)]
    public required float SecondsAfterDug { get; init; }
}

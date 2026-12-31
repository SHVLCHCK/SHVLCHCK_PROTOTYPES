// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>treasures.json</c>: what lies in the ground.</summary>
internal sealed record TreasuresFile
{
    public const string FileName = "treasures.json";

    public static DataFormat<TreasuresFile> Format { get; } = new(
        "treasures", version: 1, "What lies in the ground. The order makes no difference, because they are shuffled.", CallASpadeJson.Default.TreasuresFile);

    [DataValue("The treasures. There must be at least one for each of the four holes.")]
    public required IReadOnlyList<TreasureEntry> Treasures { get; init; }
}

/// <summary>One treasure.</summary>
internal sealed record TreasureEntry
{
    [DataValue("What it is, as part of a sentence.")]
    public required string Name { get; init; }

    [DataValue("How deep it lies.", Minimum = 1, Maximum = 30)]
    public required int Depth { get; init; }

    [DataValue("How much honey it is worth.", Minimum = 1, Maximum = 20)]
    public required int Worth { get; init; }
}

// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>ground.json</c>: what each kind of tile costs, what hides, and what can be dug up.</summary>
internal sealed record GroundFile
{
    public const string FileName = "ground.json";

    public static DataFormat<GroundFile> Format { get; } = new(
        "ground", version: 2, "The kinds of ground that a map can have.", TurnedEarthJson.Default.GroundFile);

    [DataValue(
        "How many steps it takes to climb a heap of earth. Everybody who can go needs at least as many steps, or heaps would shut them in.",
        Minimum = 1,
        Maximum = 100)]
    public required int HeapSteps { get; init; }

    [DataValue("The kinds of ground by name. The maps of the battles use these names, and look.json has a picture for each of them.")]
    public required IReadOnlyDictionary<string, GroundEntry> Grounds { get; init; }
}

/// <summary>A kind of ground.</summary>
internal sealed record GroundEntry
{
    [DataValue("The name that the player reads.")]
    public required string Name { get; init; }

    [DataValue("How many steps it takes to enter such a tile. Leave it out when nobody can enter it.", Minimum = 1, Maximum = 100)]
    public int? Steps { get; init; }

    [DataValue("True when nobody can see or throw past such a tile.")]
    public required bool Hides { get; init; }

    [DataValue("True when such a tile can be dug up.")]
    public required bool IsSoft { get; init; }

    [DataValue("True for sacks of grain. A raider that ends its turn beside them takes one, in a battle whose goal is to keep the grain.")]
    public bool? IsGrain { get; init; }

    public GroundKind ToKind(string key)
    {
        return new GroundKind(key, Name, Steps ?? GridWays.Closed, Hides, IsSoft, IsGrain ?? false);
    }
}

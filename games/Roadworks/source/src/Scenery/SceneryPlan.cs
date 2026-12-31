// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Scenery;

/// <summary>What stands beside the road of a track, as its file describes it. The kinds of things are in <c>scenery.json</c>.</summary>
internal sealed record SceneryPlan
{
    [DataValue("The name of the sky in look.json. The light and the haze belong to it.")]
    public required string Sky { get; init; }

    [DataValue("The name of what stands along the fence, in look.json.")]
    public required string Fence { get; init; }

    [DataValue("Any number. Another one puts the things of the rows and groups elsewhere.", Minimum = 0, Maximum = 1000000)]
    public required int Seed { get; init; }

    [DataValue("Signs in the sharp corners. Left out, there are none.")]
    public CornerSigns? CornerSigns { get; init; }

    [DataValue("Things that stand in rows along the road.")]
    public IReadOnlyList<ThingRow>? Rows { get; init; }

    [DataValue("Things that stand anywhere, such as the trees of a wood.")]
    public IReadOnlyList<ThingGroup>? Groups { get; init; }

    [DataValue("Single things at a place of your choice.")]
    public IReadOnlyList<SingleThing>? Things { get; init; }

    /// <summary>All names of kinds that the plan uses.</summary>
    public IEnumerable<string> GetKindNames()
    {
        IEnumerable<string> names = (Rows ?? []).SelectMany(row => row.Kinds)
            .Concat((Groups ?? []).SelectMany(group => group.Kinds))
            .Concat((Things ?? []).Select(thing => thing.Kind));
        return CornerSigns is null ? names : names.Append(CornerSigns.Kind);
    }
}

/// <summary>Signs on the outer side of corners, for the drivers who come toward them.</summary>
internal sealed record CornerSigns
{
    [DataValue("The name of a kind of thing. Its arrows must point to the right. In a corner to the left it is turned around.")]
    public required string Kind { get; init; }

    [DataValue("Only corners with at most this radius get signs.", Minimum = 1, Maximum = 5000)]
    public required float MostRadius { get; init; }

    [DataValue("How many signs stand in each corner.", Minimum = 1, Maximum = 20)]
    public required int Count { get; init; }

    [DataValue("How far apart they are.", Minimum = 1, Maximum = 100)]
    public required float Gap { get; init; }

    [DataValue("How far they are from the edge of the road.", Minimum = 0, Maximum = 100)]
    public required float Distance { get; init; }
}

/// <summary>A side of the road, in the direction of driving.</summary>
[JsonConverter(typeof(DataEnumConverter<RoadSide>))]
internal enum RoadSide
{
    Left,
    Right,
    Both,
}

/// <summary>Things that stand along the road at even distances.</summary>
internal sealed record ThingRow
{
    [DataValue("The names of the kinds of things. With more than one, they take turns.")]
    public required IReadOnlyList<string> Kinds { get; init; }

    [DataValue("The side of the road.")]
    public required RoadSide Side { get; init; }

    [DataValue("The name of the point of the road where the row begins. Left out, it goes along the whole road.")]
    public string? From { get; init; }

    [DataValue("The name of the point where it ends.")]
    public string? To { get; init; }

    [DataValue("How far apart the things are.", Minimum = 1, Maximum = 1000)]
    public required float Gap { get; init; }

    [DataValue("How far they are from the edge of the road.", Minimum = 0, Maximum = 300)]
    public required float Distance { get; init; }
}

/// <summary>Things at random places.</summary>
internal sealed record ThingGroup
{
    [DataValue("The names of the kinds of things. Each thing is one of them.")]
    public required IReadOnlyList<string> Kinds { get; init; }

    [DataValue(
        "How many of them to place. Where one would hide the road, or stand in something else, there is none.", Minimum = 1, Maximum = 20000)]
    public required int Count { get; init; }

    [DataValue("The least distance from the edge of the road, or from the fence when they are outside of it.", Minimum = 0, Maximum = 3000)]
    public required float From { get; init; }

    [DataValue("The largest distance.", Minimum = 0, Maximum = 3000)]
    public required float To { get; init; }

    [DataValue("How many of them stand close together. Left out, each one stands alone.", Minimum = 1, Maximum = 200)]
    public int? Together { get; init; }

    [DataValue("How far those that stand together are spread.", Minimum = 0, Maximum = 300)]
    public float? Spread { get; init; }

    [DataValue("Whether they are outside of the fence, where no car goes. Left out, they are inside.")]
    public bool? IsOutside { get; init; }
}

/// <summary>One thing at a chosen place.</summary>
internal sealed record SingleThing
{
    [DataValue("The name of a kind of thing.")]
    public required string Kind { get; init; }

    [DataValue("Its place to the right.", Minimum = -5000, Maximum = 5000)]
    public required float X { get; init; }

    [DataValue("Its place to the near side.", Minimum = -5000, Maximum = 5000)]
    public required float Z { get; init; }

    [DataValue("How far it is turned to the left, seen from above, in degrees. Left out, its front is on the near side.", Minimum = -360, Maximum = 360)]
    public float? DegreesAround { get; init; }

    [DataValue("How much larger it is than usual. Left out, it has its usual size.", Minimum = 0.1, Maximum = 10)]
    public float? Size { get; init; }
}

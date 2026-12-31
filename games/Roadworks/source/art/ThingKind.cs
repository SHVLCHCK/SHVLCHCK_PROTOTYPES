// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>A kind of thing that can stand beside a road.</summary>
internal sealed record ThingKind
{
    [DataValue("What it is.")]
    public required ThingShape Shape { get; init; }

    [DataValue("How high it is.", Minimum = 0.05, Maximum = 100)]
    public required float Height { get; init; }

    [DataValue("How wide it is.", Minimum = 0.05, Maximum = 100)]
    public required float Width { get; init; }

    [DataValue("How much larger or smaller some of them are, as a share of the size. Left out, all have the same size.", Minimum = 0, Maximum = 0.7)]
    public float? SizeVariation { get; init; }

    [DataValue("Its main color. With more than one, each thing gets one of them.")]
    public required IReadOnlyList<Color> Colors { get; init; }

    [DataValue("The color of its trunk, its posts or its other parts.")]
    public required Color DetailColor { get; init; }

    [DataValue("The color of stripes, lamps and other marks. Left out, it is the detail color.")]
    public Color? MarkColor { get; init; }

    [DataValue(
        "How far from its middle a car bumps into it. Left out, a car goes through it, so leave it out only for small things.",
        Minimum = 0.05,
        Maximum = 50)]
    public float? SolidRadius { get; init; }

    /// <summary>The color of marks.</summary>
    [JsonIgnore]
    public Color Mark => MarkColor ?? DetailColor;
}

/// <summary>The shapes that the game can build.</summary>
[JsonConverter(typeof(DataEnumConverter<ThingShape>))]
internal enum ThingShape
{
    RoundTree,
    TallTree,
    Pine,
    Bush,
    Rock,
    Grass,
    Flowers,
    HayBale,
    Post,
    ArrowSign,
    WarningSign,
    Barrier,
    Cone,
    Lamp,
    Bench,
    Planter,
    Stall,
    Crates,
    Fountain,
    Steeple,
    Windmill,
    Digger,
}

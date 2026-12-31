// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Physics;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>roads.json</c>: how all roads are built, and what they can be made of.</summary>
internal sealed record RoadsFile
{
    public const string FileName = "roads.json";

    public static DataFormat<RoadsFile> Format { get; } = new(
        "roads", version: 1, "How all roads are built, and what they can be made of.", RoadworksJson.Default.RoadsFile);

    [DataValue("The sizes that all roads share.")]
    public required RoadBuildSettings Building { get; init; }

    [DataValue("What roads, ground, walls and buildings can be made of, by the names that the tracks use.")]
    public required IReadOnlyDictionary<string, RoadSurface> Surfaces { get; init; }
}

/// <summary>Something that a road, the ground, a wall or a building can be made of.</summary>
internal sealed record RoadSurface
{
    [DataValue("How it feels to a car.")]
    public required SurfaceMaterial Material { get; init; }

    [DataValue("Its light color. The color of a road and of the ground changes from place to place between the light and the dark one.")]
    public required Color LightColor { get; init; }

    [DataValue("Its dark color. The pieces of a road's edges are light and dark in turn.")]
    public required Color DarkColor { get; init; }

    [DataValue("The color of the dust that wheels raise on it. Left out, there is only smoke when they slide.")]
    public Color? DustColor { get; init; }

    [DataValue("Whether a road of it has painted lines. Left out, it has none.")]
    public bool? HasLines { get; init; }

    [DataValue("How much darker some patches of a road of it are, as a share. Such a road has patches instead of lines and lanes.", Minimum = 0, Maximum = 0.5)]
    public float? PatchShade { get; init; }
}

// 261226_code
// 261226_documentation
using Shvlchck.Core;
using Shvlchck.Physics;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>
/// The contents of <c>area.json</c>: the gray area to try the car in. It is a square whose middle is at 0,0. X goes to the
/// right, and Z goes to the near side. One unit is one meter.
/// </summary>
internal sealed record AreaFile
{
    public const string FileName = "area.json";

    public static DataFormat<AreaFile> Format { get; } = new(
        "area", version: 1, "The area to try the car in. X goes to the right, and Z to the near side.", RoadworksJson.Default.AreaFile);

    [DataValue("How many fields the ground has on each side.", Minimum = 2, Maximum = 400)]
    public required int Fields { get; init; }

    [DataValue("The width of a field. Hills are made of flat fields, so smaller ones make them rounder.", Minimum = 0.5, Maximum = 100)]
    public required float FieldSize { get; init; }

    [DataValue("How many fields wide the squares of light and dark gray are.", Minimum = 1, Maximum = 100)]
    public required int FieldsPerSquare { get; init; }

    [DataValue("Where the car starts.")]
    public required AreaStart Start { get; init; }

    [DataValue("Round hills.")]
    public required IReadOnlyList<AreaHill> Hills { get; init; }

    [DataValue("Curves whose outer side is higher. Each one is half a ring on the far side of its middle.")]
    public required IReadOnlyList<AreaBankedCurve> BankedCurves { get; init; }

    [DataValue("Ramps to jump from. They rise toward the far side.")]
    public required IReadOnlyList<AreaRamp> Ramps { get; init; }

    [DataValue("Places with rough ground.")]
    public required IReadOnlyList<AreaRoughPlace> RoughPlaces { get; init; }

    [DataValue("Walls on the ground.")]
    public required IReadOnlyList<AreaWall> Walls { get; init; }

    [DataValue("The height of the fence around the area.", Minimum = 0.1, Maximum = 100)]
    public required float FenceHeight { get; init; }

    [DataValue("What the smooth ground is made of.")]
    public required SurfaceMaterial SmoothGround { get; init; }

    [DataValue("What the rough ground is made of.")]
    public required SurfaceMaterial RoughGround { get; init; }

    [DataValue("What the walls and the fence are made of.")]
    public required SurfaceMaterial WallMaterial { get; init; }
}

/// <summary>Where the car starts.</summary>
internal sealed record AreaStart
{
    [DataValue("Its place to the right.", Minimum = -10000, Maximum = 10000)]
    public required float X { get; init; }

    [DataValue("Its place to the near side.", Minimum = -10000, Maximum = 10000)]
    public required float Z { get; init; }

    [DataValue("How many degrees the car is turned to the left. With 0 it points to the far side.", Minimum = -360, Maximum = 360)]
    public required float DegreesAround { get; init; }
}

/// <summary>A round hill.</summary>
internal sealed record AreaHill
{
    [DataValue("Its middle to the right.", Minimum = -10000, Maximum = 10000)]
    public required float X { get; init; }

    [DataValue("Its middle to the near side.", Minimum = -10000, Maximum = 10000)]
    public required float Z { get; init; }

    [DataValue("How far it reaches.", Minimum = 1, Maximum = 10000)]
    public required float Radius { get; init; }

    [DataValue("How high it is. Below 0, it is a hollow.", Minimum = -100, Maximum = 100)]
    public required float Height { get; init; }
}

/// <summary>Half a ring of ground whose outer side is higher.</summary>
internal sealed record AreaBankedCurve
{
    [DataValue("The middle of the ring to the right.", Minimum = -10000, Maximum = 10000)]
    public required float X { get; init; }

    [DataValue("The middle of the ring to the near side.", Minimum = -10000, Maximum = 10000)]
    public required float Z { get; init; }

    [DataValue("Where the ground begins to rise.", Minimum = 1, Maximum = 10000)]
    public required float InnerRadius { get; init; }

    [DataValue("Where it is highest.", Minimum = 1, Maximum = 10000)]
    public required float OuterRadius { get; init; }

    [DataValue("Its height there.", Minimum = 0, Maximum = 100)]
    public required float Height { get; init; }

    [DataValue("How far the ground needs outside of the ring to come down again.", Minimum = 1, Maximum = 10000)]
    public required float FallWidth { get; init; }

    [DataValue("How far the curve needs at both ends to reach its full height.", Minimum = 1, Maximum = 10000)]
    public required float EndLength { get; init; }
}

/// <summary>A ramp that rises toward the far side and ends there.</summary>
internal sealed record AreaRamp
{
    [DataValue("Its middle to the right.", Minimum = -10000, Maximum = 10000)]
    public required float X { get; init; }

    [DataValue("Its near end, where it begins to rise.", Minimum = -10000, Maximum = 10000)]
    public required float Z { get; init; }

    [DataValue("Its width.", Minimum = 1, Maximum = 1000)]
    public required float Width { get; init; }

    [DataValue("Its length.", Minimum = 1, Maximum = 1000)]
    public required float Length { get; init; }

    [DataValue("Its height at the far end.", Minimum = 0.1, Maximum = 100)]
    public required float Height { get; init; }
}

/// <summary>A place with bumps and with ground that slows the wheels down.</summary>
internal sealed record AreaRoughPlace
{
    [DataValue("Its middle to the right.", Minimum = -10000, Maximum = 10000)]
    public required float X { get; init; }

    [DataValue("Its middle to the near side.", Minimum = -10000, Maximum = 10000)]
    public required float Z { get; init; }

    [DataValue("Its width.", Minimum = 1, Maximum = 10000)]
    public required float Width { get; init; }

    [DataValue("Its length.", Minimum = 1, Maximum = 10000)]
    public required float Length { get; init; }

    [DataValue("How high the bumps are.", Minimum = 0, Maximum = 10)]
    public required float BumpHeight { get; init; }
}

/// <summary>A straight wall.</summary>
internal sealed record AreaWall
{
    [DataValue("Its middle to the right.", Minimum = -10000, Maximum = 10000)]
    public required float X { get; init; }

    [DataValue("Its middle to the near side.", Minimum = -10000, Maximum = 10000)]
    public required float Z { get; init; }

    [DataValue("How long it is.", Minimum = 0.1, Maximum = 10000)]
    public required float Length { get; init; }

    [DataValue("How thick it is.", Minimum = 0.1, Maximum = 1000)]
    public required float Thickness { get; init; }

    [DataValue("How high it is above the ground at height 0.", Minimum = 0.1, Maximum = 100)]
    public required float Height { get; init; }

    [DataValue("How many degrees it is turned to the left, seen from above. With 0 it goes from left to right.", Minimum = -360, Maximum = 360)]
    public required float DegreesAround { get; init; }
}

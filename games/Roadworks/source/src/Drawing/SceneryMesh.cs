// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Art;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Scenery;
using Shvlchck.Games.Roadworks.Tracks;
using Shvlchck.Graphics;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Makes the pictures of what stands beside a road: things, houses and the arch over the start line.</summary>
internal static class SceneryMesh
{
    /// <summary>How many different shapes each kind of thing has.</summary>
    private const int Variants = 4;

    /// <summary>Adds all things of a track.</summary>
    public static void AddThings(ShapeBuilder shape, IEnumerable<PlacedThing> things, IReadOnlyDictionary<string, ThingKind> kinds)
    {
        Dictionary<(string Kind, int Color, int Variant), MeshVertex[]> built = [];

        foreach (PlacedThing thing in things)
        {
            ThingKind kind = kinds[thing.Kind];
            (string, int, int) key = (thing.Kind, thing.Look % kind.Colors.Count, thing.Look / kind.Colors.Count % Variants);

            if (!built.TryGetValue(key, out MeshVertex[]? vertices))
            {
                vertices = ThingShapes.Create(kind, kind.Colors[key.Item2], new RandomNumbers(key.Item3)).ToVertices();
                built.Add(key, vertices);
            }

            shape.AddShape(vertices, thing.GetPlace());
        }
    }

    /// <summary>Adds the houses. What they look like depends on where they stand, so another house in the file changes none of them.</summary>
    public static void AddHouses(ShapeBuilder shape, Track track, GameFiles files)
    {
        foreach (StandingBuilding building in track.Land.Buildings)
        {
            HousePlace place = GetHousePlace(building, track.Line);
            bool hasStyle = files.Scenery.Houses.TryGetValue(building.Surface, out HouseStyle? style);

            if (hasStyle)
            {
                int seed = (int)(MathF.Abs(place.Corners[0].X * 31f) + MathF.Abs(place.Corners[0].Y * 17f));
                shape.AddShape(HouseShape.Create(place, style!, new RandomNumbers(seed)).ToVertices(), Matrix4x4.Identity);
            }

            if (!hasStyle || !HouseShape.HasRoof(place))
            {
                AddPlainBuilding(shape, building, files.Roads.Surfaces[building.Surface]);
            }
        }
    }

    /// <summary>Adds the arch over the start line.</summary>
    public static void AddArch(ShapeBuilder shape, Track track, ArchLook look)
    {
        RoadPlace line = track.Gates[0].Place;
        ShapeBuilder arch = ArchShape.Create(StartArch.GetReach(line, track.Land.Strip.EdgeWidth, look), look);
        float around = MathF.Atan2(-line.Forward.X, -line.Forward.Z);
        shape.AddShape(arch.ToVertices(), Matrix4x4.CreateRotationY(around) * Matrix4x4.CreateTranslation(line.Middle));
    }

    private static HousePlace GetHousePlace(StandingBuilding building, RoadLine line)
    {
        Vector2[] corners = [.. building.Corners];
        Vector2 middle = corners.Aggregate(Vector2.Add) / corners.Length;
        Vector3 street = line.FindNearest(new Vector3(middle.X, 0f, middle.Y)).Place.Middle;
        return new HousePlace(corners, building.Bottom, building.Ground, building.Top, new Vector2(street.X, street.Z));
    }

    /// <summary>A block with a flat roof.</summary>
    private static void AddPlainBuilding(ShapeBuilder shape, StandingBuilding building, RoadSurface surface)
    {
        foreach (LandTriangle triangle in building.Triangles)
        {
            shape.AddTriangle(triangle.First, triangle.Second, triangle.Third, triangle.IsDark ? surface.DarkColor : surface.LightColor);
        }
    }
}

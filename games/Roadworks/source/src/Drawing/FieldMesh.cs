// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Scenery;
using Shvlchck.Graphics;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Makes the picture of the ground beside a road. Its color changes softly from place to place.</summary>
internal static class FieldMesh
{
    private const int NoiseSeed = 23;

    /// <summary>About how far it is from a light place to a dark one, in meters.</summary>
    private const float ShadeSize = 38f;

    /// <summary>How much of the dust's color the ground has right beside the road, where it is worn.</summary>
    private const float VergeShare = 0.55f;

    public static MeshData Create(Land land, IReadOnlyDictionary<string, RoadSurface> surfaces)
    {
        MeshCorners corners = new();
        GroundNormals normals = new(land.Ground);
        HashSet<Vector3> borders = [];

        for (int row = 0; row < land.Strip.RowCount; row++)
        {
            borders.Add(land.Strip.GetCorner(row, 0));
            borders.Add(land.Strip.GetCorner(row, 3));
        }

        foreach (LandTriangle triangle in land.Fields)
        {
            RoadSurface surface = surfaces[triangle.Surface];
            AddCorner(triangle.First, surface);
            AddCorner(triangle.Second, surface);
            AddCorner(triangle.Third, surface);
        }

        return corners.CreateMesh();

        void AddCorner(Vector3 place, RoadSurface surface)
        {
            float shade = ValueNoise.GetRough(new Vector2(place.X, place.Z) / ShadeSize, NoiseSeed);
            Color color = Color.Blend(surface.DarkColor, surface.LightColor, shade);

            if (surface.DustColor is Color dust && borders.Contains(place))
            {
                color = Color.Blend(color, dust, VergeShare);
            }

            corners.Add(place, color, normals.Get(place));
        }
    }
}

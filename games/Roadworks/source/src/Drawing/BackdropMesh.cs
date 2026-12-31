// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Scenery;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Makes the picture of the country outside of the fence: rings around the land that get wider and wider.</summary>
internal static class BackdropMesh
{
    /// <summary>Every ring is this many times as wide as the one before it. So far triangles are large, and there are few of them.</summary>
    private const float Growth = 1.32f;
    private const float FirstWidth = 18f;
    private const int NoiseSeed = 47;

    /// <summary>About how large a field is, in meters.</summary>
    private const float FieldSize = 110f;

    /// <summary>How many corners of the fence one side of a ring's piece takes up.</summary>
    private const int CornersPerPiece = 2;

    public static MeshData Create(Backdrop backdrop, IReadOnlyList<Vector3> outline, BackdropLook look)
    {
        MeshCorners corners = new();
        Vector2[] fence = [.. outline.Where((_, index) => index % CornersPerPiece == 0).Select(corner => new Vector2(corner.X, corner.Z))];
        Vector3[] inner = CreateRing(backdrop, fence, 0f);
        float distance = 0f;

        for (float width = FirstWidth; distance < look.Distance; width *= Growth)
        {
            distance += width;
            Vector3[] outer = CreateRing(backdrop, fence, distance);

            for (int index = 0; index < fence.Length; index++)
            {
                int next = (index + 1) % fence.Length;
                AddTriangle(corners, inner[index], outer[index], outer[next], look, backdrop);
                AddTriangle(corners, inner[index], outer[next], inner[next], look, backdrop);
            }

            inner = outer;
        }

        return corners.CreateMesh();
    }

    private static Vector3[] CreateRing(Backdrop backdrop, Vector2[] fence, float distance)
    {
        return
        [
            .. fence.Select(corner =>
            {
                Vector2 place = corner + (Vector2.Normalize(corner - backdrop.Middle) * distance);
                return new Vector3(place.X, backdrop.GetHeight(place), place.Y);
            }),
        ];
    }

    private static void AddTriangle(
        MeshCorners corners, Vector3 first, Vector3 second, Vector3 third, BackdropLook look, Backdrop backdrop)
    {
        Vector3 middle = (first + second + third) / 3f;
        Vector2 flat = new(middle.X, middle.Z);
        Color field = GetFieldColor(flat, look);
        float mountain = Math.Clamp((backdrop.GetDistance(flat) - look.MountainDistance) / look.MountainDistance, 0f, 1f);
        Color color = Color.Blend(field, look.Mountains, mountain);
        corners.Add(first, color);
        corners.Add(second, color);
        corners.Add(third, color);
    }

    /// <summary>Each field has one of the colors.</summary>
    private static Color GetFieldColor(Vector2 place, BackdropLook look)
    {
        Vector2 field = new(MathF.Floor(place.X / FieldSize), MathF.Floor(place.Y / FieldSize));
        int number = (int)(ValueNoise.Get(field, NoiseSeed) * look.Fields.Count);
        return look.Fields[Math.Min(number, look.Fields.Count - 1)];
    }
}

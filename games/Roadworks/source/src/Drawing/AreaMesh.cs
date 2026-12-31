// 261227_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Area;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Makes the picture of the test area: its triangles in plain colors.</summary>
/// <remarks>Every triangle has its own vertices, so the light shows how each field leans.</remarks>
internal static class AreaMesh
{
    public static MeshData Create(IReadOnlyList<AreaTriangle> triangles, AreaLook look)
    {
        MeshVertex[] vertices = new MeshVertex[triangles.Count * 3];
        int[] indices = [.. Enumerable.Range(0, vertices.Length)];

        for (int index = 0; index < triangles.Count; index++)
        {
            AreaTriangle triangle = triangles[index];
            Color color = GetColor(triangle.Part, look);
            vertices[index * 3] = new MeshVertex(triangle.First, Vector2.Zero, color);
            vertices[(index * 3) + 1] = new MeshVertex(triangle.Second, Vector2.Zero, color);
            vertices[(index * 3) + 2] = new MeshVertex(triangle.Third, Vector2.Zero, color);
        }

        return new MeshData(vertices, indices);
    }

    private static Color GetColor(AreaPart part, AreaLook look)
    {
        return part switch
        {
            AreaPart.LightGround => look.LightGround,
            AreaPart.DarkGround => look.DarkGround,
            AreaPart.LightRoughGround => look.LightRoughGround,
            AreaPart.DarkRoughGround => look.DarkRoughGround,
            _ => look.Walls,
        };
    }
}

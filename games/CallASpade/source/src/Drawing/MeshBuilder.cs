// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Drawing;

/// <summary>Collects flat pieces and makes a 3D shape of them.</summary>
internal sealed class MeshBuilder
{
    private readonly List<MeshVertex> vertices = [];
    private readonly List<int> indices = [];

    /// <summary>Adds a flat piece without holes and dents.</summary>
    /// <param name="corners">The corners, in the order around the piece. It does not matter which way they go.</param>
    /// <param name="facing">The side from which the piece can be seen.</param>
    /// <param name="color">Its color.</param>
    /// <param name="findTexturePlace">Finds the place in the picture for a corner, or null for its upper left pixel everywhere.</param>
    public void AddPiece(ReadOnlySpan<Vector3> corners, Vector3 facing, Color color, Func<Vector3, Vector2>? findTexturePlace = null)
    {
        int first = vertices.Count;

        foreach (Vector3 corner in corners)
        {
            vertices.Add(new MeshVertex(corner, findTexturePlace?.Invoke(corner) ?? Vector2.Zero, color) { Normal = facing });
        }

        // Seen from the front, the corners of a triangle must go around counterclockwise.
        Vector3 way = Vector3.Cross(corners[1] - corners[0], corners[2] - corners[0]);
        bool isCounterclockwise = Vector3.Dot(way, facing) > 0f;

        for (int index = 2; index < corners.Length; index++)
        {
            indices.Add(first);
            indices.Add(first + (isCounterclockwise ? index - 1 : index));
            indices.Add(first + (isCounterclockwise ? index : index - 1));
        }
    }

    /// <summary>Adds a level rectangle that can be seen from above.</summary>
    public void AddFloor(
        float left, float right, float back, float front, float height, Color color, Func<Vector3, Vector2>? findTexturePlace = null)
    {
        if (right > left && front > back)
        {
            AddPiece(
                [new(left, height, front), new(right, height, front), new(right, height, back), new(left, height, back)],
                Vector3.UnitY,
                color,
                findTexturePlace);
        }
    }

    /// <summary>Adds a box without its lower side.</summary>
    public void AddBlock(
        float left, float right, float back, float front, float height, Color color, Func<Vector3, Vector2>? findTexturePlace = null)
    {
        AddFloor(left, right, back, front, height, color, findTexturePlace);
        AddPiece([new(left, 0f, front), new(right, 0f, front), new(right, height, front), new(left, height, front)], Vector3.UnitZ, color, findTexturePlace);
        AddPiece([new(left, 0f, back), new(right, 0f, back), new(right, height, back), new(left, height, back)], -Vector3.UnitZ, color, findTexturePlace);
        AddPiece([new(right, 0f, back), new(right, 0f, front), new(right, height, front), new(right, height, back)], Vector3.UnitX, color, findTexturePlace);
        AddPiece([new(left, 0f, back), new(left, 0f, front), new(left, height, front), new(left, height, back)], -Vector3.UnitX, color, findTexturePlace);
    }

    public MeshData Build()
    {
        return new MeshData([.. vertices], [.. indices]);
    }
}

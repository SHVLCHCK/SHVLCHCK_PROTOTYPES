// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Collects the corners of triangles for a mesh in which no two triangles share a corner.</summary>
internal sealed class MeshCorners
{
    private readonly List<MeshVertex> corners = [];

    /// <summary>Adds one corner. Three of them make a triangle, and run counterclockwise, seen from its front.</summary>
    /// <param name="position">Where it is.</param>
    /// <param name="color">Its color.</param>
    /// <param name="normal">Which way the surface faces there, or null for a flat triangle.</param>
    public void Add(Vector3 position, Color color, Vector3? normal = null)
    {
        corners.Add(new MeshVertex(position, Vector2.Zero, color) { Normal = normal });
    }

    /// <summary>Adds a flat side with four corners in one color.</summary>
    public void AddQuad(Vector3 first, Vector3 second, Vector3 third, Vector3 fourth, Color color)
    {
        Add(first, color);
        Add(second, color);
        Add(third, color);
        Add(first, color);
        Add(third, color);
        Add(fourth, color);
    }

    public MeshData CreateMesh()
    {
        return new MeshData([.. corners], [.. Enumerable.Range(0, corners.Count)]);
    }
}

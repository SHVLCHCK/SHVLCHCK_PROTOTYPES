// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>Puts a shape together from simple parts. One unit is one meter, Y points up, and the front of a thing is at -Z.</summary>
/// <remarks>Every triangle has its own corners, so flat sides stay flat in the light. Only round parts get soft shading.</remarks>
internal sealed class ShapeBuilder
{
    private readonly List<MeshVertex> vertices = [];

    /// <summary>Where the next parts go, compared with the middle of the shape.</summary>
    public Matrix4x4 Place { get; set; } = Matrix4x4.Identity;

    public int TriangleCount => vertices.Count / 3;

    public MeshVertex[] ToVertices()
    {
        return [.. vertices];
    }

    public MeshData CreateMesh()
    {
        return new MeshData(ToVertices(), [.. Enumerable.Range(0, vertices.Count)]);
    }

    /// <summary>Adds a copy of a finished shape.</summary>
    /// <param name="shape">The corners of the shape's triangles.</param>
    /// <param name="place">
    /// Where the copy goes. It may be larger, smaller or mirrored, but must have the same size in every direction.
    /// </param>
    public void AddShape(ReadOnlySpan<MeshVertex> shape, in Matrix4x4 place)
    {
        // In a mirror, the corners of a triangle run the other way around.
        bool isMirrored = place.GetDeterminant() < 0f;

        for (int index = 0; index < shape.Length; index++)
        {
            MeshVertex vertex = shape[isMirrored ? index + 2 - (index % 3 * 2) : index];
            vertices.Add(vertex with
            {
                Position = Vector3.Transform(vertex.Position, place),
                Normal = vertex.Normal is Vector3 normal ? Vector3.TransformNormal(normal, place) : null,
            });
        }
    }

    /// <summary>Adds a triangle. Seen from its front, the corners run counterclockwise.</summary>
    public void AddTriangle(Vector3 first, Vector3 second, Vector3 third, Color color)
    {
        AddVertex(first, null, color);
        AddVertex(second, null, color);
        AddVertex(third, null, color);
    }

    /// <summary>Adds a flat side with four corners, which run counterclockwise, seen from its front.</summary>
    public void AddQuad(Vector3 first, Vector3 second, Vector3 third, Vector3 fourth, Color color)
    {
        AddTriangle(first, second, third, color);
        AddTriangle(first, third, fourth, color);
    }

    /// <summary>Adds a box.</summary>
    public void AddBox(Vector3 middle, Vector3 size, Color color)
    {
        AddTaperedBox(middle - new Vector3(0f, size.Y / 2f, 0f), size, new Vector2(size.X, size.Z), color);
    }

    /// <summary>Adds a box whose top has another size than its bottom.</summary>
    /// <param name="bottomMiddle">The middle of its bottom.</param>
    /// <param name="size">The width and length of its bottom, and its height.</param>
    /// <param name="topSize">The width and length of its top.</param>
    /// <param name="color">The color.</param>
    /// <param name="topBack">How far the top is moved to the back.</param>
    public void AddTaperedBox(Vector3 bottomMiddle, Vector3 size, Vector2 topSize, Color color, float topBack = 0f)
    {
        AddTube(
            GetRectangle(bottomMiddle, new Vector2(size.X, size.Z)),
            GetRectangle(bottomMiddle + new Vector3(0f, size.Y, topBack), topSize),
            color,
            hasEnds: true);
    }

    /// <summary>Joins two outlines with the same number of corners.</summary>
    /// <param name="from">The first outline. Seen from the second one, it runs counterclockwise.</param>
    /// <param name="to">The second outline, in the same order.</param>
    /// <param name="color">The color.</param>
    /// <param name="hasEnds">Whether both outlines are closed with a flat side. They must not have corners that point inward.</param>
    public void AddTube(ReadOnlySpan<Vector3> from, ReadOnlySpan<Vector3> to, Color color, bool hasEnds)
    {
        for (int index = 0; index < from.Length; index++)
        {
            int next = (index + 1) % from.Length;
            AddQuad(from[index], from[next], to[next], to[index], color);
        }

        if (hasEnds)
        {
            for (int index = 1; index < from.Length - 1; index++)
            {
                AddTriangle(from[0], from[index + 1], from[index], color);
                AddTriangle(to[0], to[index], to[index + 1], color);
            }
        }
    }

    /// <summary>Adds a round bar from one place to another, with soft shading.</summary>
    public void AddBar(Vector3 from, Vector3 to, float radius, Color color, int sides = 6)
    {
        AddCone(from, to, radius, radius, color, sides);
    }

    /// <summary>Adds a round bar whose ends can have different sizes.</summary>
    /// <param name="from">The middle of its first end.</param>
    /// <param name="to">The middle of its second end.</param>
    /// <param name="fromRadius">The radius at the first end.</param>
    /// <param name="toRadius">The radius at the second end. 0 makes a point.</param>
    /// <param name="color">The color.</param>
    /// <param name="sides">How round it is.</param>
    /// <param name="isRound">Whether the light makes it look round. Otherwise each side is flat.</param>
    public void AddCone(
        Vector3 from, Vector3 to, float fromRadius, float toRadius, Color color, int sides = 8, bool isRound = true)
    {
        Vector3 way = Vector3.Normalize(to - from);
        Vector3 across = Vector3.Normalize(Vector3.Cross(way, MathF.Abs(way.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX));
        Vector3 along = Vector3.Cross(way, across);

        for (int side = 0; side < sides; side++)
        {
            Vector3 start = GetRound(across, along, side, sides);
            Vector3 end = GetRound(across, along, side + 1, sides);
            Vector3? startNormal = isRound ? start : null;
            Vector3? endNormal = isRound ? end : null;
            AddVertex(from + (start * fromRadius), startNormal, color);
            AddVertex(from + (end * fromRadius), endNormal, color);
            AddVertex(to + (end * toRadius), endNormal, color);

            if (toRadius > 0f)
            {
                AddVertex(from + (start * fromRadius), startNormal, color);
                AddVertex(to + (end * toRadius), endNormal, color);
                AddVertex(to + (start * toRadius), startNormal, color);
                AddTriangle(to, to + (start * toRadius), to + (end * toRadius), color);
            }

            if (fromRadius > 0f)
            {
                AddTriangle(from, from + (end * fromRadius), from + (start * fromRadius), color);
            }
        }
    }

    /// <summary>Adds a ball, or an egg when the radii differ.</summary>
    /// <param name="middle">Its middle.</param>
    /// <param name="radii">How far it goes in each direction.</param>
    /// <param name="bottomColor">The color at its bottom.</param>
    /// <param name="topColor">The color at its top. In between, the two blend.</param>
    /// <param name="sides">How round it is, seen from above. It has half as many rings from the bottom to the top.</param>
    /// <param name="bump">Moves each corner. It gets the direction of the corner, and gives the share of the radius.</param>
    public void AddBall(
        Vector3 middle, Vector3 radii, Color bottomColor, Color topColor, int sides, Func<Vector3, float>? bump = null)
    {
        int rings = Math.Max(sides / 2, 2);

        for (int ring = 0; ring < rings; ring++)
        {
            for (int side = 0; side < sides; side++)
            {
                Vector3 low = GetBallDirection(ring, rings, side, sides);
                Vector3 lowNext = GetBallDirection(ring, rings, side + 1, sides);
                Vector3 high = GetBallDirection(ring + 1, rings, side, sides);
                Vector3 highNext = GetBallDirection(ring + 1, rings, side + 1, sides);

                if (ring > 0)
                {
                    AddBallTriangle(low, lowNext, highNext);
                }

                if (ring < rings - 1)
                {
                    AddBallTriangle(low, highNext, high);
                }
            }
        }

        // The lowest ring has only its upper triangles, and the highest one only its lower ones.
        void AddBallTriangle(Vector3 first, Vector3 second, Vector3 third)
        {
            AddBallVertex(first);
            AddBallVertex(second);
            AddBallVertex(third);
        }

        void AddBallVertex(Vector3 direction)
        {
            Color color = Color.Blend(bottomColor, topColor, (direction.Y + 1f) / 2f);
            float share = bump?.Invoke(direction) ?? 1f;
            AddVertex(middle + (direction * radii * share), bump is null ? direction / radii : null, color);
        }
    }

    /// <summary>The corners of a flat rectangle, counterclockwise when seen from above.</summary>
    public static Vector3[] GetRectangle(Vector3 middle, Vector2 size)
    {
        (float side, float end) = (size.X / 2f, size.Y / 2f);
        return
        [
            middle + new Vector3(-side, 0f, end),
            middle + new Vector3(side, 0f, end),
            middle + new Vector3(side, 0f, -end),
            middle + new Vector3(-side, 0f, -end),
        ];
    }

    private static Vector3 GetRound(Vector3 across, Vector3 along, int side, int sides)
    {
        (float sine, float cosine) = MathF.SinCos(side % sides * MathF.Tau / sides);
        return (across * cosine) + (along * sine);
    }

    private static Vector3 GetBallDirection(int ring, int rings, int side, int sides)
    {
        (float height, float width) = MathF.SinCos((((float)ring / rings) - 0.5f) * MathF.PI);

        if (ring == 0 || ring == rings)
        {
            return new Vector3(0f, MathF.Sign(height), 0f);
        }

        // Every second ring is turned by half a side. That looks less like a globe.
        (float sine, float cosine) = MathF.SinCos((side % sides + (ring % 2 * 0.5f)) * MathF.Tau / sides);
        return new Vector3(cosine * width, height, -sine * width);
    }

    private void AddVertex(Vector3 position, Vector3? normal, Color color)
    {
        vertices.Add(new MeshVertex(Vector3.Transform(position, Place), Vector2.Zero, color)
        {
            Normal = normal is Vector3 value ? Vector3.TransformNormal(value, Place) : null,
        });
    }
}

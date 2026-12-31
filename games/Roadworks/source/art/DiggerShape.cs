// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>Builds an excavator that rests beside the road.</summary>
internal static class DiggerShape
{
    /// <summary>The shape is built with this height, and then made as high as the data file says.</summary>
    private const float BuiltHeight = 3.4f;

    public static void Add(ShapeBuilder shape, ThingKind kind, Color color)
    {
        shape.Place = Matrix4x4.CreateScale(kind.Height / BuiltHeight);
        Color dark = kind.DetailColor;

        foreach (float side in new[] { -1f, 1f })
        {
            shape.AddTaperedBox(new Vector3(side * 0.95f, -0.3f, 0f), new Vector3(0.5f, 0.55f, 2.6f), new Vector2(0.5f, 3.3f), dark);
            shape.AddTaperedBox(new Vector3(side * 0.95f, 0.25f, 0f), new Vector3(0.5f, 0.5f, 3.3f), new Vector2(0.5f, 2.6f), dark);
        }

        shape.AddBox(new Vector3(0f, 0.7f, 0f), new Vector3(1.5f, 0.4f, 1.8f), dark);
        shape.AddTaperedBox(new Vector3(0f, 0.9f, 0.45f), new Vector3(2.4f, 1.15f, 2.2f), new Vector2(2.2f, 2f), color);
        shape.AddTaperedBox(new Vector3(0f, 0.95f, 1.75f), new Vector3(2.3f, 0.9f, 0.7f), new Vector2(2.1f, 0.4f), dark);

        // The cab, with glass between its floor and its roof.
        shape.AddBox(new Vector3(-0.62f, 1.2f, -0.75f), new Vector3(1.1f, 0.6f, 1.4f), color);
        shape.AddTaperedBox(new Vector3(-0.62f, 1.5f, -0.75f), new Vector3(1.02f, 1.6f, 1.3f), new Vector2(0.94f, 1f), kind.Mark, topBack: 0.12f);
        shape.AddBox(new Vector3(-0.62f, 3.15f, -0.6f), new Vector3(1.12f, 0.16f, 1.24f), color);

        // The arm rests on the ground with its bucket.
        AddArm(new Vector3(0.45f, 1.5f, -0.7f), new Vector3(0.45f, 3.3f, -2.7f), 0.36f, color);
        AddArm(new Vector3(0.45f, 3.35f, -2.6f), new Vector3(0.45f, 1.2f, -4.3f), 0.28f, color);
        shape.AddBar(new Vector3(0.45f, 1.5f, -1.2f), new Vector3(0.45f, 2.6f, -2.3f), 0.09f, dark);
        shape.AddTaperedBox(new Vector3(0.45f, 0.1f, -4.2f), new Vector3(0.8f, 1f, 0.45f), new Vector2(1f, 0.9f), dark);
        shape.Place = Matrix4x4.Identity;

        void AddArm(Vector3 from, Vector3 to, float thickness, Color armColor)
        {
            Vector3 way = Vector3.Normalize(to - from);
            Vector3 up = Vector3.Cross(way, Vector3.UnitX) * thickness / 2f;
            Vector3 right = Vector3.UnitX * thickness * 0.4f;
            shape.AddTube(GetEnd(from), GetEnd(to), armColor, hasEnds: true);

            // Seen from the end, the corners run counterclockwise: right, up, way.
            Vector3[] GetEnd(Vector3 place)
            {
                return [place - right - up, place + right - up, place + right + up, place - right + up];
            }
        }
    }
}

// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>Builds a wheel whose axle goes from left to right. Its middle is at 0,0,0.</summary>
internal static class WheelShape
{
    /// <summary>The rim begins at this part of the radius, and the cap in the middle ends at the smaller one.</summary>
    private const float RimShare = 0.64f;
    private const float CapShare = 0.2f;

    public static ShapeBuilder Create(float radius, WheelLook look)
    {
        ShapeBuilder shape = new();
        float half = look.Width / 2f;
        float tread = radius - look.TreadHeight;
        float shoulder = half * 0.72f;
        float rim = radius * RimShare;

        // From the left rim over the tread to the right rim. The rims are a little deeper than the tire.
        (float Right, float Radius, Color Color)[] profile =
        [
            (-half * 0.55f, 0f, look.Rim),
            (-half * 0.55f, rim, look.Rim),
            (-half, rim, look.Tire),
            (-half, radius * 0.88f, look.Tire),
            (-shoulder, tread, look.Tire),
            (shoulder, tread, look.Tire),
            (half, radius * 0.88f, look.Tire),
            (half, rim, look.Tire),
            (half * 0.55f, rim, look.Rim),
            (half * 0.55f, 0f, look.Rim),
        ];

        for (int index = 0; index < profile.Length - 1; index++)
        {
            AddRing(shape, profile[index].Right, profile[index].Radius, profile[index + 1].Right, profile[index + 1].Radius,
                look.Sides, profile[index + 1].Color);
        }

        AddTread(shape, look, tread, radius, shoulder);
        AddSpokes(shape, look, rim, half * 0.55f);
        return shape;
    }

    /// <summary>A place around the axle. From side to side it goes from the top to the back and then to the ground.</summary>
    private static Vector3 GetPlace(float right, float radius, int side, int sides)
    {
        (float sine, float cosine) = MathF.SinCos(side % sides * MathF.Tau / sides);
        return new Vector3(right, cosine * radius, sine * radius);
    }

    private static void AddRing(
        ShapeBuilder shape, float leftRight, float leftRadius, float rightRight, float rightRadius, int sides, Color color)
    {
        for (int side = 0; side < sides; side++)
        {
            Vector3 left = GetPlace(leftRight, leftRadius, side, sides);
            Vector3 leftNext = GetPlace(leftRight, leftRadius, side + 1, sides);
            Vector3 right = GetPlace(rightRight, rightRadius, side, sides);
            Vector3 rightNext = GetPlace(rightRight, rightRadius, side + 1, sides);

            if (leftRadius > 0f)
            {
                shape.AddTriangle(left, leftNext, rightNext, color);
            }

            if (rightRadius > 0f)
            {
                shape.AddTriangle(left, rightNext, right, color);
            }
        }
    }

    /// <summary>The blocks stand in two rows that are half a block apart.</summary>
    private static void AddTread(ShapeBuilder shape, WheelLook look, float bottom, float top, float reach)
    {
        for (int block = 0; block < look.TreadBlocks * 2; block++)
        {
            float middle = reach * (block % 2 == 0 ? -0.5f : 0.5f);
            float length = MathF.Tau * top / look.TreadBlocks * 0.55f;
            shape.Place = Matrix4x4.CreateRotationX(block * MathF.PI / look.TreadBlocks);
            shape.AddTaperedBox(
                new Vector3(middle, bottom * 0.97f, 0f),
                new Vector3(reach, top - (bottom * 0.97f), length),
                new Vector2(reach * 0.9f, length * 0.8f),
                look.Tread);
        }

        shape.Place = Matrix4x4.Identity;
    }

    private static void AddSpokes(ShapeBuilder shape, WheelLook look, float rim, float side)
    {
        for (int spoke = 0; spoke < look.Spokes; spoke++)
        {
            shape.Place = Matrix4x4.CreateRotationX(spoke * MathF.Tau / look.Spokes);
            shape.AddBox(new Vector3(0f, rim * 0.55f, 0f), new Vector3((side * 2f) + 0.03f, rim * 0.9f, rim * 0.26f), look.Spoke);
        }

        shape.Place = Matrix4x4.Identity;
        float reach = side + 0.03f;
        shape.AddBar(new Vector3(-reach, 0f, 0f), new Vector3(reach, 0f, 0f), rim * CapShare * 1.6f, look.Spoke, sides: 8);
    }
}

// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>Builds the parts of a driver. The game puts them together in each picture, because the driver leans and steers.</summary>
internal static class DriverShape
{
    /// <summary>Where the neck is, measured from the hip.</summary>
    public static readonly Vector3 Neck = new(0f, 0.47f, 0.03f);

    /// <summary>Where the ponytail begins, measured from the neck.</summary>
    public static readonly Vector3 PonytailRoot = new(0f, 0.2f, 0.125f);

    /// <summary>How long the ponytail's first half is.</summary>
    public const float PonytailHalf = 0.15f;

    /// <summary>How long the upper arm and the lower arm are.</summary>
    public const float ArmHalf = 0.29f;

    /// <summary>Where the arm begins, measured from the hip.</summary>
    /// <param name="side">-1 for the left arm, and 1 for the right one.</param>
    public static Vector3 GetShoulder(float side)
    {
        return new Vector3(side * 0.2f, 0.4f, 0.02f);
    }

    /// <summary>The upper body. The hip is at 0,0,0.</summary>
    public static ShapeBuilder CreateBody(DriverLook look)
    {
        ShapeBuilder shape = new();
        Vector3[] hip = GetSlice(0f, 0.3f, 0.2f, 0f);
        Vector3[] waist = GetSlice(0.14f, 0.28f, 0.19f, 0f);
        Vector3[] chest = GetSlice(0.32f, 0.38f, 0.23f, 0.015f);
        Vector3[] shoulders = GetSlice(0.43f, 0.34f, 0.17f, 0.025f);
        Vector3[] collar = GetSlice(0.47f, 0.13f, 0.13f, 0.03f);
        shape.AddTube(hip, waist, look.Shirt, hasEnds: true);
        shape.AddTube(waist, chest, look.Shirt, hasEnds: false);
        shape.AddTube(chest, shoulders, look.Shirt, hasEnds: false);
        shape.AddTube(shoulders, collar, look.Shirt, hasEnds: true);

        foreach (float side in new[] { -1f, 1f })
        {
            shape.AddBall(GetShoulder(side), new Vector3(0.075f), look.Shirt, look.Shirt, sides: 8);

            // From behind, the two straps cross.
            shape.AddBar(new Vector3(side * 0.11f, 0.42f, 0.115f), new Vector3(side * -0.09f, 0.08f, 0.13f), 0.018f, look.Straps, sides: 4);
            shape.AddBar(new Vector3(side * 0.11f, 0.42f, 0.115f), new Vector3(side * 0.11f, 0.445f, -0.06f), 0.018f, look.Straps, sides: 4);
            shape.AddBar(new Vector3(side * 0.11f, 0.445f, -0.06f), new Vector3(side * 0.09f, 0.08f, -0.13f), 0.018f, look.Straps, sides: 4);
        }

        return shape;
    }

    /// <summary>The legs. They stay where they are, so they belong to the car. The hip is at 0,0,0.</summary>
    public static ShapeBuilder CreateLegs(DriverLook look)
    {
        ShapeBuilder shape = new();

        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 hip = new(side * 0.09f, 0.03f, -0.02f);
            Vector3 knee = new(side * 0.13f, 0.16f, -0.42f);
            Vector3 foot = new(side * 0.12f, -0.12f, -0.72f);
            shape.AddCone(hip, knee, 0.095f, 0.07f, look.Trousers);
            shape.AddBall(knee, new Vector3(0.07f), look.Trousers, look.Trousers, sides: 8);
            shape.AddCone(knee, foot, 0.068f, 0.05f, look.Trousers);
            shape.AddBox(foot + new Vector3(0f, 0f, -0.05f), new Vector3(0.1f, 0.1f, 0.22f), look.Boots);
        }

        return shape;
    }

    /// <summary>The head without a helmet. The neck is at 0,0,0.</summary>
    public static ShapeBuilder CreateHead(DriverLook look)
    {
        ShapeBuilder shape = new();
        shape.AddBar(new Vector3(0f, -0.04f, 0f), new Vector3(0f, 0.09f, 0f), 0.05f, look.Skin, sides: 8);
        Vector3 middle = new(0f, 0.17f, -0.01f);
        shape.AddBall(middle, new Vector3(0.098f, 0.125f, 0.11f), look.Skin, look.Skin, sides: 12);
        shape.AddBall(middle + new Vector3(0f, 0.022f, 0.02f), new Vector3(0.112f, 0.125f, 0.118f), look.Hair, look.Hair, sides: 12);
        shape.AddCone(middle + new Vector3(0f, 0.07f, -0.075f), middle + new Vector3(0f, 0.105f, -0.1f), 0.055f, 0.03f, look.Hair);

        foreach (float side in new[] { -1f, 1f })
        {
            shape.AddBall(middle + new Vector3(side * 0.038f, 0f, -0.1f), new Vector3(0.011f, 0.016f, 0.012f), look.Hair, look.Hair, sides: 6);
            shape.AddBall(middle + new Vector3(side * 0.112f, -0.02f, 0f), new Vector3(0.014f, 0.03f, 0.02f), look.Skin, look.Skin, sides: 6);
        }

        shape.AddBall(PonytailRoot, new Vector3(0.034f), look.HairBand, look.HairBand, sides: 8);
        return shape;
    }

    /// <summary>The painted shell of a helmet, in white. The neck is at 0,0,0.</summary>
    public static ShapeBuilder CreateHelmet()
    {
        ShapeBuilder shape = new();
        shape.AddBall(new Vector3(0f, 0.17f, 0f), new Vector3(0.14f, 0.15f, 0.155f), Color.White, Color.White, sides: 14);
        return shape;
    }

    /// <summary>What belongs to a helmet but has another color: the neck and the visor.</summary>
    public static ShapeBuilder CreateVisor(DriverLook look)
    {
        ShapeBuilder shape = new();
        shape.AddBar(new Vector3(0f, -0.04f, 0f), new Vector3(0f, 0.06f, 0f), 0.055f, look.Shirt, sides: 8);
        shape.AddBall(new Vector3(0f, 0.18f, -0.035f), new Vector3(0.12f, 0.06f, 0.135f), look.Visor, look.Visor, sides: 12);
        shape.AddBar(new Vector3(0f, 0.17f, 0.13f), new Vector3(0f, 0.3f, 0.06f), 0.03f, look.Straps, sides: 4);
        return shape;
    }

    /// <summary>One half of the ponytail. It begins at 0,0,0 and goes to the back.</summary>
    public static ShapeBuilder CreatePonytail(DriverLook look, bool isEnd)
    {
        ShapeBuilder shape = new();
        (float start, float middle, float end) = isEnd ? (0.043f, 0.034f, 0.006f) : (0.026f, 0.046f, 0.043f);
        Vector3 half = new(0f, 0f, PonytailHalf / 2f);
        shape.AddCone(Vector3.Zero, half, start, middle, look.Hair);
        shape.AddCone(half, half * 2f, middle, end, look.Hair);
        return shape;
    }

    /// <summary>Half of an arm. It begins at 0,0,0 and goes to the front.</summary>
    public static ShapeBuilder CreateArm(DriverLook look, bool isLower)
    {
        ShapeBuilder shape = new();
        Vector3 end = new(0f, 0f, -ArmHalf);

        if (isLower)
        {
            // The sleeves are rolled up over the elbow.
            shape.AddCone(Vector3.Zero, end * 0.22f, 0.052f, 0.05f, look.Shirt);
            shape.AddCone(end * 0.2f, end * 0.85f, 0.04f, 0.032f, look.Skin);
            shape.AddBall(end, new Vector3(0.045f, 0.045f, 0.055f), look.Gloves, look.Gloves, sides: 8);
        }
        else
        {
            shape.AddCone(Vector3.Zero, end, 0.062f, 0.05f, look.Shirt);
            shape.AddBall(end, new Vector3(0.05f), look.Shirt, look.Shirt, sides: 8);
        }

        return shape;
    }

    /// <summary>The shovel. Its middle is at 0,0,0, and its blade points up.</summary>
    public static ShapeBuilder CreateShovel(DriverLook look)
    {
        ShapeBuilder shape = new();
        shape.AddBar(new Vector3(0f, -0.52f, 0f), new Vector3(0f, 0.3f, 0f), 0.02f, look.ShovelHandle, sides: 8);
        shape.AddBar(new Vector3(-0.07f, -0.53f, 0f), new Vector3(0.07f, -0.53f, 0f), 0.02f, look.ShovelHandle, sides: 8);
        shape.AddBar(new Vector3(0f, 0.22f, 0f), new Vector3(0f, 0.36f, 0f), 0.026f, look.ShovelBlade, sides: 8);
        AddBlade(shape, look.ShovelBlade);
        return shape;
    }

    /// <summary>A blade with a point, hollow toward the front.</summary>
    private static void AddBlade(ShapeBuilder shape, Color color)
    {
        const float Thickness = 0.02f;
        Vector3[] outline =
        [
            new(-0.1f, 0.33f, 0f), new(0.1f, 0.33f, 0f), new(0.105f, 0.5f, 0f), new(0.06f, 0.6f, 0f), new(0f, 0.65f, 0f),
            new(-0.06f, 0.6f, 0f), new(-0.105f, 0.5f, 0f),
        ];
        Vector3 toBack = new(0f, 0f, Thickness);
        shape.AddTube(outline, [.. outline.Select(corner => corner + toBack)], color, hasEnds: true);
    }

    private static Vector3[] GetSlice(float height, float width, float depth, float back)
    {
        (float side, float end) = (width / 2f, depth / 2f);
        const float Corner = 0.55f;
        return
        [
            new Vector3(-side * Corner, height, back + end),
            new Vector3(side * Corner, height, back + end),
            new Vector3(side, height, back + (end * Corner)),
            new Vector3(side, height, back - (end * Corner)),
            new Vector3(side * Corner, height, back - end),
            new Vector3(-side * Corner, height, back - end),
            new Vector3(-side, height, back - (end * Corner)),
            new Vector3(-side, height, back + (end * Corner)),
        ];
    }
}

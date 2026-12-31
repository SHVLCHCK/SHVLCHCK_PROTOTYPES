// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>Builds trees, bushes, rocks and grass.</summary>
internal static class PlantShapes
{
    /// <summary>How deep plants go into the ground, so that no gap shows on a slope.</summary>
    private const float Depth = 1f;

    /// <summary>How much darker leaves are at the bottom, where less light comes to them.</summary>
    private const float Shade = 0.38f;

    public static void AddRoundTree(ShapeBuilder shape, ThingKind kind, Color color, RandomNumbers random)
    {
        (float height, float half) = (kind.Height, kind.Width / 2f);
        float thickness = kind.Width * 0.055f;
        shape.AddCone(new Vector3(0f, -Depth, 0f), new Vector3(0f, height * 0.5f, 0f), thickness * 1.3f, thickness, kind.DetailColor, 6);
        float turn = random.NextFloat(0f, MathF.Tau);
        const int Parts = 3;

        for (int part = 0; part < Parts; part++)
        {
            (float sine, float cosine) = MathF.SinCos(turn + (part * MathF.Tau / Parts));
            Vector3 middle = new(cosine * half * 0.42f, height * random.NextFloat(0.48f, 0.58f), sine * half * 0.42f);
            shape.AddBar(new Vector3(0f, height * 0.3f, 0f), middle, thickness * 0.5f, kind.DetailColor, sides: 4);
            AddLeaves(shape, middle, new Vector3(half * 0.6f, height * 0.21f, half * 0.6f), color, random);
        }

        AddLeaves(shape, new Vector3(0f, height * 0.75f, 0f), new Vector3(half * 0.66f, height * 0.25f, half * 0.66f), color, random);
    }

    public static void AddTallTree(ShapeBuilder shape, ThingKind kind, Color color, RandomNumbers random)
    {
        (float height, float half) = (kind.Height, kind.Width / 2f);
        shape.AddCone(new Vector3(0f, -Depth, 0f), new Vector3(0f, height * 0.4f, 0f), half * 0.2f, half * 0.14f, kind.DetailColor, 6);
        AddLeaves(shape, new Vector3(0f, height * 0.45f, 0f), new Vector3(half, height * 0.33f, half), color, random);
        AddLeaves(shape, new Vector3(0f, height * 0.7f, 0f), new Vector3(half * 0.72f, height * 0.3f, half * 0.72f), color, random);
    }

    public static void AddPine(ShapeBuilder shape, ThingKind kind, Color color, RandomNumbers random)
    {
        const int Layers = 4;
        (float height, float half) = (kind.Height, kind.Width / 2f);
        shape.AddCone(new Vector3(0f, -Depth, 0f), new Vector3(0f, height * 0.3f, 0f), half * 0.17f, half * 0.12f, kind.DetailColor, 6);

        for (int layer = 0; layer < Layers; layer++)
        {
            float share = (float)layer / Layers;
            float bottom = height * (0.14f + (share * 0.68f));
            float radius = half * (1f - (share * 0.72f)) * random.NextFloat(0.92f, 1.08f);
            Color layerColor = ThingShapes.Darken(color, Shade * 0.7f * (1f - share));
            shape.Place = Matrix4x4.CreateRotationY(random.NextFloat(0f, 1f));
            shape.AddCone(
                new Vector3(0f, bottom, 0f),
                new Vector3(0f, MathF.Min(bottom + (height * 0.38f), height), 0f),
                radius,
                0f,
                layerColor,
                sides: 8,
                isRound: false);
        }

        shape.Place = Matrix4x4.Identity;
    }

    public static void AddBush(ShapeBuilder shape, ThingKind kind, Color color, RandomNumbers random)
    {
        float half = kind.Width / 2f;
        AddLeaves(shape, new Vector3(-half * 0.3f, kind.Height * 0.4f, 0f), new Vector3(half * 0.68f, kind.Height * 0.6f, half * 0.7f), color, random);
        AddLeaves(shape, new Vector3(half * 0.4f, kind.Height * 0.3f, half * 0.1f), new Vector3(half * 0.6f, kind.Height * 0.5f, half * 0.6f), color, random);
    }

    public static void AddRock(ShapeBuilder shape, ThingKind kind, Color color, RandomNumbers random)
    {
        float half = kind.Width / 2f;
        shape.AddBall(
            new Vector3(0f, kind.Height * 0.25f, 0f),
            new Vector3(half, kind.Height * 0.78f, half * 0.8f),
            ThingShapes.Darken(color, 0.25f),
            color,
            sides: 6,
            CreateBump(random, 0.22f));
    }

    /// <summary>A few blades of grass. Both of their sides can be seen, and the light treats them like the ground below.</summary>
    public static void AddGrass(ShapeBuilder shape, ThingKind kind, Color color, RandomNumbers random, bool hasFlowers)
    {
        const int Blades = 6;

        for (int blade = 0; blade < Blades; blade++)
        {
            (float sine, float cosine) = MathF.SinCos((blade * MathF.Tau / Blades) + random.NextFloat(0f, 0.8f));
            Vector3 way = new(cosine, 0f, sine);
            Vector3 toSide = new Vector3(-sine, 0f, cosine) * kind.Width * 0.09f;
            Vector3 root = way * kind.Width * random.NextFloat(0.05f, 0.22f);
            Vector3 tip = (way * kind.Width * random.NextFloat(0.3f, 0.5f)) + new Vector3(0f, kind.Height * random.NextFloat(0.65f, 1f), 0f);
            shape.AddTriangle(root - toSide, root + toSide, tip, color);
            shape.AddTriangle(root + toSide, root - toSide, tip, color);

            if (hasFlowers && blade % 2 == 0)
            {
                shape.AddBall(tip, new Vector3(kind.Width * 0.1f), kind.Mark, kind.Mark, sides: 4);
            }
        }
    }

    /// <summary>A bumpy ball of leaves, darker at the bottom.</summary>
    public static void AddLeaves(ShapeBuilder shape, Vector3 middle, Vector3 radii, Color color, RandomNumbers random)
    {
        shape.AddBall(middle, radii, ThingShapes.Darken(color, Shade), color, sides: 8, CreateBump(random, 0.14f));
    }

    /// <summary>Moves corners in or out. The same direction always gives the same share, so no gap opens between two triangles.</summary>
    private static Func<Vector3, float> CreateBump(RandomNumbers random, float strength)
    {
        Vector3 turn = new(random.NextFloat(0f, 6f), random.NextFloat(0f, 6f), random.NextFloat(0f, 6f));
        return direction =>
            1f + (strength * MathF.Sin((direction.X * 5.1f) + turn.X) * MathF.Cos((direction.Z * 4.3f) + (direction.Y * 3.7f) + turn.Y))
            + (strength * 0.5f * MathF.Sin((direction.Y * 7.9f) + (direction.Z * 6.1f) + turn.Z));
    }
}

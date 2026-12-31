// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>Builds the things that stand beside a road. They stand at 0,0,0, and a driver who passes looks along -Z.</summary>
internal static class ThingShapes
{
    /// <summary>How deep things go into the ground, so that no gap shows on a slope.</summary>
    private const float Depth = 0.8f;

    /// <summary>Builds one thing.</summary>
    /// <param name="kind">What to build.</param>
    /// <param name="color">Its main color.</param>
    /// <param name="random">Makes things of the same kind a little different.</param>
    public static ShapeBuilder Create(ThingKind kind, Color color, RandomNumbers random)
    {
        ShapeBuilder shape = new();

        switch (kind.Shape)
        {
            case ThingShape.RoundTree:
                PlantShapes.AddRoundTree(shape, kind, color, random);
                break;
            case ThingShape.TallTree:
                PlantShapes.AddTallTree(shape, kind, color, random);
                break;
            case ThingShape.Pine:
                PlantShapes.AddPine(shape, kind, color, random);
                break;
            case ThingShape.Bush:
                PlantShapes.AddBush(shape, kind, color, random);
                break;
            case ThingShape.Rock:
                PlantShapes.AddRock(shape, kind, color, random);
                break;
            case ThingShape.Grass:
                PlantShapes.AddGrass(shape, kind, color, random, hasFlowers: false);
                break;
            case ThingShape.Flowers:
                PlantShapes.AddGrass(shape, kind, color, random, hasFlowers: true);
                break;
            case ThingShape.HayBale:
                AddHayBale(shape, kind, color);
                break;
            case ThingShape.Post:
                AddPost(shape, kind, color);
                break;
            case ThingShape.ArrowSign:
                AddArrowSign(shape, kind, color);
                break;
            case ThingShape.WarningSign:
                AddWarningSign(shape, kind, color);
                break;
            case ThingShape.Barrier:
                AddBarrier(shape, kind, color);
                break;
            case ThingShape.Cone:
                AddTrafficCone(shape, kind, color);
                break;
            case ThingShape.Lamp:
                AddLamp(shape, kind, color);
                break;
            case ThingShape.Bench:
                AddBench(shape, kind, color);
                break;
            case ThingShape.Planter:
                AddPlanter(shape, kind, color, random);
                break;
            case ThingShape.Stall:
                AddStall(shape, kind, color, random);
                break;
            case ThingShape.Crates:
                AddCrates(shape, kind, color, random);
                break;
            case ThingShape.Fountain:
                AddFountain(shape, kind, color);
                break;
            case ThingShape.Steeple:
                AddSteeple(shape, kind, color);
                break;
            case ThingShape.Windmill:
                AddWindmill(shape, kind, color);
                break;
            case ThingShape.Digger:
                DiggerShape.Add(shape, kind, color);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind.Shape, "There is no code that builds this shape.");
        }

        return shape;
    }

    /// <summary>A darker shade of a color.</summary>
    public static Color Darken(Color color, float amount)
    {
        return Color.Blend(color, Color.Black, amount) with { Alpha = color.Alpha };
    }

    private static void AddHayBale(ShapeBuilder shape, ThingKind kind, Color color)
    {
        float radius = kind.Height / 2f;
        Vector3 toSide = new(kind.Width / 2f, 0f, 0f);
        Vector3 middle = new(0f, radius * 0.95f, 0f);
        shape.AddCone(middle - toSide, middle + toSide, radius, radius, color, sides: 12, isRound: false);

        foreach (float side in new[] { -0.45f, 0.45f })
        {
            Vector3 band = middle + (toSide * side);
            shape.AddCone(
                band - new Vector3(0.05f, 0f, 0f), band + new Vector3(0.05f, 0f, 0f), radius * 1.015f, radius * 1.015f, kind.DetailColor, 12);
        }
    }

    private static void AddPost(ShapeBuilder shape, ThingKind kind, Color color)
    {
        Vector2 top = new(kind.Width, kind.Width * 0.6f);
        shape.AddTaperedBox(new Vector3(0f, -Depth, 0f), new Vector3(top.X, Depth + kind.Height, top.Y), top, color);
        shape.AddBox(new Vector3(0f, kind.Height * 0.8f, 0f), new Vector3(top.X * 1.08f, kind.Height * 0.2f, top.Y * 1.12f), kind.DetailColor);
        shape.AddBox(new Vector3(0f, kind.Height * 0.8f, 0f), new Vector3(top.X * 0.5f, kind.Height * 0.13f, top.Y * 1.3f), kind.Mark);
    }

    /// <summary>A board with arrows to the right. The game turns it around for the other side of the road.</summary>
    private static void AddArrowSign(ShapeBuilder shape, ThingKind kind, Color color)
    {
        float boardHeight = kind.Height * 0.52f;
        float bottom = kind.Height - boardHeight;
        AddPosts(shape, kind.Width * 0.38f, bottom + 0.1f, -0.05f, kind.DetailColor);
        shape.AddBox(new Vector3(0f, bottom + (boardHeight / 2f), 0f), new Vector3(kind.Width, boardHeight, 0.06f), kind.DetailColor);
        const float Front = 0.04f;
        AddBoard(shape, kind.Width * 0.96f, boardHeight * 0.92f, bottom + (boardHeight / 2f), Front, color);
        const int Arrows = 3;
        float step = kind.Width / Arrows;

        for (int arrow = 0; arrow < Arrows; arrow++)
        {
            float left = ((arrow - 1.5f) * step) + (step * 0.16f);
            float middle = bottom + (boardHeight / 2f);
            float half = boardHeight * 0.38f;
            (float thick, float point) = (step * 0.34f, step * 0.34f);

            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 outerBack = new(left, middle + (side * half), Front + 0.012f);
                Vector3 outerFront = outerBack + new Vector3(thick, 0f, 0f);
                Vector3 innerFront = new(left + point + thick, middle, Front + 0.012f);
                Vector3 innerBack = new(left + point, middle, Front + 0.012f);

                if (side > 0f)
                {
                    shape.AddQuad(innerBack, innerFront, outerFront, outerBack, kind.Mark);
                }
                else
                {
                    shape.AddQuad(outerBack, outerFront, innerFront, innerBack, kind.Mark);
                }
            }
        }
    }

    /// <summary>A yellow diamond with a digging shovel's shape would be too small to read, so it is a plain triangle with a mark.</summary>
    private static void AddWarningSign(ShapeBuilder shape, ThingKind kind, Color color)
    {
        shape.AddBar(new Vector3(0f, -Depth, 0f), new Vector3(0f, kind.Height * 0.9f, 0f), 0.04f, kind.DetailColor);
        float side = kind.Width;
        float bottom = kind.Height - (side * 0.87f);
        AddTriangleBoard(shape, side, bottom, 0.05f, kind.Mark);
        AddTriangleBoard(shape, side * 0.66f, bottom + (side * 0.1f), 0.065f, color);
        shape.AddBox(new Vector3(0f, bottom + (side * 0.35f), 0.07f), new Vector3(side * 0.08f, side * 0.24f, 0.01f), kind.DetailColor);
        shape.AddBox(new Vector3(0f, bottom + (side * 0.17f), 0.07f), new Vector3(side * 0.08f, side * 0.07f, 0.01f), kind.DetailColor);
    }

    private static void AddTriangleBoard(ShapeBuilder shape, float side, float bottom, float front, Color color)
    {
        Vector3[] near = [new(-side / 2f, bottom, front), new(side / 2f, bottom, front), new(0f, bottom + (side * 0.87f), front)];
        Vector3 toBack = new(0f, 0f, 0.03f);
        shape.AddTube([.. near.Select(corner => corner - toBack)], near, color, hasEnds: true);
    }

    /// <summary>Striped planks on two feet, as at every building site.</summary>
    private static void AddBarrier(ShapeBuilder shape, ThingKind kind, Color color)
    {
        const int Stripes = 6;
        AddPosts(shape, kind.Width * 0.4f, kind.Height, 0f, kind.DetailColor);

        foreach (float side in new[] { -1f, 1f })
        {
            shape.AddBox(new Vector3(side * kind.Width * 0.4f, 0.04f, 0f), new Vector3(0.12f, 0.1f, 0.7f), kind.DetailColor);
            shape.AddBall(new Vector3(side * kind.Width * 0.4f, kind.Height + 0.1f, 0f), new Vector3(0.09f), kind.Mark, kind.Mark, sides: 8);
        }

        foreach (float height in new[] { 0.84f, 0.45f })
        {
            for (int stripe = 0; stripe < Stripes; stripe++)
            {
                float width = kind.Width / Stripes;
                shape.AddBox(
                    new Vector3((stripe - (Stripes / 2f) + 0.5f) * width, kind.Height * height, 0f),
                    new Vector3(width, kind.Height * 0.24f, 0.06f),
                    stripe % 2 == 0 ? color : Color.Blend(Color.White, color, 0.06f));
            }
        }
    }

    private static void AddTrafficCone(ShapeBuilder shape, ThingKind kind, Color color)
    {
        float radius = kind.Width * 0.36f;
        shape.AddBox(new Vector3(0f, 0.03f, 0f), new Vector3(kind.Width, 0.06f, kind.Width), kind.DetailColor);
        AddPart(0.05f, 0.4f, color);
        AddPart(0.4f, 0.7f, kind.Mark);
        AddPart(0.7f, 1f, color);

        void AddPart(float from, float to, Color partColor)
        {
            shape.AddCone(
                new Vector3(0f, kind.Height * from, 0f),
                new Vector3(0f, kind.Height * to, 0f),
                radius * (1.1f - from),
                radius * (1.1f - to),
                partColor,
                sides: 10);
        }
    }

    private static void AddLamp(ShapeBuilder shape, ThingKind kind, Color color)
    {
        shape.AddCone(new Vector3(0f, -Depth, 0f), new Vector3(0f, kind.Height * 0.14f, 0f), 0.16f, 0.12f, color);
        shape.AddCone(new Vector3(0f, kind.Height * 0.14f, 0f), new Vector3(0f, kind.Height * 0.86f, 0f), 0.07f, 0.05f, color);
        shape.AddBar(new Vector3(-0.3f, kind.Height * 0.8f, 0f), new Vector3(0.3f, kind.Height * 0.8f, 0f), 0.03f, color);
        float bottom = kind.Height * 0.86f;
        float glass = kind.Height * 0.09f;
        shape.AddTaperedBox(
            new Vector3(0f, bottom, 0f), new Vector3(kind.Width * 0.6f, glass, kind.Width * 0.6f), new Vector2(kind.Width * 0.9f), kind.Mark);
        shape.AddTaperedBox(
            new Vector3(0f, bottom + glass, 0f), new Vector3(kind.Width * 1.1f, kind.Height * 0.05f, kind.Width * 1.1f), new Vector2(0.06f), color);
    }

    private static void AddBench(ShapeBuilder shape, ThingKind kind, Color color)
    {
        foreach (float side in new[] { -0.38f, 0.38f })
        {
            shape.AddBox(new Vector3(side * kind.Width, 0.1f, 0f), new Vector3(0.08f, 0.7f, 0.42f), kind.DetailColor);
            shape.AddBox(new Vector3(side * kind.Width, 0.6f, 0.2f), new Vector3(0.06f, 0.6f, 0.06f), kind.DetailColor);
        }

        foreach (float back in new[] { -0.15f, 0f, 0.15f })
        {
            shape.AddBox(new Vector3(0f, 0.47f, back), new Vector3(kind.Width, 0.05f, 0.12f), color);
        }

        foreach (float height in new[] { 0.66f, 0.82f })
        {
            shape.AddBox(new Vector3(0f, height, 0.2f), new Vector3(kind.Width, 0.12f, 0.05f), color);
        }
    }

    private static void AddPlanter(ShapeBuilder shape, ThingKind kind, Color color, RandomNumbers random)
    {
        float box = kind.Height * 0.4f;
        shape.AddTaperedBox(
            new Vector3(0f, -Depth, 0f), new Vector3(kind.Width * 0.8f, Depth + box, kind.Width * 0.8f), new Vector2(kind.Width), kind.DetailColor);
        PlantShapes.AddLeaves(
            shape, new Vector3(0f, kind.Height * 0.66f, 0f), new Vector3(kind.Width * 0.52f, kind.Height * 0.36f, kind.Width * 0.52f), color, random);

        for (int flower = 0; flower < 6; flower++)
        {
            (float sine, float cosine) = MathF.SinCos(random.NextFloat(0f, MathF.Tau));
            Vector3 place = new(cosine * kind.Width * 0.4f, kind.Height * random.NextFloat(0.7f, 0.9f), sine * kind.Width * 0.4f);
            shape.AddBall(place, new Vector3(0.07f), kind.Mark, kind.Mark, sides: 4);
        }
    }

    private static void AddStall(ShapeBuilder shape, ThingKind kind, Color color, RandomNumbers random)
    {
        const int Stripes = 6;
        (float width, float depth) = (kind.Width, kind.Width * 0.7f);
        (float low, float high) = (kind.Height * 0.72f, kind.Height);

        foreach (float side in new[] { -1f, 1f })
        {
            foreach (float back in new[] { -1f, 1f })
            {
                Vector3 foot = new(side * width * 0.46f, -Depth, back * depth * 0.44f);
                shape.AddBar(foot, foot with { Y = back > 0f ? low : high }, 0.05f, kind.DetailColor);
            }
        }

        // The roof falls toward the near side.
        for (int stripe = 0; stripe < Stripes; stripe++)
        {
            float left = ((float)stripe / Stripes * width) - (width / 2f);
            float right = left + (width / Stripes);
            Color stripeColor = stripe % 2 == 0 ? color : Color.Blend(Color.White, color, 0.06f);
            Vector3[] bottom =
            [
                new(left, low, depth * 0.62f), new(right, low, depth * 0.62f), new(right, high, -depth * 0.5f), new(left, high, -depth * 0.5f),
            ];
            shape.AddTube(bottom, [.. bottom.Select(corner => corner + new Vector3(0f, 0.05f, 0f))], stripeColor, hasEnds: true);
            shape.AddBox(
                new Vector3((left + right) / 2f, low - 0.1f, depth * 0.62f), new Vector3((right - left) * 0.96f, 0.22f, 0.03f), stripeColor);
        }

        shape.AddBox(new Vector3(0f, 0.3f, depth * 0.2f), new Vector3(width * 0.88f, 1.1f, depth * 0.36f), kind.DetailColor);

        for (int fruit = 0; fruit < 16; fruit++)
        {
            Vector3 place = new(
                (((fruit % 8) - 3.5f) * width * 0.1f), 0.88f, depth * (fruit < 8 ? 0.13f : 0.27f));
            Color fruitColor = random.NextBool() ? kind.Mark : color;
            shape.AddBall(place, new Vector3(width * 0.045f), fruitColor, fruitColor, sides: 6);
        }
    }

    private static void AddCrates(ShapeBuilder shape, ThingKind kind, Color color, RandomNumbers random)
    {
        float size = kind.Width * 0.46f;
        AddCrate(new Vector3(-size * 0.56f, 0f, 0f));
        AddCrate(new Vector3(size * 0.56f, 0f, size * 0.1f));
        AddCrate(new Vector3(random.NextFloat(-0.2f, 0.2f) * size, size, 0f));

        void AddCrate(Vector3 bottom)
        {
            float height = MathF.Min(size, kind.Height / 2f);
            shape.AddBox(bottom + new Vector3(0f, height / 2f, 0f), new Vector3(size * 0.94f, height * 0.94f, size * 0.94f), color);

            foreach (float share in new[] { 0.08f, 0.92f })
            {
                shape.AddBox(bottom + new Vector3(0f, height * share, 0f), new Vector3(size, height * 0.14f, size), kind.DetailColor);
            }
        }
    }

    private static void AddFountain(ShapeBuilder shape, ThingKind kind, Color color)
    {
        float radius = kind.Width / 2f;
        Color stone = color;
        AddDisc(-Depth, 0.55f, radius, radius * 0.97f, stone);
        AddDisc(0.55f, 0.57f, radius * 0.86f, radius * 0.86f, kind.Mark);
        AddDisc(0.5f, kind.Height * 0.55f, radius * 0.16f, radius * 0.11f, stone);
        AddDisc(kind.Height * 0.52f, kind.Height * 0.6f, radius * 0.16f, radius * 0.45f, stone);
        AddDisc(kind.Height * 0.6f, kind.Height * 0.61f, radius * 0.4f, radius * 0.4f, kind.Mark);
        AddDisc(kind.Height * 0.6f, kind.Height * 0.9f, radius * 0.08f, radius * 0.05f, stone);
        shape.AddBall(new Vector3(0f, kind.Height * 0.93f, 0f), new Vector3(radius * 0.09f), stone, stone, sides: 8);
        const int Drops = 8;

        for (int drop = 0; drop < Drops; drop++)
        {
            (float sine, float cosine) = MathF.SinCos(drop * MathF.Tau / Drops);
            Vector3 way = new(cosine, 0f, sine);
            Vector3 top = (way * radius * 0.43f) + new Vector3(0f, kind.Height * 0.59f, 0f);
            Vector3 bottom = (way * radius * 0.6f) + new Vector3(0f, 0.56f, 0f);
            shape.AddCone(top, bottom, 0.03f, 0.06f, Color.Blend(kind.Mark, Color.White, 0.5f), sides: 5);
        }

        void AddDisc(float bottom, float top, float bottomRadius, float topRadius, Color discColor)
        {
            shape.AddCone(
                new Vector3(0f, bottom, 0f), new Vector3(0f, top, 0f), bottomRadius, topRadius, discColor, sides: 16, isRound: false);
        }
    }

    private static void AddSteeple(ShapeBuilder shape, ThingKind kind, Color color)
    {
        float wall = kind.Height * 0.62f;
        shape.AddBox(new Vector3(0f, wall / 2f, 0f), new Vector3(kind.Width, wall, kind.Width), color);
        shape.AddBox(new Vector3(0f, wall, 0f), new Vector3(kind.Width * 1.1f, 0.5f, kind.Width * 1.1f), Darken(color, 0.12f));
        shape.AddTaperedBox(
            new Vector3(0f, wall + 0.25f, 0f), new Vector3(kind.Width * 1.06f, kind.Height * 0.36f, kind.Width * 1.06f), new Vector2(0.05f), kind.DetailColor);
        shape.AddBall(new Vector3(0f, kind.Height * 0.985f, 0f), new Vector3(0.3f), kind.Mark, kind.Mark, sides: 8);
        Color dark = Darken(kind.DetailColor, 0.55f);

        for (int side = 0; side < 4; side++)
        {
            shape.Place = Matrix4x4.CreateRotationY(side * MathF.PI / 2f);

            foreach (float place in new[] { -0.2f, 0.2f })
            {
                shape.AddBox(new Vector3(place * kind.Width, wall * 0.88f, kind.Width / 2f), new Vector3(kind.Width * 0.2f, wall * 0.13f, 0.16f), dark);
            }

            // A clock on each side.
            Vector3 middle = new(0f, wall * 0.72f, kind.Width / 2f);
            shape.AddCone(middle, middle + new Vector3(0f, 0f, 0.12f), kind.Width * 0.2f, kind.Width * 0.2f, Color.White, sides: 14);
            shape.AddBox(middle + new Vector3(0f, kind.Width * 0.07f, 0.15f), new Vector3(0.16f, kind.Width * 0.15f, 0.05f), dark);
            shape.AddBox(middle + new Vector3(kind.Width * 0.05f, 0f, 0.15f), new Vector3(kind.Width * 0.11f, 0.16f, 0.05f), dark);
        }

        shape.Place = Matrix4x4.Identity;
    }

    private static void AddWindmill(ShapeBuilder shape, ThingKind kind, Color color)
    {
        float tower = kind.Height * 0.66f;
        float radius = kind.Width / 2f;
        shape.AddCone(new Vector3(0f, -Depth, 0f), new Vector3(0f, tower, 0f), radius, radius * 0.62f, color, sides: 8, isRound: false);
        shape.AddCone(
            new Vector3(0f, tower, 0f), new Vector3(0f, tower + (radius * 0.9f), 0f), radius * 0.74f, 0f, kind.DetailColor, sides: 8, isRound: false);
        shape.AddBox(new Vector3(0f, 1.1f, radius * 0.93f), new Vector3(1.2f, 2.4f, 0.4f), kind.DetailColor);
        Vector3 hub = new(0f, tower + (radius * 0.16f), radius * 0.95f);
        shape.AddBar(hub with { Z = 0f }, hub + new Vector3(0f, 0f, 0.3f), 0.2f, kind.DetailColor);
        float length = kind.Height * 0.36f;

        for (int blade = 0; blade < 4; blade++)
        {
            shape.Place = Matrix4x4.CreateRotationZ((blade * MathF.PI / 2f) + 0.4f) * Matrix4x4.CreateTranslation(hub);
            shape.AddBox(new Vector3(0f, length / 2f, 0.1f), new Vector3(0.16f, length, 0.12f), kind.DetailColor);
            shape.AddBox(new Vector3(length * 0.11f, length * 0.58f, 0.1f), new Vector3(length * 0.2f, length * 0.78f, 0.05f), kind.Mark);
        }

        shape.Place = Matrix4x4.Identity;
    }

    private static void AddPosts(ShapeBuilder shape, float toSide, float top, float back, Color color)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            shape.AddBox(
                new Vector3(side * toSide, (top - Depth) / 2f, back), new Vector3(0.09f, top + Depth, 0.07f), color);
        }
    }

    private static void AddBoard(ShapeBuilder shape, float width, float height, float middle, float front, Color color)
    {
        (float side, float up) = (width / 2f, height / 2f);
        shape.AddQuad(
            new Vector3(-side, middle - up, front),
            new Vector3(side, middle - up, front),
            new Vector3(side, middle + up, front),
            new Vector3(-side, middle + up, front),
            color);
    }
}

// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Art.Places;
using Shvlchck.PixelArt;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art.Jars;

/// <summary>How a jar looks that somebody spoke into.</summary>
/// <param name="Name">Its name in the cast of the game.</param>
/// <param name="Clay">Its material.</param>
/// <param name="Wax">What closes it.</param>
/// <param name="Outline">Half its width at some heights, from its foot to its opening.</param>
internal sealed record JarLook(string Name, Ramp Clay, Ramp Wax, Vector2[] Outline)
{
    /// <summary>The height of its opening.</summary>
    public int Height => (int)Outline[^1].Y;

    /// <summary>Half the width of its opening.</summary>
    public float Opening => Outline[^1].X;
}

/// <summary>The pictures of one jar. All have the same size, and the jar stands in the middle of their lower edge.</summary>
/// <param name="Look">How it looks.</param>
/// <param name="Body">The whole jar, open.</param>
/// <param name="Seal">What closes it.</param>
/// <param name="Glow">Where its voice shines out.</param>
/// <param name="Left">Its left half after it broke.</param>
/// <param name="Right">Its right half.</param>
internal sealed record DrawnJar(JarLook Look, PixelPicture Body, PixelPicture Seal, PixelPicture Glow, PixelPicture Left, PixelPicture Right);

/// <summary>Draws the four jars from the wall of the well, and the one of the heroine. Each is of another hand and another time.</summary>
internal static class JarArt
{
    private const int Margin = 14;

    /// <summary>How flat the opening looks from the side.</summary>
    private const float Flatness = 0.24f;

    public static IReadOnlyList<JarLook> All { get; } =
    [
        // A big pot of a man who dug wells: strong, plain, closed with pitch.
        new("well digger", Ramp.FromHex(0x3a1a12, 0x84452c, 0xb5663f, 0xd68c5c, 0xedb489), Ramp.FromHex(0x120d10, 0x272026, 0x41363c, 0x64565c, 0x968790),
            [new(44, 0), new(60, 40), new(70, 95), new(66, 145), new(50, 180), new(44, 192), new(50, 204)]),

        // Tall and glazed with honey colors, and closed with bees' wax.
        new("first beekeeper", Ramp.FromHex(0x33210e, 0x6f4a1c, 0xa06f2a, 0xc99a42, 0xf0d080), Ramp.FromHex(0x7a5618, 0xc08f30, 0xe8bf55, 0xfadc86, 0xfff2c0),
            [new(48, 0), new(62, 26), new(74, 90), new(78, 140), new(66, 182), new(52, 200), new(52, 212), new(58, 220)]),

        // Small and crooked, made by a child.
        new("child of long ago", Ramp.FromHex(0x4a2622, 0x935b50, 0xc48474, 0xe0aa96, 0xf6cfbe), Ramp.FromHex(0x6a5440, 0xa88c6a, 0xd2b890, 0xecdab8, 0xfcf2de),
            [new(33, 0), new(44, 24), new(50, 70), new(47, 112), new(38, 142), new(35, 154), new(38, 164)]),

        // An old honey jar of the badgers, wide and heavy.
        new("badger of long ago", Ramp.FromHex(0x231c1e, 0x50423f, 0x786560, 0xa08c82, 0xc8b5a6), Ramp.FromHex(0x5a3c12, 0x966a22, 0xc4943a, 0xe2ba66, 0xf6dea0),
            [new(62, 0), new(78, 24), new(86, 80), new(84, 135), new(72, 175), new(62, 190), new(62, 204), new(68, 212)]),

        // Hers is fresh from the kiln.
        new("heroine in a jar", Ramp.FromHex(0x4e1c10, 0xa04a28, 0xd9774a, 0xf09c6c, 0xffc8a0), Ramp.FromHex(0x7a5a1c, 0xc29a38, 0xe8cf6a, 0xf8e69c, 0xfff8d0),
            [new(38, 0), new(52, 30), new(60, 85), new(54, 130), new(42, 158), new(40, 170), new(46, 182)]),
    ];

    public static DrawnJar Draw(JarLook look)
    {
        int width = (2 * (int)MathF.Ceiling(look.Outline.Max(place => place.X))) + (2 * Margin);
        int height = look.Height + 40;
        PixelPicture body = DrawBody(look, width, height);
        return new DrawnJar(
            look,
            body,
            DrawSeal(look, width, height),
            DrawGlow(look, width, height),
            CutHalf(body, look, isLeft: true),
            CutHalf(body, look, isLeft: false));
    }

    /// <summary>Finds half the width of a jar at a height, with soft curves between the places of its outline.</summary>
    private static float FindRadius(JarLook look, float y)
    {
        Vector2[] outline = look.Outline;
        int index = 0;

        while (index < outline.Length - 2 && outline[index + 1].Y < y)
        {
            index++;
        }

        float share = Math.Clamp((y - outline[index].Y) / (outline[index + 1].Y - outline[index].Y), 0f, 1f);
        float before = outline[Math.Max(0, index - 1)].X;
        float from = outline[index].X;
        float to = outline[index + 1].X;
        float after = outline[Math.Min(outline.Length - 1, index + 2)].X;
        
        // A curve through all places of the outline, which goes on without a corner.
        float bend = (2f * before) - (5f * from) + (4f * to) - after;
        float rest = (3f * (from - to)) + after - before;
        return from + (0.5f * share * (to - before + (share * (bend + (share * rest)))));
    }

    /// <summary>The child's jar leans, because a child made it.</summary>
    private static float FindLean(JarLook look, float y)
    {
        return look.Name == "child of long ago" ? (4f * MathF.Sin(y * 0.021f)) + (y * 0.02f) : 0f;
    }

    private static PixelPicture DrawBody(JarLook look, int width, int height)
    {
        PlacePainter painter = new(width, height);
        painter.PaintAll((x, y) =>
        {
            float right = x + 0.5f - FindLean(look, y);
            float share = MathF.Min(1f, MathF.Abs(right) / look.Outline[0].X);
            float footDrop = 7f * (1f - MathF.Sqrt(1f - (share * share)));
            float radius = FindRadius(look, y);
            float across = right / radius;

            if (MathF.Abs(across) >= 1f || y < footDrop || y > look.Height)
            {
                return default;
            }

            bool isEdge = MathF.Abs(right) > radius - 1.4f || y < footDrop + 1.4f;
            return isEdge ? look.Clay.Line : ChooseClay(look, across, y, x);
        });
        PaintMarks(painter, look);
        PaintOpening(painter, look);
        return painter.Picture;
    }

    private static Color ChooseClay(JarLook look, float across, int y, int x)
    {
        float round = MathF.Sqrt(1f - (across * across));
        float light = 0.2f + (0.36f * round) - (0.3f * across) + (0.05f * y / look.Height);
        float bend = 9f * round;

        // The fingers of the potter left rings, and old clay has spots.
        float ring = MathF.Sin((y + bend) * (look.Name == "child of long ago" ? 0.19f : 0.42f));
        float spots = (Noise.Get(x / 2, y / 2, 131) * 0.4f) + (Noise.Get(x / 7, y / 6, 132) * 0.6f) - 0.5f;
        light += (0.05f * ring) + (0.14f * spots);

        // A narrow shine on the shoulder.
        float shine = 1f - (new Vector2((across + 0.42f) / 0.16f, (y - (look.Height * 0.66f)) / (look.Height * 0.13f)).Length());
        light += shine > 0f ? 0.3f : 0f;

        if (look.Name == "first beekeeper")
        {
            // Dark glaze ran down from the shoulder.
            float drip = (look.Height * 0.6f) - (13f * MathF.Pow(MathF.Sin((MathF.Asin(across) * 6f) + 1f), 2f)) - (15f * MathF.Pow(MathF.Sin(MathF.Asin(across) * 2.3f), 2f));
            light += y > drip ? -0.16f : y > drip - 2.5f ? 0.16f : 0.05f;
        }

        return PlacePainter.ChooseTone(look.Clay, light, x, y);
    }

    private static void PaintMarks(PlacePainter painter, JarLook look)
    {
        PaintArea all = new(-90, 0, 180, look.Height);

        switch (look.Name)
        {
            case "well digger":
                // A spade is stamped into the clay, and a rope was pressed around the shoulder.
                PaintDeep(Shapes.Together(
                    Shapes.Line(4f, new(0f, 74f), new(0f, 112f)),
                    Shapes.Line(4f, new(-8f, 113f), new(8f, 113f)),
                    Shapes.Polygon(new(-11f, 78f), new(11f, 78f), new(9f, 58f), new(0f, 48f), new(-9f, 58f))));
                PaintBand(150, 5);
                PaintBand(30, 4);
                break;

            case "first beekeeper":
                // Cells of a comb go around it.
                for (int cell = -3; cell <= 3; cell++)
                {
                    PaintDeep(Shapes.Outline(CreateCell(cell * 17f, 68f + (MathF.Abs(cell) * 0.8f)), 1.8f));
                    PaintDeep(Shapes.Outline(CreateCell((cell * 17f) + 8.5f, 53f + (MathF.Abs(cell) * 0.8f)), 1.8f));
                }

                break;

            case "child of long ago":
                // A small thumb was pressed into it all around, and a child drew a sun.
                foreach ((float x, float y) in (ReadOnlySpan<(float, float)>)[(-34f, 116f), (-19f, 111f), (-2f, 109f), (16f, 111f), (32f, 117f)])
                {
                    painter.Paint(Shapes.Ellipse(x + 3f, y, 5.5f, 6.5f), all, (_, _) => look.Clay.Dark);
                    painter.Paint(Shapes.Ellipse(x + 4f, y - 1.6f, 4.2f, 4.8f), all, (_, _) => look.Clay.Middle);
                    painter.Paint(Shapes.Line(1.4f, new(x, y - 6.4f), new(x + 6f, y - 6.6f)), all, (_, _) => look.Clay.Shine);
                }

                PaintDeep(Shapes.Outline(Shapes.Ellipse(0f, 62f, 11f, 10f), 2f));

                for (int ray = 0; ray < 9; ray++)
                {
                    float angle = (ray * MathF.Tau / 9f) + 0.2f;
                    Vector2 way = new(MathF.Cos(angle), MathF.Sin(angle));
                    PaintDeep(Shapes.Line(1.8f, new Vector2(0f, 62f) + (way * 15f), new Vector2(0f, 62f) + (way * (20f + (ray % 3)))));
                }

                break;

            case "badger of long ago":
                // Four claws went over it, and the second one is broken: it leaves two short marks where the others leave a long one.
                for (int claw = 0; claw < 4; claw++)
                {
                    float x = -34f + (claw * 20f);
                    Vector2 from = new(x + 10f, 142f - (claw * 3f));
                    Vector2 to = new(x - 6f, 62f - (claw * 3f));
                    PaintClaw(from, claw == 1 ? Vector2.Lerp(from, to, 0.3f) : to);

                    if (claw == 1)
                    {
                        PaintClaw(Vector2.Lerp(from, to, 0.82f), to);
                    }
                }

                break;

            default:
                // She drew the waves of the water around her own.
                for (int row = 0; row < 3; row++)
                {
                    int waveY = 70 + (row * 13);
                    painter.Paint(-56, waveY - 6, 112, 12, (x, y) =>
                        painter.Picture.IsDrawn(x + (painter.Picture.Width / 2), painter.Picture.Height - 1 - y) && MathF.Abs(x) < 53f
                        && MathF.Abs(y - waveY + (0.004f * x * x * 0.6f) - (3f * MathF.Sin(x * 0.3f))) < 1.2f ? look.Clay.Dark : default);
                }

                break;
        }

        void PaintDeep(Shape shape)
        {
            painter.Paint(Moved(shape, new Vector2(1f, -1f)), all, (_, _) => look.Clay.Light);
            painter.Paint(shape, all, (_, _) => look.Clay.Line);
        }

        void PaintClaw(Vector2 from, Vector2 to)
        {
            painter.Paint(Shapes.Line(2f, from + new Vector2(2.4f, 0f), to + new Vector2(2.4f, 0f)), all, (_, _) => look.Clay.Shine);
            painter.Paint(Shapes.Line(4.2f, from, to), all, (_, _) => look.Clay.Line);
        }

        void PaintBand(int bandY, int thickness)
        {
            painter.Paint(-90, bandY - 10, 180, 20, (x, y) =>
            {
                float across = x / FindRadius(look, y);

                if (MathF.Abs(across) > 0.96f)
                {
                    return default;
                }

                float from = y - bandY + (6f * MathF.Sqrt(1f - (across * across)));
                return from < 0f || from > thickness ? default
                    : (x + (int)from + 900) % 5 < 2 ? look.Clay.Line
                    : across < 0.2f ? look.Clay.Light : look.Clay.Middle;
            });
        }
    }

    private static Shape CreateCell(float x, float y)
    {
        Vector2[] corners = new Vector2[6];

        for (int corner = 0; corner < corners.Length; corner++)
        {
            float angle = (corner + 0.5f) * MathF.Tau / 6f;
            corners[corner] = new Vector2(x + (8.6f * MathF.Cos(angle)), y + (8.6f * MathF.Sin(angle)));
        }

        return Shapes.Polygon(corners);
    }

    private static Shape Moved(Shape shape, Vector2 by)
    {
        return point => shape(point - by);
    }

    private static void PaintOpening(PlacePainter painter, JarLook look)
    {
        float x = FindLean(look, look.Height);
        float flat = look.Opening * Flatness;
        PaintArea area = new(-90, look.Height - 24, 180, 60);
        painter.PaintSolid(Shapes.Ellipse(x, look.Height, look.Opening, flat), area, look.Clay with { Middle = look.Clay.Light, Light = look.Clay.Shine }, 2f);
        painter.Paint(Shapes.Ellipse(x, look.Height, look.Opening - 6f, flat - 2.6f), area, (_, y) => y > look.Height + (flat * 0.45f) ? look.Clay.Line : PlaceColors.Dark);
    }

    private static PixelPicture DrawSeal(JarLook look, int width, int height)
    {
        PlacePainter painter = new(width, height);
        float x = FindLean(look, look.Height);
        float half = look.Opening + 4f;
        float flat = half * Flatness;
        float top = look.Height + 9f;
        bool isCrooked = look.Name == "child of long ago";
        PaintArea area = new(-90, look.Height - 34, 180, 74);

        // It runs down over the edge in drops, and its top is flat.
        painter.Paint(area.Left, area.Bottom, area.Width, area.Height, (atX, y) =>
        {
            float right = atX + 0.5f - x;
            float across = right / half;

            if (MathF.Abs(across) >= 1f)
            {
                return default;
            }

            float tilt = isCrooked ? right * 0.13f : 0f;
            float round = MathF.Sqrt(1f - (across * across));
            int drop = (int)MathF.Floor((across + 1f) * 5.5f);
            float inDrop = MathF.Abs((((across + 1f) * 5.5f) - drop - 0.5f) * 2f);
            float low = look.Height - 5f - (flat * round) - (13f * Noise.Get(drop, look.Height, 141) * (1f - (inDrop * inDrop)));
            float high = top + tilt + (flat * round);
            return y < low || y > high ? default
                : y < low + 1.3f || y > high - 1.2f || MathF.Abs(across) > 0.975f ? look.Wax.Line
                : y > top + tilt - (flat * round) ? PlacePainter.ChooseTone(look.Wax, 0.68f - (0.14f * across) + (0.1f * Noise.Get(atX / 3, y / 2, 142)), atX, y)
                : PlacePainter.ChooseTone(look.Wax, 0.42f - (0.3f * across), atX, y);
        });
        PaintSealMark(painter, look, x, top, area);
        return painter.Picture;
    }

    private static void PaintSealMark(PlacePainter painter, JarLook look, float x, float top, PaintArea area)
    {
        switch (look.Name)
        {
            case "first beekeeper":
                // A bee, scratched into the wax with a stick.
                foreach (Shape line in (ReadOnlySpan<Shape>)
                         [
                             Shapes.Outline(Shapes.Ellipse(x + 3f, top - 0.5f, 15f, 5.6f), 1.8f),
                             Shapes.Outline(Shapes.Ellipse(x - 7f, top + 7.5f, 9f, 3.4f), 1.5f),
                             Shapes.Outline(Shapes.Ellipse(x + 9f, top + 7.5f, 8f, 3.2f), 1.5f),
                             Shapes.Line(1.8f, new(x - 2f, top - 5f), new(x - 2f, top + 4f)),
                             Shapes.Line(1.8f, new(x + 4f, top - 5f), new(x + 4f, top + 4f)),
                             Shapes.Line(1.8f, new(x + 10f, top - 4f), new(x + 10f, top + 3f)),
                             Shapes.Line(1.4f, new(x - 12f, top + 1f), new(x - 20f, top + 5f)),
                             Shapes.Line(1.4f, new(x - 12f, top - 1f), new(x - 21f, top)),
                         ])
                {
                    painter.Paint(line, area, (_, _) => look.Wax.Line);
                }

                break;

            case "heroine in a jar":
                // Her thumb, with its lines.
                painter.Paint(Shapes.Ellipse(x, top, 13f, 6.5f), area, (_, _) => look.Wax.Dark);
                painter.Paint(Shapes.Ellipse(x + 1f, top - 1f, 11.4f, 5.2f), area, (_, _) => look.Wax.Middle);

                foreach (float size in (ReadOnlySpan<float>)[8.6f, 5.4f, 2.4f])
                {
                    painter.Paint(Shapes.Outline(Shapes.Ellipse(x + 1f, top - 1f, size, size * 0.45f), 1.1f), area, (_, _) => look.Wax.Line);
                }

                break;

            case "child of long ago":
                painter.PaintSolid(Shapes.Ellipse(x + 2f, top + 8f, 8f, 7f), area, look.Wax, 2.4f);
                break;
        }
    }

    /// <summary>The voice shines out of the opening, and out of the crack of the first jar, which nobody opened.</summary>
    private static PixelPicture DrawGlow(JarLook look, int width, int height)
    {
        PlacePainter painter = new(width, height);
        PaintArea area = new(-90, 0, 180, height);

        if (look.Name == "well digger")
        {
            painter.Paint(Shapes.Line(3.4f, FindCrack(look)), area, (_, _) => PlaceColors.FireLight);
            painter.Paint(Shapes.Line(1.4f, FindCrack(look)), area, (_, _) => PlaceColors.Honey.Shine);
            return painter.Picture;
        }

        float x = FindLean(look, look.Height);
        float flat = look.Opening * Flatness;
        painter.Paint(Shapes.Ellipse(x, look.Height, look.Opening - 6f, flat - 2.6f), area, (_, y) =>
            y < look.Height + (flat * 0.2f) ? PlaceColors.Honey.Shine : PlaceColors.FireLight);
        return painter.Picture;
    }

    private static Vector2[] FindCrack(JarLook look)
    {
        const int corners = 9;
        Vector2[] crack = new Vector2[corners];

        for (int corner = 0; corner < corners; corner++)
        {
            float y = look.Height * corner / (corners - 1f);
            float side = corner % 2 == 0 ? -1f : 1f;
            crack[corner] = new Vector2(4f + (side * (3f + (8f * Noise.Get(corner, look.Height, 151)))), y);
        }

        return crack;
    }

    private static PixelPicture CutHalf(PixelPicture body, JarLook look, bool isLeft)
    {
        Vector2[] crack = FindCrack(look);
        PixelPicture half = new(body.Width, body.Height);
        half.Fill((column, row) =>
        {
            float x = column + 0.5f - (body.Width / 2);
            float y = body.Height - row - 0.5f;
            int index = Math.Clamp((int)(y * (crack.Length - 1) / look.Height), 0, crack.Length - 2);
            float share = (y - crack[index].Y) / (crack[index + 1].Y - crack[index].Y);
            float edge = float.Lerp(crack[index].X, crack[index + 1].X, share);
            float inside = isLeft ? edge - x : x - edge;
            return inside < 0f || !body.IsDrawn(column, row) ? default : inside < 3f ? (isLeft ? look.Clay.Dark : look.Clay.Shine) : body[column, row];
        });
        return half;
    }
}

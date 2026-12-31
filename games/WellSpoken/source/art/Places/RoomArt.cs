// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art.Places;

/// <summary>
/// The room of the grandmother from Call a Spade, seen from another side of the table: the painted hearth on the left, the window in the
/// middle, and shelves with dishes and honey on the right.
/// </summary>
internal static class RoomArt
{
    private const int Width = 1280;
    private const int Height = 540;
    private const int HearthX = -248;
    private const int WindowLeft = -78;
    private const int WindowBottom = 208;
    private const int WindowWidth = 116;
    private const int WindowHeight = 104;

    /// <summary>A flower with leaves, as people paint them on a hearth. Each letter is a color.</summary>
    private static readonly string[] Flower =
    [
        "...r.r...",
        "..rrrrr..",
        "b.rryrr.b",
        "bbryyyrbb",
        "b.rryrr.b",
        "..rrrrr..",
        "...rgr...",
        "g...g...g",
        "gg..g..gg",
        ".ggggggg.",
        "...ggg...",
        "....g....",
    ];

    private static readonly Ramp Blue = Ramp.FromHex(0x1d3558, 0x2b5488, 0x356aa8, 0x5a8cc4, 0x8cb4dc);

    public static DrawnPlace Draw()
    {
        return new DrawnPlace(
            "room",
            [new DrawnLayer("outside", 0.45f, false, OutsideArt.Draw()), new DrawnLayer("wall", 0.92f, false, DrawWall())],
            [
                new DrawnThing("moon in the window", 0, 4, 272, [VillageArt.DrawMoon(11)]),
                new DrawnThing("snow on the hills", 0, 0, 0, [OutsideArt.DrawSnow()]),
                new DrawnThing("fire", 1, HearthX, 124, [.. Enumerable.Range(0, 6).Select(DrawFire)], 0.13f),
                new DrawnThing("candle flame", 1, HearthX + 64, 243, [DrawFlame(0), DrawFlame(1), DrawFlame(2)], 0.21f),
                new DrawnThing("honey on the sill", 1, -82, WindowBottom, [DrawHoney()]),
                new DrawnThing("snow on the sill", 1, WindowLeft + (WindowWidth / 2), WindowBottom, [DrawSnowOnGlass()]),
            ]);
    }

    /// <summary>A jar full of honey, with a cloth over its lid.</summary>
    public static PixelPicture DrawHoney()
    {
        PlacePainter painter = new(26, 34);
        PaintArea area = new(-13, 0, 26, 34);
        painter.PaintSolid(Shapes.Box(-10f, 1f, 20f, 23f, 5f), area, PlaceColors.Honey, 4f);
        painter.Fill(-6, 8, 2, 11, PlaceColors.Honey.Shine);
        painter.PaintSolid(Shapes.Together(Shapes.Box(-9f, 24f, 18f, 5f, 2f), Shapes.Box(-11f, 21f, 22f, 4f, 1f)), area, PlaceColors.Curtain);
        painter.Fill(-9, 23, 18, 1, PlaceColors.Rope.Light);
        return painter.Picture;
    }

    private static PixelPicture DrawWall()
    {
        PlacePainter painter = new(Width, Height);
        painter.PaintAll((x, y) =>
        {
            bool isWindow = x >= WindowLeft && x < WindowLeft + WindowWidth && y >= WindowBottom && y < WindowBottom + WindowHeight;
            return isWindow ? default
                : PlacePainter.ChooseTone(PlaceColors.Wall, 0.5f + (0.5f * (painter.FindSpots(x, y, 32, 61) - 0.5f)) + (Noise.Get(x / 4, y / 3, 62) < 0.05f ? -0.18f : 0f), x, y);
        });
        PaintPanels(painter);
        PaintTimbers(painter);
        PaintHearth(painter);
        PaintWindowFrame(painter);
        PaintShelves(painter);
        PaintBesideTheView(painter);
        return painter.Picture;
    }

    private static void PaintPanels(PlacePainter painter)
    {
        painter.Paint(-640, 0, Width, 168, (x, y) =>
        {
            int board = Noise.Repeat(x, 20);
            float own = Noise.Get((x + 640) / 20, 0, 63) * 0.14f;
            float grain = Noise.Get(x, y / 17, 64) < 0.16f ? -0.14f : 0f;
            return y > 160 ? (y == 167 ? PlaceColors.Wood.Light : y == 161 ? PlaceColors.Wood.Line : PlaceColors.Wood.Middle)
                : board == 0 ? PlaceColors.Timber.Line
                : PlacePainter.ChooseTone(PlaceColors.Timber, (board == 1 ? 0.75f : 0.45f) + own + grain, x, y);
        });
        painter.Paint(-640, 0, Width, 74, (x, y) => y % 19 == 0 || (x + (y / 19 * 57)) % 128 == 0 ? PlaceColors.OldWood.Line
            : PlacePainter.ChooseTone(PlaceColors.OldWood, 0.4f + (Noise.Get(x / 15, y, 65) < 0.25f ? -0.15f : 0f) + (y / 400f), x, y));
    }

    private static void PaintTimbers(PlacePainter painter)
    {
        foreach (int x in (ReadOnlySpan<int>)[-600, -450, -128, 84, 336, 474, 610])
        {
            painter.PaintBeam(x - 7, 166, 14, 230, PlaceColors.Timber, x);
        }

        painter.PaintBeam(-640, 332, Width, 14, PlaceColors.Timber, 66);
        painter.PaintBeam(-640, 396, Width, 24, PlaceColors.Timber, 67);
        painter.Paint(-640, 420, Width, 120, (x, y) => PlacePainter.ChooseTone(PlaceColors.Timber, (y % 24 < 2 ? 0f : 0.34f) + (Noise.Get(x / 19, y, 68) < 0.2f ? -0.12f : 0f), x, y));

        // Herbs and onions hang from the beam.
        int[] places = [-184, -164, -144, -110, 66, 330, -330];

        for (int bunch = 0; bunch < places.Length; bunch++)
        {
            int x = places[bunch];
            painter.Fill(x, 318, 1, 16, PlaceColors.Rope.Middle);

            if (bunch % 3 == 2)
            {
                foreach ((int right, int down) in (ReadOnlySpan<(int, int)>)[(-3, 14), (3, 15), (0, 21)])
                {
                    painter.PaintSolid(Shapes.Ellipse(x + right, 333f - down, 4f, 4f), new PaintArea(x - 9, 304, 19, 24), PlaceColors.Pot);
                }
            }
            else
            {
                Plants.PaintLeaves(painter, [new(x - 2, 316f, 5f), new(x + 3, 314f, 5f), new(x, 309f, 5f)], PlaceColors.Herb, bunch % 3 == 0 ? PlaceColors.Blossom : null, 70 + bunch);
            }
        }
    }

    private static void PaintHearth(PlacePainter painter)
    {
        const int x = HearthX;
        const int half = 84;
        const int mantel = 226;

        // The chimney, and the painted block below it.
        painter.Paint(x - 54, mantel, 108, 172, (atX, y) => atX == x - 54 || atX == x + 53 ? PlaceColors.Plaster.Line
            : PlacePainter.ChooseTone(PlaceColors.Plaster, 0.62f - ((atX - x) / 300f) + (0.4f * (painter.FindSpots(atX, y, 16, 81) - 0.5f)), atX, y));
        painter.Paint(x - half, 60, 2 * half, mantel - 60, (atX, y) => atX == x - half || atX == x + half - 1 ? PlaceColors.Plaster.Line
            : PlacePainter.ChooseTone(PlaceColors.Plaster, 0.6f - ((atX - x) / 400f) + (0.35f * (painter.FindSpots(atX, y, 16, 82) - 0.5f)), atX, y));

        Shape arch = Shapes.Together(Shapes.Ellipse(x, 166f, 46f, 34f), Shapes.Box(x - 46f, 100f, 92f, 66f));
        PaintArea area = new(x - 62, 100, 124, 118);
        painter.Paint(Shapes.Grow(arch, 12f), area, (atX, y) =>
        {
            Vector2 way = new((atX - x) / 46f, (y - 166f) / 34f);
            float place = y > 166 ? MathF.Atan2(way.Y, way.X) * 5.2f : y / 9f;
            bool isGap = place - MathF.Floor(place) < 0.14f || arch(new Vector2(atX + 0.5f, y + 0.5f)) > 10.5f;
            return isGap ? PlaceColors.Brick.Line : PlacePainter.ChooseTone(PlaceColors.Brick, 0.42f + (0.3f * Noise.Get((int)MathF.Floor(place), 0, 83)), atX, y);
        });
        painter.Paint(arch, area, (atX, y) =>
        {
            float warm = 1f - (new Vector2((atX - x) / 56f, (y - 118f) / 70f).Length());
            return warm < 0.05f ? PlaceColors.Dark : PlacePainter.ChooseTone(PlaceColors.Brick, warm * 0.5f, atX, y);
        });
        painter.PaintSolid(Shapes.Line(10f, new(x - 30f, 120f), new(x + 26f, 126f)), new PaintArea(x - 40, 108, 80, 30), PlaceColors.OldWood, 3f);
        painter.PaintSolid(Shapes.Line(9f, new(x - 24f, 127f), new(x + 32f, 119f)), new PaintArea(x - 40, 108, 80, 30), PlaceColors.OldWood, 3f);

        Dictionary<char, Core.Color> colors = new()
        {
            ['r'] = PlaceColors.Curtain.Light, ['y'] = PlaceColors.Honey.Light, ['b'] = Blue.Middle, ['g'] = PlaceColors.Herb.Middle,
        };

        foreach (int left in (ReadOnlySpan<int>)[x - 80, x + 62])
        {
            for (int flower = 0; flower < 4; flower++)
            {
                painter.Picture.DrawSigns(Flower, (Width / 2) + left, Height - 212 + (flower * 26), 2, 2, colors);
            }
        }

        painter.PaintBeam(x - half - 7, mantel, (2 * half) + 14, 11, PlaceColors.Wood, 84);

        // A clock, a plate and a candle stand on the mantel. The flame moves, so it is not here.
        painter.PaintSolid(Shapes.Ellipse(x - 44f, 254f, 16f, 16f), new PaintArea(x - 62, 236, 36, 36), PlaceColors.Plaster, 3f);
        painter.Paint(Shapes.Outline(Shapes.Ellipse(x - 44f, 254f, 10f, 10f), 2f), new PaintArea(x - 62, 236, 36, 36), (_, _) => Blue.Middle);
        painter.PaintSolid(Shapes.Ellipse(x - 44f, 254f, 3f, 3f), new PaintArea(x - 62, 236, 36, 36), PlaceColors.Curtain, 1f);
        painter.PaintSolid(Shapes.Polygon(new(x - 15f, 237f), new(x + 21f, 237f), new(x + 18f, 268f), new(x + 3f, 282f), new(x - 12f, 268f)), new PaintArea(x - 18, 236, 42, 48), PlaceColors.Wood, 3f);
        painter.PaintSolid(Shapes.Ellipse(x + 3f, 260f, 9f, 9f), new PaintArea(x - 8, 250, 24, 22), PlaceColors.Plaster, 2f);
        painter.Fill(x + 2, 260, 1, 7, PlaceColors.Timber.Line);
        painter.Fill(x + 2, 259, 5, 1, PlaceColors.Timber.Line);
        painter.PaintSolid(Shapes.Box(x + 57f, 237f, 14f, 3f, 1f), new PaintArea(x + 55, 236, 18, 6), PlaceColors.Honey, 1f);
        painter.PaintSolid(Shapes.Box(x + 61f, 239f, 6f, 11f), new PaintArea(x + 59, 238, 10, 14), PlaceColors.Plaster, 1.5f);
    }

    private static void PaintWindowFrame(PlacePainter painter)
    {
        const int right = WindowLeft + WindowWidth;
        painter.PaintBeam(WindowLeft + (WindowWidth / 2) - 3, WindowBottom, 6, WindowHeight, PlaceColors.Wood, 85);
        painter.PaintBeam(WindowLeft, WindowBottom + 60, WindowWidth, 5, PlaceColors.Wood, 86);
        painter.PaintBeam(WindowLeft - 8, WindowBottom - 4, 8, WindowHeight + 10, PlaceColors.Wood, 87);
        painter.PaintBeam(right, WindowBottom - 4, 8, WindowHeight + 10, PlaceColors.Wood, 88);
        painter.PaintBeam(WindowLeft - 8, WindowBottom + WindowHeight, WindowWidth + 16, 8, PlaceColors.Wood, 89);
        painter.PaintBeam(WindowLeft - 16, WindowBottom - 9, WindowWidth + 32, 9, PlaceColors.Wood, 90);

        foreach (int side in (ReadOnlySpan<int>)[0, 1])
        {
            int left = side == 0 ? WindowLeft - 14 : right - 14;
            painter.Paint(left, WindowBottom + 4, 28, WindowHeight + 6, (x, y) =>
            {
                int fromWall = side == 0 ? x - left : left + 27 - x;
                float up = (y - WindowBottom) / (float)WindowHeight;
                float wide = up < 0.35f ? 11f + (6f * (0.35f - up)) : 10f + (22f * MathF.Pow(up - 0.35f, 1.4f));
                float fold = MathF.Sin((fromWall * 1.1f) + (up * 2f));
                return fromWall > wide ? default
                    : fromWall > wide - 1f || y == WindowBottom + 4 ? PlaceColors.Curtain.Line
                    : up is > 0.33f and < 0.37f ? PlaceColors.Honey.Middle
                    : PlacePainter.ChooseTone(PlaceColors.Curtain, 0.48f + (0.24f * fold), x, y);
            });
        }

        painter.Paint(WindowLeft - 18, WindowBottom + WindowHeight + 1, WindowWidth + 36, 15, (x, y) =>
        {
            int up = y - WindowBottom - WindowHeight - 1;
            return up < 3 && Noise.Repeat(x, 8) < 4 ? default
                : up == 3 ? PlaceColors.Honey.Middle
                : PlacePainter.ChooseTone(PlaceColors.Curtain, 0.5f + (0.2f * MathF.Sin(x * 0.8f)), x, y);
        });
    }

    private static void PaintShelves(PlacePainter painter)
    {
        // Above everybody's head are the plates of the family, and below them hangs what is used every day.
        painter.PaintBeam(96, 292, 226, 7, PlaceColors.Wood, 91);
        painter.PaintBeam(108, 280, 6, 13, PlaceColors.Timber, 92);
        painter.PaintBeam(302, 280, 6, 13, PlaceColors.Timber, 93);

        for (int place = 0; place < 7; place++)
        {
            int x = 112 + (place * 32);

            if (place % 3 == 1)
            {
                painter.Picture.Draw(DrawHoney(), (Width / 2) + x - 13, Height - 299 - 34);
            }
            else
            {
                PaintArea area = new(x - 16, 298, 32, 34);
                painter.PaintSolid(Shapes.Ellipse(x, 314f, 14f, 14f), area, PlaceColors.Plaster, 3f);
                painter.Paint(Shapes.Outline(Shapes.Ellipse(x, 314f, 9f, 9f), 2f), area, (_, _) => place % 2 == 0 ? Blue.Middle : PlaceColors.Curtain.Light);
                painter.Paint(Shapes.Ellipse(x, 314f, 3f, 3f), area, (_, _) => place % 2 == 0 ? PlaceColors.Curtain.Light : Blue.Middle);
            }
        }

        for (int cup = 0; cup < 6; cup++)
        {
            int x = 124 + (cup * 33);
            painter.Fill(x, 286, 1, 7, PlaceColors.Iron.Middle);
            painter.PaintSolid(Shapes.Box(x - 7f, 271f, 14f, 15f, 4f), new PaintArea(x - 9, 269, 19, 19), cup % 2 == 0 ? PlaceColors.Pot : Blue, 3f);
        }
    }

    /// <summary>Only wide windows show these: a door on the left, and a cupboard on the right.</summary>
    private static void PaintBesideTheView(PlacePainter painter)
    {
        painter.PaintBeam(-440, 70, 92, 230, PlaceColors.Timber, 94);

        for (int board = 0; board < 4; board++)
        {
            painter.PaintBeam(-434 + (board * 20), 70, 20, 222, PlaceColors.Wood, 95 + board);
        }

        painter.PaintSolid(Shapes.Ellipse(-364f, 176f, 4f, 4f), new PaintArea(-370, 170, 12, 12), PlaceColors.Honey, 2f);
        painter.PaintBeam(352, 70, 114, 236, PlaceColors.Timber, 99);

        for (int shelf = 0; shelf < 4; shelf++)
        {
            int bottom = 100 + (shelf * 50);
            painter.Fill(359, bottom, 100, 42, PlaceColors.Timber.Line);

            for (int dish = 0; dish < 3; dish++)
            {
                int x = 376 + (dish * 33);
                PaintArea area = new(x - 16, bottom, 32, 34);

                if ((dish + shelf) % 2 == 0)
                {
                    painter.PaintSolid(Shapes.Box(x - 10f, bottom, 20f, 25f, 7f), area, dish == 0 ? Blue : PlaceColors.Pot, 4f);
                }
                else
                {
                    painter.PaintSolid(Shapes.Ellipse(x, bottom + 14f, 13f, 14f), area, PlaceColors.Plaster, 3f);
                    painter.Paint(Shapes.Outline(Shapes.Ellipse(x, bottom + 14f, 8f, 8f), 2f), area, (_, _) => PlaceColors.Curtain.Light);
                }
            }
        }
    }

    private static PixelPicture DrawFire(int frame)
    {
        PlacePainter painter = new(72, 54);
        painter.PaintAll((x, y) =>
        {
            // The flames repeat after six pictures, because each of them goes up a sixth of the way.
            float up = y / 54f;
            int moved = y - (frame * 8);
            float wind = (Noise.GetSmoothArea(x + 48, Noise.Repeat(moved, 48), 8, 48, 96) - 0.5f) * 22f * up;
            float wide = 31f * MathF.Pow(1f - up, 0.75f);
            float tongue = 0.62f + (0.45f * Noise.GetSmoothArea(x + 48, Noise.Repeat(moved, 48), 12, 48, 97));
            float heat = ((wide * tongue) - MathF.Abs(x + wind)) / 20f;
            return heat < 0f ? default
                : heat < 0.18f ? PlaceColors.Brick.Light
                : heat < 0.42f ? PlaceColors.Pot.Light
                : heat < 0.75f ? PlaceColors.Honey.Light
                : PlaceColors.Honey.Shine;
        });
        return painter.Picture;
    }

    public static PixelPicture DrawFlame(int frame)
    {
        PlacePainter painter = new(8, 13);
        float lean = frame - 1f;
        PaintArea area = new(-4, 0, 8, 13);
        painter.Paint(Shapes.Together(Shapes.Ellipse(0f, 4f, 2.8f, 3.6f), Shapes.Line(2f, new(0f, 5f), new(lean, 11f - (0.6f * frame)))), area, (_, _) => PlaceColors.Honey.Light);
        painter.Paint(Shapes.Ellipse(0f, 3.6f, 1.5f, 2.4f), area, (_, _) => PlaceColors.Honey.Shine);
        return painter.Picture;
    }

    private static PixelPicture DrawSnowOnGlass()
    {
        PlacePainter painter = new(WindowWidth, 72);
        painter.PaintAll((x, y) =>
        {
            float inPane = MathF.Abs(MathF.Cos((x + (WindowWidth / 2f)) * MathF.Tau / WindowWidth));
            float edge = 2f + (6f * inPane);
            bool isLow = y < edge;
            bool isHigh = y >= 65 && y < 65 + (edge * 0.6f);
            bool isBar = Math.Abs(x) < 4 && y > 1;
            return (isLow || isHigh) && !isBar ? PlacePainter.ChooseTone(PlaceColors.Snow, 0.6f + (y % 65 / edge * 0.4f), x, y) : default;
        });
        return painter.Picture;
    }
}

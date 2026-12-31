// 261228_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art.Room;

/// <summary>
/// Draws the wall behind the table: a painted hearth, a window with a winter evening, and a shelf for honey jars. What moves, such as the
/// fire and the snow, is in <see cref="RoomThings"/>.
/// </summary>
internal static class RoomArt
{
    private static readonly Ramp Timber = Create(0x1f1210, 0x3a231b, 0x553526, 0x744c35);
    private static readonly Ramp Plaster = Create(0x7a6a5c, 0xc9b79c, 0xeadfc8, 0xfbf4e2);
    private static readonly Ramp Brick = Create(0x2e1614, 0x6a2f25, 0x964434, 0xb9634a);
    private static readonly Ramp Clay = Create(0x3a1c14, 0x8a4a30, 0xb96a42, 0xdd935f);
    private static readonly Ramp Green = Create(0x1c2a1c, 0x3c5a34, 0x587f46, 0x84a862);
    private static readonly Color Blue = Palette.FromHex(0x356aa8);
    private static readonly Color Red = Palette.FromHex(0xb93a38);
    private static readonly Color Leaf = Palette.FromHex(0x4e8a4a);
    private static readonly Color Yellow = Palette.FromHex(0xeab23a);

    private static readonly Color[] SkyColors =
    [
        Palette.FromHex(0x141c3c), Palette.FromHex(0x1f2d58), Palette.FromHex(0x30477c), Palette.FromHex(0x5a6fa2), Palette.FromHex(0x9a8fb0),
    ];

    /// <summary>A flower that is painted on the hearth. Each letter is a color.</summary>
    private static readonly string[] Flower =
    [
        "....rrr....",
        "...rrrrr...",
        ".bbrryrrbb.",
        ".bbryyyrbb.",
        "..brryrrb..",
        "...rrrrr...",
        "....rrr....",
        ".....g.....",
        ".gg..g..gg.",
        ".ggg.g.ggg.",
        "..gggggg...",
        ".....g.....",
    ];

    public static PixelPicture Draw()
    {
        PixelPicture picture = new(RoomPlan.Width, RoomPlan.Height);
        RoomPainter painter = new(picture);
        DrawWall(painter);
        DrawTimbers(painter);
        DrawThingsBesideTheView(painter);
        DrawHearth(painter);
        DrawShelf(painter);
        LetLightFall(picture);

        // The evening outside gets no light from the hearth.
        DrawWindow(painter);
        return picture;
    }

    private static Ramp Create(int line, int dark, int middle, int light)
    {
        return new Ramp(
            Palette.FromHex(line), Palette.FromHex(dark), Palette.FromHex(middle), Palette.FromHex(light), Palette.FromHex(light));
    }

    private static void DrawWall(RoomPainter painter)
    {
        Color wall = Palette.FromHex(0x9c7c5e);
        Color spot = Palette.FromHex(0x8e6f53);
        painter.Fill(-RoomPlan.Width / 2, -RoomPlan.BelowTable, RoomPlan.Width, RoomPlan.Height, (right, up) =>
        {
            int patch = ((right / 5 * 31) + (up / 3 * 57) + (right / 23 * up / 17)) % 23;
            return patch < 2 ? spot : wall;
        });
    }

    private static void DrawTimbers(RoomPainter painter)
    {
        const int half = RoomPlan.Width / 2;

        foreach (int x in (ReadOnlySpan<int>)[-560, -430, -330, -122, 330, 460, 590])
        {
            painter.Beam(x - 7, -RoomPlan.BelowTable, 14, RoomPlan.Height, Timber);
        }

        painter.Beam(-half, 152, RoomPlan.Width, 14, Timber);
        painter.Beam(-half, 250, RoomPlan.Width, 22, Timber);
        painter.Fill(-half, 272, RoomPlan.Width, RoomPlan.Height - 272 - RoomPlan.BelowTable, (right, up) =>
            up % 26 < 2 ? Timber.Line : (up / 26 % 2 == 0 ? Timber.Dark : Timber.Middle));

        // Herbs hang from the beam to dry.
        for (int bunch = 0; bunch < 7; bunch++)
        {
            int x = -60 + (bunch * 22);
            painter.Fill(Shapes.Line(2f, new(0f, 0f), new(0f, 14f)), x, 152f, Timber.Light);
            painter.FillSolid(
                Shapes.Together(Shapes.Ellipse(0f, 20f, 5f, 10f), Shapes.Ellipse(-3f, 24f, 4f, 8f), Shapes.Ellipse(3f, 25f, 4f, 8f)), x, 152f, bunch % 2 == 0 ? Green : Clay);
        }
    }

    /// <summary>Only wide windows show these: a door on the left, and a cupboard with dishes on the right.</summary>
    private static void DrawThingsBesideTheView(RoomPainter painter)
    {
        painter.Block(-420, -RoomPlan.BelowTable, 76, 150, Timber);

        for (int board = 0; board < 4; board++)
        {
            painter.Beam(-414 + (board * 16), -RoomPlan.BelowTable, 16, 144, Clay with { Middle = Palette.FromHex(0x7a4c34) });
        }

        painter.FillSolid(Shapes.Ellipse(0f, 0f, 3f, 3f), -354, 56, Create(0x4a3410, 0x9a7424, 0xd8a83a, 0xffe08a));
        painter.Block(346, -RoomPlan.BelowTable, 104, 140, Timber);

        for (int shelf = 0; shelf < 3; shelf++)
        {
            int bottom = 8 + (shelf * 40);
            painter.Fill(352, bottom, 92, 34, Timber.Line);

            for (int plate = 0; plate < 3; plate++)
            {
                painter.FillSolid(Shapes.Ellipse(0f, 0f, 12f, 12f), 368 + (plate * 30), bottom + 14, Plaster);
                painter.Fill(Shapes.Outline(Shapes.Ellipse(0f, 0f, 8f, 8f), 1.6f), 368 + (plate * 30), bottom + 14, (plate + shelf) % 2 == 0 ? Blue : Red);
            }
        }
    }

    private static void DrawHearth(RoomPainter painter)
    {
        const int x = RoomPlan.HearthX;
        const int halfWidth = 74;

        // The chimney.
        painter.Fill(x - 46, 66, 92, 190, (right, up) =>
            right is 0 or 91 ? Plaster.Line : right < 4 ? Plaster.Light : right > 86 ? Plaster.Dark : (up / 7 * 13 + (right / 11)) % 19 == 0 ? Plaster.Dark : Plaster.Middle);
        painter.Block(x - halfWidth, -RoomPlan.BelowTable, 2 * halfWidth, 70 + RoomPlan.BelowTable, Plaster);

        // The opening is an arch of bricks, and dark inside.
        Shape arch = Shapes.Together(Shapes.Ellipse(0f, -26f, 40f, 24f), Shapes.Box(-40f, -26f, 80f, 40f));
        painter.Fill(Shapes.Grow(arch, 9f), x, 0f, Brick.Line);
        painter.Fill(Shapes.Grow(arch, 8f), x, 0f, Brick.Middle);

        for (int brick = 0; brick <= 14; brick++)
        {
            float angle = MathF.PI * brick / 14f;
            float outX = -MathF.Cos(angle);
            float outY = MathF.Sin(angle);
            painter.Fill(
                Shapes.Line(1.2f, new(outX * 40f, -26f - (outY * 24f)), new(outX * 49f, -26f - (outY * 33f))), x, 0f, Brick.Line);
        }

        for (int up = 0; up < 26; up += 8)
        {
            painter.Fill(x - 49, up, 9, 1, Brick.Line);
            painter.Fill(x + 40, up, 9, 1, Brick.Line);
        }

        painter.Fill(arch, x, 0f, Palette.FromHex(0x1a0e12));
        painter.Fill(Shapes.Inside(arch, Shapes.Ellipse(0f, 6f, 38f, 34f)), x, 0f, Palette.FromHex(0x3a1414));
        painter.Fill(Shapes.Inside(arch, Shapes.Ellipse(0f, 8f, 32f, 24f)), x, 0f, Palette.FromHex(0x64201a));

        // Logs below the fire.
        painter.FillSolid(Shapes.Line(8f, new(-22f, -3f), new(20f, 1f)), x, 0f, Timber);
        painter.FillSolid(Shapes.Line(8f, new(-18f, 2f), new(23f, -4f)), x, 0f, Timber);

        // Painted flowers beside the arch, and a border of dots below the mantel.
        IReadOnlyDictionary<char, Color> colors = new Dictionary<char, Color> { ['r'] = Red, ['y'] = Yellow, ['b'] = Blue, ['g'] = Leaf };

        foreach (int left in (ReadOnlySpan<int>)[x - 69, x + 58])
        {
            foreach (int top in (ReadOnlySpan<int>)[52, 32, 12])
            {
                painter.Picture.DrawSigns(Flower, (RoomPlan.Width / 2) + left, RoomPlan.Height - RoomPlan.BelowTable - top, 1, 1, colors);
            }
        }

        for (int dot = 0; dot < 23; dot++)
        {
            painter.Fill(x - halfWidth + 6 + (dot * 6), 64, 3, 2, dot % 3 == 0 ? Red : dot % 3 == 1 ? Yellow : Blue);
        }

        painter.Beam(x - halfWidth - 6, 70, (2 * halfWidth) + 12, 9, Timber);

        // The candle on the mantel. Its flame moves, so it is not here.
        painter.FillSolid(Shapes.Together(Shapes.Box(-7f, -3f, 14f, 3f), Shapes.Box(-3f, -5f, 6f, 4f)), x + 66, 79f, Create(0x4a3410, 0x9a7424, 0xd8a83a, 0xffe08a));
        painter.FillSolid(Shapes.Box(-2.5f, -17f, 5f, 12f), x + 66, 79f, Plaster);
    }

    private static void DrawShelf(RoomPainter painter)
    {
        const int left = RoomPlan.ShelfLeft;
        const int width = RoomPlan.ShelfRight - RoomPlan.ShelfLeft;

        foreach (int x in (ReadOnlySpan<int>)[left + 14, left + width - 20])
        {
            painter.Block(x, RoomPlan.ShelfTop - 16, 6, 12, Timber);
        }

        painter.Beam(left, RoomPlan.ShelfTop - 6, width, 6, Clay);

        // A cloth with a painted edge hangs below the front of the shelf.
        painter.Fill(left + 24, RoomPlan.ShelfTop - 12, width - 48, 7, (right, up) =>
            up < 3 && (right / 3 + up) % 2 == 0 ? default : up == 4 ? Red : Plaster.Middle);
    }

    private static void DrawWindow(RoomPainter painter)
    {
        const int left = RoomPlan.WindowLeft;
        const int bottom = RoomPlan.WindowBottom;
        const int width = RoomPlan.WindowWidth;
        const int height = RoomPlan.WindowHeight;
        painter.Fill(left, bottom, width, height, ChooseEvening);

        // A small house with a light far away.
        painter.Fill(left + 50, bottom + 24, 12, 7, Palette.FromHex(0x2c2438));
        painter.Fill(left + 48, bottom + 31, 16, 3, Palette.FromHex(0xc7d4ee));
        painter.Fill(left + 54, bottom + 26, 3, 3, Palette.FromHex(0xffc85a));

        painter.Fill(left, bottom + (height / 2) - 1, width, 3, Timber.Dark);
        painter.Fill(left + (width / 2) - 1, bottom, 3, height, Timber.Dark);

        foreach ((int x, int y, int w, int h) in (ReadOnlySpan<(int, int, int, int)>)
                 [(left - 6, bottom - 6, 6, height + 12), (left + width, bottom - 6, 6, height + 12), (left - 6, bottom + height, width + 12, 6)])
        {
            painter.Block(x, y, w, h, Timber);
        }

        painter.Block(left - 10, bottom - 8, width + 20, 8, Timber);

        // Snow lies in the corners of the glass, and curtains hang at the sides.
        painter.Fill(left, bottom, width, 7, (right, up) =>
            up < 2 + (3f * MathF.Abs(MathF.Cos(right * MathF.PI / width))) ? Palette.FromHex(0xdfe8f8) : default);

        foreach (int side in (ReadOnlySpan<int>)[0, 1])
        {
            painter.Fill(side == 0 ? left - 8 : left + width - 6, bottom + 14, 14, height - 6, (right, up) =>
            {
                int fromWall = side == 0 ? right : 13 - right;
                int wide = 7 + (up * up / 1300);
                return fromWall > wide ? default
                    : fromWall == wide || up == 0 ? Palette.FromHex(0x4a1620)
                    : (right + (up / 16)) % 5 < 2 ? Palette.FromHex(0x75242e) : Palette.FromHex(0x96333a);
            });
        }

        painter.Fill(left - 12, bottom + height + 2, width + 24, 10, (right, up) => up == 0 ? Palette.FromHex(0x4a1620) : right % 9 < 4 ? Palette.FromHex(0x75242e) : Palette.FromHex(0x96333a));
    }

    private static Color ChooseEvening(int right, int up)
    {
        int nearHill = 14 + (int)MathF.Round(5f * MathF.Sin((right + 10) * 0.07f));
        int farHill = 27 + (int)MathF.Round(4f * MathF.Sin((right + 40) * 0.11f));

        if (up < nearHill)
        {
            return up > nearHill - 3 ? Palette.FromHex(0xc7d4ee) : Palette.FromHex(0x8fa3cc);
        }

        if (up < farHill)
        {
            return up > farHill - 2 ? Palette.FromHex(0x7f90bd) : Palette.FromHex(0x5b6c9c);
        }

        float place = (RoomPlan.WindowHeight - up) / (float)(RoomPlan.WindowHeight - 20) * (SkyColors.Length - 1);
        int index = Math.Clamp((int)place, 0, SkyColors.Length - 2);
        return SkyColors[Dither.IsAbove(place - index, right, up) ? index + 1 : index];
    }

    /// <summary>The room is warm and bright near the fire, and gets darker and colder with the way from it.</summary>
    private static void LetLightFall(PixelPicture picture)
    {
        const int levels = 9;
        Color dark = Palette.FromHex(0x1b1520);
        Color warm = Palette.FromHex(0xffa040);
        const float fireX = (RoomPlan.Width / 2) + RoomPlan.HearthX;
        const float fireY = RoomPlan.Height - RoomPlan.BelowTable - 30;

        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                float distance = MathF.Sqrt(MathF.Pow((x - fireX) / 620f, 2f) + MathF.Pow((y - fireY) / 330f, 2f));
                float place = Math.Clamp(0.12f + (0.75f * distance), 0f, 0.92f) * levels;
                int level = (int)place;
                float shade = (Dither.IsAbove(place - level, x, y) ? level + 1 : level) / (float)levels;
                Color color = Color.Blend(picture[x, y], dark, shade);
                picture[x, y] = Color.Blend(color, warm, 0.12f * (1f - shade)) with { Alpha = 1f };
            }
        }
    }
}

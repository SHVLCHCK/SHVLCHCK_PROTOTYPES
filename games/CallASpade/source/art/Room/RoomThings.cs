// 261228_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art.Room;

/// <summary>Draws what moves or changes in the room: the fire, the flame of the candle, the snow outside and one honey jar.</summary>
internal static class RoomThings
{
    private const int FlameFrames = 8;
    private const int SnowFrames = 48;

    private static readonly Color[] FireColors =
    [
        Palette.FromHex(0xa8281a), Palette.FromHex(0xe2561c), Palette.FromHex(0xf8922a), Palette.FromHex(0xffc94a), Palette.FromHex(0xfff2b0),
    ];

    public static IEnumerable<SheetWriter> CreateSheets()
    {
        yield return CreateFire();
        yield return CreateCandle();
        yield return CreateSnow();
        yield return CreateJar();
    }

    private static SheetWriter CreateFire()
    {
        const int width = RoomPlan.FireWidth;
        const int height = RoomPlan.FireHeight;
        SheetWriter sheet = new("fire", width, height, width / 2, height);
        sheet.AddAnimation("burning", [.. Enumerable.Range(0, FlameFrames).Select(frame => sheet.Add(DrawFire(width, height, frame)))], framesPerSecond: 9);
        return sheet;
    }

    /// <summary>Some tongues of fire beside each other. Each grows and leans in its own time, and all come around together.</summary>
    private static PixelPicture DrawFire(int width, int height, int frame)
    {
        PixelPicture picture = new(width, height);
        (float X, float Width, float Height, int Shift)[] tongues = [(-17f, 8f, 20f, 3), (15f, 8f, 23f, 6), (-7f, 9f, 32f, 0), (7f, 9f, 29f, 4), (0f, 8f, 38f, 2)];

        for (int layer = 0; layer < FireColors.Length; layer++)
        {
            float size = 1f - (layer * 0.2f);
            Shape[] shapes =
            [
                .. tongues.Select(tongue =>
                {
                    float time = MathF.Tau * (frame + tongue.Shift) / FlameFrames;
                    float tall = tongue.Height * size * (1f + (0.16f * MathF.Sin(time)));
                    float lean = 3f * MathF.Sin(time + 1f);
                    return Tongue((width / 2f) + tongue.X, height - 2f, tongue.Width * MathF.Sqrt(size), tall, lean);
                }),
            ];
            picture.Fill(Shapes.Together(shapes), FireColors[layer]);
        }

        // Two sparks rise and go out.
        for (int spark = 0; spark < 2; spark++)
        {
            int step = (frame + (spark * 4)) % FlameFrames;
            picture[(width / 2) - 8 + (spark * 15) + (step / 3), height - 30 - (step * 2)] = step < 6 ? FireColors[3] : default;
        }

        return picture;
    }

    /// <summary>A flame that is round below and ends in a point that leans.</summary>
    private static Shape Tongue(float x, float bottom, float halfWidth, float height, float lean)
    {
        return point =>
        {
            float up = (bottom - point.Y) / height;

            if (up is < 0f or > 1f)
            {
                return 1f;
            }

            float wide = halfWidth * MathF.Sqrt(up < 0.25f ? 0.55f + (up * 1.8f) : 1f) * (up < 0.25f ? 1f : MathF.Pow((1f - up) / 0.75f, 0.8f));
            return MathF.Abs(point.X - x - (lean * up * up)) - wide;
        };
    }

    private static SheetWriter CreateCandle()
    {
        const int width = 9;
        const int height = 14;
        SheetWriter sheet = new("candle", width, height, width / 2, height);
        sheet.AddAnimation(
            "burning",
            [
                .. Enumerable.Range(0, FlameFrames).Select(frame =>
                {
                    PixelPicture picture = new(width, height);
                    float time = MathF.Tau * frame / FlameFrames;
                    float lean = 1.4f * MathF.Sin(time);
                    float tall = 10.5f + MathF.Cos(time);
                    picture.Fill(Tongue(4.5f, height - 1f, 2.6f, tall, lean), FireColors[2]);
                    picture.Fill(Tongue(4.5f, height - 1f, 1.8f, tall * 0.75f, lean), FireColors[3]);
                    picture.Fill(Tongue(4.5f, height - 1f, 1f, tall * 0.5f, lean), FireColors[4]);
                    picture[4, height - 1] = Palette.Night;
                    return sheet.Add(picture);
                }),
            ],
            framesPerSecond: 7);
        return sheet;
    }

    /// <summary>Snow that falls slowly behind the glass. Every flake has come around when the movement begins again.</summary>
    private static SheetWriter CreateSnow()
    {
        const int width = RoomPlan.WindowWidth;
        const int height = RoomPlan.WindowHeight;
        SheetWriter sheet = new("snow", width, height, 0, height);
        sheet.AddAnimation("falling", [.. Enumerable.Range(0, SnowFrames).Select(frame => sheet.Add(DrawSnow(width, height, frame)))], framesPerSecond: 10);
        return sheet;
    }

    private static PixelPicture DrawSnow(int width, int height, int frame)
    {
        const int flakes = 34;
        PixelPicture picture = new(width, height);

        for (int flake = 0; flake < flakes; flake++)
        {
            bool isNear = flake % 3 == 0;
            int rounds = isNear ? 2 : 1;
            float share = (((flake * 0.618f) + ((float)frame * rounds / SnowFrames)) % 1f) * height;
            float sway = 2.4f * MathF.Sin(MathF.Tau * ((float)frame / SnowFrames) + flake);
            int x = (int)((flake * 37 % (width - 22)) + 11 + sway);
            Color color = isNear ? Palette.FromHex(0xf4f8ff) : Palette.FromHex(0xa8b8dc);
            Draw(x, (int)share);

            if (isNear)
            {
                Draw(x + 1, (int)share);
            }

            void Draw(int column, int row)
            {
                // The bars of the window are in front of the snow.
                bool isBar = Math.Abs(column - (width / 2)) <= 1 || Math.Abs(row - (height / 2)) <= 2;

                if (!isBar && row < height - 6)
                {
                    picture[column, row] = color;
                }
            }
        }

        return picture;
    }

    private static SheetWriter CreateJar()
    {
        const int width = 18;
        const int height = 27;
        SheetWriter sheet = new("jar", width, height, width / 2, height - 1);
        PixelPicture picture = new(width, height);
        Shape glass = Shapes.Box(2f, 7f, 14f, 19f, 3.5f);
        Shape cloth = Shapes.Together(Shapes.Box(3f, 1f, 12f, 5f, 2f), Shapes.Polygon(new(3f, 5f), new(15f, 5f), new(17f, 9f), new(1f, 9f)));
        picture.Fill(Shapes.Grow(Shapes.Together(glass, cloth), 1f), Palette.FromHex(0x4a2a10));
        picture.FillSolid(glass, new Ramp(default, Palette.FromHex(0xc77a14), Palette.FromHex(0xf0a724), Palette.FromHex(0xffd566), default), edge: 2.2f);
        picture.Fill(Shapes.Box(4f, 14f, 10f, 7f), Palette.FromHex(0xf6eedb));
        picture.Fill(Shapes.Ellipse(9f, 17.5f, 2.2f, 2.2f), Palette.FromHex(0xe08a1a));
        picture.FillSolid(cloth, Palette.CreateRamp(Palette.FromHex(0xb93a38)));
        picture.Fill(Shapes.Box(3f, 6f, 12f, 1f), Palette.FromHex(0xf6eedb));
        sheet.AddAnimation("standing", [sheet.Add(picture)], framesPerSecond: 1);
        return sheet;
    }
}

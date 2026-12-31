// 261228_code
// 261228_documentation
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art.Places;

/// <summary>What is seen through the window of the room and through the door of the den: the evening over the hills. It is small, because only a part of it shows.</summary>
internal static class OutsideArt
{
    private const int Width = 320;
    private const int Height = 540;

    /// <summary>The sky outside is dark, so that the same light can fall on it as on the room.</summary>
    private static readonly Ramp Evening = Ramp.FromHex(0x1b2650, 0x2a3c70, 0x43588f, 0x7a7cab, 0xb79cb2);
    private static readonly Ramp EveningHill = Ramp.FromHex(0x141d2c, 0x1f2f3c, 0x2b414a, 0x3c5656, 0x506c64);

    public static PixelPicture Draw()
    {
        PlacePainter painter = new(Width, Height);
        painter.PaintAll((x, y) => PlacePainter.ChooseTone(Evening, 1f - ((y - 222) / 110f), x, y));
        painter.PaintAll((x, y) => y < FindFar(x) ? PlacePainter.ChooseTone(EveningHill, 0.72f, x, y) : default);
        painter.PaintAll((x, y) => y < FindNear(x) ? PlacePainter.ChooseTone(EveningHill, 0.3f + (0.3f * painter.FindSpots(x, y, 16, 101)), x, y) : default);

        for (int tree = 0; tree < 9; tree++)
        {
            int x = -150 + (tree * 37);
            Plants.PaintTree(painter, x, (int)FindNear(x) - 4, 6 + (tree % 3 * 2), EveningHill, null, 102 + tree);
        }

        return painter.Picture;
    }

    /// <summary>The same hills under snow.</summary>
    public static PixelPicture DrawSnow()
    {
        PlacePainter painter = new(Width, 270);
        painter.PaintAll((x, y) =>
        {
            float near = FindNear(x);
            return y < near ? PlacePainter.ChooseTone(PlaceColors.Snow, 0.62f + ((y - near) / 60f), x, y)
                : y < FindFar(x) ? PlacePainter.ChooseTone(PlaceColors.Snow, 0.22f, x, y)
                : default;
        });

        for (int tree = 0; tree < 9; tree++)
        {
            int x = -150 + (tree * 37);
            Plants.PaintTree(painter, x, (int)FindNear(x) - 4, 6 + (tree % 3 * 2), EveningHill, PlaceColors.Snow, 102 + tree);
        }

        return painter.Picture;
    }

    private static float FindNear(int x)
    {
        return 226f + (8f * MathF.Sin((x * MathF.Tau / Width) + 1f)) + (3f * MathF.Sin(x * 3f * MathF.Tau / Width));
    }

    private static float FindFar(int x)
    {
        return 242f + (8f * MathF.Sin((x * 2f * MathF.Tau / Width) + 2.5f));
    }
}

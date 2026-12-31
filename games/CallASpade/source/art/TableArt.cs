// 261228_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art;

/// <summary>
/// Draws what the table is made of: boards, the earth around a hole, and the frame of the tray. One unit of the table is 40 pixels, so a
/// pixel is about as large as one of a card. <c>look.json</c> says where each part is.
/// </summary>
internal static class TableArt
{
    private const int Width = 256;
    private const int BoardHeight = 52;
    private const int BoardCount = 4;
    private const int EarthSize = 84;
    private const int FrameHeight = 8;

    private static readonly Color[] BoardColors =
    [
        Palette.FromHex(0x9a6a42), Palette.FromHex(0x8d5e39), Palette.FromHex(0xa2724a), Palette.FromHex(0x92633d),
    ];

    public static Image Draw()
    {
        PixelPicture picture = new(Width, (BoardCount * BoardHeight) + EarthSize);
        picture.Fill((_, _) => BoardColors[0]);

        for (int board = 0; board < BoardCount; board++)
        {
            DrawBoard(picture, board);
        }

        DrawEarth(picture, left: 0, top: BoardCount * BoardHeight);
        DrawFrame(picture, left: EarthSize, top: BoardCount * BoardHeight);
        Image image = new(picture.Width, picture.Height);
        picture.CopyTo(image, 0, 0);
        return image;
    }

    /// <summary>A board has long lines that bend around a few knots. It is calm, because numbers lie on it.</summary>
    private static void DrawBoard(PixelPicture picture, int board)
    {
        Color middle = BoardColors[board];
        Color line = Color.Blend(middle, Palette.Night, 0.17f);
        Color light = Color.Blend(middle, Palette.Paper, 0.12f);
        Color gap = Color.Blend(middle, Palette.Night, 0.55f);
        float knotX = 60f + (board * 47f % 150f);
        float knotY = 16f + (board * 13f % 22f);

        for (int y = 0; y < BoardHeight; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                float wayX = (x - knotX) / 26f;
                float wayY = (y - knotY) / 9f;
                float bend = 5f * MathF.Exp(-((wayX * wayX) + (wayY * wayY))) * MathF.Sign(wayY);
                float grain = y - bend + (1.6f * MathF.Sin((x * 0.021f) + (board * 2f))) + (0.8f * MathF.Sin((x * 0.063f) + y));
                int row = (int)MathF.Floor(grain);
                bool isLine = (row + (board * 3)) % 7 == 0 && ((x / 19) + row) % 5 != 0;
                bool isLight = (row + (board * 3)) % 7 == 3 && ((x / 23) + row) % 3 == 0;
                bool isEdge = y == BoardHeight - 1 || x == Width - 1;
                picture[x, (board * BoardHeight) + y] = isEdge ? gap : y == 0 || x == 0 ? light : isLine ? line : isLight ? light : middle;
            }
        }
    }

    /// <summary>Earth with small stones and a few roots.</summary>
    private static void DrawEarth(PixelPicture picture, int left, int top)
    {
        Color middle = Palette.FromHex(0x8a6243);
        Color dark = Palette.FromHex(0x6c4a33);
        Color light = Palette.FromHex(0xa87c56);

        for (int y = 0; y < EarthSize; y++)
        {
            for (int x = 0; x < EarthSize; x++)
            {
                int grain = ((x * 73) ^ (y * 151) ^ (x * y * 7)) % 41;
                picture[left + x, top + y] = grain is 0 or 1 or 2 or 3 ? dark : grain is 7 or 8 or 9 ? light : middle;
            }
        }

        (int X, int Y, int Radius)[] stones = [(9, 10, 3), (73, 8, 2), (76, 72, 4), (7, 70, 2), (12, 77, 3), (68, 78, 2)];

        foreach ((int x, int y, int radius) in stones)
        {
            Shape stone = Shapes.Ellipse(left + x, top + y, radius + 0.5f, radius * 0.8f);
            picture.Fill(Shapes.Grow(stone, 1f), Palette.FromHex(0x4c3427));
            picture.FillSolid(stone, Palette.CreateRamp(Palette.FromHex(0x9a948c)));
        }
    }

    private static void DrawFrame(PixelPicture picture, int left, int top)
    {
        Color middle = Palette.FromHex(0x6b432a);

        for (int y = 0; y < EarthSize; y++)
        {
            for (int x = left; x < Width; x++)
            {
                int row = y % FrameHeight;
                picture[x, top + y] = row == 0 ? Palette.FromHex(0x8c5c3b)
                    : row == FrameHeight - 1 ? Palette.FromHex(0x4e2f1e)
                    : row == 3 && x / 13 % 3 != 0 ? Palette.FromHex(0x5b3823) : middle;
            }
        }
    }
}

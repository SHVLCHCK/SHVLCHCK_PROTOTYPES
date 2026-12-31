// 261228_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art;

/// <summary>Draws the numbers and signs that lie on the table. The numbers are white, because the game gives them their color.</summary>
internal static class SignArt
{
    public const int Size = 96;
    private const int Columns = 10;
    private const int Rows = 2;

    /// <summary>A sign with a picture has squares of 3 by 3 pixels.</summary>
    private const int IconPixelSize = 3;
    private const int IconPixels = Size / IconPixelSize;

    /// <summary>A square of a number. It is a little higher than wide, so that two numbers fit beside each other.</summary>
    private const int SquareWidth = 6;
    private const int SquareHeight = 8;

    private static readonly string[] Slash =
    [
        "......##", "......##", ".....##.", ".....##.", "....##..", "....##..", "...##...", "...##...", "..##....", "..##....",
    ];

    public static Image Draw()
    {
        Image image = new(Columns * Size, Rows * Size);
        MakeClearWhite(image);

        for (int number = 0; number < Columns; number++)
        {
            DrawWhite(image, Numerals.Get(number), number, row: 0);
        }

        DrawWhite(image, Slash, column: 0, row: 1);
        Icon[] icons = [Icon.Shovel, Icon.Pick, Icon.Hoe, Icon.Bees];

        for (int index = 0; index < icons.Length; index++)
        {
            PixelPicture sign = new(IconPixels, IconPixels);
            icons[index].Draw(sign, IconPixels / 2f, IconPixels / 2f, IconPixels - 4f);
            sign.CopyTo(image, (index + 1) * Size, Size, IconPixelSize);
        }

        return image;
    }

    private static void DrawWhite(Image image, string[] rows, int column, int row)
    {
        PixelPicture sign = new(Size, Size);
        int left = (Size - (rows[0].Length * SquareWidth)) / 2;
        int top = (Size - (rows.Length * SquareHeight)) / 2;
        sign.DrawSigns(rows, left, top, SquareWidth, SquareHeight, new Dictionary<char, Color> { ['#'] = Color.White });
        sign.CopyTo(image, column * Size, row * Size);
    }

    /// <summary>Without this, the edges of the white numbers would mix with black when they are drawn smaller.</summary>
    private static void MakeClearWhite(Image image)
    {
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                image.SetPixel(x, y, Color.White with { Alpha = 0f });
            }
        }
    }
}

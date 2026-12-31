// 261228_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art;

/// <summary>What all cards share: their size, the edge of paper, a line in one color, and the large number.</summary>
internal static class CardFrame
{
    /// <summary>The size of a card in pixels of the art.</summary>
    public const int Width = 56;
    public const int Height = 77;

    /// <summary>
    /// The edge of paper. It has the same color on every card, because the smaller copies of the picture mix the edges of neighbors.
    /// </summary>
    private const int PaperWidth = 3;
    private const int BandWidth = 2;

    /// <summary>Each square of a number is this many pixels wide and high.</summary>
    private const int NumberSquare = 3;

    private const int NumberTop = 9;

    /// <summary>Draws the edge over the picture of a card.</summary>
    /// <param name="card">The card.</param>
    /// <param name="band">The color of the line inside the paper.</param>
    public static void Draw(PixelPicture card, Color band)
    {
        Ramp ramp = Palette.CreateRamp(band);

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                int border = Math.Min(Math.Min(x, Width - 1 - x), Math.Min(y, Height - 1 - y));

                if (border <= PaperWidth + BandWidth)
                {
                    card[x, y] = border < PaperWidth ? Palette.Paper
                        : border == PaperWidth + BandWidth ? Palette.Night
                        : border == PaperWidth ? ramp.Middle
                        : ramp.Light;
                }
            }
        }
    }

    /// <summary>Draws a number with a light body and a dark line around it, so that it can be read on every ground.</summary>
    public static void DrawNumber(PixelPicture card, int number)
    {
        const int left = (Width - (Numerals.Columns * NumberSquare)) / 2;
        string[] rows = Numerals.Get(number);
        Dictionary<char, Color> dark = new() { ['#'] = Palette.Night };
        Dictionary<char, Color> light = new() { ['#'] = Palette.Paper };

        for (int y = -2; y <= 2; y++)
        {
            for (int x = -2; x <= 2; x++)
            {
                card.DrawSigns(rows, left + x, NumberTop + y, NumberSquare, NumberSquare, dark);
            }
        }

        card.DrawSigns(rows, left, NumberTop, NumberSquare, NumberSquare, light);
    }
}

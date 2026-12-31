// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Art;

/// <summary>Mixes two colors with a pattern of 4 by 4 pixels, so that few colors look like many.</summary>
internal static class Dither
{
    private static readonly int[] Limits = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

    /// <summary>Says whether a pixel gets the second color.</summary>
    /// <param name="share">How much of the second color there is, from 0 to 1.</param>
    /// <param name="x">The place of the pixel.</param>
    /// <param name="y">The place of the pixel.</param>
    public static bool IsAbove(float share, int x, int y)
    {
        return share > (Limits[((y & 3) * 4) + (x & 3)] + 0.5f) / 16f;
    }
}

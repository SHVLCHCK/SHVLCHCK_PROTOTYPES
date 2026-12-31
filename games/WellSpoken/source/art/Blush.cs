// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>Draws warm cheeks as a pattern of single pixels.</summary>
internal static class Blush
{
    private static readonly Color Warm = VillageColors.FromHex(0xe08a74);

    public static void Draw(PortraitPainter painter, Turn turn, Vector3 place, float size)
    {
        Vector2 middle = turn.Place(place.X, place.Y, place.Z);
        int half = (int)MathF.Round(size * turn.FindWidth(place.X, place.Z));

        for (int up = -2; up <= 2; up++)
        {
            for (int right = -half; right <= half; right++)
            {
                bool isRound = new Vector2((float)right / Math.Max(1, half), up / 2.6f).Length() < 1f;

                if (isRound && ((right + up) & 1) == 0)
                {
                    painter.DrawPixel(middle.X, middle.Y, right, up, Warm);
                }
            }
        }
    }
}

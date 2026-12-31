// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>What the brows of somebody are like, and how they are drawn.</summary>
internal sealed record BrowLook
{
    public required float X { get; init; }

    public required float Y { get; init; }

    public required float Z { get; init; }

    public float HalfWidth { get; init; } = 8f;

    /// <summary>How thick a brow is at its inner end.</summary>
    public float Thickness { get; init; } = 3f;

    /// <summary>How much higher the middle of a brow is than its ends.</summary>
    public float Bow { get; init; } = 2f;

    public required Ramp Colors { get; init; }

    /// <summary>Draws both brows.</summary>
    /// <param name="painter">Where to draw.</param>
    /// <param name="turn">How the head is turned.</param>
    /// <param name="tilt">Above 0 the inner ends go up, as when somebody worries, and below 0 down, as when somebody is angry. In pixels.</param>
    public void Draw(PortraitPainter painter, in Turn turn, float tilt)
    {
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            float width = turn.FindWidth(side * X, Z);

            if (width <= 0.15f)
            {
                continue;
            }

            Vector2 middle = turn.Place(side * X, Y, Z);
            int half = Math.Max(2, (int)MathF.Round(HalfWidth * width));

            for (int right = -half; right <= half; right++)
            {
                float outward = side * right / (float)half;
                int top = (int)MathF.Round((Bow * (1f - (outward * outward))) - (tilt * outward));
                int rows = Math.Max(1, (int)MathF.Round(Thickness * (outward < -0.85f ? 0.6f : 1f - (0.65f * MathF.Max(0f, outward)))));

                for (int row = 0; row < rows; row++)
                {
                    painter.DrawPixel(middle.X, middle.Y, right, top - row, row == 0 && rows > 1 ? Colors.Middle : Colors.Dark);
                }
            }
        }
    }
}

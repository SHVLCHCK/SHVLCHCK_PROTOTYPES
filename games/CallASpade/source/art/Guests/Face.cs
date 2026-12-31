// 261228_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art.Guests;

/// <summary>Draws eyes, brows, cheeks and a mouth on a head.</summary>
internal sealed record Face
{
    private static readonly Color White = Palette.FromHex(0xfffaf0);
    private static readonly Color MouthInside = Palette.FromHex(0x5a1a22);
    private static readonly Color Tongue = Palette.FromHex(0xc8545a);
    private static readonly Color Red = Palette.FromHex(0xe0605a);

    /// <summary>The middle between the eyes.</summary>
    public float EyeY { get; init; } = 68f;

    /// <summary>How far each eye is from the middle of the face.</summary>
    public float EyeX { get; init; } = 6.5f;

    /// <summary>Half of the width of an eye in pixels, without its middle.</summary>
    public int EyeWidth { get; init; } = 2;

    /// <summary>Half of the height of an eye that is open.</summary>
    public float EyeHeight { get; init; } = 3f;

    public Color EyeWhite { get; init; } = White;

    public Color Iris { get; init; } = Palette.FromHex(0x4a2c1c);

    /// <summary>The line of a closed eye.</summary>
    public Color LidLine { get; init; } = Palette.FromHex(0x4a2219);

    public Color Brow { get; init; } = Palette.FromHex(0x48291b);

    /// <summary>How far the brows are above the eyes.</summary>
    public float BrowHeight { get; init; } = 6f;

    /// <summary>Half of the width of a brow.</summary>
    public int BrowWidth { get; init; } = 3;

    public int BrowThickness { get; init; } = 2;

    /// <summary>Whether the outer corners of the eyes have lashes.</summary>
    public bool HasLashes { get; init; }

    public float MouthY { get; init; } = 55f;

    /// <summary>Half of the width of the mouth.</summary>
    public float MouthWidth { get; init; } = 5f;

    public Color MouthLine { get; init; } = Palette.FromHex(0x6e3527);

    /// <summary>The color of the cheeks, or null for a face that cannot blush.</summary>
    public Color? Cheek { get; init; } = Palette.FromHex(0xe3a583);

    public void Draw(PortraitPainter painter, in Expression expression)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            DrawCheek(painter, expression, side);
            DrawEye(painter, expression, side);
            DrawBrow(painter, expression, side);
        }

        DrawMouth(painter, expression);
    }

    private void DrawCheek(PortraitPainter painter, in Expression expression, int side)
    {
        if (Cheek is not Color skin || expression.Blush <= 0.05f)
        {
            return;
        }

        Color color = Color.Blend(skin, Red, 0.5f * expression.Blush);

        for (int y = -1; y <= 1; y++)
        {
            for (int x = -2; x <= 2; x++)
            {
                if (Math.Abs(x) + Math.Abs(y) < 3)
                {
                    painter.DrawPixel(side * (EyeX + 3.5f), EyeY - 6.5f, x, y, color);
                }
            }
        }
    }

    private void DrawEye(PortraitPainter painter, in Expression expression, int side)
    {
        float x = side * EyeX;
        int height = (int)MathF.Round(EyeHeight * expression.Lids);

        if (height < 1)
        {
            // Smiling eyes are a bow that goes up in the middle, and sleeping ones a bow that goes down.
            int bend = expression.EyeSmile > 0.5f ? 1 : -1;

            for (int right = -EyeWidth - 1; right <= EyeWidth + 1; right++)
            {
                int up = Math.Abs(right) <= EyeWidth - 1 ? bend : Math.Abs(right) == EyeWidth ? 0 : -bend;
                painter.DrawPixel(x, EyeY, right, up, LidLine);
                painter.DrawPixel(x, EyeY, right, up - 1, LidLine);
            }

            return;
        }

        if (HasLashes)
        {
            painter.DrawPixel(x, EyeY, side * (EyeWidth + 1), height, LidLine);
            painter.DrawPixel(x, EyeY, side * (EyeWidth + 1), height - 1, LidLine);
        }

        int lookX = (int)MathF.Round(expression.LookX);
        int lookY = (int)MathF.Round(expression.LookY);

        for (int up = -height; up <= height; up++)
        {
            for (int right = -EyeWidth; right <= EyeWidth; right++)
            {
                bool isCorner = Math.Abs(up) == height && Math.Abs(right) == EyeWidth;

                if (isCorner)
                {
                    continue;
                }

                bool isIris = Math.Abs(right - lookX) <= 1 && Math.Abs(up - lookY) <= 1;
                bool isShine = right - lookX == -1 && up - lookY == 1;
                painter.DrawPixel(x, EyeY, right, up, up == height ? LidLine : isShine && isIris ? White : isIris ? Iris : EyeWhite);
            }
        }
    }

    private void DrawBrow(PortraitPainter painter, in Expression expression, int side)
    {
        for (int right = -BrowWidth; right <= BrowWidth; right++)
        {
            // Toward the middle of the face is inward.
            float inward = -side * right / (float)BrowWidth;
            float round = Math.Abs(right) == BrowWidth ? -1f : 0f;
            int up = (int)MathF.Round(BrowHeight + expression.BrowLift + (expression.BrowTilt * inward) + round);

            for (int row = 0; row < BrowThickness; row++)
            {
                painter.DrawPixel(side * (EyeX + 0.5f), EyeY, right, up - row, Brow);
            }
        }
    }

    private void DrawMouth(PortraitPainter painter, in Expression expression)
    {
        int half = Math.Max(1, (int)MathF.Round(MouthWidth * expression.MouthWidth));
        float open = expression.MouthOpen * 8f;

        for (int right = -half; right <= half; right++)
        {
            float outward = (float)right / half;
            float bow = expression.MouthCurve * 3f * ((outward * outward) - 0.4f);
            int top = (int)MathF.Round(bow);
            int bottom = (int)MathF.Round(bow - (open * MathF.Sqrt(MathF.Max(0f, 1f - (outward * outward * 0.9f)))));

            for (int up = bottom; up <= top; up++)
            {
                bool isEdge = up == top || up == bottom || Math.Abs(right) == half;
                Color inside = up >= top - 1 && open > 3f && expression.MouthCurve > 0f ? White : up <= bottom + 2 ? Tongue : MouthInside;
                painter.DrawPixel(0f, MouthY, right, up, isEdge ? MouthLine : inside);
            }
        }
    }
}

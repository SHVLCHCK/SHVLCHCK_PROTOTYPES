// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>What the mouth of somebody is like, and how it is drawn.</summary>
internal sealed record MouthLook
{
    private static readonly Color Inside = VillageColors.FromHex(0x4a141d);
    private static readonly Color Tongue = VillageColors.FromHex(0xc05058);
    private static readonly Color Teeth = VillageColors.FromHex(0xf6efe2);

    public required float Y { get; init; }

    public required float Z { get; init; }

    public float HalfWidth { get; init; } = 8f;

    /// <summary>How far the lower lip goes down when the mouth is wide open.</summary>
    public float Drop { get; init; } = 11f;

    public required Color Line { get; init; }

    /// <summary>The color of the lips, or null for lips that are only a line.</summary>
    public Color? Lips { get; init; }

    /// <summary>The soft shadow below the lower lip.</summary>
    public Color? Shadow { get; init; }

    /// <summary>Draws the mouth.</summary>
    /// <param name="painter">Where to draw.</param>
    /// <param name="turn">How the head is turned.</param>
    /// <param name="curve">1 is a smile and -1 the opposite.</param>
    /// <param name="open">How open it is, from 0 to 1.</param>
    /// <param name="width">How wide it is, where 1 is usual. A round "o" is narrow.</param>
    public void Draw(PortraitPainter painter, in Turn turn, float curve, float open, float width)
    {
        Vector2 middle = turn.Place(0f, Y, Z);
        int half = Math.Max(2, (int)MathF.Round(HalfWidth * width * turn.FindWidth(0f, Z)));
        float depth = open * Drop;

        for (int right = -half; right <= half; right++)
        {
            float outward = (float)right / half;
            float bow = curve * 3.4f * ((outward * outward) - 0.35f);
            int top = (int)MathF.Round(bow + (open * 1.5f * (1f - (outward * outward))));
            int bottom = (int)MathF.Round(bow - (depth * MathF.Sqrt(MathF.Max(0f, 1f - (outward * outward)))));

            for (int up = bottom; up <= top; up++)
            {
                painter.DrawPixel(middle.X, middle.Y, right, up, ChooseColor(up, top, bottom, depth, curve));
            }

            DrawLips(painter, middle, right, outward, top, bottom);
        }

        // The corners go up or down a little beyond the mouth.
        if (MathF.Abs(curve) > 0.6f)
        {
            int corner = (int)MathF.Round(curve * 3.4f * 0.65f) + Math.Sign(curve);
            painter.DrawPixel(middle.X, middle.Y, -half - 1, corner, Line);
            painter.DrawPixel(middle.X, middle.Y, half + 1, corner, Line);
        }
    }

    private Color ChooseColor(int up, int top, int bottom, float depth, float curve)
    {
        bool isEdge = up == top || up == bottom;
        bool isTooth = up >= top - (depth > 6f ? 2 : 1) && depth > 2.5f && curve > -0.5f;
        return isEdge ? Line : isTooth ? Teeth : up <= bottom + (depth * 0.35f) ? Tongue : Inside;
    }

    private void DrawLips(PortraitPainter painter, Vector2 middle, int right, float outward, int top, int bottom)
    {
        if (Lips is Color lips && MathF.Abs(outward) < 0.8f)
        {
            painter.DrawPixel(middle.X, middle.Y, right, bottom - 1, lips);

            if (MathF.Abs(outward) is > 0.12f and < 0.6f)
            {
                painter.DrawPixel(middle.X, middle.Y, right, top + 1, lips);
            }
        }

        if (Shadow is Color shadow && MathF.Abs(outward) < 0.45f)
        {
            painter.DrawPixel(middle.X, middle.Y, right, bottom - (Lips is null ? 2 : 3), shadow);
        }
    }
}

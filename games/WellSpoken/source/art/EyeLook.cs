// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>What the eyes of somebody are like, and how they are drawn.</summary>
internal sealed record EyeLook
{
    private static readonly Color White = VillageColors.FromHex(0xfbf4ea);
    private static readonly Color Shine = VillageColors.FromHex(0xffffff);

    /// <summary>How far each eye is from the middle of the face.</summary>
    public required float X { get; init; }

    public required float Y { get; init; }

    /// <summary>How far they are in front of the middle of the head.</summary>
    public required float Z { get; init; }

    /// <summary>Half of the width of an eye.</summary>
    public float HalfWidth { get; init; } = 7f;

    /// <summary>How far the upper lid is above the middle when the eye is open as usual, and the lower one below it.</summary>
    public float Above { get; init; } = 5f;

    public float Below { get; init; } = 3.4f;

    /// <summary>How much higher the outer corner is than the inner one.</summary>
    public float OuterLift { get; init; } = 1f;

    public float IrisRadius { get; init; } = 3.6f;

    public Color EyeWhite { get; init; } = White;

    /// <summary>The white right below the lid, which throws a shadow.</summary>
    public Color EyeShade { get; init; } = VillageColors.FromHex(0xcbb8ae);

    public Color Iris { get; init; } = VillageColors.FromHex(0x7a4a2a);

    public Color IrisLight { get; init; } = VillageColors.FromHex(0xa86e3e);

    public Color Pupil { get; init; } = VillageColors.FromHex(0x1c1014);

    /// <summary>The line of the upper lid and the lashes.</summary>
    public Color LidLine { get; init; } = VillageColors.FromHex(0x341a16);

    /// <summary>The soft line below the eye and the fold above it.</summary>
    public required Color Fold { get; init; }

    public bool HasLashes { get; init; }

    /// <summary>Draws both eyes.</summary>
    /// <param name="painter">Where to draw.</param>
    /// <param name="turn">How the head is turned.</param>
    /// <param name="lids">How open the eyes are. 1 is as usual, and more is wide open.</param>
    /// <param name="smile">How far the lower lids are up, from 0 to 1. Closed eyes bend up with it.</param>
    /// <param name="look">Where the eyes look, from -1 to 1. Above 0 is right and up.</param>
    public void Draw(PortraitPainter painter, in Turn turn, float lids, float smile, Vector2 look)
    {
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            float width = turn.FindWidth(side * X, Z);

            if (width > 0.2f)
            {
                DrawEye(painter, turn.Place(side * X, Y, Z), side, width, lids, smile, look);
            }
        }
    }

    private void DrawEye(PortraitPainter painter, Vector2 middle, int side, float width, float lids, float smile, Vector2 look)
    {
        int half = Math.Max(2, (int)MathF.Round(HalfWidth * width));
        Vector2 iris = new(look.X * (HalfWidth - 2.6f) * width, (look.Y * 1.8f) + 0.4f);

        for (int right = -half; right <= half; right++)
        {
            float outward = side * right / (float)half;
            float round = MathF.Pow(MathF.Max(0f, 1f - (outward * outward)), 0.62f);
            float lift = outward * OuterLift;
            float bottom = lift + (round * float.Lerp(-Below, Above * 0.45f, smile));
            float top = float.Lerp(bottom, lift + (round * Above * MathF.Max(1f, lids)), MathF.Min(1f, lids));
            int lower = (int)MathF.Round(bottom);
            int upper = Math.Max(lower, (int)MathF.Round(top));

            for (int up = lower + 1; up < upper; up++)
            {
                painter.DrawPixel(middle.X, middle.Y, right, up, ChooseColor(new Vector2(right - iris.X, up - iris.Y), width, up == upper - 1));
            }

            DrawLids(painter, middle, right, outward, lower, upper, lids);
        }
    }

    private Color ChooseColor(Vector2 fromIris, float width, bool isBelowLid)
    {
        float distance = new Vector2(fromIris.X / MathF.Max(0.6f, width), fromIris.Y).Length();

        // One small light on the upper left makes an eye alive.
        bool isShine = fromIris.X is >= -2f and < -0.4f && fromIris.Y is > 0.4f and <= 2.2f;

        return distance > IrisRadius ? (isBelowLid ? EyeShade : EyeWhite)
            : isShine ? Shine
            : distance > IrisRadius - 0.9f || isBelowLid ? Pupil
            : distance < IrisRadius * 0.48f ? Pupil
            : fromIris.Y < 0f ? IrisLight
            : Iris;
    }

    private void DrawLids(PortraitPainter painter, Vector2 middle, int right, float outward, int lower, int upper, float lids)
    {
        bool isOpen = upper - lower > 1;

        if (isOpen && MathF.Abs(outward) < 0.75f)
        {
            painter.DrawPixel(middle.X, middle.Y, right, lower, Fold);
        }

        // The lid is thicker toward the outside.
        painter.DrawPixel(middle.X, middle.Y, right, upper, LidLine);

        if (outward > -0.3f && MathF.Abs(outward) < 0.95f)
        {
            painter.DrawPixel(middle.X, middle.Y, right, upper + (isOpen ? 1 : 0), LidLine);
        }

        if (HasLashes && outward > 0.8f)
        {
            painter.DrawPixel(middle.X, middle.Y, right + Math.Sign(right), upper + (isOpen ? 1 : 0), LidLine);
        }

        if (lids > 0.35f && MathF.Abs(outward) < 0.7f)
        {
            painter.DrawPixel(middle.X, middle.Y, right, upper + 3, Fold);
        }
    }
}

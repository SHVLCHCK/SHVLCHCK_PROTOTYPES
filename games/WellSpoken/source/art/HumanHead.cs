// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>The bare head of a human, without hair and without what moves in the face. All sizes are in pixels.</summary>
internal sealed record HumanHead
{
    /// <summary>The height of the middle of the skull.</summary>
    public required float Y { get; init; }

    public required Ramp Skin { get; init; }

    /// <summary>Half of the width of the skull, of the cheeks and of the chin.</summary>
    public float Width { get; init; } = 26f;

    public float CheekWidth { get; init; } = 20.5f;

    public float ChinWidth { get; init; } = 8.5f;

    /// <summary>How far the chin is below the middle of the skull.</summary>
    public float ChinDepth { get; init; } = 33f;

    public float EarSize { get; init; } = 1f;

    /// <summary>The size of a round nose, or 0 for a narrow one that is only a line and a light.</summary>
    public float NoseRadius { get; init; }

    public void Draw(PortraitPainter painter, Turn turn)
    {
        DrawEars(painter, turn, isInFront: false);
        painter.Draw(
            Skin,
            7f,
            turn.Ball(0f, Y, 0f, Width, 25f, 25f),
            turn.Ball(0f, Y - (ChinDepth * 0.55f), 3f, CheekWidth, 17f, 21f),
            turn.Ball(0f, Y - ChinDepth, 11f, ChinWidth, 7f, 9f));
        painter.Shade(Skin, 2f, turn.Ball(0f, Y - ChinDepth - 7.5f, 9f, ChinWidth + 5.5f, 4f, 12f));
        DrawNose(painter, turn);
    }

    /// <summary>The ear toward the viewer lies on the hair, and the other one is behind the face. So hair is drawn between the two calls.</summary>
    public void DrawEars(PortraitPainter painter, Turn turn, bool isInFront)
    {
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            float x = side * (Width + 1f);

            if (turn.FindDepth(x, -3f) > -5f == isInFront)
            {
                painter.Draw(Skin, 0f, turn.Ball(x, Y - 11f, -3f, 3.6f * EarSize, 6.4f * EarSize, 5f * EarSize));
                painter.Shade(Skin, 0f, turn.Ball(x, Y - 12f, -2f, 1.8f * EarSize, 3.6f * EarSize, 2f * EarSize));
            }
        }
    }

    /// <summary>Draws the neck and the shadow of the chin on it.</summary>
    public void DrawNeck(PortraitPainter painter, Turn turn, float lowerEnd, float radius, params SoftShape[] breast)
    {
        painter.Draw(Skin, 3f, [turn.Stick(new(0f, lowerEnd, 0f), new(0f, Y - 28f, 0f), radius + 1.5f, radius), .. breast]);
        painter.Shade(Skin, 2f, turn.Ball(1f, Y - ChinDepth - 2f, 6f, radius + 7.5f, 12f, 14f));
    }

    private void DrawNose(PortraitPainter painter, Turn turn)
    {
        Vector2 tip = turn.Place(0f, Y - 19f, 30f);

        if (NoseRadius > 0f)
        {
            painter.Draw(
                Skin with { Line = Skin.Dark }, 2f, turn.Ball(0f, Y - 18f, 27f, NoseRadius, NoseRadius * 0.9f, NoseRadius),
                turn.Stick(new(0f, Y - 8f, 22f), new(0f, Y - 16f, 26f), NoseRadius * 0.4f, NoseRadius * 0.6f));
            return;
        }

        Vector2 root = turn.Place(0f, Y - 6f, 24f);
        painter.DrawFold(Skin.Dark, new(root.X + 3f, root.Y), new(tip.X + 3f, tip.Y + 2f), new(tip.X + 2f, tip.Y - 1f), new(tip.X - 2f, tip.Y - 2f));
        painter.DrawFold(Skin.Shine, new(tip.X, tip.Y + 5f), new(tip.X, tip.Y + 1f));
    }
}

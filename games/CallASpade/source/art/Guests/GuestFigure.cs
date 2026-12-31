// 261228_code
// 261227_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.CallASpade.Art.Guests;

/// <summary>
/// One guest behind the table, from the chest up. The cards are 3D and lie in front of the guest, so the hands that hold them are a
/// picture of their own, which the game draws over the cards.
/// </summary>
internal abstract class GuestFigure
{
    /// <summary>The size of a picture. The edge of the table is at <see cref="OriginY"/>, and the middle of the guest at <see cref="OriginX"/>.</summary>
    public const int Width = 184;
    public const int Height = 132;
    public const int OriginX = Width / 2;
    public const int OriginY = Height - 6;

    /// <summary>Around this point the head leans.</summary>
    private static readonly Vector2 Neck = new(0f, 50f);

    /// <summary>The name of the files of the guest.</summary>
    public abstract string Name { get; }

    /// <summary>Draws the guest without the hands.</summary>
    public PixelPicture Draw(in Expression expression)
    {
        PixelPicture picture = new(Width, Height);
        PortraitPainter painter = new(picture, OriginX, OriginY);
        DrawChair(painter);
        painter.Place = Matrix3x2.CreateTranslation(0f, MathF.Round(expression.Shoulders));
        DrawBody(painter);
        painter.Place = Matrix3x2.CreateRotation(float.DegreesToRadians(expression.HeadTilt), Neck)
            * Matrix3x2.CreateTranslation(MathF.Round(expression.HeadX), MathF.Round(expression.HeadY + expression.Shoulders));
        DrawHead(painter, expression);
        painter.DrawOutline(Palette.Night);
        return picture;
    }

    /// <summary>Draws only the hands.</summary>
    public PixelPicture DrawHands()
    {
        PixelPicture picture = new(Width, Height);
        PortraitPainter painter = new(picture, OriginX, OriginY);
        DrawHands(painter);
        painter.DrawOutline(Palette.Night);
        return picture;
    }

    /// <summary>Gives the face of this guest for a mood. Most guests share the usual ones.</summary>
    public virtual Expression GetExpression(Mood mood)
    {
        return Moods.GetUsual(mood);
    }

    protected abstract void DrawBody(PortraitPainter painter);

    protected abstract void DrawHead(PortraitPainter painter, in Expression expression);

    /// <summary>Draws two hands whose fingers lie over the lower edge of the cards.</summary>
    protected virtual void DrawHands(PortraitPainter painter)
    {
        DrawHumanHands(painter, GuestColors.Skin, size: 1f);
    }

    protected virtual void DrawChair(PortraitPainter painter)
    {
        painter.Draw(GuestColors.Wood, 0f, [.. Both(side => Stick(side * 25f, 0f, side * 27f, 62f, 3.5f, 3f)), .. Both(side => Ball(side * 27f, 66f, 4.5f, 4.5f))]);
        painter.Draw(GuestColors.Wood, 0f, Stick(-26f, 54f, 26f, 54f, 4f, 4f));
    }

    /// <summary>Draws shoulders and arms that go down to the hands.</summary>
    protected static void DrawArms(PortraitPainter painter, Ramp sleeve, Ramp lower, float shoulder, float thickness)
    {
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.Draw(lower, 3f, Stick(side * (shoulder + 7f), 14f, side * 18f, 7f, thickness * 0.8f, thickness * 0.65f));
            painter.Draw(sleeve, 4f, Stick(side * shoulder, 36f, side * (shoulder + 7f), 14f, thickness, thickness));
        }
    }

    protected static void DrawHumanHands(PortraitPainter painter, Ramp skin, float size)
    {
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.Draw(skin, 2f, Ball(side * 17f, 6f, 6.5f * size, 5.5f * size));

            for (int finger = 0; finger < 3; finger++)
            {
                float x = side * (18f - (finger * 4.2f * size));
                painter.Draw(skin, 1f, Stick(x, 6f, x - (side * 1.5f), 13f - finger, 2.4f * size, 2.1f * size));
            }
        }
    }

    /// <summary>Draws a neck and a head without hair.</summary>
    protected static void DrawHumanHead(PortraitPainter painter, float width = 15f)
    {
        painter.Draw(GuestColors.Skin, 0f, Stick(0f, 44f, 0f, 54f, 7f, 7f));
        painter.Draw(GuestColors.Skin, 0f, Both(side => Ball(side * width, 65f, 3.6f, 5f)));
        painter.Draw(GuestColors.Skin, 8f, Ball(0f, 69f, width, 17f), Ball(0f, 58f, width * 0.76f, 10f));
    }

    protected static void DrawNose(PortraitPainter painter, float size = 1f)
    {
        painter.Draw(GuestColors.Skin with { Line = GuestColors.Skin.Dark }, 2f, Ball(0f, 62.5f, 2.9f * size, 2.6f * size));
    }
}

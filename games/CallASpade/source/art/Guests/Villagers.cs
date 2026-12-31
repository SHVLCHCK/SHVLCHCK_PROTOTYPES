// 261228_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.CallASpade.Art.Guests;

/// <summary>The baker with the red headscarf and the white apron.</summary>
internal sealed class Baker : GuestFigure
{
    private static readonly Face Face = new() { MouthWidth = 4.5f, BrowThickness = 1, BrowHeight = 6f, HasLashes = true, MouthLine = Palette.FromHex(0xa23a3c) };

    public override string Name => "baker";

    protected override void DrawBody(PortraitPainter painter)
    {
        painter.Draw(GuestColors.BlueCloth, 10f, Ball(0f, 16f, 30f, 30f), Stick(-20f, 37f, 20f, 37f, 9.5f, 9.5f));
        painter.Draw(GuestColors.WhiteCloth, 4f, Ball(0f, 14f, 19f, 24f), Stick(-13f, 32f, 13f, 32f, 3f, 3f));
        painter.Draw(GuestColors.WhiteCloth, 0f, Both(side => Stick(side * 13f, 32f, side * 16f, 46f, 2.6f, 2.6f)));
        DrawArms(painter, GuestColors.BlueCloth, GuestColors.Skin, shoulder: 29f, thickness: 9f);
    }

    protected override void DrawHead(PortraitPainter painter, in Expression expression)
    {
        // The knot of the headscarf is behind the head.
        painter.Draw(GuestColors.RedCloth, 2f, Ball(19f, 52f, 5f, 8f, 25f), Ball(16f, 57f, 4f, 4f));
        DrawHumanHead(painter);
        painter.Draw(GuestColors.BrownHair, 3f, Stick(-12f, 75f, -1f, 80f, 4f, 4f), Stick(1f, 80f, 12f, 75f, 4f, 4f));
        painter.Draw(GuestColors.BrownHair, 0f, Both(side => Stick(side * 13.5f, 74f, side * 13f, 57f, 2.6f, 1.4f)));
        painter.Draw(
            GuestColors.RedCloth, 5f, Ball(0f, 84f, 14f, 6f), Stick(-15.5f, 66f, -11f, 81f, 3f, 4.5f), Stick(15.5f, 66f, 11f, 81f, 3f, 4.5f));
        Face.Draw(painter, expression with { Blush = MathF.Max(expression.Blush, 0.5f) });
        DrawNose(painter);
    }
}

/// <summary>The beekeeper with the wide straw hat.</summary>
internal sealed class Beekeeper : GuestFigure
{
    private static readonly Face Face = new() { MouthWidth = 5f, EyeY = 67f, BrowHeight = 5f };

    public override string Name => "beekeeper";

    protected override void DrawBody(PortraitPainter painter)
    {
        painter.Draw(GuestColors.CreamCloth, 10f, Ball(0f, 16f, 27f, 30f), Stick(-19f, 37f, 19f, 37f, 9f, 9f));
        painter.Draw(GuestColors.OliveCloth, 0f, Both(side => Stick(side * 13f, 0f, side * 15f, 45f, 3f, 3f)));
        painter.Draw(GuestColors.CreamCloth, 2f, Stick(-9f, 46f, 0f, 40f, 3.4f, 3.4f), Stick(9f, 46f, 0f, 40f, 3.4f, 3.4f));
        DrawArms(painter, GuestColors.CreamCloth, GuestColors.CreamCloth, shoulder: 27f, thickness: 8.5f);
    }

    protected override void DrawHead(PortraitPainter painter, in Expression expression)
    {
        painter.Draw(GuestColors.BrownHair, 4f, Ball(0f, 66f, 17f, 16f));
        DrawHumanHead(painter, width: 14f);
        painter.Draw(GuestColors.BrownHair, 0f, Both(side => Stick(side * 13.5f, 77f, side * 13.5f, 66f, 3f, 2f)));
        Face.Draw(painter, expression);
        DrawNose(painter, size: 1.15f);

        // The hat covers the brow, and its brim is wider than the shoulders of a child.
        painter.Draw(GuestColors.Straw, 3f, Ball(0f, 79f, 33f, 5.5f));
        painter.Draw(GuestColors.Straw, 5f, Ball(0f, 87f, 16f, 11f), Ball(0f, 83f, 17f, 5f));
        painter.Draw(GuestColors.Leather, 0f, Stick(-15f, 83.5f, 15f, 83.5f, 2.4f, 2.4f));
    }
}

/// <summary>The smith with the bald head and the black beard.</summary>
internal sealed class Smith : GuestFigure
{
    private static readonly Face Face = new()
    {
        Brow = Palette.FromHex(0x1c1a22),
        BrowThickness = 3,
        BrowWidth = 4,
        EyeY = 70f,
        MouthY = 54f,
        MouthLine = Palette.FromHex(0x0f0c14),
    };

    public override string Name => "smith";

    protected override void DrawBody(PortraitPainter painter)
    {
        painter.Draw(GuestColors.RustCloth, 12f, Ball(0f, 14f, 42f, 34f), Stick(-29f, 36f, 29f, 36f, 13f, 13f));
        painter.Draw(GuestColors.LeatherApron, 5f, Ball(0f, 10f, 27f, 27f), Stick(-17f, 32f, 17f, 32f, 3.5f, 3.5f));
        painter.Draw(GuestColors.LeatherApron, 0f, Both(side => Stick(side * 17f, 32f, side * 22f, 48f, 3f, 3f)));
        DrawArms(painter, GuestColors.RustCloth, GuestColors.Skin, shoulder: 41f, thickness: 12f);
    }

    protected override void DrawHands(PortraitPainter painter)
    {
        DrawHumanHands(painter, GuestColors.Skin, size: 1.25f);
    }

    protected override void DrawHead(PortraitPainter painter, in Expression expression)
    {
        painter.Draw(GuestColors.Skin, 0f, Stick(0f, 44f, 0f, 56f, 11f, 10f));
        DrawHumanHead(painter, width: 16f);
        float jaw = expression.MouthOpen * 3f;
        painter.Draw(
            GuestColors.BlackHair, 5f, Ball(0f, 52f - jaw, 15f, 9f + (jaw / 2f)), Ball(0f, 43f - jaw, 9f, 8f), Ball(-14f, 60f, 3.5f, 9f), Ball(14f, 60f, 3.5f, 9f));
        Face.Draw(painter, expression);
        painter.Draw(GuestColors.BlackHair, 1.5f, Stick(0f, 59f, -9f, 56f, 3f, 1.8f), Stick(0f, 59f, 9f, 56f, 3f, 1.8f));
        painter.Draw(GuestColors.Skin with { Line = GuestColors.Skin.Dark }, 2f, Ball(0f, 63.5f, 4f, 3.6f));
    }
}

/// <summary>Grandmother with the white bun, the purple shawl and her spectacles. She is smaller than the others.</summary>
internal sealed class Grandmother : GuestFigure
{
    private static readonly Color Gold = Palette.FromHex(0xd9a036);
    private static readonly Matrix3x2 Smaller = Matrix3x2.CreateScale(0.95f, new Vector2(0f, 0f)) * Matrix3x2.CreateTranslation(0f, -4f);
    private static readonly Face Face = new()
    {
        Brow = Palette.FromHex(0xa9a7b4),
        BrowHeight = 7f,
        BrowThickness = 1,
        MouthWidth = 4f,
    };

    public override string Name => "grandmother";

    protected override void DrawBody(PortraitPainter painter)
    {
        painter.Draw(GuestColors.PurpleCloth, 8f, Ball(0f, 12f, 26f, 28f));
        DrawArms(painter, GuestColors.PurpleCloth, GuestColors.PurpleCloth, shoulder: 26f, thickness: 8f);
        painter.Draw(GuestColors.PurpleShawl, 8f, Ball(-15f, 28f, 19f, 13f, -28f), Ball(15f, 28f, 19f, 13f, 28f), Stick(-14f, 36f, 14f, 36f, 7f, 7f));
        painter.Draw(GuestColors.PurpleShawl, 3f, Ball(0f, 19f, 5f, 5f), Stick(0f, 18f, -5f, 7f, 3f, 4f), Stick(0f, 18f, 5f, 7f, 3f, 4f));
    }

    protected override void DrawHead(PortraitPainter painter, in Expression expression)
    {
        painter.Place = Smaller * painter.Place;
        painter.Draw(GuestColors.WhiteHair, 2f, Ball(0f, 92f, 8.5f, 8f));
        DrawHumanHead(painter, width: 14.5f);
        painter.Draw(
            GuestColors.WhiteHair, 5f, Ball(0f, 83f, 13f, 6f), Ball(-11f, 78f, 6f, 8f, -25f), Ball(11f, 78f, 6f, 8f, 25f), Ball(-15f, 68f, 3.4f, 6f), Ball(15f, 68f, 3.4f, 6f));
        Face.Draw(painter, expression with { Blush = MathF.Max(expression.Blush, 0.4f) });
        DrawNose(painter, size: 1.2f);
        DrawSpectacles(painter);
    }

    private static void DrawSpectacles(PortraitPainter painter)
    {
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            for (int up = -5; up <= 5; up++)
            {
                for (int right = -5; right <= 5; right++)
                {
                    float distance = MathF.Sqrt((up * up) + (right * right));

                    if (distance is > 4.4f and < 5.4f)
                    {
                        painter.DrawPixel(side * 6.5f, 67.5f, right, up, Gold);
                    }
                }
            }
        }

        for (int right = -1; right <= 1; right++)
        {
            painter.DrawPixel(0f, 68.5f, right, 0, Gold);
        }
    }
}

// 261228_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.CallASpade.Art.Guests;

/// <summary>
/// The giant honey badger. It is far too large for its chair, which it has pushed apart, and it holds its cards in its claws. It is proud,
/// so it grins with its brows down when it wins, and sulks when it loses.
/// </summary>
internal sealed class Badger : GuestFigure
{
    private static readonly Face Face = new()
    {
        EyeY = 80f,
        EyeX = 17f,
        EyeWidth = 3,
        EyeHeight = 3f,
        EyeWhite = Palette.FromHex(0xffb03a),
        Iris = Palette.FromHex(0x24100a),
        LidLine = Palette.FromHex(0xc87a3a),
        Brow = Palette.FromHex(0x0f0c14),
        BrowHeight = 6f,
        BrowWidth = 6,
        BrowThickness = 3,
        MouthY = 57f,
        MouthWidth = 14f,
        MouthLine = Palette.FromHex(0x8d7a80),
        Cheek = null,
    };

    public override string Name => "badger";

    public override Expression GetExpression(Mood mood)
    {
        return mood switch
        {
            Mood.Waiting => new Expression { BrowTilt = -1.5f, MouthCurve = 0.4f, Lids = 0.8f },
            Mood.Thinking => Moods.GetUsual(mood) with { BrowTilt = -2.5f, MouthWidth = 0.7f, Lids = 0.6f },
            Mood.Pleased => new Expression
            {
                Lids = 0.6f, BrowTilt = -2f, BrowLift = 1f, MouthCurve = 1f, MouthOpen = 0.45f, HeadY = 2f, HeadTilt = -3f, Shoulders = 1f,
            },
            Mood.Winning => new Expression
            {
                Lids = 0f, EyeSmile = 1f, BrowTilt = -2f, BrowLift = 1f, MouthCurve = 1f, MouthOpen = 0.9f, HeadY = 3f, Shoulders = 2f,
            },
            Mood.Losing => new Expression
            {
                Lids = 0.6f, LookX = 1f, LookY = -1f, BrowTilt = -3f, BrowLift = -1f, MouthCurve = -1f, MouthWidth = 0.8f, HeadY = -5f, HeadTilt = -5f,
                Shoulders = -1f,
            },
            _ => Moods.GetUsual(mood) with { MouthWidth = 0.7f, MouthOpen = 1f },
        };
    }

    protected override void DrawChair(PortraitPainter painter)
    {
        painter.Draw(GuestColors.Wood, 0f, Stick(-60f, 20f, -76f, 58f, 4f, 3.5f), Ball(-78f, 63f, 5f, 5f));
        painter.Draw(GuestColors.Wood, 0f, Stick(60f, 20f, 72f, 52f, 4f, 3.5f), Ball(74f, 57f, 5f, 5f));
    }

    protected override void DrawBody(PortraitPainter painter)
    {
        painter.Draw(GuestColors.BadgerFur, 14f, Ball(0f, 14f, 60f, 46f), Ball(-44f, 26f, 26f, 26f), Ball(44f, 26f, 26f, 26f));

        // The light mantle goes from the head over the shoulders.
        painter.Draw(GuestColors.BadgerMantle, 8f, Ball(-37f, 45f, 23f, 9f, 24f), Ball(37f, 45f, 23f, 9f, -24f));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.Draw(GuestColors.BadgerFur, 6f, Stick(side * 56f, 30f, side * 52f, 12f, 15f, 14f), Stick(side * 52f, 12f, side * 30f, 6f, 13f, 10f));
        }
    }

    protected override void DrawHead(PortraitPainter painter, in Expression expression)
    {
        painter.Draw(GuestColors.BadgerFur, 0f, Both(side => Ball(side * 33f, 88f, 7f, 8f)));
        painter.Draw(GuestColors.BadgerFur, 14f, Ball(0f, 78f, 36f, 25f), Ball(0f, 60f, 26f, 17f));
        painter.Draw(GuestColors.BadgerMantle, 8f, Ball(0f, 98f, 29f, 9f), Ball(-23f, 91f, 12f, 7f, 30f), Ball(23f, 91f, 12f, 7f, -30f));
        painter.Draw(
            GuestColors.BadgerFur with { Middle = Palette.FromHex(0x454050), Light = Palette.FromHex(0x6a6374), Shine = Palette.FromHex(0x6a6374) },
            6f, Ball(0f, 63f, 19f, 12f));
        Face.Draw(painter, expression);

        // Two teeth of the lower jaw always stand out.
        float jaw = expression.MouthOpen * 7f;
        painter.Draw(GuestColors.Tusk, 0f, Both(side => Stick(side * 9f, 55f - jaw, side * 9.6f, 61f - jaw, 2.4f, 1.2f)));
        painter.Draw(GuestColors.BadgerNose, 3f, Ball(0f, 70f, 9f, 6f));
    }

    protected override void DrawHands(PortraitPainter painter)
    {
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.Draw(GuestColors.BadgerFur, 3f, Ball(side * 28f, 5f, 12f, 8.5f));

            for (int claw = 0; claw < 4; claw++)
            {
                float x = side * (34f - (claw * 6f));
                painter.Draw(GuestColors.Tusk, 0f, Stick(x, 8f, x - (side * 4f), 20f - (claw * 1.2f), 2.6f, 1f));
                painter.Draw(GuestColors.BadgerFur, 0f, Ball(x, 7.5f, 3.6f, 4f));
            }
        }
    }
}

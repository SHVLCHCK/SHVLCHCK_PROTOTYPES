// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>How an arm is held. All places are those of the right arm in the picture, and the left one is its mirror image.</summary>
/// <param name="Elbow">Where the elbow is.</param>
/// <param name="Wrist">Where the wrist is.</param>
/// <param name="Hand">Which way the hand points, in degrees counterclockwise from the right.</param>
/// <param name="Curl">How far the fingers are closed, from 0 to 1.</param>
internal readonly record struct ArmPose(Vector2 Elbow, Vector2 Wrist, float Hand, float Curl = 0.4f)
{
    public static ArmPose Blend(in ArmPose from, in ArmPose to, float share)
    {
        return new ArmPose(
            Vector2.Lerp(from.Elbow, to.Elbow, share),
            Vector2.Lerp(from.Wrist, to.Wrist, share),
            float.Lerp(from.Hand, to.Hand, share),
            float.Lerp(from.Curl, to.Curl, share));
    }
}

/// <summary>What the arms of somebody are like, and how they are drawn.</summary>
internal sealed record ArmLook
{
    /// <summary>Where the arm begins.</summary>
    public required Vector2 Shoulder { get; init; }

    public required ArmPose Down { get; init; }

    /// <summary>The pose at -1, such as a hand on the hip.</summary>
    public required ArmPose Low { get; init; }

    /// <summary>The pose at 1, such as a hand at the chest.</summary>
    public required ArmPose High { get; init; }

    public required Ramp Sleeve { get; init; }

    public required Ramp Skin { get; init; }

    public float UpperRadius { get; init; } = 11f;

    public float ElbowRadius { get; init; } = 9f;

    public float WristRadius { get; init; } = 5.5f;

    /// <summary>How much of the lower arm the sleeve covers, from 0 for rolled up to 1.</summary>
    public float SleeveLength { get; init; }

    public float HandSize { get; init; } = 1f;

    /// <summary>The color of long claws, or null for the hand of a human.</summary>
    public Ramp? Claws { get; init; }

    /// <summary>Above this height the arm is below other clothes, such as a shawl.</summary>
    public float CoveredAbove { get; init; } = float.MaxValue;

    /// <summary>Draws one arm.</summary>
    /// <param name="painter">Where to draw.</param>
    /// <param name="side">-1 for the left arm in the picture, and 1 for the right one.</param>
    /// <param name="position">Which pose, from -1 to 1.</param>
    public void Draw(PortraitPainter painter, int side, float position)
    {
        ArmPose pose = position < 0f ? ArmPose.Blend(Down, Low, -position) : ArmPose.Blend(Down, High, position);
        Vector2 mirror = new(side, 1f);
        Vector2 shoulder = Shoulder * mirror;
        Vector2 elbow = pose.Elbow * mirror;
        Vector2 wrist = pose.Wrist * mirror;
        Vector2 cuff = Vector2.Lerp(elbow, wrist, MathF.Max(0.12f, SleeveLength));

        if (SleeveLength < 0.95f)
        {
            painter.Draw(Skin, 2f, Stick(elbow.X, elbow.Y, wrist.X, wrist.Y, ElbowRadius * 0.82f, WristRadius));
        }

        if (Claws is null)
        {
            DrawHand(painter, wrist, side, pose);
        }

        painter.Draw(
            Sleeve,
            5f,
            Stick(shoulder.X, shoulder.Y, elbow.X, elbow.Y, UpperRadius, ElbowRadius),
            Stick(elbow.X, elbow.Y, cuff.X, cuff.Y, ElbowRadius, float.Lerp(ElbowRadius, WristRadius + 2f, SleeveLength)));

        if (Claws is Ramp claws)
        {
            DrawPaw(painter, claws, wrist, side, pose);
        }
        else
        {
            DrawCuff(painter, elbow, wrist, cuff);
        }

        DrawFolds(painter, shoulder, elbow, side);

        // Without its line and its inner half at the top, the arm grows out of the shoulder instead of being stuck to it.
        painter.Erase(Sleeve, place => IsShoulder(place, shoulder, side));
        painter.DrawOutline(VillageColors.ChooseOutline, place => IsShoulder(place, shoulder, side));
    }

    private bool IsShoulder(Vector2 place, Vector2 shoulder, int side)
    {
        bool isInside = place.X * side < Shoulder.X - 1f && place.Y > shoulder.Y - (UpperRadius * 0.4f);
        return Vector2.Distance(place, shoulder) < UpperRadius + 3f && (isInside || place.Y > CoveredAbove);
    }

    /// <summary>Draws the rolled end of the sleeve.</summary>
    private void DrawCuff(PortraitPainter painter, Vector2 elbow, Vector2 wrist, Vector2 cuff)
    {
        Vector2 along = Vector2.Normalize(wrist - elbow);
        Vector2 across = new Vector2(-along.Y, along.X) * (float.Lerp(ElbowRadius, WristRadius + 2f, SleeveLength) - 1f);
        painter.Draw(Sleeve, 0f, Stick(cuff.X - across.X, cuff.Y - across.Y, cuff.X + across.X, cuff.Y + across.Y, 3f, 3f));
    }

    private void DrawFolds(PortraitPainter painter, Vector2 shoulder, Vector2 elbow, int side)
    {
        Vector2 way = elbow - shoulder;
        Vector2 across = Vector2.Normalize(new Vector2(-way.Y, way.X)) * ElbowRadius * side;

        for (int fold = 0; fold < 3; fold++)
        {
            Vector2 start = shoulder + (way * (0.5f + (fold * 0.17f)));
            Vector2 inner = start - (across * 1.05f);
            Vector2 tip = start + (across * (0.1f + (0.25f * fold))) + (way * 0.07f);
            Cloth.Crease(painter, Sleeve, inner, tip, 5f);
        }
    }

    private void DrawHand(PortraitPainter painter, Vector2 wrist, int side, in ArmPose pose)
    {
        (Vector2 along, Vector2 across) = FindWays(side, pose);
        Vector2 palm = wrist + (along * 7f * HandSize);
        Vector2 thumb = palm + (across * 5f * HandSize) + (along * 3f * HandSize);
        SoftShape[] shapes = new SoftShape[5];
        shapes[0] = Stick(wrist.X, wrist.Y, palm.X, palm.Y, WristRadius, 5.5f * HandSize);

        for (int finger = 0; finger < 4; finger++)
        {
            (Vector2 root, Vector2 tip) = FindFinger(palm, along, across, finger, pose.Curl);
            shapes[finger + 1] = Stick(root.X, root.Y, tip.X, tip.Y, 2.4f * HandSize, 1.8f * HandSize);
        }

        painter.Draw(Skin with { Line = Skin.Middle }, 1f, shapes);

        for (int finger = 0; finger < 3; finger++)
        {
            (Vector2 root, Vector2 tip) = FindFinger(palm, along, across, finger, pose.Curl);
            (_, Vector2 next) = FindFinger(palm, along, across, finger + 1, pose.Curl);
            Vector2 between = root - (across * 1.45f * HandSize);
            painter.DrawFold(Skin.Dark, between, Vector2.Lerp(tip, next, 0.5f));
        }

        Vector2 end = thumb + (((across * 0.35f) + along) * 4.5f * HandSize);
        painter.Draw(
            Skin with { Line = Skin.Dark }, 0f,
            Stick(palm.X + (across.X * 2f), palm.Y + (across.Y * 2f), end.X, end.Y, 2.8f * HandSize, 1.9f * HandSize));
    }

    private void DrawPaw(PortraitPainter painter, Ramp claws, Vector2 wrist, int side, in ArmPose pose)
    {
        (Vector2 along, Vector2 across) = FindWays(side, pose);
        Vector2 palm = wrist + (along * 5f * HandSize);
        Ramp toes = Skin with { Line = Skin.Dark, Light = Skin.Middle, Shine = Skin.Light };
        painter.Draw(toes with { Line = Skin.Middle }, 4f, Stick(wrist.X, wrist.Y, palm.X, palm.Y, WristRadius, 9.5f * HandSize));

        for (int claw = 0; claw < 4; claw++)
        {
            Vector2 toe = palm + (((across * (7.2f - (claw * 4.8f))) + (along * (claw is 1 or 2 ? 7f : 5f))) * HandSize);
            Vector2 tip = toe + (((along * 14f) - (across * 2.5f)) * HandSize);
            painter.Draw(claws, 0f, Stick(toe.X, toe.Y, tip.X, tip.Y, 2.5f * HandSize, 0.7f));
            painter.Draw(toes, 0f, Ball(toe.X, toe.Y, 3.6f * HandSize, 3.6f * HandSize));
        }
    }

    /// <summary>Finds which way the fingers point, and which way the thumb is.</summary>
    private static (Vector2 Along, Vector2 Across) FindWays(int side, in ArmPose pose)
    {
        float angle = float.DegreesToRadians(side > 0 ? pose.Hand : 180f - pose.Hand);
        Vector2 along = new(MathF.Cos(angle), MathF.Sin(angle));
        return (along, new Vector2(-along.Y, along.X) * side);
    }

    private (Vector2 Root, Vector2 Tip) FindFinger(Vector2 palm, Vector2 along, Vector2 across, int finger, float curl)
    {
        Vector2 root = palm + (((across * (4.2f - (finger * 2.9f))) + (along * 2f)) * HandSize);
        float length = (finger switch { 0 => 9f, 1 => 11f, 2 => 10f, _ => 7.5f }) * HandSize * (1f - (0.6f * curl));
        return (root, root + (along * length) - (across * finger * 0.35f));
    }
}

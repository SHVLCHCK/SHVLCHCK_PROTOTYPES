// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Drawing;

/// <summary>Knows where everything is on the table, for drawing it and for finding what is below the mouse.</summary>
internal sealed class TableLayout
{
    /// <summary>How far apart cards lie on each other, compared with how thick they are.</summary>
    private const float OverlapDistance = 1.2f;

    private readonly TableFile table;
    private readonly DraggingFile dragging;

    public TableLayout(TableFile table, DraggingFile dragging)
    {
        this.table = table;
        this.dragging = dragging;
        Camera = CreateCamera(table.Camera);
    }

    /// <summary>The one view of the table. It never moves.</summary>
    public Camera Camera { get; }

    /// <summary>Finds the middle of a hole at the height of the table.</summary>
    public Vector3 GetHoleCenter(int hole)
    {
        return new Vector3((hole - ((Duel.HoleCount - 1) / 2f)) * table.Holes.Spacing, 0f, 0f);
    }

    /// <summary>Finds the place of a card in a hand.</summary>
    /// <param name="side">Whose hand it is.</param>
    /// <param name="index">The place of the card, from the left.</param>
    /// <param name="count">How many cards are in the hand.</param>
    /// <param name="lift">How far the card comes up toward the eye.</param>
    public Pose GetHandPose(Side side, int index, int count, float lift = 0f)
    {
        HandRow row = side == Side.Near ? table.NearHand : table.FarHand;
        Quaternion tilt = Tilt(row.Tilt);
        float fromMiddle = index - ((count - 1) / 2f);
        float turn = -float.DegreesToRadians(row.Fan) * fromMiddle;

        // Cards that are turned like a fan lie on an arc, so the outer ones are lower.
        float lower = fromMiddle * row.Spacing * MathF.Tan(MathF.Abs(turn) / 2f) * MathF.Sign(fromMiddle);
        bool isOverlapping = row.Spacing < table.Card.Width * row.Scale;
        float above = isOverlapping ? index * table.Card.Thickness * row.Scale * OverlapDistance : 0f;
        Vector3 inHand = new(fromMiddle * row.Spacing, lift + above, lower - lift);
        return new Pose(
            new Vector3(row.X, row.Y, row.Z) + Vector3.Transform(inHand, tilt),
            tilt * Quaternion.CreateFromAxisAngle(Vector3.UnitY, turn),
            row.Scale);
    }

    /// <summary>Finds the place of a treasure card behind its hole.</summary>
    public Pose GetTreasurePose(int hole)
    {
        Vector3 center = GetHoleCenter(hole);
        return new Pose(
            new Vector3(center.X, table.Card.Thickness * table.Holes.TreasureScale / 2f, table.Holes.TreasureZ),
            Quaternion.Identity,
            table.Holes.TreasureScale);
    }

    /// <summary>Finds the middle of the pile that is drawn from, at the height of the table.</summary>
    public Vector3 GetDeckPlace()
    {
        return new Vector3(table.Deck.X, 0f, table.Deck.Z);
    }

    /// <summary>Finds the place of a card that lies on top of a pile, with its front up.</summary>
    /// <param name="pile">The middle of the pile, at the height of the table.</param>
    /// <param name="height">The height of the pile.</param>
    public static Pose GetPoseOnPile(Vector3 pile, float height)
    {
        return new Pose(pile with { Y = height }, Quaternion.Identity, Scale: 1f);
    }

    /// <summary>Finds the middle of the pile of played cards, at the height of the table.</summary>
    public Vector3 GetPlayedPlace()
    {
        return new Vector3(table.Played.X, 0f, table.Played.Z);
    }

    /// <summary>Finds the place of a piece of honey: its middle.</summary>
    /// <param name="side">Whose honey it is.</param>
    /// <param name="index">The number of the piece, from 0.</param>
    public Vector3 GetHoneyPlace(Side side, int index)
    {
        HoneyPlace place = side == Side.Near ? table.NearHoney : table.FarHoney;
        int pile = index / place.PileHeight;
        return new Vector3(
            place.X + (pile % place.PilesInRow * place.Spacing),
            ((index % place.PileHeight) + 0.5f) * place.Thickness,
            place.Z + (pile / place.PilesInRow * place.Spacing));
    }

    /// <summary>Finds the place of a card that waits above a hole.</summary>
    public Pose GetPoseAboveHole(int hole)
    {
        return Carry(GetHoleCenter(hole) with { Y = dragging.CarryHeight });
    }

    /// <summary>Finds the place of a card that follows the mouse.</summary>
    /// <param name="center">Where the middle of the card should be in the picture, in pixels.</param>
    /// <param name="screen">The size of the picture.</param>
    /// <returns>The place, or null when the mouse is above the horizon.</returns>
    public Pose? FindCarriedPose(Vector2 center, ScreenSize screen)
    {
        return Camera.ScreenToGround(center, screen, dragging.CarryHeight) is Vector3 place ? Carry(place) : null;
    }

    /// <summary>Finds the hole for a card that is let go below the mouse. Its treasure card and its numbers belong to it too.</summary>
    /// <returns>The number of the hole, or null.</returns>
    public int? FindHole(Vector2 mouse, ScreenSize screen)
    {
        HoleRow holes = table.Holes;

        if (Camera.ScreenToGround(mouse, screen) is not Vector3 ground || ground.Z < holes.DropBack || ground.Z > holes.DropFront)
        {
            return null;
        }

        int hole = (int)MathF.Floor((ground.X / holes.Spacing) + (Duel.HoleCount / 2f));
        return hole is >= 0 and < Duel.HoleCount ? hole : null;
    }

    /// <summary>Finds the card of a hand that is below the mouse. A card that has come up still counts where it lay before.</summary>
    /// <returns>The place of the card in the hand, or null.</returns>
    public int? FindCardInHand(Vector2 mouse, ScreenSize screen, Side side, int count)
    {
        // Where cards overlap, the right one lies on top.
        for (int index = count - 1; index >= 0; index--)
        {
            if (IsOnCard(mouse, screen, GetHandPose(side, index, count)))
            {
                return index;
            }
        }

        return null;
    }

    private static Camera CreateCamera(TableCamera settings)
    {
        float down = float.DegreesToRadians(settings.DownAngle);
        return new Camera
        {
            View = CameraView.Perspective,
            Target = new Vector3(settings.TargetX, 0f, settings.TargetZ),
            Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitX, -down),
            FieldOfView = float.DegreesToRadians(settings.FieldOfView),
            ViewHeight = settings.ViewHeight,
            MinimumViewWidth = settings.LeastViewWidth,
        };
    }

    private static Quaternion Tilt(float degrees)
    {
        return Quaternion.CreateFromAxisAngle(Vector3.UnitX, float.DegreesToRadians(degrees));
    }

    private Pose Carry(Vector3 position)
    {
        return new Pose(position, Tilt(dragging.CarryTilt), Scale: 1f);
    }

    private bool IsOnCard(Vector2 mouse, ScreenSize screen, in Pose pose)
    {
        Vector2 half = new(table.Card.Width / 2f, table.Card.Height / 2f);
        ReadOnlySpan<Vector2> corners = [new(-half.X, -half.Y), new(half.X, -half.Y), new(half.X, half.Y), new(-half.X, half.Y)];
        Span<Vector2> places = stackalloc Vector2[corners.Length];

        for (int index = 0; index < corners.Length; index++)
        {
            Vector3 corner = new Vector3(corners[index].X, 0f, corners[index].Y) * pose.Scale;

            if (Camera.WorldToScreen(pose.Position + Vector3.Transform(corner, pose.Rotation), screen) is not Vector2 place)
            {
                return false;
            }

            places[index] = place;
        }

        // The corners go around clockwise, so a point inside is to the right of every side.
        for (int index = 0; index < places.Length; index++)
        {
            Vector2 side = places[(index + 1) % places.Length] - places[index];
            Vector2 way = mouse - places[index];

            if ((side.X * way.Y) - (side.Y * way.X) < 0f)
            {
                return false;
            }
        }

        return true;
    }
}

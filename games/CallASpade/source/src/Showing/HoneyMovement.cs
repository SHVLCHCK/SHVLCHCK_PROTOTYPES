// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Showing;

/// <summary>The honey of one side as the picture shows it. New pieces fly one after the other from the hole to their place.</summary>
/// <param name="side">Whose honey it is.</param>
/// <param name="motion">How it moves.</param>
/// <param name="stepsPerSecond">How many steps make one second.</param>
internal sealed class HoneyMovement(Side side, TreasureMotion motion, int stepsPerSecond)
{
    private readonly List<SmoothedPose> pieces = [];

    public List<SmoothedPose> Pieces => pieces;

    public bool IsMoving => pieces.Count > 0 && !pieces[^1].IsAtGoal;

    /// <summary>Shows as many pieces as the side has in the duel from now on.</summary>
    /// <param name="desk">The duel.</param>
    /// <param name="source">From where new pieces come.</param>
    /// <param name="pace">How fast everything is.</param>
    public void Show(DuelDesk desk, Vector3 source, in Pace pace)
    {
        int count = desk.Duel.GetHoney(side);

        if (pieces.Count > count)
        {
            pieces.RemoveRange(count, pieces.Count - count);
        }

        for (int added = 1; pieces.Count < count; added++)
        {
            SmoothedPose piece = new(new Pose(source, Quaternion.Identity, Scale: 1f), secondsBehind: 0f, stepsPerSecond);
            piece.Wait(pace.Time(added * motion.HoneyPauseSeconds));
            pieces.Add(piece);
        }
    }

    /// <summary>Plays one step.</summary>
    public void Step(DuelDesk desk, in Pace pace)
    {
        for (int index = 0; index < pieces.Count; index++)
        {
            Pose place = new(desk.Layout.GetHoneyPlace(side, index), Quaternion.Identity, Scale: 1f);
            pieces[index].SecondsBehind = pace.Time(motion.HoneySeconds);
            pieces[index].StepTo(place, pace.Strength(motion.Hop));
        }
    }
}

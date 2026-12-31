// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Showing;

/// <summary>One hole as the picture shows it. Its bottom sinks or closes, one treasure leaves, and the next one comes out of the ground.</summary>
internal sealed class HoleMovement
{
    /// <summary>How large a treasure is where it comes from and where it goes, compared with other cards.</summary>
    private const float SmallScale = 0.15f;

    /// <summary>This close to the honey, a treasure has become honey.</summary>
    private const float HoneyDistance = 0.3f;

    private readonly int number;
    private readonly GameFiles files;
    private readonly SmoothedValue depth;
    private float previousDepth;
    private SmoothedPose treasure;
    private SmoothedPose leaving;
    private Side winner;

    /// <param name="number">The number of the hole.</param>
    /// <param name="files">The numbers of the game.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public HoleMovement(int number, GameFiles files, int stepsPerSecond)
    {
        this.number = number;
        this.files = files;
        depth = new SmoothedValue(secondsBehind: 0f, stepsPerSecond);
        treasure = new SmoothedPose(default(Pose) with { Rotation = Quaternion.Identity }, secondsBehind: 0f, stepsPerSecond);
        leaving = new SmoothedPose(default(Pose) with { Rotation = Quaternion.Identity }, secondsBehind: 0f, stepsPerSecond);
    }

    /// <summary>The hole with the numbers that are on the picture. It changes only when the card hits the ground.</summary>
    public Hole Seen { get; private set; } = Hole.Empty;

    /// <summary>False while bees close the hole on the picture.</summary>
    public bool IsOpen { get; private set; } = true;

    /// <summary>The treasure of the hole.</summary>
    public SmoothedPose Treasure => treasure;

    /// <summary>True when the treasure is there and has come out of the ground.</summary>
    public bool IsTreasureSeen => Seen.HasTreasure && !treasure.IsWaiting;

    /// <summary>The numbers of a treasure that somebody just got, or null.</summary>
    public Hole? LeavingHole { get; private set; }

    /// <summary>Where that treasure is.</summary>
    public SmoothedPose Leaving => leaving;

    /// <summary>How deep the bottom is after the last step, in units.</summary>
    public float Depth => depth.Value;

    public bool IsMoving => LeavingHole is not null || (Seen.HasTreasure && !treasure.IsAtGoal);

    /// <summary>Finds the depth of the bottom for a picture between the last two steps.</summary>
    public float GetDepthBetween(float blend)
    {
        return float.Lerp(previousDepth, depth.Value, blend);
    }

    /// <summary>Shows the hole as it is in the duel from now on.</summary>
    public void Show(DuelDesk desk, in Pace pace)
    {
        Hole hole = desk.Duel.GetHole(number);
        IsOpen = desk.Duel.IsOpen(number);

        if (hole.Treasure != Seen.Treasure)
        {
            SendAway(desk);
            BringNext(desk, pace);
        }

        Seen = hole;
    }

    /// <summary>Plays one step.</summary>
    public void Step(DuelDesk desk, in Pace pace)
    {
        TreasureMotion motion = files.Motion.Treasure;
        HoleRow row = files.Table.Holes;

        // The bottom lies a little below the last ring, so that a hole at 0 still looks like the beginning of one.
        previousDepth = depth.Value;
        depth.SecondsBehind = pace.Time(motion.HoleSeconds);
        depth.StepTo(MathF.Min(Seen.Dug + 0.5f, row.DeepestSeen) * row.DepthOfOne);
        treasure.SecondsBehind = pace.Time(motion.SecondsBehind);
        treasure.StepTo(desk.Layout.GetTreasurePose(number), pace.Strength(motion.Hop));

        if (LeavingHole is not null)
        {
            Pose honey = FindHoney(desk);
            leaving.SecondsBehind = pace.Time(motion.SecondsBehind);
            leaving.StepTo(honey, pace.Strength(motion.Hop));
            LeavingHole = leaving.IsNear(honey, HoneyDistance) ? null : LeavingHole;
        }
    }

    /// <summary>Lets the treasure of before go to whoever got it.</summary>
    private void SendAway(DuelDesk desk)
    {
        if (Seen.HasTreasure && desk.Duel.GetOwner(Seen.Treasure) is Side owner)
        {
            LeavingHole = Seen;
            winner = owner;
            (leaving, treasure) = (treasure, leaving);
        }
    }

    /// <summary>Puts the next treasure into the ground, from where it comes out turned over.</summary>
    private void BringNext(DuelDesk desk, in Pace pace)
    {
        Vector3 ground = desk.Layout.GetHoleCenter(number);
        treasure.JumpTo(new Pose(ground, Quaternion.Identity, SmallScale).TurnOver());
        treasure.Wait(pace.Time(files.Motion.Treasure.NextSeconds));
    }

    private Pose FindHoney(DuelDesk desk)
    {
        int last = Math.Max(0, desk.Duel.GetHoney(winner) - 1);
        return new Pose(desk.Layout.GetHoneyPlace(winner, last), Quaternion.Identity, SmallScale);
    }
}

// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Showing;

/// <summary>A card that was played. It falls into its hole, stays there for a moment, and goes to the pile of played cards.</summary>
/// <param name="card">The card, where it was let go.</param>
/// <param name="played">What it has done. The rules know that already, and the picture shows it when the card hits the ground.</param>
internal sealed class FallingCard(MovingCard card, PlayedCard played)
{
    /// <summary>This close to the ground, the card hits it.</summary>
    private const float HitDistance = 0.12f;

    /// <summary>This close to the pile, the card belongs to it.</summary>
    private const float PileDistance = 0.04f;

    /// <summary>This high above the table, the card may fly to the side.</summary>
    private const float OutOfHoleHeight = 0.25f;

    private float secondsInHole;
    private bool isOutOfHole;

    public MovingCard Card => card;

    public PlayedCard Played => played;

    /// <summary>True once the card has hit the ground.</summary>
    public bool HasHit { get; private set; }

    /// <summary>True once the card lies on the pile.</summary>
    public bool HasLanded { get; private set; }

    /// <summary>Plays one step.</summary>
    /// <param name="ground">The place in the hole.</param>
    /// <param name="pile">The place on top of the pile.</param>
    /// <param name="motion">How it moves.</param>
    /// <param name="seconds">The length of the step.</param>
    /// <param name="pace">How fast it moves.</param>
    public void Step(in Pose ground, in Pose pile, PlayMotion motion, float seconds, in Pace pace)
    {
        if (HasHit && secondsInHole >= pace.Time(motion.SecondsInHole))
        {
            Leave(ground, pile, motion, pace);
            return;
        }

        card.Pose.SecondsBehind = pace.Time(motion.FallSeconds);
        card.Pose.StepTo(ground with { Scale = motion.ScaleInHole });

        if (HasHit)
        {
            secondsInHole += seconds;
        }

        HasHit = HasHit || Vector3.Distance(card.Pose.Value.Position, ground.Position) <= HitDistance;
    }

    /// <summary>Goes out of the hole and then to the pile. It would cut through the ground if it did both at once.</summary>
    private void Leave(in Pose ground, in Pose pile, PlayMotion motion, in Pace pace)
    {
        isOutOfHole = isOutOfHole || pace.TimeShare == 0f || card.Pose.Value.Position.Y >= OutOfHoleHeight;
        Pose above = ground with { Position = ground.Position with { Y = 2f * OutOfHoleHeight }, Scale = motion.ScaleInHole };
        card.Pose.SecondsBehind = pace.Time(motion.LeaveSeconds);
        card.Pose.StepTo(isOutOfHole ? pile : above, isOutOfHole ? pace.Strength(motion.Hop) : 0f);
        HasLanded = isOutOfHole && card.Pose.IsNear(pile, PileDistance);
    }
}

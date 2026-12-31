// 261227_code
// 261227_documentation

using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Showing;

/// <summary>A card as the picture shows it.</summary>
/// <param name="card">Its number, or null when nobody may know which one it is. It is then drawn with two backs.</param>
/// <param name="pose">Where it is.</param>
internal sealed class MovingCard(int? card, SmoothedPose pose)
{
    /// <summary>This close to its place, a card that flew has arrived.</summary>
    private const float Arrived = 0.1f;

    public int? Card { get; set; } = card;

    public SmoothedPose Pose { get; } = pose;

    /// <summary>True on the long way from the pile or to a hole. Only then it hops.</summary>
    public bool IsFlying { get; private set; } = true;

    /// <summary>Goes one step nearer to its place.</summary>
    /// <param name="goal">The place.</param>
    /// <param name="flySeconds">How far it is behind on a long way.</param>
    /// <param name="otherSeconds">How far it is behind otherwise.</param>
    /// <param name="hop">How much higher it flies for each unit that it still has to go.</param>
    public void StepTo(in Pose goal, float flySeconds, float otherSeconds, float hop)
    {
        Pose.SecondsBehind = IsFlying ? flySeconds : otherSeconds;
        Pose.StepTo(goal, IsFlying ? hop : 0f);
        IsFlying = IsFlying && !Pose.IsNear(goal, Arrived);
    }

    /// <summary>Sends the card on another long way.</summary>
    public void Fly()
    {
        IsFlying = true;
    }
}

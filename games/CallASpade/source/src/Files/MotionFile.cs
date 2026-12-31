// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Particles;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>motion.json</c>: how fast and how strongly the things on the table move. No rule depends on it.</summary>
internal sealed record MotionFile
{
    public const string FileName = "motion.json";

    public static DataFormat<MotionFile> Format { get; } = new(
        "motion",
        version: 1,
        "How fast and how strongly the things on the table move. Most times say how far a thing is behind its goal, so the whole way takes about three times as long.",
        CallASpadeJson.Default.MotionFile);

    [DataValue("The card that the player carries.")]
    public required CarryMotion Carry { get; init; }

    [DataValue("The cards in the hands and on their way to and from them.")]
    public required HandMotion Hand { get; init; }

    [DataValue("A card that is played.")]
    public required PlayMotion Play { get; init; }

    [DataValue("The holes, the treasures and the honey.")]
    public required TreasureMotion Treasure { get; init; }

    [DataValue("The earth and the crumbs that fly.")]
    public required FlyingBits Bits { get; init; }

    [DataValue("How the view shakes when a hole caves in.")]
    public required ShakeMotion Shake { get; init; }

    [DataValue(
        "How long movements take for players who chose calm ones, as a part of the usual time. Nothing hops, tilts, flies apart or shakes for them.",
        Minimum = 0,
        Maximum = 1)]
    public required float CalmShare { get; init; }
}

/// <summary>How a carried card moves.</summary>
internal sealed record CarryMotion
{
    [DataValue("How far the card stays behind the mouse, in seconds.", Minimum = 0, Maximum = 1)]
    public required float SecondsBehind { get; init; }

    [DataValue("How far the card tilts for each unit that it moves in a second, in degrees.", Minimum = 0, Maximum = 45)]
    public required float LeanDegrees { get; init; }

    [DataValue("How far the card tilts at most, in degrees.", Minimum = 0, Maximum = 80)]
    public required float MostLeanDegrees { get; init; }
}

/// <summary>How the cards of the hands move.</summary>
internal sealed record HandMotion
{
    [DataValue("How far a card that comes up, makes room or slides back is behind its goal, in seconds.", Minimum = 0, Maximum = 1)]
    public required float SecondsBehind { get; init; }

    [DataValue("How far a card that flies from the pile to a hand, or from a hidden hand to a hole, is behind its goal, in seconds.", Minimum = 0, Maximum = 1)]
    public required float FlySeconds { get; init; }

    [DataValue("How much higher a flying card is for each unit that it still has to go.", Minimum = 0, Maximum = 2)]
    public required float Hop { get; init; }

    [DataValue("How long the next card waits when several are dealt or drawn, in seconds.", Minimum = 0, Maximum = 2)]
    public required float PauseSeconds { get; init; }

    [DataValue("How far the light of a hand is behind when the turn changes, in seconds.", Minimum = 0, Maximum = 2)]
    public required float LightSeconds { get; init; }
}

/// <summary>How a card falls into a hole and goes to the pile of played cards.</summary>
internal sealed record PlayMotion
{
    [DataValue("How far the falling card is behind its goal, in seconds.", Minimum = 0, Maximum = 1)]
    public required float FallSeconds { get; init; }

    [DataValue("How large the card is in the hole, compared with its usual size.", Minimum = 0.05, Maximum = 1)]
    public required float ScaleInHole { get; init; }

    [DataValue("How long the card stays in the hole, in seconds.", Minimum = 0, Maximum = 2)]
    public required float SecondsInHole { get; init; }

    [DataValue("How far the card is behind its goal on the way to the pile, in seconds.", Minimum = 0, Maximum = 1)]
    public required float LeaveSeconds { get; init; }

    [DataValue("How much higher the card is on the way to the pile, for each unit that it still has to go.", Minimum = 0, Maximum = 2)]
    public required float Hop { get; init; }
}

/// <summary>How holes, treasures and honey move.</summary>
internal sealed record TreasureMotion
{
    [DataValue("How far the bottom of a hole is behind its goal, in seconds.", Minimum = 0, Maximum = 1)]
    public required float HoleSeconds { get; init; }

    [DataValue("How far a treasure is behind its goal, in seconds.", Minimum = 0, Maximum = 1)]
    public required float SecondsBehind { get; init; }

    [DataValue("How much higher a treasure is for each unit that it still has to go.", Minimum = 0, Maximum = 2)]
    public required float Hop { get; init; }

    [DataValue("How long the next treasure waits before it comes out of the hole, in seconds.", Minimum = 0, Maximum = 5)]
    public required float NextSeconds { get; init; }

    [DataValue("How far a piece of honey is behind its goal, in seconds.", Minimum = 0, Maximum = 1)]
    public required float HoneySeconds { get; init; }

    [DataValue("How long each next piece of honey waits, in seconds.", Minimum = 0, Maximum = 1)]
    public required float HoneyPauseSeconds { get; init; }
}

/// <summary>What flies out of a hole. Whatever has nothing to fly is left out.</summary>
internal sealed record FlyingBits
{
    [DataValue("How many there are at once at most, in all holes together.", Minimum = 1, Maximum = 5000)]
    public required int MostAtOnce { get; init; }

    [DataValue("Somebody digs.")]
    public required ParticleBurst Digs { get; init; }

    [DataValue("Somebody gets the treasure.")]
    public required ParticleBurst Takes { get; init; }

    [DataValue("The hole caves in.")]
    public required ParticleBurst CavesIn { get; init; }

    [DataValue("A heap of earth falls on the treasure.")]
    public required ParticleBurst ThrowsBack { get; init; }

    [DataValue("A honey cake lies down beside the treasure.")]
    public required ParticleBurst Sweetens { get; init; }

    /// <summary>Gives what flies when something happens to a hole, or null.</summary>
    public ParticleBurst? Find(HoleChangeKind kind)
    {
        return kind switch
        {
            HoleChangeKind.Digs => Digs,
            HoleChangeKind.Takes => Takes,
            HoleChangeKind.CavesIn => CavesIn,
            HoleChangeKind.ThrowsBack => ThrowsBack,
            HoleChangeKind.Sweetens => Sweetens,
            _ => null,
        };
    }
}

/// <summary>How the view shakes.</summary>
internal sealed record ShakeMotion
{
    [DataValue("How far the view moves to a side at most, in units. 0 is no shaking.", Minimum = 0, Maximum = 2)]
    public required float Strength { get; init; }

    [DataValue("After how long the view is calm again, in seconds.", Minimum = 0.05, Maximum = 5)]
    public required float Seconds { get; init; }
}

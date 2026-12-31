// 261227_code
// 261227_documentation
using Shvlchck.Animation;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Showing;

/// <summary>
/// The face of the guest behind the table. It learns only what everybody sees: what a card did when it hit the ground, whether the guest
/// thinks, and who has won. It never gets the duel or a hand, so it cannot tell what is hidden.
/// </summary>
internal sealed class GuestMovement
{
    private const string WayIn = "-in";
    private const string WayOut = "-out";

    /// <summary>The names of the movements, made once, because making them again in a step would leave garbage.</summary>
    private static readonly MoodNames[] Names =
        [.. Enum.GetValues<GuestMood>().Select(mood => mood.ToString().ToLowerInvariant()).Select(name => new MoodNames(name, name + WayIn, name + WayOut))];

    private readonly AnimationPlayer player;
    private readonly float reactionSeconds;
    private GuestMood reaction;
    private float reactionSecondsLeft;

    /// <param name="pictures">The pictures of the guest.</param>
    /// <param name="reactionSeconds">How long the guest is pleased or shocked.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public GuestMovement(AnimationSheet pictures, float reactionSeconds, int stepsPerSecond)
    {
        this.reactionSeconds = reactionSeconds;
        player = new AnimationPlayer(pictures, Names[(int)GuestMood.Waiting].Loop, stepsPerSecond);
    }

    /// <summary>Every movement that the pictures of a guest need.</summary>
    public static IReadOnlyList<string> NeededAnimations { get; } =
        [Names[0].Loop, .. Names.Skip(1).SelectMany(names => (string[])[names.Loop, names.WayIn, names.WayOut]), HandsName];

    /// <summary>The movement with the hands that hold the cards.</summary>
    public static string HandsName => "hands";

    /// <summary>The mood that the guest has or is on the way to.</summary>
    public GuestMood Mood { get; private set; }

    /// <summary>The picture that shows now.</summary>
    public int Cell => player.Cell;

    /// <summary>The name of the movement that plays now, such as "pleased-in".</summary>
    public string AnimationName => player.Animation.Name;

    /// <summary>Lets the guest react to a card. Call it when the card hits the ground, because the rules know everything earlier.</summary>
    public void React(in PlayOutcome outcome)
    {
        int gain = 0;

        foreach (HoleChange change in outcome.Holes)
        {
            Side? winner = change.Kind switch
            {
                HoleChangeKind.Takes => outcome.Side,
                HoleChangeKind.CavesIn => outcome.Side.GetOther(),
                _ => null,
            };
            gain += winner is null ? 0 : winner == ComputerPlayer.ItsSide ? change.Worth : -change.Worth;
        }

        if (gain != 0)
        {
            reaction = gain > 0 ? GuestMood.Pleased : GuestMood.Shocked;
            reactionSecondsLeft = reactionSeconds;
        }
    }

    /// <summary>Plays one step.</summary>
    /// <param name="isThinking">Whether the guest thinks about a card. That always takes equally long.</param>
    /// <param name="winner">Who has won, once the picture shows the last card on the ground.</param>
    /// <param name="seconds">The length of the step.</param>
    /// <param name="isCalm">True for players who chose calm movements. The face still changes, but the guest does not bob or shake with it.</param>
    public void Step(bool isThinking, Side? winner, float seconds, bool isCalm)
    {
        reactionSecondsLeft = MathF.Max(0f, reactionSecondsLeft - seconds);
        GoTo(ChooseMood(isThinking, winner));
        bool isLively = Mood is GuestMood.Pleased or GuestMood.Shocked or GuestMood.Winning;

        if (!(isCalm && isLively && IsPlaying(Names[(int)Mood].Loop)))
        {
            player.Step();
        }
    }

    private GuestMood ChooseMood(bool isThinking, Side? winner)
    {
        return winner is Side side ? (side == ComputerPlayer.ItsSide ? GuestMood.Winning : GuestMood.Losing)
            : reactionSecondsLeft > 0f ? reaction
            : isThinking ? GuestMood.Thinking
            : GuestMood.Waiting;
    }

    /// <summary>
    /// Heads for a mood. From one mood to another, the guest goes back to the waiting face first. A way that is not over turns around where
    /// it is, so that a face never jumps.
    /// </summary>
    private void GoTo(GuestMood wanted)
    {
        MoodNames names = Names[(int)Mood];
        bool isWaiting = IsPlaying(Names[(int)GuestMood.Waiting].Loop);

        if (isWaiting)
        {
            Mood = wanted;

            if (wanted != GuestMood.Waiting)
            {
                player.Play(Names[(int)wanted].WayIn);
            }
        }
        else if (Mood == wanted)
        {
            if (IsPlaying(names.WayOut))
            {
                TurnAround(names.WayIn);
            }
        }
        else if (IsPlaying(names.WayIn))
        {
            TurnAround(names.WayOut);
        }
        else if (!IsPlaying(names.WayOut))
        {
            player.Play(names.WayOut);
        }
    }

    private void TurnAround(string way)
    {
        player.Play(way, player.Animation.FrameCount - 1 - player.Frame);
    }

    private bool IsPlaying(string name)
    {
        return player.Animation.Name == name;
    }

    /// <summary>The names of the movements of one mood.</summary>
    private readonly record struct MoodNames(string Loop, string WayIn, string WayOut);
}

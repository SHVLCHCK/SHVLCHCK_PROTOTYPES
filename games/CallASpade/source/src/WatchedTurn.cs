// 261227_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade;

/// <summary>
/// Plays the turn of the computer so slowly that a person can follow it: it thinks, shows a card above its hole, plays it, and goes on
/// with the next one. It says what to play, and the game plays it.
/// </summary>
internal sealed class WatchedTurn(ComputerPlayer player, PaceEntry pace)
{
    private Phase phase;
    private float secondsLeft;

    /// <summary>The place of the next card in the plan.</summary>
    private int next;

    private enum Phase
    {
        /// <summary>It is not the turn of the computer.</summary>
        Resting,
        Thinking,

        /// <summary>The next card is known, but the player still looks at the last one.</summary>
        Pausing,
        Showing,
    }

    public bool IsThinking => phase == Phase.Thinking;

    /// <summary>The card that the player sees above its hole, before it is played, or null.</summary>
    public DuelCommand? Shown => phase == Phase.Showing ? player.Commands[next] : null;

    /// <summary>Begins a turn, or plans the rest of one again.</summary>
    /// <param name="view">What the computer knows now.</param>
    /// <param name="level">How well it thinks.</param>
    public void Begin(SideView view, ComputerLevel level)
    {
        player.BeginPlan(view, level);
        next = 0;
        Enter(Phase.Thinking, pace.ThinkSeconds);
    }

    /// <summary>Goes on after a card, when the turn is not over yet.</summary>
    /// <param name="view">What the computer knows now.</param>
    /// <param name="level">How well it thinks.</param>
    /// <param name="isPlanStillGood">False when the card has shown something new, so that the rest of the plan is worth nothing.</param>
    public void GoOn(SideView view, ComputerLevel level, bool isPlanStillGood)
    {
        next++;

        if (isPlanStillGood && next < player.Commands.Count)
        {
            Enter(Phase.Pausing, pace.NextSeconds);
        }
        else
        {
            Begin(view, level);
        }
    }

    /// <summary>Forgets the turn, because it is over or a person plays it.</summary>
    public void Stop()
    {
        phase = Phase.Resting;
    }

    /// <summary>Lets time pass.</summary>
    /// <param name="seconds">How much.</param>
    /// <returns>What to play now, or null. Afterwards it needs one of the other methods.</returns>
    public DuelCommand? Step(float seconds)
    {
        secondsLeft -= seconds;

        if (phase == Phase.Thinking)
        {
            player.Think();
        }

        if (secondsLeft > 0f || (phase == Phase.Thinking && !player.IsReady))
        {
            return null;
        }

        DuelCommand? played = Shown;

        if (phase is Phase.Thinking or Phase.Pausing)
        {
            Enter(Phase.Showing, pace.ShowSeconds);
        }

        return played;
    }

    private void Enter(Phase newPhase, float seconds)
    {
        phase = newPhase;
        secondsLeft = seconds;
    }
}

// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.TurnedEarth;

/// <summary>
/// Shows a turn of the computer to the player, or one of a battle that was played before: first it thinks, and then its commands come one after the other, with time to see each.
/// </summary>
/// <remarks>What the player does not see takes no time at all, so nobody can count from the pauses what happens in the dark.</remarks>
internal sealed class WatchedTurn(ITurnLeader leader, Commander commander, WatchingFile watching)
{
    private int nextCommand;
    private float secondsLeft;
    private bool isSkipped;

    /// <summary>True from the beginning of the turn until the player has seen the last command.</summary>
    public bool IsGoingOn { get; private set; }

    public bool IsThinking => IsGoingOn && !leader.IsReady;

    /// <summary>What the player sees now, or null when nothing was seen yet.</summary>
    public DoneCommand? Shown { get; private set; }

    /// <summary>Where the player should look, or null.</summary>
    public GridPlace? PlaceToShow { get; private set; }

    /// <summary>How fast everybody goes, in tiles for each second.</summary>
    public float TilesPerSecond { get; private set; }

    public void Begin(TurnPlannerSettings settings)
    {
        IsGoingOn = true;
        isSkipped = false;
        nextCommand = 0;
        secondsLeft = 0f;
        Shown = null;
        PlaceToShow = null;
        leader.BeginTurn(commander.Battle, settings);
    }

    /// <summary>Plays one step.</summary>
    /// <param name="seconds">How long the step is.</param>
    /// <param name="isAnybodyGoing">True while somebody in the picture is still on their way.</param>
    /// <param name="isFaster">True while the player wants everything to go faster.</param>
    /// <param name="isSkipPressed">True when the player wants to see only how it ends.</param>
    public void Step(float seconds, bool isAnybodyGoing, bool isFaster, bool isSkipPressed)
    {
        float factor = isFaster ? watching.FasterFactor : 1f;
        isSkipped |= isSkipPressed;
        TilesPerSecond = isSkipped ? float.PositiveInfinity : watching.TilesPerSecond * factor;

        if (!leader.IsReady)
        {
            leader.Think();
            return;
        }

        if (!isAnybodyGoing)
        {
            secondsLeft -= seconds * factor;
        }

        if (isSkipped || (!isAnybodyGoing && secondsLeft <= 0f))
        {
            ShowNext();
        }
    }

    /// <summary>Does the commands up to the next one that the player sees.</summary>
    private void ShowNext()
    {
        while (nextCommand < leader.Commands.Count)
        {
            DoneCommand done = commander.DoForComputer(leader.Commands[nextCommand]);
            nextCommand++;

            if (!done.IsSeen)
            {
                continue;
            }

            Shown = done;
            PlaceToShow = FindPlaceToShow(done);
            secondsLeft = done.Command.Kind == CommandKind.Go ? watching.SecondsAfterWay : watching.SecondsAfterBlow;

            if (!isSkipped)
            {
                return;
            }
        }

        IsGoingOn = false;
    }

    /// <summary>Finds the last place of the command that the player sees, so that the view tells nothing about the dark either.</summary>
    private static GridPlace? FindPlaceToShow(DoneCommand done)
    {
        // What the badger announces counts where it will be.
        if (done.Announced.Deed != AnnouncedDeed.None)
        {
            return done.Announced.EndsAt.Place;
        }

        if (done.Deed is BadgerDeed deed)
        {
            return deed.EndsAt.Place;
        }

        for (int index = done.Way.Count - 1; index >= 0; index--)
        {
            if (!done.IsHidden(index))
            {
                return done.Way[index];
            }
        }

        return done.Target?.State.Place ?? done.Actor?.State.Place ?? done.EndOfTurn.WhoClimbsOut?.State.Place;
    }
}

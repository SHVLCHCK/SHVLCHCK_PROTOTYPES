// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Opponent;

/// <summary>
/// The computer as a player of one duel. It gets only the view of its side, and gives the same commands as a person. It thinks a little
/// in each step of the game.
/// </summary>
internal sealed class ComputerPlayer
{
    /// <summary>The computer sits at the back of the table.</summary>
    public const Side ItsSide = Side.Far;

    /// <summary>How many of the best turns are kept with their reasons.</summary>
    private const int ExplainedPlans = 3;

    private readonly Dictionary<ComputerLevel, DuelPlanner> planners;
    private readonly PlanningFile planning;
    private DuelPlanner? planner;
    private int stepsLeft;
    private bool isPlanned;

    /// <param name="setup">The cards and treasures of the duel.</param>
    /// <param name="planning">How it thinks on each level.</param>
    /// <param name="seed">
    /// The number from which its guesses follow. It must not be the one from which the cards were shuffled, so that no guess can have
    /// anything to do with the real cards.
    /// </param>
    /// <param name="guest">What is important to it, or null for nobody in particular.</param>
    public ComputerPlayer(DuelSetup setup, PlanningFile planning, int seed, GuestWeights? guest = null)
    {
        this.planning = planning;
        Seed = seed;
        planners = Enum.GetValues<ComputerLevel>().ToDictionary(level => level, level => planning.CreatePlanner(setup, level, guest));
    }

    public int Seed { get; }

    /// <summary>True when it knows what to play.</summary>
    public bool IsReady => isPlanned && stepsLeft <= 0;

    /// <summary>The cards that it wants to play. They count once it is ready.</summary>
    public IReadOnlyList<DuelCommand> Commands { get; private set; } = [];

    /// <summary>How many situations it has looked at for its last plan.</summary>
    public int Situations => planner?.Situations ?? 0;

    /// <summary>The best turns of its last plan, with their reasons.</summary>
    public IReadOnlyList<PlanReason> Explanation { get; private set; } = [];

    /// <summary>
    /// Says whether a card has shown something that nobody could know when the plan was made: another treasure, or the other hand. Then
    /// the rest of the plan is worth nothing.
    /// </summary>
    public static bool HasShownSomethingNew(DuelSetup setup, in PlayOutcome outcome)
    {
        bool isTreasureNew = false;

        for (int hole = 0; hole < Duel.HoleCount; hole++)
        {
            isTreasureNew |= outcome.Holes[hole].EmptiesHole;
        }

        return isTreasureNew || setup.Cards[outcome.Command.Card].Kind == CardKind.Spectacles;
    }

    /// <summary>Begins to think about a turn, or about the rest of one.</summary>
    /// <param name="view">What its side knows now.</param>
    /// <param name="level">How well it thinks.</param>
    public void BeginPlan(SideView view, ComputerLevel level)
    {
        planner = planners[level];

        // Each plan has a number of its own, and it follows from the table. So the same duel always goes on in the same way.
        planner.Begin(view, new RandomNumbers((Seed * DuelSetup.MostThings) + view.GetPlayed().Length));

        // It always takes the same time, because a shorter one would tell something about its cards.
        stepsLeft = planning.CountSteps(level);
        isPlanned = false;
    }

    /// <summary>Thinks for one step of the game.</summary>
    public void Think()
    {
        stepsLeft--;

        if (planner is null || isPlanned)
        {
            return;
        }

        planner.Step(planning.SituationsPerStep);

        if (planner.IsDone)
        {
            Commands = [.. planner.Commands];
            Explanation = planner.Explain(ExplainedPlans);
            isPlanned = true;
        }
    }
}

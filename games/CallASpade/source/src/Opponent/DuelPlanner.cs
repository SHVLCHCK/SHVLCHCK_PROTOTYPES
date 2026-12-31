// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.CallASpade.Opponent;

/// <summary>Plans turns in one way of playing, such as a level. It gets nothing but the view of a side.</summary>
internal sealed class DuelPlanner
{
    private readonly TurnPlannerSettings settings;
    private readonly DuelJudge judge;
    private readonly DuelGuesser guesser;
    private readonly Duel[] guesses;
    private readonly TurnPlanner<Duel, DuelCommand> planner;
    private Side side;

    /// <param name="setup">The cards and treasures.</param>
    /// <param name="settings">How much it compares.</param>
    /// <param name="guessCount">How many hands of the other one it tries.</param>
    /// <param name="weights">What is important to it.</param>
    public DuelPlanner(DuelSetup setup, TurnPlannerSettings settings, int guessCount, JudgeWeights weights)
    {
        this.settings = settings;
        judge = new DuelJudge(setup, weights);
        guesser = new DuelGuesser(setup);
        guesses = [.. Enumerable.Range(0, guessCount).Select(_ => new Duel(setup))];
        planner = new TurnPlanner<Duel, DuelCommand>(new DuelTurnGame(setup, judge));
    }

    public bool IsDone => planner.IsDone;

    /// <summary>How many situations it has looked at for this plan.</summary>
    public int Situations => planner.SituationCount;

    /// <summary>The cards that it wants to play, once it is done.</summary>
    public IReadOnlyList<DuelCommand> Commands => planner.ChosenPlan.Moves;

    /// <summary>Begins to think.</summary>
    /// <param name="view">What its side knows. It has to be its turn.</param>
    /// <param name="random">Guesses what is hidden, and chooses between turns that are almost equally good.</param>
    public void Begin(SideView view, RandomNumbers random)
    {
        if (view.Turn != view.Side || view.IsOver)
        {
            throw new ArgumentException($"The side {view.Side} can plan only in its own turn.", nameof(view));
        }

        side = view.Side;
        guesser.Guess(view, random, guesses);
        planner.BeginWithGuesses(guesses, settings, random);
    }

    /// <summary>Goes on thinking.</summary>
    /// <param name="mostSituations">How many situations it may look at now.</param>
    public void Step(int mostSituations)
    {
        planner.Step(mostSituations);
    }

    /// <summary>Gives the best turns with their reasons, the best one first.</summary>
    /// <param name="count">How many to give at the most.</param>
    public IReadOnlyList<PlanReason> Explain(int count)
    {
        // Chance can choose a turn that is not among the first ones.
        IEnumerable<int> numbers = Enumerable.Range(0, Math.Min(count, planner.Plans.Count));

        if (planner.ChosenIndex >= count)
        {
            numbers = numbers.SkipLast(1).Append(planner.ChosenIndex);
        }

        // Everything that is judged can be seen, so it is the same in every guess.
        Judgment before = judge.Judge(guesses[0], side);
        return [.. numbers.Select(number => Explain(planner.Plans[number], before, number == planner.ChosenIndex))];
    }

    private PlanReason Explain(TurnPlan<Duel, DuelCommand> plan, Judgment before, bool isChosen)
    {
        Judgment after = plan.IsAnswered
            ? plan.Outcomes.Aggregate(default(Judgment), (sum, outcome) => sum + judge.Judge(outcome.Situation, side)) / plan.Outcomes.Count
            : judge.Judge(plan.Situation, side);
        return new PlanReason(
            [.. plan.Moves],
            [.. plan.Outcomes.Select(outcome => outcome.Answer.ToArray())],
            plan.Score - before.Score,
            after - before,
            isChosen);
    }
}

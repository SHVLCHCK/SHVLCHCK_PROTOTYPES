// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>
/// Plans one turn for a side. It gets only what the side sees and remembers, so it cannot know more than a player could. It can play
/// either side.
/// </summary>
internal sealed class SidePlanner
{
    private readonly ImaginedBattle imagined;
    private readonly BattleJudge judge;
    private readonly TurnPlanner<Battle, PieceAction> planner;
    private readonly Side side;

    /// <summary>Begins to think.</summary>
    /// <param name="view">What the side sees and remembers. It has to be its turn.</param>
    /// <param name="notes">What it remembers for looking for the others.</param>
    /// <param name="judgeSettings">What is important to it.</param>
    /// <param name="plannerSettings">How much it compares.</param>
    /// <param name="random">Chooses between plans that are almost equally good.</param>
    /// <param name="habit">What the side allows itself, or null for everything.</param>
    public SidePlanner(
        SideView view, SideNotes notes, JudgeSettings judgeSettings, TurnPlannerSettings plannerSettings, RandomNumbers random, Habit? habit = null)
    {
        if (view.Turn != view.Side)
        {
            throw new ArgumentException($"The {view.Side} can plan only when it is their turn.", nameof(view));
        }

        side = view.Side;
        imagined = new ImaginedBattle(view);
        judge = new BattleJudge(imagined.Start, judgeSettings, SearchGoal.Find(imagined.Start, side, notes));
        planner = new TurnPlanner<Battle, PieceAction>(new BattleTurnGame(imagined.Start, judge, habit));

        // Whoever has lost all patience no longer thinks about the answer. Otherwise two who are left could wait for each other forever,
        // because whoever comes closer is struck first.
        bool isPatient = judgeSettings.GetCautionLeft(view.Round) > 0;
        planner.Begin(imagined.Start, isPatient ? plannerSettings : plannerSettings with { PlansAnswered = 0 }, random);
    }

    public bool IsDone => planner.IsDone;

    /// <summary>Goes on thinking.</summary>
    /// <param name="mostSituations">How many situations it may look at now.</param>
    /// <returns>How many it has looked at.</returns>
    public int Step(int mostSituations)
    {
        return planner.Step(mostSituations);
    }

    /// <summary>Says whether it knew about somebody when it began. Whoever appears afterwards can change everything.</summary>
    public bool Knows(int piece)
    {
        return imagined.Knows(piece);
    }

    /// <summary>Lists the commands of the chosen plan, with the numbers of the real battle.</summary>
    public IReadOnlyList<BattleCommand> ListCommands()
    {
        return ToCommands(planner.ChosenPlan.Moves);
    }

    /// <summary>Gives the best plans with the reasons for their scores, the best one first.</summary>
    /// <param name="count">How many to give at the most.</param>
    public IReadOnlyList<PlanReason> Explain(int count)
    {
        Judgment before = judge.Judge(imagined.Start, side);

        // Chance can choose a plan that is not among the first ones.
        IEnumerable<int> numbers = Enumerable.Range(0, Math.Min(count, planner.Plans.Count));

        if (planner.ChosenIndex >= count)
        {
            numbers = numbers.SkipLast(1).Append(planner.ChosenIndex);
        }

        return [.. numbers.Select(number =>
        {
            TurnPlan<Battle, PieceAction> plan = planner.Plans[number];
            Judgment reasons = judge.Judge(plan.Situation, side) - before;
            return new PlanReason(ToCommands(plan.Moves), ToCommands(plan.Answer), plan.Score, reasons, number == planner.ChosenIndex);
        })];
    }

    private List<BattleCommand> ToCommands(IReadOnlyList<PieceAction> moves)
    {
        List<BattleCommand> commands = [];

        foreach (PieceAction move in moves)
        {
            if (move.Way is BattleCommand way)
            {
                commands.Add(imagined.ToReal(way));
            }

            commands.Add(imagined.ToReal(move.Last));
        }

        return commands;
    }
}

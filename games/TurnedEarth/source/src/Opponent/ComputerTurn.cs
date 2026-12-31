// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>
/// Thinks through one whole turn of the computer before anything of it is shown. It plays the turn on a copy of the battle, with the
/// real rules, and plans again when somebody comes into sight whom it did not know about.
/// </summary>
/// <remarks>
/// Everything is thought through first, so that the picture never has to wait between two of the commands. Somebody who looks at the
/// picture could learn from such a pause that something happens in the dark.
/// <para>
/// The badger is always the first of its side: it does what it announced, and announces what comes next. Then the others plan, who
/// know it.
/// </para>
/// <para>The plans are made from what the side sees at that moment. The copy only does what they say, as the real battle would.</para>
/// </remarks>
internal sealed class ComputerTurn
{
    /// <summary>How many of the best plans it explains.</summary>
    private const int ExplainedPlans = 3;

    /// <summary>With fewer situations than this it is not worth planning again.</summary>
    private const int FewestSituations = 50;

    private readonly Battle rehearsal;
    private readonly BattleRules rules;
    private readonly SideView view;
    private readonly SideNotes notes;
    private readonly JudgeSettings judgeSettings;
    private readonly TurnPlannerSettings plannerSettings;
    private readonly RandomNumbers random;
    private readonly Habit? habit;
    private readonly List<BattleCommand> commands = [];
    private readonly int round;
    private SidePlanner? planner;
    private bool hasBadgerActed;

    /// <param name="battle">The battle. It does not change.</param>
    /// <param name="notes">What the side remembers. It goes on with what the side sees in this turn.</param>
    /// <param name="judgeSettings">What is important to the side.</param>
    /// <param name="plannerSettings">How much it compares in the whole turn.</param>
    /// <param name="random">Chooses between plans that are almost equally good.</param>
    /// <param name="habit">What the side allows itself, or null for everything. The computer of the game never has one.</param>
    public ComputerTurn(
        Battle battle, SideNotes notes, JudgeSettings judgeSettings, TurnPlannerSettings plannerSettings, RandomNumbers random, Habit? habit = null)
    {
        rehearsal = battle.Copy();
        rules = new BattleRules(battle.Setup);
        view = new SideView(battle, battle.Turn);
        round = battle.Round;
        this.notes = notes;
        this.judgeSettings = judgeSettings;
        this.plannerSettings = plannerSettings;
        this.random = random;
        this.habit = habit;
        IsDone = battle.Winner is not null;
    }

    /// <summary>The commands of the turn. They are complete when it is done.</summary>
    public IReadOnlyList<BattleCommand> Commands => commands;

    public bool IsDone { get; private set; }

    /// <summary>How many situations it has looked at. It is never more than the limit of the level.</summary>
    public int Situations { get; private set; }

    /// <summary>How often it made a plan. It is more than 1 when somebody came into sight.</summary>
    public int PlanCount { get; private set; }

    /// <summary>The best plans of the first time that it planned in this turn, with their reasons.</summary>
    public IReadOnlyList<PlanReason> Explanation { get; private set; } = [];

    private bool IsStillItsTurn => rehearsal.Winner is null && rehearsal.Turn == view.Side && rehearsal.Round == round;

    /// <summary>Goes on thinking.</summary>
    /// <param name="mostSituations">How many situations it may look at now.</param>
    public void Step(int mostSituations)
    {
        int left = mostSituations;

        if (!IsDone && !hasBadgerActed)
        {
            hasBadgerActed = true;
            LeadBadger();
        }

        while (!IsDone && left > 0)
        {
            planner ??= BeginToPlan();

            if (planner is null)
            {
                EndTurn();
                return;
            }

            int looked = planner.Step(left);
            left -= looked;
            Situations += looked;

            if (planner.IsDone)
            {
                Rehearse(planner);
                planner = null;
            }
        }
    }

    private void LeadBadger()
    {
        int badger = rehearsal.Setup.Badger;

        if (badger == Battle.Nobody || rehearsal.GetSide(badger) != view.Side)
        {
            return;
        }

        if (rehearsal.HasToCarryOut)
        {
            Do(BattleCommand.CarryOut(badger));
        }

        if (IsStillItsTurn && BattleRules.CheckPiece(rehearsal, badger) == Refusal.None)
        {
            Do(BadgerMind.Choose(view, random));
        }

        IsDone = !IsStillItsTurn;
    }

    private SidePlanner? BeginToPlan()
    {
        int left = plannerSettings.MostSituations - Situations;

        // In the dark somebody can come into sight at any time, so some of the thinking is kept for that.
        int most = rehearsal.Setup.HasHiddenAreas ? left / 2 : left;

        if (most < FewestSituations)
        {
            return null;
        }

        PlanCount++;
        view.Update(rehearsal);
        return new SidePlanner(view, notes, judgeSettings, plannerSettings with { MostSituations = most }, random, habit);
    }

    /// <summary>Does the commands of a plan until it is over or something happens that it did not know about.</summary>
    private void Rehearse(SidePlanner finished)
    {
        if (Explanation.Count == 0)
        {
            Explanation = finished.Explain(ExplainedPlans);
        }

        foreach (BattleCommand command in finished.ListCommands())
        {
            if (rules.Check(rehearsal, command) != Refusal.None)
            {
                return;
            }

            Do(command);

            if (!IsStillItsTurn)
            {
                IsDone = true;
                return;
            }

            if (SeesSomebodyNew(finished))
            {
                return;
            }
        }

        // The limit was reached before everybody had something to do.
        EndTurn();
    }

    private void EndTurn()
    {
        Do(BattleCommand.EndTurn);
        IsDone = true;
    }

    private void Do(BattleCommand command)
    {
        rules.Do(rehearsal, command);
        commands.Add(command);
        view.Update(rehearsal);
        notes.Update(view);
    }

    private bool SeesSomebodyNew(SidePlanner finished)
    {
        foreach (SeenPiece piece in view.Pieces)
        {
            if (piece.Side != view.Side && !finished.Knows(piece.Number))
            {
                return true;
            }
        }

        return false;
    }
}

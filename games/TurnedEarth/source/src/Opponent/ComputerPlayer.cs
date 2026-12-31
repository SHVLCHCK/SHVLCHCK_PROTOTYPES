// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>Leads one side through a battle. It remembers what its side has seen, and thinks a little in each step of the game.</summary>
internal sealed class ComputerPlayer : ITurnLeader
{
    private readonly JudgeSettings judgeSettings;
    private readonly int situationsPerStep;
    private readonly SideNotes notes;
    private RandomNumbers random;
    private ComputerTurn? turn;
    private int stepsLeft;

    /// <param name="view">What its side knows at the beginning.</param>
    /// <param name="judgeSettings">What is important to it.</param>
    /// <param name="situationsPerStep">How many situations it looks at in one step.</param>
    /// <param name="random">Chooses between plans that are almost equally good.</param>
    public ComputerPlayer(SideView view, JudgeSettings judgeSettings, int situationsPerStep, RandomNumbers random)
    {
        Side = view.Side;
        this.judgeSettings = judgeSettings;
        this.situationsPerStep = situationsPerStep;
        this.random = random;
        notes = new SideNotes(view);
    }

    public Side Side { get; }

    /// <summary>What it has seen, for saving a battle.</summary>
    public SideNotes Notes => notes;

    /// <summary>Uses other random numbers from its next turn on, so that a battle that was saved goes on the same way.</summary>
    public void UseRandom(RandomNumbers numbers)
    {
        random = numbers;
    }

    /// <summary>True when the whole turn is thought through.</summary>
    public bool IsReady => turn is { IsDone: true } && stepsLeft <= 0;

    /// <summary>The commands of the turn. They count once it is ready.</summary>
    public IReadOnlyList<BattleCommand> Commands => turn?.Commands ?? [];

    /// <summary>How many situations it has looked at in its last turn.</summary>
    public int Situations => turn?.Situations ?? 0;

    /// <summary>How often it made a plan in its last turn.</summary>
    public int PlanCount => turn?.PlanCount ?? 0;

    /// <summary>The best plans of its last turn, with their reasons.</summary>
    public IReadOnlyList<PlanReason> Explanation => turn?.Explanation ?? [];

    /// <summary>Counts how many steps of the game it thinks before a turn when areas are hidden.</summary>
    public static int CountSteps(TurnPlannerSettings settings, int situationsPerStep)
    {
        return ((settings.MostSituations - 1) / situationsPerStep) + 1;
    }

    /// <summary>Begins to think about a turn.</summary>
    /// <param name="battle">The battle, in which its side has the turn. It does not change.</param>
    /// <param name="settings">How much to compare.</param>
    public void BeginTurn(Battle battle, TurnPlannerSettings settings)
    {
        turn = new ComputerTurn(battle, notes, judgeSettings, settings, random);

        // Where something is hidden, it always takes the same time, because a shorter one would tell how much the computer sees.
        stepsLeft = battle.Setup.HasHiddenAreas ? CountSteps(settings, situationsPerStep) : 0;
    }

    /// <summary>Thinks for one step of the game.</summary>
    public void Think()
    {
        turn?.Step(situationsPerStep);
        stepsLeft--;
    }

    /// <summary>Writes down what its side sees in the turn of the others.</summary>
    public void Watch(SideView view)
    {
        notes.Update(view);
    }
}

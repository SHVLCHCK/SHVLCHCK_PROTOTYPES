// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.TurnedEarth.Balance.Players;

/// <summary>Plans each turn as the computer of the game does, from what the side sees and remembers.</summary>
/// <param name="judgeSettings">What is important to it.</param>
/// <param name="plannerSettings">How much it compares.</param>
/// <param name="random">Chooses between plans that are almost equally good.</param>
/// <param name="habit">What it allows itself, or null for everything.</param>
internal sealed class PlanningPlayer(JudgeSettings judgeSettings, TurnPlannerSettings plannerSettings, RandomNumbers random, Habit? habit = null)
    : ITestPlayer
{
    public IReadOnlyList<BattleCommand> PlanTurn(Battle battle, SideNotes notes)
    {
        ComputerTurn turn = new(battle, notes, judgeSettings, plannerSettings, random, habit);

        while (!turn.IsDone)
        {
            turn.Step(plannerSettings.MostSituations);
        }

        return turn.Commands;
    }
}

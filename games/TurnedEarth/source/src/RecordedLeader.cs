// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.TurnedEarth;

/// <summary>Leads both sides of a battle by doing once more what they did before.</summary>
internal sealed class RecordedLeader(RecordedBattle recorded) : ITurnLeader
{
    private readonly BattleRules rules = new(recorded.Setup);
    private readonly List<BattleCommand> commands = [];
    private int nextCommand;

    /// <summary>True when nothing is left to do.</summary>
    public bool IsOver => nextCommand >= recorded.Commands.Count;

    public bool IsReady => true;

    public IReadOnlyList<BattleCommand> Commands => commands;

    /// <summary>Takes the commands up to the end of the turn.</summary>
    public void BeginTurn(Battle battle, TurnPlannerSettings settings)
    {
        Battle rehearsal = battle.Copy();
        commands.Clear();

        while (!IsOver && rehearsal.Winner is null && rehearsal.Turn == battle.Turn && rehearsal.Round == battle.Round)
        {
            BattleCommand command = recorded.Commands[nextCommand];
            rules.Do(rehearsal, command);
            commands.Add(command);
            nextCommand++;
        }
    }

    public void Think()
    {
        // Everything is known already.
    }
}

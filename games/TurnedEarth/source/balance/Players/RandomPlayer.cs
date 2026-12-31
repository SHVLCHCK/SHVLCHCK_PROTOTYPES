// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Balance.Players;

/// <summary>
/// Does anything that is allowed, until nobody of the side can do more. Which commands are allowed never depends on what is hidden.
/// </summary>
internal sealed class RandomPlayer(BattleSetup setup, RandomNumbers random) : ITestPlayer
{
    private readonly BattleRules rules = new(setup);
    private readonly List<BattleCommand> allowed = [];

    public IReadOnlyList<BattleCommand> PlanTurn(Battle battle, SideNotes notes)
    {
        Battle rehearsal = battle.Copy();
        SideView view = new(battle, battle.Turn);
        List<BattleCommand> commands = [];

        while (rehearsal.Winner is null && rehearsal.Turn == battle.Turn && rehearsal.Round == battle.Round)
        {
            rules.ListCommands(rehearsal, allowed);

            // Going to and fro would only take time, and ending the turn early would make this player weaker than chance.
            allowed.RemoveAll(command => command.Kind is CommandKind.TakeBack or CommandKind.EndTurn);
            BattleCommand command = allowed.Count > 0 ? random.Pick(allowed) : BattleCommand.EndTurn;
            rules.Do(rehearsal, command);
            commands.Add(command);
            view.Update(rehearsal);
            notes.Update(view);
        }

        return commands;
    }
}

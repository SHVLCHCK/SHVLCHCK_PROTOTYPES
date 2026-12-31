// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Balance.Players;

/// <summary>Leads one side through a battle without a person.</summary>
internal interface ITestPlayer
{
    /// <summary>Decides on a whole turn. The answer never depends on something that the side cannot see.</summary>
    /// <param name="battle">The battle, in which the side has its turn. It does not change.</param>
    /// <param name="notes">What the side remembers. It goes on with what the side sees in this turn.</param>
    IReadOnlyList<BattleCommand> PlanTurn(Battle battle, SideNotes notes);
}

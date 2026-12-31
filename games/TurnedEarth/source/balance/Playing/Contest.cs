// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Balance.Players;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Balance.Playing;

/// <summary>Two test players who play the same battle many times. Together with a number, its name says exactly what happens.</summary>
/// <param name="Name">Its name for the commands and the report, such as <c>orchard-careful</c>.</param>
/// <param name="Battle">What they play.</param>
/// <param name="Tested">The player whose results count.</param>
/// <param name="Opponent">The one on the other side.</param>
internal sealed record Contest(string Name, MeasuredBattle Battle, PlayerRole Tested, PlayerRole Opponent)
{
    /// <summary>
    /// True when the tested player leads the villagers only in every second battle, and the raiders in the others. Then it does not
    /// matter which side begins.
    /// </summary>
    public bool SwapsSides { get; init; }

    /// <summary>Says which side the tested player leads in a battle.</summary>
    public Side GetTestedSide(int number)
    {
        return SwapsSides && number % 2 == 0 ? Side.Raiders : Side.Villagers;
    }

    /// <summary>Gives who leads a side in a battle.</summary>
    public PlayerRole GetRole(int number, Side side)
    {
        return side == GetTestedSide(number) ? Tested : Opponent;
    }
}

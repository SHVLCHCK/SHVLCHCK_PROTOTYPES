// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Balance.Playing;

/// <summary>A battle that is played many times.</summary>
/// <param name="Name">Its short name in <c>fairness.json</c>.</param>
/// <param name="Setup">The battle as its file describes it.</param>
/// <param name="LastRound">The round after which it is over, also when nobody has won.</param>
/// <param name="IsMirrored">True when both sides have the same people on a map that looks the same after half a turn.</param>
internal sealed record MeasuredBattle(string Name, BattleSetup Setup, int LastRound, bool IsMirrored)
{
    /// <summary>The file of the battle in the data of the game, or null for one that a test made.</summary>
    public string? File { get; init; }
}

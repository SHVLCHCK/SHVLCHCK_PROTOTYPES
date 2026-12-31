// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth;

/// <summary>A battle that was played before, so that somebody can watch it.</summary>
/// <param name="Setup">What it began with.</param>
/// <param name="Commands">Everything that both sides did.</param>
/// <param name="EndText">What the player reads when it is over and nobody has won.</param>
internal sealed record RecordedBattle(BattleSetup Setup, IReadOnlyList<BattleCommand> Commands, string EndText)
{
    /// <summary>The file that the battle began with, for its name and goal, or null for the first battle of the game.</summary>
    public string? BattleFile { get; init; }
}

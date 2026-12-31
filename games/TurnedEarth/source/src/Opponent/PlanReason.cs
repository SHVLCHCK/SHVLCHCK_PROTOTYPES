// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>One of the best plans, with the reasons for its score, for whoever wants to know why the computer plays as it does.</summary>
/// <param name="Commands">The commands of the turn, with the numbers of the real battle.</param>
/// <param name="Answer">The commands of the best answer that it imagined. It is empty when it imagined none.</param>
/// <param name="Score">How good the situation is afterwards.</param>
/// <param name="Reasons">What gets better and what gets worse for each question, compared with the beginning of the turn.</param>
/// <param name="IsChosen">True for the plan that it takes.</param>
internal sealed record PlanReason(
    IReadOnlyList<BattleCommand> Commands, IReadOnlyList<BattleCommand> Answer, int Score, Judgment Reasons, bool IsChosen);

// 261227_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Opponent;

/// <summary>A turn that the computer thought about, and why it is good or bad.</summary>
/// <param name="Commands">The cards of the turn.</param>
/// <param name="Answers">The best answer of the other one in each guess, or nothing when it did not think about one.</param>
/// <param name="Score">How much better or worse it makes the situation, on average.</param>
/// <param name="Reasons">What the score comes from. Each part is rounded, so their sum can be a little different.</param>
/// <param name="IsChosen">True for the turn that it plays.</param>
internal sealed record PlanReason(
    IReadOnlyList<DuelCommand> Commands,
    IReadOnlyList<IReadOnlyList<DuelCommand>> Answers,
    int Score,
    Judgment Reasons,
    bool IsChosen);

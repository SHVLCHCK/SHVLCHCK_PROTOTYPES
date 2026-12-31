// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Opponent;

/// <summary>Who plays at the back of the table.</summary>
/// <param name="IsComputer">True for the computer. Otherwise one person plays both sides.</param>
/// <param name="Level">How well the computer thinks.</param>
/// <param name="Seed">The number from which the guesses of the computer follow. It is never the one from which the cards were shuffled.</param>
internal readonly record struct OpponentChoice(bool IsComputer, ComputerLevel Level, int Seed);

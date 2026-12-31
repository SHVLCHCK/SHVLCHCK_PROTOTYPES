// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Rules;

/// <summary>Playing one card, which is all that somebody can do in a duel. Nothing else changes one.</summary>
/// <param name="Card">The number of the card in <see cref="DuelSetup.Cards"/>.</param>
/// <param name="Hole">The hole from 0, or <see cref="Duel.EveryHole"/> for a card that does the same everywhere.</param>
/// <param name="Digs">How deep the claw digs, or 0 for every other card.</param>
internal readonly record struct DuelCommand(int Card, int Hole, int Digs = 0);

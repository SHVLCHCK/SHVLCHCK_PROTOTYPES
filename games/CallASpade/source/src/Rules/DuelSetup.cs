// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Rules;

/// <summary>What a duel is played with. It never changes while the duel goes on.</summary>
/// <param name="Cards">Every card. Its place in this list is the number by which commands and hands name it.</param>
/// <param name="Treasures">Every treasure.</param>
/// <param name="Numbers">What the cards without a number do.</param>
/// <param name="HandSize">How many cards both hold.</param>
internal sealed record DuelSetup(IReadOnlyList<Card> Cards, IReadOnlyList<Treasure> Treasures, CardNumbers Numbers, int HandSize)
{
    /// <summary>A situation keeps the numbers of cards and treasures in bytes, so that it can be copied quickly.</summary>
    public const int MostThings = 250;

    /// <summary>Says what makes a duel impossible.</summary>
    /// <returns>The mistakes, or an empty list.</returns>
    public IReadOnlyList<string> FindMistakes()
    {
        List<string> mistakes = [];
        int cardsForBothHands = HandSize * SideExtensions.Count;

        if (Cards.Count < cardsForBothHands || Cards.Count > MostThings)
        {
            mistakes.Add($"There are {Cards.Count} cards, but there must be from {cardsForBothHands}, so that both can fill their hand, to {MostThings}.");
        }

        if (Treasures.Count < Duel.HoleCount || Treasures.Count > MostThings)
        {
            mistakes.Add($"There are {Treasures.Count} treasures, but there must be from {Duel.HoleCount}, one for each hole, to {MostThings}.");
        }

        if (Numbers.ClawLeast > Numbers.ClawMost)
        {
            mistakes.Add($"The claw digs at least {Numbers.ClawLeast}, which is more than its most, {Numbers.ClawMost}.");
        }

        return mistakes;
    }

    /// <summary>Says whether a duel with another setup can go on with this one, because the same cards and treasures are in it.</summary>
    public bool CanTakeOver(DuelSetup other)
    {
        return HandSize == other.HandSize && Cards.SequenceEqual(other.Cards) && Treasures.SequenceEqual(other.Treasures);
    }
}

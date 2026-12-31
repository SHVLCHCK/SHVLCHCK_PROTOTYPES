// 261227_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>Puts the deck, the treasures and the cards of one or two guests together.</summary>
internal static class DuelReader
{
    private static readonly Tool[] Tools = [Tool.Shovel, Tool.Pick, Tool.Hoe];

    /// <exception cref="Core.ShvlchckException">Thrown when no game can be played with these numbers.</exception>
    public static DuelSetup Read(DeckFile deck, TreasuresFile treasures, Guest guest, Guest? lender = null)
    {
        DuelSetup setup = new(
            [
                .. CreateDiggingCards(deck),
                .. Repeat(CardKind.Heap, deck.Heaps),
                .. Repeat((CardKind)guest.Card, guest.Count),
                .. lender is null ? [] : Repeat((CardKind)lender.Card, lender.Count),
            ],
            [.. treasures.Treasures.Select(entry => new Treasure(entry.Name, entry.Depth, entry.Worth))],
            new CardNumbers(deck.HeapDepth, deck.CakeHoney, deck.HammerDepth, deck.ClawLeast, deck.ClawMost),
            deck.HandSize);

        return setup.FindMistakes() is { Count: > 0 } mistakes
            ? throw DataMistake.In($"{DeckFile.FileName}, {TreasuresFile.FileName} and {GuestsFile.FileName}", mistakes)
            : setup;
    }

    private static IEnumerable<Card> CreateDiggingCards(DeckFile deck)
    {
        return
            from tool in Tools
            from number in Enumerable.Range(1, deck.HighestNumber)
            from copy in Enumerable.Range(0, deck.Copies)
            select new Card(CardKind.Digging, number, tool);
    }

    private static IEnumerable<Card> Repeat(CardKind kind, int count)
    {
        return Enumerable.Repeat(new Card(kind), count);
    }
}

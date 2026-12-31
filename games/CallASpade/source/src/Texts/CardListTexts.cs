// 261227_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Texts;

/// <summary>Writes lists of cards: those that the player has not seen yet, and after a game all that stayed hidden.</summary>
internal static class CardListTexts
{
    /// <summary>Lists the cards that are still out, as far as one side knows: neither played nor in a hand that it sees.</summary>
    public static string DescribeUnseen(DuelTexts texts, CardListPage page, SideView view)
    {
        HashSet<byte> seen = [.. view.GetPlayed(), .. view.GetHand(), .. view.GetOtherHand()];
        IEnumerable<Card> unseen = Enumerable.Range(0, view.Setup.Cards.Count)
            .Where(number => !seen.Contains((byte)number))
            .Select(number => view.Setup.Cards[number]);
        return $"{page.Unseen}\n{Describe(texts, page, unseen)}";
    }

    /// <summary>Lists both hands and the rest of the deck of a game that is over.</summary>
    public static string DescribeAfter(DuelTexts texts, CardListPage page, Duel duel)
    {
        List<string> parts = [];

        foreach (Side side in (Side[])[Side.Near, Side.Far])
        {
            parts.Add(DuelTexts.Fill(page.HandOf, ("side", texts.GetName(side))));
            parts.Add(Describe(texts, page, Faces(duel, duel.GetHand(side))));
        }

        parts.Add(page.NotDrawn);
        parts.Add(Describe(texts, page, Faces(duel, duel.GetDeck())));
        return string.Join('\n', parts);
    }

    private static List<Card> Faces(Duel duel, ReadOnlySpan<byte> numbers)
    {
        List<Card> cards = [];

        foreach (byte number in numbers)
        {
            cards.Add(duel.Setup.Cards[number]);
        }

        return cards;
    }

    /// <summary>One line for each tool with its numbers, and one for all other cards with how many there are of each.</summary>
    private static string Describe(DuelTexts texts, CardListPage page, IEnumerable<Card> cards)
    {
        List<Card> all = [.. cards];

        if (all.Count == 0)
        {
            return page.Nothing;
        }

        List<string> lines = [.. all
            .Where(card => card.Kind == CardKind.Digging)
            .GroupBy(card => card.Tool)
            .OrderBy(group => group.Key)
            .Select(group => DuelTexts.Fill(
                page.ToolLine,
                ("tool", texts.GetToolName(group.Key)),
                ("numbers", string.Join(", ", group.Select(card => card.Number).Order()))))];
        string others = string.Join(", ", all
            .Where(card => card.Kind != CardKind.Digging)
            .GroupBy(card => card.Kind)
            .OrderBy(group => group.Key)
            .Select(group => DuelTexts.Fill(page.Others, ("count", group.Count()), ("card", texts.GetKindName(group.Key)))));

        if (others.Length > 0)
        {
            lines.Add(others);
        }

        return string.Join('\n', lines);
    }
}

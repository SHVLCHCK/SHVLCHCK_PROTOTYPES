// 261227_code
// 261227_documentation
using System.Runtime.InteropServices;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Opponent;

/// <summary>
/// Makes up duels that could be true for somebody who knows only a <see cref="SideView"/>. It counts which cards are still out, as a
/// careful player does, and chance deals them to the other hand and the deck.
/// </summary>
internal sealed class DuelGuesser(DuelSetup setup)
{
    private readonly bool[] isCardKnown = new bool[setup.Cards.Count];
    private readonly bool[] isTreasureKnown = new bool[setup.Treasures.Count];
    private readonly List<byte> hiddenCards = [];
    private readonly List<byte> hiddenTreasures = [];

    /// <summary>Fills duels with guesses.</summary>
    /// <param name="view">What the side knows. Nothing else is looked at.</param>
    /// <param name="random">Deals the cards. It must not have anything to do with how the real ones were shuffled.</param>
    /// <param name="guesses">The duels to fill.</param>
    public void Guess(SideView view, RandomNumbers random, IReadOnlyList<Duel> guesses)
    {
        ListHiddenCards(view);
        ListHiddenTreasures(view);

        for (int index = 0; index < guesses.Count; index++)
        {
            random.Shuffle(hiddenCards);
            random.Shuffle(hiddenTreasures);
            guesses[index].Imagine(view, CollectionsMarshal.AsSpan(hiddenCards), CollectionsMarshal.AsSpan(hiddenTreasures));
        }
    }

    private static void Mark(bool[] isKnown, ReadOnlySpan<byte> numbers)
    {
        foreach (byte number in numbers)
        {
            isKnown[number] = true;
        }
    }

    private static void ListOthers(bool[] isKnown, List<byte> others)
    {
        others.Clear();

        for (int number = 0; number < isKnown.Length; number++)
        {
            if (!isKnown[number])
            {
                others.Add((byte)number);
            }
        }
    }

    private void ListHiddenCards(SideView view)
    {
        Array.Clear(isCardKnown);
        Mark(isCardKnown, view.GetHand());
        Mark(isCardKnown, view.GetOtherHand());
        Mark(isCardKnown, view.GetPlayed());
        ListOthers(isCardKnown, hiddenCards);
    }

    private void ListHiddenTreasures(SideView view)
    {
        for (int treasure = 0; treasure < isTreasureKnown.Length; treasure++)
        {
            isTreasureKnown[treasure] = view.GetOwner(treasure) is not null;
        }

        for (int hole = 0; hole < Duel.HoleCount; hole++)
        {
            if (view.GetHole(hole).HasTreasure)
            {
                isTreasureKnown[view.GetHole(hole).Treasure] = true;
            }
        }

        ListOthers(isTreasureKnown, hiddenTreasures);
    }
}

// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Dragging;
using Shvlchck.Games.CallASpade.Drawing;
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade;

/// <summary>Tells dragging about the cards and holes: the cards of a person whose turn it is can be picked up, and every open hole accepts them.</summary>
internal sealed class CardDragTable(TableLayout layout, Duel duel) : IDragGame<int, int>
{
    private static readonly int[] Holes = [.. Enumerable.Range(0, Duel.HoleCount)];

    private readonly List<int> cards = [];

    /// <summary>The numbers of the cards that can be picked up.</summary>
    public IReadOnlyList<int> Things => cards;

    public IReadOnlyList<int> Places => Holes;

    /// <summary>Looks at the hand again after a card was played.</summary>
    /// <param name="isPlayersTurn">False while the computer plays. Then nothing can be picked up.</param>
    public void Update(bool isPlayersTurn)
    {
        cards.Clear();

        if (duel.IsOver || !isPlayersTurn)
        {
            return;
        }

        foreach (byte card in duel.GetHand(duel.Turn))
        {
            cards.Add(card);
        }
    }

    public int? FindThing(Vector2 mouse, ScreenSize screen)
    {
        return layout.FindCardInHand(mouse, screen, duel.Turn, cards.Count) is int index ? cards[index] : null;
    }

    public int? FindPlace(Vector2 mouse, ScreenSize screen)
    {
        return layout.FindHole(mouse, screen);
    }

    /// <summary>A card that digs everywhere is put into an open hole too, so that the picture always means the same.</summary>
    public bool CanDrop(int thing, int place)
    {
        return duel.IsOpen(place);
    }
}

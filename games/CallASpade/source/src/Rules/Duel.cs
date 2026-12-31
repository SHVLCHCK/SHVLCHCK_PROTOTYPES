// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.CallASpade.Rules;

/// <summary>
/// One situation of a duel: the holes, both hands, the deck and the honey. It knows nothing about drawing, input and time, and holds
/// everything that can change, so a copy is the whole situation.
/// </summary>
/// <remarks>
/// Only <see cref="DuelRules.Play"/> changes one. Copying makes no garbage, so that a computer player can try thousands of them.<br/>
/// It holds what is hidden too. Whoever draws or plans for one side gets a <see cref="SideView"/>.
/// </remarks>
internal sealed class Duel
{
    /// <summary>The rules are made for four holes, so this is no number to change.</summary>
    public const int HoleCount = 4;

    /// <summary>Stands in a command for all holes together.</summary>
    public const int EveryHole = -1;

    private const byte Nobody = byte.MaxValue;

    /// <summary>The cards in the order in which they are drawn. Those before <see cref="drawnCount"/> are in hands or played.</summary>
    private readonly byte[] deck;

    /// <summary>The treasures in the order in which they come. Those before <see cref="shownTreasureCount"/> have been on the table.</summary>
    private readonly byte[] treasures;

    /// <summary>The <see cref="Side"/> that has each treasure, or <see cref="Nobody"/>.</summary>
    private readonly byte[] treasureOwners;

    private readonly byte[] played;
    private readonly byte[] hands;
    private readonly int[] handCounts = new int[SideExtensions.Count];
    private readonly int[] honey = new int[SideExtensions.Count];
    private readonly Hole[] holes = new Hole[HoleCount];
    private int drawnCount;
    private int shownTreasureCount;

    /// <summary>Makes room for a situation. <see cref="CopyFrom"/> or <see cref="Deal"/> fills it.</summary>
    public Duel(DuelSetup setup)
    {
        if (setup.FindMistakes() is [string mistake, ..])
        {
            throw new ArgumentException(mistake, nameof(setup));
        }

        Setup = setup;
        deck = new byte[setup.Cards.Count];
        played = new byte[setup.Cards.Count];
        treasures = new byte[setup.Treasures.Count];
        treasureOwners = new byte[setup.Treasures.Count];
        hands = new byte[setup.HandSize * SideExtensions.Count];
        FillWithNumbers(deck);
        FillWithNumbers(treasures);
        Array.Fill(treasureOwners, Nobody);
    }

    public DuelSetup Setup { get; }

    /// <summary>The number from which the cards and the treasures were shuffled. It says where everything is, so it is as hidden as the deck.</summary>
    public int Seed { get; private set; }

    /// <summary>Who had the first turn, and wins when both have the same.</summary>
    public Side Beginner { get; private set; }

    /// <summary>Whose turn it is.</summary>
    public Side Turn => (Side)(((int)Beginner + TurnNumber) % SideExtensions.Count);

    /// <summary>How many turns there were before this one, with those that were skipped.</summary>
    public int TurnNumber { get; private set; }

    /// <summary>True when a card of this turn asks for one more.</summary>
    public bool MustPlayOnceMore { get; private set; }

    /// <summary>True when the one whose turn it is looks through the spectacles, until the turn is over.</summary>
    public bool IsOtherHandSeen { get; private set; }

    /// <summary>How many turns were skipped after the last card, because nobody could play anything in them.</summary>
    public int SkippedTurns { get; private set; }

    public bool IsOver { get; private set; }

    /// <summary>Who has won, or null while the duel goes on.</summary>
    public Side? Winner
    {
        get
        {
            if (!IsOver)
            {
                return null;
            }

            int lead = GetHoney(Side.Near) - GetHoney(Side.Far);
            return lead == 0 ? Beginner : lead > 0 ? Side.Near : Side.Far;
        }
    }

    /// <summary>How many cards can still be drawn.</summary>
    public int DeckCount => deck.Length - drawnCount;

    /// <summary>How many treasures are not on the table yet.</summary>
    public int HiddenTreasureCount => treasures.Length - shownTreasureCount;

    public int PlayedCount { get; private set; }

    /// <summary>Shuffles the cards and the treasures, puts four treasures on the table, and gives both a full hand.</summary>
    /// <param name="setup">The cards and treasures.</param>
    /// <param name="seed">The number from which the order follows. This is the only chance in a duel.</param>
    /// <param name="beginner">Who has the first turn.</param>
    public static Duel Deal(DuelSetup setup, int seed, Side beginner)
    {
        Duel duel = new(setup) { Seed = seed, Beginner = beginner };
        RandomNumbers random = new(seed);
        random.Shuffle(duel.deck);
        random.Shuffle(duel.treasures);
        duel.LayTable();
        return duel;
    }

    /// <summary>Begins a duel without shuffling: cards and treasures come in the order of the setup, and the beginner gets the first cards.</summary>
    /// <remarks>It is for situations that somebody makes up, such as in tests.</remarks>
    public static Duel DealInOrder(DuelSetup setup, Side beginner)
    {
        Duel duel = new(setup) { Beginner = beginner };
        duel.LayTable();
        return duel;
    }

    /// <summary>Begins a duel with cards and treasures in a chosen order, such as for a game that teaches the rules.</summary>
    /// <param name="setup">The cards and treasures.</param>
    /// <param name="cardOrder">The number of every card, each once, in the order in which they are drawn.</param>
    /// <param name="treasureOrder">The number of every treasure, each once, in the order in which they come.</param>
    /// <param name="beginner">Who has the first turn.</param>
    /// <exception cref="ArgumentException">Thrown when an order does not have every number once.</exception>
    public static Duel DealPrepared(DuelSetup setup, ReadOnlySpan<byte> cardOrder, ReadOnlySpan<byte> treasureOrder, Side beginner)
    {
        Duel duel = new(setup) { Beginner = beginner };
        TakeOrder(cardOrder, duel.deck, nameof(cardOrder));
        TakeOrder(treasureOrder, duel.treasures, nameof(treasureOrder));
        duel.LayTable();
        return duel;
    }

    public Hole GetHole(int hole)
    {
        return holes[hole];
    }

    /// <summary>Says whether somebody can put a card into a hole in this turn.</summary>
    public bool IsOpen(int hole)
    {
        return holes[hole].HasTreasure && holes[hole].ClosedInTurn != TurnNumber;
    }

    /// <summary>Gives the numbers of the cards that somebody holds, in the order in which they were drawn.</summary>
    public ReadOnlySpan<byte> GetHand(Side side)
    {
        return hands.AsSpan((int)side * Setup.HandSize, handCounts[(int)side]);
    }

    /// <summary>Gives the numbers of the cards that were played, from the first to the last.</summary>
    public ReadOnlySpan<byte> GetPlayed()
    {
        return played.AsSpan(0, PlayedCount);
    }

    /// <summary>Gives the numbers of the cards that nobody has drawn, beginning with the next one.</summary>
    public ReadOnlySpan<byte> GetDeck()
    {
        return deck.AsSpan(drawnCount);
    }

    public int GetHoney(Side side)
    {
        return honey[(int)side];
    }

    /// <summary>Says who has a treasure, or null when it is still in the ground.</summary>
    public Side? GetOwner(int treasure)
    {
        return treasureOwners[treasure] == Nobody ? null : (Side)treasureOwners[treasure];
    }

    /// <summary>Takes over another situation of a duel with the same cards. It makes no garbage.</summary>
    public void CopyFrom(Duel other)
    {
        if (other.deck.Length != deck.Length || other.treasures.Length != treasures.Length || other.hands.Length != hands.Length)
        {
            throw new ArgumentException("The two duels do not have the same cards and treasures.", nameof(other));
        }

        other.deck.AsSpan().CopyTo(deck);
        other.treasures.AsSpan().CopyTo(treasures);
        other.treasureOwners.AsSpan().CopyTo(treasureOwners);
        other.played.AsSpan().CopyTo(played);
        other.hands.AsSpan().CopyTo(hands);
        other.handCounts.AsSpan().CopyTo(handCounts);
        other.honey.AsSpan().CopyTo(honey);
        other.holes.AsSpan().CopyTo(holes);
        drawnCount = other.drawnCount;
        shownTreasureCount = other.shownTreasureCount;
        Seed = other.Seed;
        Beginner = other.Beginner;
        TurnNumber = other.TurnNumber;
        MustPlayOnceMore = other.MustPlayOnceMore;
        IsOtherHandSeen = other.IsOtherHandSeen;
        SkippedTurns = other.SkippedTurns;
        IsOver = other.IsOver;
        PlayedCount = other.PlayedCount;
    }

    /// <summary>
    /// Becomes a situation that could be true for somebody who knows only a view. What the view does not have comes from a guess. It makes
    /// no garbage.
    /// </summary>
    /// <param name="view">What one side knows.</param>
    /// <param name="hiddenCards">
    /// Every card that the side does not see, in a guessed order. The first ones fill the other hand, and the others are the deck.
    /// </param>
    /// <param name="hiddenTreasures">Every treasure that has not been on the table, in a guessed order.</param>
    /// <exception cref="ArgumentException">Thrown when there are more or fewer cards or treasures than the view says.</exception>
    public void Imagine(SideView view, ReadOnlySpan<byte> hiddenCards, ReadOnlySpan<byte> hiddenTreasures)
    {
        int cardsToGuess = view.OtherHandCount - view.GetOtherHand().Length;

        if (hiddenCards.Length != view.DeckCount + cardsToGuess || hiddenTreasures.Length != view.HiddenTreasureCount)
        {
            throw new ArgumentException("The guess does not have as many cards and treasures as are hidden.", nameof(hiddenCards));
        }

        // The number of the shuffling is hidden, and nobody may find it here.
        Seed = 0;
        Beginner = view.Beginner;
        TurnNumber = view.TurnNumber;
        MustPlayOnceMore = view.MustPlayOnceMore;
        IsOtherHandSeen = view.IsOtherHandSeen;
        SkippedTurns = 0;
        IsOver = view.IsOver;
        PlayedCount = view.GetPlayed().Length;
        view.GetPlayed().CopyTo(played);
        SetHand(view.Side, view.GetHand(), []);
        SetHand(view.Side.GetOther(), view.GetOtherHand(), hiddenCards[..cardsToGuess]);
        ImagineDeck(hiddenCards[cardsToGuess..]);
        ImagineTreasures(view, hiddenTreasures);
        honey[(int)Side.Near] = view.GetHoney(Side.Near);
        honey[(int)Side.Far] = view.GetHoney(Side.Far);
    }

    /// <summary>Goes on with other numbers for the cards, after the data files were read again.</summary>
    /// <param name="setup">The same cards and treasures, as <see cref="DuelSetup.CanTakeOver"/> says.</param>
    public Duel ContinueWith(DuelSetup setup)
    {
        Duel duel = new(setup);
        duel.CopyFrom(this);
        return duel;
    }

    /// <summary>Says whether two situations are the same, also in what is hidden.</summary>
    public bool IsSameAs(Duel other)
    {
        return Seed == other.Seed
            && Beginner == other.Beginner
            && TurnNumber == other.TurnNumber
            && MustPlayOnceMore == other.MustPlayOnceMore
            && IsOtherHandSeen == other.IsOtherHandSeen
            && SkippedTurns == other.SkippedTurns
            && IsOver == other.IsOver
            && shownTreasureCount == other.shownTreasureCount
            && deck.AsSpan().SequenceEqual(other.deck)
            && treasures.AsSpan().SequenceEqual(other.treasures)
            && treasureOwners.AsSpan().SequenceEqual(other.treasureOwners)
            && honey.AsSpan().SequenceEqual(other.honey)
            && holes.AsSpan().SequenceEqual(other.holes)
            && GetPlayed().SequenceEqual(other.GetPlayed())
            && GetDeck().SequenceEqual(other.GetDeck())
            && GetHand(Side.Near).SequenceEqual(other.GetHand(Side.Near))
            && GetHand(Side.Far).SequenceEqual(other.GetHand(Side.Far));
    }

    /// <summary>Changes the situation as an outcome says. Only <see cref="DuelRules.Play"/> calls it.</summary>
    internal void Apply(in PlayOutcome outcome)
    {
        Card card = Setup.Cards[outcome.Command.Card];
        MoveToPlayed(outcome.Side, outcome.Command.Card);

        for (int hole = 0; hole < HoleCount; hole++)
        {
            ChangeHole(hole, outcome.Holes[hole], outcome.Side, card.Tool);
        }

        IsOtherHandSeen |= card.Kind == CardKind.Spectacles;
        MustPlayOnceMore = outcome.PlaysOnceMore;
        IsOver = outcome.EndsDuel;
        SkippedTurns = 0;

        if (!IsOver && !MustPlayOnceMore)
        {
            PassTurn();
        }
    }

    /// <summary>Says whether the one whose turn it is could play any card.</summary>
    private bool CanAnythingBePlayed()
    {
        if (handCounts[(int)Turn] == 0)
        {
            return false;
        }

        for (int hole = 0; hole < HoleCount; hole++)
        {
            if (IsOpen(hole))
            {
                return true;
            }
        }

        return false;
    }

    private static void FillWithNumbers(byte[] numbers)
    {
        for (int index = 0; index < numbers.Length; index++)
        {
            numbers[index] = (byte)index;
        }
    }

    private static void TakeOrder(ReadOnlySpan<byte> order, byte[] numbers, string name)
    {
        bool[] isTaken = new bool[numbers.Length];

        if (order.Length != numbers.Length)
        {
            throw new ArgumentException($"The order needs {numbers.Length} numbers.", name);
        }

        foreach (byte number in order)
        {
            if (number >= numbers.Length || isTaken[number])
            {
                throw new ArgumentException($"The number {number} is not in the game, or is twice in the order.", name);
            }

            isTaken[number] = true;
        }

        order.CopyTo(numbers);
    }

    private void LayTable()
    {
        for (int hole = 0; hole < HoleCount; hole++)
        {
            ShowNextTreasure(hole);
        }

        FillHand(Beginner);
        FillHand(Beginner.GetOther());
    }

    private void ChangeHole(int hole, in HoleChange change, Side player, Tool tool)
    {
        switch (change.Kind)
        {
            case HoleChangeKind.None:
                return;

            case HoleChangeKind.Takes:
                GiveTreasure(hole, player, change.Worth);
                return;

            case HoleChangeKind.CavesIn:
                GiveTreasure(hole, player.GetOther(), change.Worth);
                return;

            default:
                holes[hole] = holes[hole] with
                {
                    Dug = change.Dug,
                    Depth = change.Depth,
                    Worth = change.Worth,
                    LastTool = tool == Tool.None ? holes[hole].LastTool : tool,
                    ClosedInTurn = change.Kind == HoleChangeKind.Closes ? TurnNumber + 1 : holes[hole].ClosedInTurn,
                };
                return;
        }
    }

    private void GiveTreasure(int hole, Side owner, int worth)
    {
        treasureOwners[holes[hole].Treasure] = (byte)owner;
        honey[(int)owner] += worth;
        ShowNextTreasure(hole);
    }

    private void ShowNextTreasure(int hole)
    {
        if (HiddenTreasureCount == 0)
        {
            holes[hole] = Hole.Empty;
            return;
        }

        int number = treasures[shownTreasureCount++];
        Treasure treasure = Setup.Treasures[number];
        holes[hole] = new Hole(number, Dug: 0, treasure.Depth, treasure.Worth, Tool.None, Hole.None);
    }

    private void SetHand(Side side, ReadOnlySpan<byte> seen, ReadOnlySpan<byte> guessed)
    {
        Span<byte> hand = hands.AsSpan((int)side * Setup.HandSize, Setup.HandSize);
        seen.CopyTo(hand);
        guessed.CopyTo(hand[seen.Length..]);
        handCounts[(int)side] = seen.Length + guessed.Length;
    }

    /// <summary>The order of the cards that are drawn already means nothing, so any will do.</summary>
    private void ImagineDeck(ReadOnlySpan<byte> guessed)
    {
        drawnCount = deck.Length - guessed.Length;
        GetPlayed().CopyTo(deck);
        GetHand(Side.Near).CopyTo(deck.AsSpan(PlayedCount));
        GetHand(Side.Far).CopyTo(deck.AsSpan(PlayedCount + handCounts[(int)Side.Near]));
        guessed.CopyTo(deck.AsSpan(drawnCount));
    }

    private void ImagineTreasures(SideView view, ReadOnlySpan<byte> guessed)
    {
        shownTreasureCount = 0;

        for (int treasure = 0; treasure < treasureOwners.Length; treasure++)
        {
            treasureOwners[treasure] = view.GetOwner(treasure) is Side owner ? (byte)owner : Nobody;

            if (treasureOwners[treasure] != Nobody)
            {
                treasures[shownTreasureCount++] = (byte)treasure;
            }
        }

        for (int hole = 0; hole < HoleCount; hole++)
        {
            holes[hole] = view.GetHole(hole);

            if (holes[hole].HasTreasure)
            {
                treasures[shownTreasureCount++] = (byte)holes[hole].Treasure;
            }
        }

        guessed.CopyTo(treasures.AsSpan(shownTreasureCount));
    }

    /// <summary>Takes a card out of a hand. The others keep their order.</summary>
    private void MoveToPlayed(Side side, int card)
    {
        Span<byte> hand = hands.AsSpan((int)side * Setup.HandSize, handCounts[(int)side]);
        int place = hand.IndexOf((byte)card);
        hand[(place + 1)..].CopyTo(hand[place..]);
        handCounts[(int)side]--;
        played[PlayedCount++] = (byte)card;
    }

    private void FillHand(Side side)
    {
        while (handCounts[(int)side] < Setup.HandSize && DeckCount > 0)
        {
            hands[((int)side * Setup.HandSize) + handCounts[(int)side]++] = deck[drawnCount++];
        }
    }

    /// <summary>
    /// Fills the hand of whoever has played, and goes on to the next turn in which somebody can play. While cards and treasures are
    /// left, there always is one: bees stay for one turn only, and somebody holds a card.
    /// </summary>
    private void PassTurn()
    {
        FillHand(Turn);
        IsOtherHandSeen = false;
        TurnNumber++;

        while (!CanAnythingBePlayed())
        {
            TurnNumber++;
            SkippedTurns++;
        }
    }
}

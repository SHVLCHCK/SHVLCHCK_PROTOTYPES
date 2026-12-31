// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Rules;

/// <summary>
/// What one side may know of a duel: its own hand, everything on the table and every card that was played. It never has the other hand,
/// the order of the deck or the treasures that come later, so nobody who gets only this can show or use them by mistake.
/// </summary>
/// <remarks>Its numbers are copies. It has no way back to the duel, and none to the number from which the duel was shuffled.</remarks>
internal sealed class SideView
{
    private readonly byte[] hand;
    private readonly byte[] otherHand;
    private readonly byte[] played;
    private readonly byte[] treasureOwners;
    private readonly Hole[] holes = new Hole[Duel.HoleCount];
    private readonly bool[] openHoles = new bool[Duel.HoleCount];
    private readonly int[] honey = new int[SideExtensions.Count];
    private int handCount;
    private int seenCount;
    private int playedCount;

    public SideView(DuelSetup setup, Side side)
    {
        Setup = setup;
        Side = side;
        hand = new byte[setup.HandSize];
        otherHand = new byte[setup.HandSize];
        played = new byte[setup.Cards.Count];
        treasureOwners = new byte[setup.Treasures.Count];
    }

    /// <summary>All cards and treasures that are in the game. Both know them.</summary>
    public DuelSetup Setup { get; }

    /// <summary>Whose view it is.</summary>
    public Side Side { get; }

    public Side Turn { get; private set; }

    public Side Beginner { get; private set; }

    public int TurnNumber { get; private set; }

    public bool MustPlayOnceMore { get; private set; }

    /// <summary>How many cards the other one holds.</summary>
    public int OtherHandCount { get; private set; }

    /// <summary>True while this side looks through the spectacles. Only then <see cref="GetOtherHand"/> has cards.</summary>
    public bool IsOtherHandSeen { get; private set; }

    public int DeckCount { get; private set; }

    public int HiddenTreasureCount { get; private set; }

    public Side? Winner { get; private set; }

    public bool IsOver => Winner is not null;

    /// <summary>Takes over what this side may know now. It makes no garbage.</summary>
    public void Update(Duel duel)
    {
        Side other = Side.GetOther();
        ReadOnlySpan<byte> cards = duel.GetHand(Side);
        cards.CopyTo(hand);
        handCount = cards.Length;

        OtherHandCount = duel.GetHand(other).Length;
        IsOtherHandSeen = duel.IsOtherHandSeen && duel.Turn == Side;
        seenCount = IsOtherHandSeen ? OtherHandCount : 0;
        otherHand.AsSpan().Clear();
        duel.GetHand(other)[..seenCount].CopyTo(otherHand);

        duel.GetPlayed().CopyTo(played);
        playedCount = duel.PlayedCount;

        for (int hole = 0; hole < Duel.HoleCount; hole++)
        {
            holes[hole] = duel.GetHole(hole);
            openHoles[hole] = duel.IsOpen(hole);
        }

        for (int treasure = 0; treasure < treasureOwners.Length; treasure++)
        {
            treasureOwners[treasure] = duel.GetOwner(treasure) is Side owner ? (byte)owner : byte.MaxValue;
        }

        honey[(int)Side.Near] = duel.GetHoney(Side.Near);
        honey[(int)Side.Far] = duel.GetHoney(Side.Far);
        Turn = duel.Turn;
        Beginner = duel.Beginner;
        TurnNumber = duel.TurnNumber;
        MustPlayOnceMore = duel.MustPlayOnceMore;
        DeckCount = duel.DeckCount;
        HiddenTreasureCount = duel.HiddenTreasureCount;
        Winner = duel.Winner;
    }

    public Hole GetHole(int hole)
    {
        return holes[hole];
    }

    /// <summary>Says whether a card can be put into a hole in this turn.</summary>
    public bool IsOpen(int hole)
    {
        return openHoles[hole];
    }

    /// <summary>Gives the numbers of the cards that this side holds.</summary>
    public ReadOnlySpan<byte> GetHand()
    {
        return hand.AsSpan(0, handCount);
    }

    /// <summary>Gives the numbers of the cards that the other one holds, or none while they are hidden.</summary>
    public ReadOnlySpan<byte> GetOtherHand()
    {
        return otherHand.AsSpan(0, seenCount);
    }

    /// <summary>Gives the numbers of the cards that were played, from the first to the last.</summary>
    public ReadOnlySpan<byte> GetPlayed()
    {
        return played.AsSpan(0, playedCount);
    }

    public int GetHoney(Side side)
    {
        return honey[(int)side];
    }

    /// <summary>Says who has a treasure, or null when it is in the ground.</summary>
    public Side? GetOwner(int treasure)
    {
        return treasureOwners[treasure] == byte.MaxValue ? null : (Side)treasureOwners[treasure];
    }
}

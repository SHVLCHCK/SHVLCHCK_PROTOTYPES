// 261228_code
// 261228_documentation
namespace Shvlchck.Games.CallASpade;

/// <summary>Who plays against whom, and with which cards.</summary>
/// <param name="Opponent">The place of the guest who sits at the back of the table.</param>
/// <param name="Cards">The place of the guest whose cards are in the deck.</param>
/// <param name="Lender">The place of the guest who lends cards too, or null.</param>
/// <param name="IsEvening">True for a game of the evening, which counts for how far it has come.</param>
/// <param name="IsLesson">True for the prepared game that teaches the rules.</param>
internal readonly record struct MatchSetup(int Opponent, int Cards, int? Lender, bool IsEvening, bool IsLesson)
{
    /// <summary>
    /// Says whether such a game can be on the table. One from a damaged saved game, or from before the data files changed, may name guests
    /// who do not exist.
    /// </summary>
    /// <param name="guestCount">How many guests the data files have.</param>
    public bool IsPossible(int guestCount)
    {
        bool isLenderKnown = Lender is not int lender || (IsGuest(lender, guestCount) && lender != Cards);

        // The prepared cards of the lesson are those of the first guest alone.
        bool isLessonPossible = !IsLesson || (Cards == 0 && Lender is null);
        return IsGuest(Opponent, guestCount) && IsGuest(Cards, guestCount) && isLenderKnown && isLessonPossible;
    }

    private static bool IsGuest(int place, int guestCount)
    {
        return place >= 0 && place < guestCount;
    }
}

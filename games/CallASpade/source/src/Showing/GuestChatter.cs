// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Showing;

/// <summary>
/// The short line that the guest says now and then during a game. Like the face, it learns only what everybody sees: what a card did when it
/// hit the ground, and how many jars are left. It never gets the duel or a hand.
/// </summary>
internal sealed class GuestChatter
{
    private readonly LinesFile file;
    private readonly GuestLines lines;
    private readonly CardKind guestCard;
    private readonly RandomNumbers random;
    private int cardsSinceLine;
    private float secondsLeft;
    private string? last;

    /// <param name="file">The lines of all guests.</param>
    /// <param name="guest">Who sits at the table.</param>
    /// <param name="seed">The number of the game, so that the same game gives the same lines.</param>
    public GuestChatter(LinesFile file, Guest guest, int seed)
    {
        this.file = file;
        lines = file.Guests[guest.Name];
        guestCard = Enum.Parse<CardKind>(guest.Card.ToString());
        random = new RandomNumbers(seed);

        // The first card that gives a reason can be answered.
        cardsSinceLine = file.CardsBetween;
    }

    /// <summary>The line on the screen, or null.</summary>
    public string? Line => secondsLeft > 0f ? last : null;

    /// <summary>How long it is until the line is gone, in seconds.</summary>
    public float SecondsLeft => secondsLeft;

    /// <summary>Takes the line away, such as when the game ends.</summary>
    public void Stop()
    {
        secondsLeft = 0f;
    }

    /// <summary>Speaks of the jars that are gone, when a game begins.</summary>
    public void Begin(int jarsLost)
    {
        if (jarsLost > 0)
        {
            Say(LineMoment.Jars);
        }
    }

    /// <summary>Plays one step.</summary>
    public void Step(float seconds)
    {
        secondsLeft = MathF.Max(0f, secondsLeft - seconds);
    }

    /// <summary>Lets the guest speak about a card that has just hit the ground, if it is worth a word and they have not just spoken.</summary>
    public void React(in PlayOutcome outcome, CardKind card)
    {
        cardsSinceLine++;

        if (cardsSinceLine <= file.CardsBetween || FindMoment(outcome, card) is not LineMoment moment
            || lines.Get(moment).Count == 0 || random.NextInteger(1, 100) > file.SharePercent)
        {
            return;
        }

        Say(moment);
    }

    private LineMoment? FindMoment(in PlayOutcome outcome, CardKind card)
    {
        bool isGuests = outcome.Side == ComputerPlayer.ItsSide;

        foreach (HoleChange change in outcome.Holes)
        {
            if (change.Kind == HoleChangeKind.Takes)
            {
                return isGuests ? LineMoment.Takes : LineMoment.PlayerTakes;
            }

            if (change.Kind == HoleChangeKind.CavesIn)
            {
                return isGuests ? LineMoment.CavedIn : LineMoment.PlayerCavedIn;
            }
        }

        if (card == guestCard)
        {
            return isGuests ? LineMoment.OwnCard : LineMoment.PlayerCard;
        }

        return card == CardKind.Heap ? LineMoment.Heap : null;
    }

    /// <summary>Picks a line of a moment that is not the one before.</summary>
    private void Say(LineMoment moment)
    {
        IReadOnlyList<string> said = lines.Get(moment);

        if (said.Count == 0)
        {
            return;
        }

        int place = random.NextInteger(0, said.Count - 1);
        last = said[place] == last ? said[(place + 1) % said.Count] : said[place];
        secondsLeft = file.Seconds;
        cardsSinceLine = 0;
    }
}

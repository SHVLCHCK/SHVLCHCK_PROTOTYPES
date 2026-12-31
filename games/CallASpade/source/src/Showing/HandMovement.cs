// 261227_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Drawing;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Showing;

/// <summary>
/// The cards of one hand, which come from the pile, make room, come up and turn over. A hidden hand is only a number of cards, so the
/// picture cannot tell which one came when.
/// </summary>
internal sealed class HandMovement
{
    private readonly Side side;
    private readonly GameFiles files;
    private readonly int stepsPerSecond;
    private readonly List<MovingCard> cards = [];
    private readonly SmoothedValue light;

    /// <param name="side">Whose hand it is.</param>
    /// <param name="files">The numbers of the game.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public HandMovement(Side side, GameFiles files, int stepsPerSecond)
    {
        this.side = side;
        this.files = files;
        this.stepsPerSecond = stepsPerSecond;
        light = new SmoothedValue(secondsBehind: 0f, stepsPerSecond);
    }

    /// <summary>The cards from left to right.</summary>
    public List<MovingCard> Cards => cards;

    /// <summary>How bright the hand is: 1 for the side that plays, and 0 for the one that waits.</summary>
    public float Light => light.Value;

    /// <summary>Makes a card that lies on top of the pile.</summary>
    public static MovingCard DrawFromPile(int? card, DuelDesk desk, TableFile table, int stepsPerSecond)
    {
        float height = desk.Duel.DeckCount * table.Card.PileThickness;
        Pose top = TableLayout.GetPoseOnPile(desk.Layout.GetDeckPlace(), height).TurnOver();
        return new MovingCard(card, new SmoothedPose(top, secondsBehind: 0f, stepsPerSecond));
    }

    /// <summary>Takes a card out of the hand, with the place that it has now. From a hidden hand, it is always the one in the middle.</summary>
    /// <returns>The card, or null when the hand is empty.</returns>
    public MovingCard? Take(int card)
    {
        if (cards.Count == 0)
        {
            return null;
        }

        int index = FindCard(card, from: 0);
        index = index < 0 ? cards.Count / 2 : index;
        MovingCard taken = cards[index];
        cards.RemoveAt(index);
        taken.Card = card;
        taken.Fly();
        return taken;
    }

    /// <summary>Gives a card back to the hand, such as one that the computer has shown and does not play.</summary>
    public void Return(MovingCard card)
    {
        cards.Insert(cards.Count / 2, card);
    }

    /// <summary>Counts the cards that still lie on the pile, because others come first.</summary>
    public int CountWaiting()
    {
        int count = 0;

        foreach (MovingCard card in cards)
        {
            count += card.Pose.IsWaiting ? 1 : 0;
        }

        return count;
    }

    public bool IsMoving()
    {
        foreach (MovingCard card in cards)
        {
            if (!card.Pose.IsAtGoal)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Goes one step nearer to the hand as it is in the duel.</summary>
    public void Step(DuelDesk desk, in Pace pace)
    {
        ReadOnlySpan<byte> open = desk.GetOpenHand(side);

        if (open.IsEmpty)
        {
            HaveCards(desk, desk.CountCardsInHand(side), pace);
        }
        else
        {
            HaveCards(desk, open, pace);
        }

        light.SecondsBehind = pace.Time(files.Motion.Hand.LightSeconds);
        light.StepTo(side == desk.Duel.Turn ? 1f : 0f);

        for (int index = 0; index < cards.Count; index++)
        {
            MoveCard(desk, index, !open.IsEmpty, pace);
        }
    }

    /// <summary>Makes the hand as large as a hidden one.</summary>
    private void HaveCards(DuelDesk desk, int count, in Pace pace)
    {
        while (cards.Count > count)
        {
            cards.RemoveAt(cards.Count / 2);
        }

        for (int added = 1; cards.Count < count; added++)
        {
            AddFromPile(card: null, added, desk, pace);
        }
    }

    /// <summary>Gives the hand exactly the cards that may be seen, in their order.</summary>
    private void HaveCards(DuelDesk desk, ReadOnlySpan<byte> open, in Pace pace)
    {
        // The card that the computer shows has left its hand already.
        int? shown = side == ComputerPlayer.ItsSide && desk.IsComputersTurn ? desk.CarriedCard : null;
        int place = 0;
        int added = 0;

        foreach (byte card in open)
        {
            if (card == shown)
            {
                continue;
            }

            int index = FindCard(card, place);
            index = index < 0 ? FindCard(card: null, place) : index;

            if (index < 0)
            {
                added++;
                AddFromPile(card, added, desk, pace);
                index = cards.Count - 1;
            }

            MovingCard found = cards[index];
            found.Card = card;
            cards.RemoveAt(index);
            cards.Insert(place, found);
            place++;
        }

        cards.RemoveRange(place, cards.Count - place);
    }

    private int FindCard(int? card, int from)
    {
        for (int index = from; index < cards.Count; index++)
        {
            if (cards[index].Card == card)
            {
                return index;
            }
        }

        return -1;
    }

    private void AddFromPile(int? card, int number, DuelDesk desk, in Pace pace)
    {
        MovingCard drawn = DrawFromPile(card, desk, files.Table, stepsPerSecond);
        drawn.Pose.Wait(pace.Time(number * files.Motion.Hand.PauseSeconds));
        cards.Add(drawn);
    }

    private void MoveCard(DuelDesk desk, int index, bool isOpen, in Pace pace)
    {
        HandMotion motion = files.Motion.Hand;
        MovingCard card = cards[index];

        if (card.Card is int carried && carried == desk.CarriedCard && desk.CarriedPose is Pose pose)
        {
            Carry(card, pose, desk.Drag.FollowsMouse, pace);
            return;
        }

        float lift = isOpen && card.Card is int number && number == desk.Drag.Pointed ? files.Dragging.PointedLift : 0f;
        Pose place = desk.Layout.GetHandPose(side, index, cards.Count, lift);
        Pose goal = isOpen ? place : place.TurnOver();
        card.StepTo(goal, pace.Time(motion.FlySeconds), pace.Time(motion.SecondsBehind), pace.Strength(motion.Hop));

        // Once its back is up, nothing remembers which card it was.
        if (!isOpen && card.Pose.IsAtGoal)
        {
            card.Card = null;
        }
    }

    /// <summary>Lets a card follow the hand of the player.</summary>
    private void Carry(MovingCard card, in Pose goal, bool isFollowingMouse, in Pace pace)
    {
        CarryMotion motion = files.Motion.Carry;
        Pose leaning = goal.LeanBack(card.Pose.Speed, pace.Strength(motion.LeanDegrees), motion.MostLeanDegrees);
        float seconds = pace.Time(isFollowingMouse ? motion.SecondsBehind : files.Motion.Hand.SecondsBehind);
        card.StepTo(leaning, seconds, seconds, hop: 0f);
    }
}

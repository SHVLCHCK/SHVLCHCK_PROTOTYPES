// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Games.CallASpade.Drawing;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Graphics;
using Shvlchck.Particles;

namespace Shvlchck.Games.CallASpade.Showing;

/// <summary>
/// Lets everything on the table move to where the duel says it is. It only looks at the duel and never changes it, so no rule can depend
/// on a movement, and nobody has to wait for one.
/// </summary>
internal sealed class TableMovement
{
    /// <summary>How far above the ground earth begins to fly, in units.</summary>
    private const float BitsHeight = 0.05f;

    private readonly GameFiles files;
    private readonly int stepsPerSecond;
    private readonly HandMovement[] hands;
    private readonly HoleMovement[] holes = new HoleMovement[Duel.HoleCount];
    private readonly HoneyMovement[] honey;
    private readonly List<FallingCard> falling = [];
    private readonly ParticleMaker bits;
    private readonly ViewShake shake = new();

    /// <summary>How many cards were played when this last looked at the duel.</summary>
    private int seenHistory;

    /// <summary>From where the next honey comes.</summary>
    private Vector3 honeySource;

    /// <param name="files">The numbers of the game.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <param name="desk">The duel.</param>
    /// <param name="isDealt">True when the cards are dealt now. Otherwise everything lies in its place at once.</param>
    public TableMovement(GameFiles files, int stepsPerSecond, DuelDesk desk, bool isDealt)
    {
        this.files = files;
        this.stepsPerSecond = stepsPerSecond;
        hands = [new HandMovement(Side.Near, files, stepsPerSecond), new HandMovement(Side.Far, files, stepsPerSecond)];
        honey = [new HoneyMovement(Side.Near, files.Motion.Treasure, stepsPerSecond), new HoneyMovement(Side.Far, files.Motion.Treasure, stepsPerSecond)];
        bits = new ParticleMaker(new ParticleCloud(files.Motion.Bits.MostAtOnce, ParticleView.Space));
        seenHistory = desk.History.Count;
        Guest = new GuestMovement(files.Pictures.Guests[desk.Match.Opponent], files.Room.Guest.ReactionSeconds, stepsPerSecond);
        Room = new RoomMovement(files.Room, files.Pictures, stepsPerSecond);

        for (int hole = 0; hole < holes.Length; hole++)
        {
            holes[hole] = new HoleMovement(hole, files, stepsPerSecond);
        }

        if (!isDealt)
        {
            Finish(desk);
        }
        else
        {
            Moments.Add(new TableMoment(TableMomentKind.Dealt));
        }
    }

    /// <summary>What could be seen since somebody last took them away. The game reads and clears them for the sounds, the music and the guest.</summary>
    public List<TableMoment> Moments { get; } = [];

    /// <summary>True once no card is on its way to the pile, so that the picture shows how a game has ended.</summary>
    public bool IsTableSettled => falling.Count == 0;

    /// <summary>True when movements are short and calm, and nothing flies apart or shakes.</summary>
    public bool IsCalm { get; set; }

    /// <summary>The guest behind the table.</summary>
    public GuestMovement Guest { get; }

    /// <summary>The fire, its light and the snow.</summary>
    public RoomMovement Room { get; }

    /// <summary>The card that the computer shows above its hole, or null.</summary>
    public MovingCard? Shown { get; private set; }

    /// <summary>The cards that were played and do not lie on the pile yet, the oldest first.</summary>
    public List<FallingCard> Falling => falling;

    /// <summary>The earth and the crumbs that fly.</summary>
    public ParticleCloud Bits => bits.Cloud;

    /// <summary>True while anything is on its way.</summary>
    public bool IsMoving => Shown is { Pose.IsAtGoal: false }
        || falling.Count > 0
        || hands[0].IsMoving() || hands[1].IsMoving()
        || honey[0].IsMoving || honey[1].IsMoving
        || holes[0].IsMoving || holes[1].IsMoving || holes[2].IsMoving || holes[3].IsMoving
        || bits.Cloud.Count > 0;

    private Pace UsualPace => new(IsCalm ? files.Motion.CalmShare : 1f, IsLively: !IsCalm);

    public HandMovement GetHand(Side side)
    {
        return hands[(int)side];
    }

    public HoleMovement GetHole(int hole)
    {
        return holes[hole];
    }

    public HoneyMovement GetHoney(Side side)
    {
        return honey[(int)side];
    }

    /// <summary>Finds how far the view is from where it belongs while it shakes.</summary>
    public Vector2 GetShake(float blend)
    {
        return shake.GetOffset(blend);
    }

    /// <summary>Counts the cards that lie on the pile of the picture.</summary>
    public int CountDeck(DuelDesk desk)
    {
        return desk.Duel.DeckCount + hands[0].CountWaiting() + hands[1].CountWaiting();
    }

    /// <summary>Puts everything into its place at once, so that nobody has to wait. Only what flew apart still falls down.</summary>
    /// <param name="desk">The duel, before the player does something new.</param>
    public void Finish(DuelDesk desk)
    {
        Pace atOnce = UsualPace with { TimeShare = 0f };
        int before = Moments.Count;

        do
        {
            Step(desk, seconds: 0f, atOnce);
        }
        while (falling.Count > 0);

        KeepOneOfEachKind(before);
        shake.Stop();
    }

    /// <summary>Much happens at once when movements are finished, and nobody wants to hear all of it at the same time.</summary>
    private void KeepOneOfEachKind(int from)
    {
        for (int index = Moments.Count - 1; index > from; index--)
        {
            for (int earlier = index - 1; earlier >= from; earlier--)
            {
                if (Moments[earlier].Kind == Moments[index].Kind)
                {
                    Moments.RemoveAt(earlier);
                    index--;
                }
            }
        }
    }

    /// <summary>Plays one step.</summary>
    /// <param name="desk">The duel after the same step.</param>
    /// <param name="seconds">The length of the step.</param>
    public void Step(DuelDesk desk, float seconds)
    {
        Step(desk, seconds, UsualPace);

        if (IsCalm)
        {
            shake.Stop();
            bits.Cloud.Clear();
        }

        shake.Step(seconds);
        bits.Cloud.Step(seconds);
        Room.Step(seconds, IsCalm);

        // The last card must hit the ground before the guest knows who has won.
        Guest.Step(desk.IsComputerThinking, IsAnyCardInTheAir() ? null : desk.Duel.Winner, seconds, IsCalm);
    }

    private void Step(DuelDesk desk, float seconds, in Pace pace)
    {
        LetPlayedCardFall(desk);
        ShowCardOfComputer(desk, pace);
        int waiting = hands[0].CountWaiting() + hands[1].CountWaiting();
        hands[(int)Side.Near].Step(desk, pace);
        hands[(int)Side.Far].Step(desk, pace);

        if (hands[0].CountWaiting() + hands[1].CountWaiting() < waiting)
        {
            Moments.Add(new TableMoment(TableMomentKind.Drawn));
        }

        MoveFallingCards(desk, seconds, pace);
        MoveHolesAndHoney(desk, pace);
    }

    /// <summary>Notices that a card was played, and takes it from where the picture shows it.</summary>
    private void LetPlayedCardFall(DuelDesk desk)
    {
        if (desk.History.Count == seenHistory)
        {
            return;
        }

        seenHistory = desk.History.Count;

        if (desk.LastPlayed is not PlayedCard played)
        {
            return;
        }

        int number = played.Outcome.Command.Card;
        MovingCard? card = Shown?.Card == number ? Shown : hands[(int)played.Outcome.Side].Take(number);
        Shown = Shown?.Card == number ? null : Shown;
        falling.Add(new FallingCard(card ?? HandMovement.DrawFromPile(number, desk, files.Table, stepsPerSecond), played));
    }

    /// <summary>Takes the card that the computer shows out of its hand, or gives it back.</summary>
    private void ShowCardOfComputer(DuelDesk desk, in Pace pace)
    {
        HandMovement hand = hands[(int)ComputerPlayer.ItsSide];
        int? wanted = desk.IsComputersTurn ? desk.CarriedCard : null;

        if (Shown is MovingCard before && before.Card != wanted)
        {
            hand.Return(before);
            Shown = null;
        }

        if (wanted is int card && Shown is null)
        {
            Shown = hand.Take(card);

            if (Shown is not null)
            {
                Moments.Add(new TableMoment(TableMomentKind.CardShown));
            }
        }

        if (Shown is MovingCard shown && desk.CarriedPose is Pose goal)
        {
            HandMotion motion = files.Motion.Hand;
            float seconds = pace.Time(motion.FlySeconds);
            shown.StepTo(goal, seconds, seconds, pace.Strength(motion.Hop));
        }
    }

    private void MoveFallingCards(DuelDesk desk, float seconds, in Pace pace)
    {
        float pileHeight = desk.Duel.PlayedCount * files.Table.Card.PileThickness;
        Pose pile = TableLayout.GetPoseOnPile(desk.Layout.GetPlayedPlace(), pileHeight);

        for (int index = 0; index < falling.Count; index++)
        {
            FallingCard card = falling[index];
            bool hadHit = card.HasHit;
            Vector3 ground = desk.Layout.GetHoleCenter(card.Played.Hole);
            ground.Y = (files.Table.Card.Thickness / 2f) - holes[card.Played.Hole].Depth;
            card.Step(new Pose(ground, Quaternion.Identity, Scale: 1f), pile, files.Motion.Play, seconds, pace);

            if (card.HasHit && !hadHit)
            {
                Hit(desk, card.Played.Outcome, pace);
            }
        }

        // They land in the order in which they were played, because the pile shows the last one on top.
        while (falling.Count > 0 && falling[0].HasLanded)
        {
            falling.RemoveAt(0);
        }
    }

    /// <summary>Lets the guest react, earth fly from every hole to which something happens, and the view shake when one caves in.</summary>
    private void Hit(DuelDesk desk, in PlayOutcome outcome, in Pace pace)
    {
        Moments.Add(new TableMoment(TableMomentKind.CardHit, outcome));
        Guest.React(outcome);

        for (int hole = 0; hole < Duel.HoleCount; hole++)
        {
            HoleChange change = outcome.Holes[hole];
            Vector3 center = desk.Layout.GetHoleCenter(hole);

            if (change.EmptiesHole)
            {
                honeySource = center;
            }

            if (!pace.IsLively)
            {
                continue;
            }

            if (files.Motion.Bits.Find(change.Kind) is ParticleBurst burst)
            {
                bits.AddBurst(burst, center with { Y = BitsHeight });
            }

            if (change.Kind == HoleChangeKind.CavesIn)
            {
                shake.Begin(files.Motion.Shake.Strength, files.Motion.Shake.Seconds);
            }
        }
    }

    private void MoveHolesAndHoney(DuelDesk desk, in Pace pace)
    {
        // What a card does is seen when it hits the ground, and not before.
        if (!IsAnyCardInTheAir())
        {
            foreach (HoleMovement hole in holes)
            {
                hole.Show(desk, pace);
            }

            honey[(int)Side.Near].Show(desk, honeySource, pace);
            honey[(int)Side.Far].Show(desk, honeySource, pace);
        }

        foreach (HoleMovement hole in holes)
        {
            hole.Step(desk, pace);
        }

        honey[(int)Side.Near].Step(desk, pace);
        honey[(int)Side.Far].Step(desk, pace);
    }

    private bool IsAnyCardInTheAir()
    {
        foreach (FallingCard card in falling)
        {
            if (!card.HasHit)
            {
                return true;
            }
        }

        return false;
    }
}

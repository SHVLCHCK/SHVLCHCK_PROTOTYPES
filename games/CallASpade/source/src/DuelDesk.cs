// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Dragging;
using Shvlchck.Games.CallASpade.Drawing;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Games.CallASpade.Texts;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade;

/// <summary>A claw that was let go in a hole and waits for its number.</summary>
/// <param name="Card">The number of the card.</param>
/// <param name="Hole">The hole.</param>
/// <param name="Digs">The number that is chosen now.</param>
internal readonly record struct DepthQuestion(int Card, int Hole, int Digs);

/// <summary>A card that was played.</summary>
/// <param name="Outcome">What it has done.</param>
/// <param name="Hole">The hole into which it falls. A card that does the same everywhere has one too.</param>
internal readonly record struct PlayedCard(PlayOutcome Outcome, int Hole);

/// <summary>
/// A duel with everything that the player needs to play it: cards that can be carried, what each will do, and what has happened. This is
/// where the actions of <c>input.json</c> get their meaning. The computer plays at the back, or one person plays both sides.
/// </summary>
internal sealed class DuelDesk
{
    private readonly DraggingFile dragging;
    private readonly HudFile hud;
    private readonly HudLayout hudLayout;
    private readonly CardDragTable dragTable;
    private readonly SideView nearView;
    private readonly SideView farView;
    private readonly WatchedTurn computersTurn;
    private readonly List<string> news = [];
    private readonly List<DuelCommand> history = [];
    private readonly GameFiles files;
    private bool isSaveDue;

    /// <summary>The number of the turn that the news are about.</summary>
    private int newsTurn;
    private bool isComputerPlaying;

    /// <summary>From where the mouse picked up a card to the middle of the card, as shares of the height of the picture.</summary>
    private Vector2 wayToCardCenter;

    /// <summary>Begins a duel, or goes on with one.</summary>
    /// <param name="files">The numbers of the game.</param>
    /// <param name="match">Who plays against whom.</param>
    /// <param name="duel">The duel, as it is now.</param>
    /// <param name="opponent">Who plays at the back.</param>
    /// <param name="news">What the news say at first.</param>
    /// <param name="played">The cards that were played in it before.</param>
    /// <param name="seenLessons">The sentences of the first game that the player has read.</param>
    public DuelDesk(
        GameFiles files,
        MatchSetup match,
        Duel duel,
        OpponentChoice opponent,
        IEnumerable<string> news,
        IEnumerable<DuelCommand>? played = null,
        IEnumerable<Lesson>? seenLessons = null)
    {
        this.files = files;
        Match = match;
        Duel = duel;
        Seed = duel.Seed;
        Opponent = files.Guests[match.Opponent];
        history.AddRange(played ?? []);
        Lessons = match.IsLesson ? new Lessons(files.Lesson.Sentences) : null;
        Lessons?.Remember(seenLessons ?? []);
        this.news.AddRange(news);
        newsTurn = duel.TurnNumber;
        dragging = files.Dragging;
        hud = files.Hud;
        hudLayout = new HudLayout(files.Hud);
        Layout = new TableLayout(files.Table, files.Dragging);
        dragTable = new CardDragTable(Layout, duel);
        Drag = new DragAndDrop<int, int>(files.Dragging.Drag);
        nearView = new SideView(duel.Setup, Side.Near);
        farView = new SideView(duel.Setup, Side.Far);
        Computer = new ComputerPlayer(duel.Setup, files.Planning, opponent.Seed, Opponent.Weights);
        computersTurn = new WatchedTurn(Computer, files.Planning.Pace);
        Level = opponent.Level;
        isComputerPlaying = opponent.IsComputer;
        Texts = new DuelTexts(hud.Texts, isComputerPlaying, Opponent.Name);
        LookAgain();
        BeginComputersTurn();
    }

    /// <summary>Who plays against whom.</summary>
    public MatchSetup Match { get; }

    /// <summary>The guest at the back of the table.</summary>
    public Guest Opponent { get; }

    /// <summary>The number from which the cards were shuffled.</summary>
    public int Seed { get; }

    /// <summary>The sentences that teach the rules, or null in every game but the first.</summary>
    public Lessons? Lessons { get; }

    /// <summary>Every card that was played, with its hole.</summary>
    public IReadOnlyList<DuelCommand> History => history;

    /// <summary>True when the button for the cards that are still out was chosen in this step.</summary>
    public bool IsCardsRequested { get; private set; }

    public Duel Duel { get; }

    public TableLayout Layout { get; }

    public DragAndDrop<int, int> Drag { get; }

    /// <summary>The claw that waits for its number, or null.</summary>
    public DepthQuestion? Question { get; private set; }

    /// <summary>The computer as a player. It is there also while a person plays its side.</summary>
    public ComputerPlayer Computer { get; }

    /// <summary>How well the computer thinks, from its next plan on.</summary>
    public ComputerLevel Level { get; set; }

    /// <summary>True when the computer plays at the back, and false when one person plays both sides.</summary>
    public bool IsComputerPlaying
    {
        get => isComputerPlaying;
        set => SetComputerPlaying(value);
    }

    public bool IsComputersTurn => isComputerPlaying && !Duel.IsOver && Duel.Turn == ComputerPlayer.ItsSide;

    public bool IsComputerThinking => computersTurn.IsThinking;

    /// <summary>True when the plans of the computer are on the screen, for whoever develops the game.</summary>
    public bool ArePlansShown { get; set; }

    /// <summary>Puts this duel into words, with the names of those who play it.</summary>
    public DuelTexts Texts { get; private set; }

    /// <summary>How the plans of the computer are written.</summary>
    public PlansLook PlansLook => hud.Plans;

    /// <summary>True when the hand of the side that waits is hidden. The hand of the computer always is.</summary>
    public bool HidesWaitingHand { get; private set; }

    /// <summary>How the last card that was carried got away. It stays until the next one.</summary>
    public DragEnd LastEnd { get; private set; }

    /// <summary>What the card would do if it was let go now, or null.</summary>
    public PlayOutcome? Preview { get; private set; }

    /// <summary>The last card that was played, or null before the first one. The picture shows from it how the card falls.</summary>
    public PlayedCard? LastPlayed { get; private set; }

    /// <summary>What has happened last, in words.</summary>
    public string News => string.Join('\n', news);

    /// <summary>The button below the mouse, or null.</summary>
    public HudAction? PointedButton { get; private set; }

    /// <summary>True when the button for the menu was clicked in this step.</summary>
    public bool IsMenuRequested { get; private set; }

    /// <summary>Where the carried card belongs, or null. The picture lets it go there softly.</summary>
    public Pose? CarriedPose { get; private set; }

    /// <summary>The number of the card above the table: one that the player carries, one that waits for its number, or one of the computer.</summary>
    public int? CarriedCard => computersTurn.Shown?.Card ?? PlayersCard;

    /// <summary>The hole that this card is above, or null.</summary>
    public int? TargetHole => computersTurn.Shown is DuelCommand shown ? FindHoleFor(shown) : Question?.Hole ?? Drag.Place;

    /// <summary>True when the button for going back has something to do.</summary>
    public bool CanGoBack => PlayersCard is not null;

    private int? PlayersCard => Question?.Card ?? Drag.Carried;

    /// <summary>Gives what one side may know.</summary>
    public SideView GetView(Side side)
    {
        return side == Side.Near ? nearView : farView;
    }

    /// <summary>Counts the cards that are still in a hand on the picture. What the computer shows has left its hand.</summary>
    public int CountCardsInHand(Side side)
    {
        int count = GetView(side.GetOther()).OtherHandCount;
        return side == ComputerPlayer.ItsSide && computersTurn.Shown is not null ? count - 1 : count;
    }

    /// <summary>
    /// Gives the cards of a hand as far as they may be seen now. The hand of the computer is always hidden, and one person who plays both
    /// sides can hide the hand that waits. The spectacles show a hidden hand.
    /// </summary>
    /// <returns>The numbers of the cards, or nothing for a hidden hand.</returns>
    public ReadOnlySpan<byte> GetOpenHand(Side side)
    {
        bool isOpen = isComputerPlaying ? side != ComputerPlayer.ItsSide : !HidesWaitingHand || side == Duel.Turn;
        return isOpen ? GetView(side).GetHand() : GetView(side.GetOther()).GetOtherHand();
    }

    /// <summary>Explains the card that the player points at or carries, or tells what has happened last.</summary>
    public string DescribeNow()
    {
        return (PlayersCard ?? Drag.Pointed) is int card ? Texts.DescribeCard(Duel.Setup.Cards[card], Duel.Setup.Numbers) : News;
    }

    /// <summary>Deals a new duel. The first game is dealt as its file says, and all others are shuffled.</summary>
    public static Duel Deal(GameFiles files, MatchSetup match, int seed, Side beginner)
    {
        DuelSetup setup = files.GetSetup(match.Cards, match.Lender);
        return match.IsLesson ? PreparedDeal.Deal(setup, files.Lesson) : Duel.Deal(setup, seed, beginner);
    }

    /// <summary>Says whether something happened since the last call that should be saved, and forgets it.</summary>
    public bool TakeSaveDue()
    {
        bool wasDue = isSaveDue;
        isSaveDue = false;
        return wasDue;
    }

    /// <summary>Goes on with the same duel after the data files were read again, or begins a new one from the same number.</summary>
    public DuelDesk ContinueWith(GameFiles files)
    {
        int lastGuest = files.Guests.Count - 1;
        MatchSetup match = Match with
        {
            Opponent = Math.Min(Match.Opponent, lastGuest),
            Cards = Math.Min(Match.Cards, lastGuest),
            Lender = Match.Lender is int lender && lender <= lastGuest ? lender : null,
        };
        OpponentChoice opponent = new(isComputerPlaying, Level, Computer.Seed);
        DuelSetup setup = files.GetSetup(match.Cards, match.Lender);
        DuelDesk desk = setup.CanTakeOver(Duel.Setup)
            ? new DuelDesk(files, match, Duel.ContinueWith(setup), opponent, news, history, Lessons?.Seen)
            : new DuelDesk(files, match, Deal(files, match, Seed, Duel.Beginner), opponent, [files.Hud.Texts.Begin]);
        desk.HidesWaitingHand = HidesWaitingHand;
        desk.ArePlansShown = ArePlansShown;
        return desk;
    }

    /// <summary>Plays one step.</summary>
    /// <param name="input">What the player does.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(InputState input, float seconds)
    {
        bool isClicked = input.WasPressed("grab");
        PointedButton = input.MousePosition is Vector2 mouse ? hudLayout.FindButton(mouse, input.ScreenSize, isComputerPlaying) : null;
        IsMenuRequested = isClicked && PointedButton == HudAction.Menu;
        IsCardsRequested = input.WasPressed("show-cards") || (isClicked && PointedButton == HudAction.Cards);

        if (!isComputerPlaying && (input.WasPressed("hide-hand") || (isClicked && PointedButton == HudAction.HideHand)))
        {
            HidesWaitingHand = !HidesWaitingHand;
        }

        if (IsComputersTurn && computersTurn.Step(seconds) is DuelCommand command)
        {
            Play(command);
        }

        // A button never picks up or drops what lies below it.
        DragInput drag = ReadDragInput(input, isClicked && PointedButton is null);

        if (Question is DepthQuestion question)
        {
            StepQuestion(drag, question);
        }
        else
        {
            StepDrag(drag);
        }

        Preview = ForeseeNow();
        MoveCarriedCard(drag);
    }

    /// <summary>Puts a carried card back, because the game does not go on. Call it instead of <see cref="Step"/>.</summary>
    public void Interrupt()
    {
        IsMenuRequested = false;
        IsCardsRequested = false;
        PointedButton = null;

        if (IsComputersTurn)
        {
            // Its card stays where it is until the game goes on.
            return;
        }

        bool wasCarrying = CanGoBack;
        Drag.Interrupt();
        PutBack();
        LastEnd = wasCarrying ? DragEnd.Interrupted : LastEnd;
    }

    private static DragInput ReadDragInput(InputState input, bool isGrabPressed)
    {
        return new DragInput
        {
            MousePosition = input.MousePosition,
            HasMouseMoved = input.HasMouseMoved,
            ScreenSize = input.ScreenSize,
            IsGrabPressed = isGrabPressed,
            IsGrabReleased = input.WasReleased("grab"),
            StepsToNext = (input.WasPressed("next") ? 1 : 0) - (input.WasPressed("previous") ? 1 : 0),
            IsChoosePressed = input.WasPressed("choose"),
            IsBackPressed = input.WasPressed("back"),
        };
    }

    private void StepDrag(in DragInput input)
    {
        DragKind kindBefore = Drag.Kind;
        DragResult<int, int> result = Drag.Step(input, dragTable);

        if (input.IsGrabPressed && Drag.Kind == DragKind.Held && Drag.Carried is int grabbed)
        {
            RememberWhereItWasGrabbed(grabbed, input);
        }

        if (result.End == DragEnd.None)
        {
            LastEnd = Drag.Kind != DragKind.None && kindBefore == DragKind.None ? DragEnd.None : LastEnd;
            return;
        }

        LastEnd = result.End;

        if (result is { End: DragEnd.Dropped, Thing: int card, Place: int hole })
        {
            Drop(card, hole);
        }
    }

    private void Drop(int card, int hole)
    {
        CardNumbers numbers = Duel.Setup.Numbers;

        if (Duel.Setup.Cards[card].NeedsDepth)
        {
            // It begins as deep as possible without making the hole cave in.
            Question = new DepthQuestion(card, hole, Math.Clamp(Duel.GetHole(hole).Left, numbers.ClawLeast, numbers.ClawMost));
            return;
        }

        Play(DuelRules.CreateCommand(Duel.Setup, card, hole, digs: 0));
    }

    private void StepQuestion(in DragInput input, DepthQuestion question)
    {
        CardNumbers numbers = Duel.Setup.Numbers;
        int count = numbers.ClawMost - numbers.ClawLeast + 1;
        int? pointed = input.MousePosition is Vector2 mouse ? hudLayout.FindDepth(mouse, input.ScreenSize, count) : null;

        if (input.IsBackPressed || (input.IsGrabPressed && pointed is null))
        {
            PutBack();
            LastEnd = DragEnd.TakenBack;
            return;
        }

        int digs = pointed is int index && (input.HasMouseMoved || input.IsGrabPressed)
            ? numbers.ClawLeast + index
            : Math.Clamp(question.Digs + input.StepsToNext, numbers.ClawLeast, numbers.ClawMost);
        Question = question with { Digs = digs };

        if (input.IsGrabPressed || input.IsChoosePressed)
        {
            Question = null;
            Play(DuelRules.CreateCommand(Duel.Setup, question.Card, question.Hole, digs));
        }
    }

    /// <summary>Plays a card, as a drag, the keys or the computer chose it.</summary>
    internal void Play(DuelCommand command)
    {
        int turn = Duel.TurnNumber;
        bool wasComputersTurn = IsComputersTurn;
        PlayOutcome outcome = DuelRules.Foresee(Duel, command);
        string played = Texts.DescribePlayed(Duel, outcome);
        LastPlayed = new PlayedCard(outcome, FindHoleFor(command));
        DuelRules.Play(Duel, command);
        history.Add(command);

        // The computer goes through a turn of several cards again when a game is continued in the middle of it.
        isSaveDue |= !wasComputersTurn || Duel.TurnNumber != turn || Duel.IsOver;
        Tell(turn, played, Texts.DescribeSkipped(outcome.Side, Duel.SkippedTurns));
        LookAgain();
        LeadComputer(outcome, isSameTurn: Duel.TurnNumber == turn);
    }

    /// <summary>Says what a card has done. The other cards of the same turn stay in the news, so that nobody misses one.</summary>
    private void Tell(int turn, string played, IEnumerable<string> skipped)
    {
        if (newsTurn != turn || Duel.PlayedCount == 1)
        {
            news.Clear();
            newsTurn = turn;
        }

        news.Add(played);
        news.RemoveRange(0, Math.Max(0, news.Count - hud.Texts.MostNews));
        news.AddRange(skipped);
    }

    /// <summary>Lets the computer begin its turn, go on with it, or rest.</summary>
    private void LeadComputer(in PlayOutcome outcome, bool isSameTurn)
    {
        if (!IsComputersTurn)
        {
            computersTurn.Stop();
        }
        else if (isSameTurn)
        {
            bool isPlanStillGood = !ComputerPlayer.HasShownSomethingNew(Duel.Setup, outcome);
            computersTurn.GoOn(GetView(ComputerPlayer.ItsSide), Level, isPlanStillGood);
        }
        else
        {
            BeginComputersTurn();
        }
    }

    private void BeginComputersTurn()
    {
        if (IsComputersTurn)
        {
            computersTurn.Begin(GetView(ComputerPlayer.ItsSide), Level);
        }
    }

    private void SetComputerPlaying(bool isPlaying)
    {
        if (isPlaying == isComputerPlaying)
        {
            return;
        }

        isComputerPlaying = isPlaying;
        Texts = new DuelTexts(hud.Texts, isPlaying, Opponent.Name);
        Drag.Interrupt();
        PutBack();
        computersTurn.Stop();
        LookAgain();
        BeginComputersTurn();
    }

    private void LookAgain()
    {
        dragTable.Update(!IsComputersTurn);
        nearView.Update(Duel);
        farView.Update(Duel);

        if (isComputerPlaying)
        {
            Lessons?.Update(nearView);
        }
    }

    private void PutBack()
    {
        Question = null;
        Preview = null;
        CarriedPose = null;
    }

    /// <summary>A card that does the same everywhere is shown above the first open hole.</summary>
    private int FindHoleFor(DuelCommand command)
    {
        return command.Hole == Duel.EveryHole ? Enumerable.Range(0, Duel.HoleCount).First(Duel.IsOpen) : command.Hole;
    }

    private PlayOutcome? ForeseeNow()
    {
        if (computersTurn.Shown is DuelCommand shown)
        {
            return DuelRules.Foresee(Duel, shown);
        }

        if (Question is DepthQuestion question)
        {
            return DuelRules.Foresee(Duel, new DuelCommand(question.Card, question.Hole, question.Digs));
        }

        // What a claw does is known only once it has its number.
        return Drag is { Carried: int card, Place: int hole, IsAccepted: true } && !Duel.Setup.Cards[card].NeedsDepth
            ? DuelRules.Foresee(Duel, DuelRules.CreateCommand(Duel.Setup, card, hole, digs: 0))
            : null;
    }

    /// <summary>Keeps the same point of the card below the mouse, so that it does not jump when it is picked up.</summary>
    private void RememberWhereItWasGrabbed(int card, in DragInput input)
    {
        Vector3 center = GetPoseInHand(card, lift: 0f).Position;
        wayToCardCenter = Layout.Camera.WorldToScreen(center, input.ScreenSize) is Vector2 place
            ? (place - Drag.GrabbedAt) / input.ScreenSize.Height
            : Vector2.Zero;
    }

    private void MoveCarriedCard(in DragInput input)
    {
        CarriedPose = CarriedCard is int card ? FindCarriedPose(card, input) : null;
    }

    private Pose FindCarriedPose(int card, in DragInput input)
    {
        if (Drag.FollowsMouse && input.MousePosition is Vector2 mouse)
        {
            return Layout.FindCarriedPose(mouse + (wayToCardCenter * input.ScreenSize.Height), input.ScreenSize)
                ?? CarriedPose
                ?? GetPoseInHand(card, dragging.ChosenLift);
        }

        bool isAboveHole = computersTurn.Shown is not null || Question is not null || Drag.IsAccepted;
        return isAboveHole && TargetHole is int hole ? Layout.GetPoseAboveHole(hole) : GetPoseInHand(card, dragging.ChosenLift);
    }

    private Pose GetPoseInHand(int card, float lift)
    {
        ReadOnlySpan<byte> hand = Duel.GetHand(Duel.Turn);
        return Layout.GetHandPose(Duel.Turn, hand.IndexOf((byte)card), hand.Length, lift);
    }
}

// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Commanding;

/// <summary>
/// Turns pointing and choosing into commands: choose somebody, see where they can go and whom they can strike, choose a tile, see
/// exactly what will happen, and confirm or take back. It knows nothing about keys, the mouse or the picture.
/// </summary>
/// <remarks>
/// Without a <see cref="Viewer"/> it serves whichever side has its turn, so two people can play at one computer, or one person both
/// sides. With one, a person leads only this side, and the computer the other one. Then everything that is shown is always what this
/// side knows, also in the turn of the others. Whatever it offers follows from what the side knows.
/// </remarks>
internal sealed class Commander
{
    private readonly List<GridPlace> places = [];
    private readonly List<int> targets = [];
    private readonly List<GridPlace> specialTiles = [];
    private readonly List<GridPlace> way = [];
    private readonly List<DoneCommand> done = [];
    private readonly List<DoneCommand> happened = [];
    private readonly BattleRules rules;
    private readonly Confirming confirming;
    private readonly SideView villagersView;
    private readonly SideView raidersView;
    private readonly DangerFinder dangerFinder;
    private readonly bool[] danger;

    /// <summary>A second battle, for finding out what a way would uncover.</summary>
    private readonly Battle trial;

    /// <summary>The tile that the player has chosen to dig up, or null.</summary>
    private GridPlace? tileToDigUp;

    /// <summary>The round of what is in <see cref="Happened"/>.</summary>
    private int roundOfHappened;

    /// <param name="battle">The battle. It changes with the commands.</param>
    /// <param name="confirming">What needs a second press.</param>
    /// <param name="viewer">The only side that a person leads, or null when a person leads both.</param>
    public Commander(Battle battle, Confirming confirming, Side? viewer = null)
    {
        Battle = battle;
        Viewer = viewer;
        this.confirming = confirming;
        rules = new BattleRules(battle.Setup);
        trial = battle.Copy();
        villagersView = new SideView(battle, Side.Villagers);
        raidersView = new SideView(battle, Side.Raiders);
        dangerFinder = new DangerFinder(battle.Setup.Map.Columns, battle.Setup.Map.Rows);
        danger = new bool[battle.Setup.Map.Columns * battle.Setup.Map.Rows];
    }

    /// <summary>The battle with everything in it, also what is hidden. The picture and the texts use <see cref="View"/>.</summary>
    public Battle Battle { get; }

    /// <summary>The only side that a person leads, or null when a person leads whichever side has its turn.</summary>
    public Side? Viewer { get; private set; }

    /// <summary>True when nobody leads anybody, because a battle is shown that was played before.</summary>
    public bool IsOnlyWatching { get; private set; }

    /// <summary>True when a person leads the side whose turn it is.</summary>
    public bool IsLed => !IsOnlyWatching && (Viewer is null || Viewer == Battle.Turn);

    /// <summary>What the picture and the texts may show: what the <see cref="Viewer"/> knows, or else the side whose turn it is.</summary>
    public SideView View => GetView(Viewer ?? Battle.Turn);

    /// <summary>Who is chosen, or <see cref="Battle.Nobody"/>.</summary>
    public int Chosen { get; private set; } = Battle.Nobody;

    /// <summary>Where the chosen one can go, the nearest first.</summary>
    public IReadOnlyList<GridPlace> Places => places;

    /// <summary>Whom the chosen one can strike in this turn, also after going somewhere first.</summary>
    public IReadOnlyList<int> Targets => targets;

    /// <summary>True while the player chooses tiles for the special of the chosen one.</summary>
    public bool IsUsingSpecial { get; private set; }

    /// <summary>The tiles that can be chosen for the special now.</summary>
    public IReadOnlyList<GridPlace> SpecialTiles => specialTiles;

    /// <summary>The tile that will be dug up when the player has chosen where the earth goes, or null.</summary>
    public GridPlace? TileToDigUp => tileToDigUp;

    /// <summary>The one of the others whose danger is shown alone, or <see cref="Battle.Nobody"/>.</summary>
    public int Watched { get; private set; } = Battle.Nobody;

    /// <summary>True while the danger from all others in sight is shown.</summary>
    public bool IsDangerShown { get; private set; }

    /// <summary>What waits for a second press, or null.</summary>
    public Offer? Proposal { get; private set; }

    /// <summary>What a press would do now: confirm the proposal, or choose the tile that the player points at.</summary>
    public Offer Offer { get; private set; } = Offer.Nothing;

    /// <summary>The way of the offer, with the first and the last place. It is empty when nobody goes.</summary>
    public IReadOnlyList<GridPlace> Way => way;

    /// <summary>What was done in the last step, in this order.</summary>
    public IReadOnlyList<DoneCommand> Done => done;

    /// <summary>
    /// What the watching side saw of the last turn that the computer led, in this order. It is there until the computer's next turn.
    /// </summary>
    public IReadOnlyList<DoneCommand> Happened => happened;

    /// <summary>True when the chosen one has gone and can go back.</summary>
    public bool CanTakeBack => Chosen != Battle.Nobody && rules.Check(Battle, BattleCommand.TakeBack(Chosen)) == Refusal.None;

    /// <summary>True when the chosen one has a special and can use it now, if there is something to use it on.</summary>
    public bool CanUseSpecial => CheckSpecial() == Refusal.None;

    /// <summary>True when there is something that <see cref="CommanderInput.IsBackPressed"/> would undo.</summary>
    public bool CanGoBack => Proposal is not null || Chosen != Battle.Nobody || Watched != Battle.Nobody;

    /// <summary>Says why the chosen one cannot use their special.</summary>
    public Refusal CheckSpecial()
    {
        return Chosen == Battle.Nobody ? Refusal.NobodyThere
            : Battle.GetKind(Chosen).Special is not Special special ? Refusal.CannotDoThat
            : Specials.CheckReady(Battle, Chosen, special.Kind);
    }

    /// <summary>Says whether the danger that is shown now marks a tile of the map.</summary>
    public bool IsInDanger(GridPlace tile)
    {
        return danger[(tile.Row * View.Columns) + tile.Column];
    }

    /// <summary>Plays one step.</summary>
    public void Step(in CommanderInput input)
    {
        done.Clear();
        CarryOutWhatIsAnnounced();

        if (input.IsDangerPressed)
        {
            IsDangerShown = !IsDangerShown;
            Watched = Battle.Nobody;
            FindDanger();
        }

        if (input.IsBackPressed)
        {
            GoBack();
        }
        else if (!IsLed)
        {
            LookAt(input.Tile);
            return;
        }
        else if (input.IsEndTurnPressed)
        {
            EndTurn();
        }
        else if (input.IsFinishPressed)
        {
            FinishChosen();
        }
        else if (input.IsSpecialPressed)
        {
            SwitchSpecial();
        }
        else if (input.StepsToNext != 0)
        {
            ChooseNext(input.StepsToNext);
        }
        else if (input.IsChoosePressed)
        {
            ChooseTile(input.Tile);
        }

        LookAt(input.Tile);
    }

    /// <summary>
    /// Lets the badger do what it has announced, when a person leads it. There is nothing to choose about it, so nobody has to press anything.
    /// </summary>
    private void CarryOutWhatIsAnnounced()
    {
        if (IsLed && Battle.HasToCarryOut && Battle.Winner is null)
        {
            Do(BattleCommand.CarryOut(Battle.Setup.Badger));
            Choose(Battle.Nobody);
        }
    }

    /// <summary>Counts who of the side that has its turn could still do something.</summary>
    public int CountIdle()
    {
        return Enumerable.Range(0, Battle.PieceCount).Count(IsIdle);
    }

    /// <summary>Gives what a side knows. Only whoever leads the side may use it.</summary>
    public SideView GetView(Side side)
    {
        return side == Side.Villagers ? villagersView : raidersView;
    }

    /// <summary>Lets a person lead only one side from now on, or both.</summary>
    /// <param name="side">The only side that they lead, or null for both.</param>
    public void SetViewer(Side? side)
    {
        Viewer = side;
        Watched = Battle.Nobody;
        Choose(Battle.Nobody);
        FindDanger();
        LookAt(null);
    }

    /// <summary>From now on a person leads nobody, and only watches what a side sees.</summary>
    public void WatchOnly(Side side)
    {
        IsOnlyWatching = true;
        SetViewer(side);
    }

    /// <summary>Does a command of the computer. The rules check it like one of a person.</summary>
    /// <returns>What the watching side saw of it.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a person leads the side, or when the rules do not allow it.</exception>
    public DoneCommand DoForComputer(BattleCommand command)
    {
        if (IsLed)
        {
            throw new InvalidOperationException($"A person leads the {Battle.Turn} now, so the computer cannot do {command}.");
        }

        ForgetOlderRounds(Battle.Round);
        Do(command);

        if (done[^1].IsSeen)
        {
            happened.Add(done[^1]);
        }

        return done[^1];
    }

    /// <summary>Empties the list of what happened when it is about an earlier round.</summary>
    private void ForgetOlderRounds(int round)
    {
        if (roundOfHappened != round)
        {
            roundOfHappened = round;
            happened.Clear();
        }
    }

    private bool IsIdle(int piece)
    {
        PieceState state = Battle.GetPiece(piece);
        return CanAct(piece)
            && ((!state.HasGone && !state.IsHeld) || CanStrikeSomebodyFrom(piece, state.Place) || FindSpecialTiles(piece, null).Any());
    }

    private bool CanAct(int piece)
    {
        return Battle.Winner is null && IsLed && BattleRules.CheckPiece(Battle, piece) == Refusal.None;
    }

    private bool CanStrikeSomebodyFrom(int piece, GridPlace place)
    {
        return Enumerable.Range(0, Battle.PieceCount).Any(target => HitsFrom(piece, place, target));
    }

    /// <summary>Says whether a blow from a place is allowed and does something, and is not a charge that something stops.</summary>
    private bool HitsFrom(int piece, GridPlace place, int target)
    {
        return !Blows.IsShruggedOff(Battle, target)
            && Blows.Check(Battle, piece, place, target) == Refusal.None
            && Blows.Foresee(Battle, piece, place, target).StoppedBy == ChargeStop.Nothing;
    }

    /// <summary>
    /// Goes back one thing: first the proposal, then the special, then the way that the chosen one went, then the choice itself.
    /// </summary>
    private void GoBack()
    {
        if (Proposal is not null)
        {
            Proposal = null;
        }
        else if (tileToDigUp is not null)
        {
            ChooseTileToDigUp(null);
        }
        else if (IsUsingSpecial)
        {
            LeaveSpecial();
        }
        else if (CanTakeBack)
        {
            int piece = Chosen;
            Do(BattleCommand.TakeBack(piece));
            Choose(piece);
        }
        else if (Chosen != Battle.Nobody)
        {
            Choose(Battle.Nobody);
        }
        else
        {
            Watch(Battle.Nobody);
        }
    }

    private void EndTurn()
    {
        if (Battle.Winner is not null)
        {
            return;
        }

        if (confirming.EndOfTurn && Proposal?.Kind != OfferKind.EndTurn && CountIdle() > 0)
        {
            Proposal = Offer.EndTurn;
            return;
        }

        Do(BattleCommand.EndTurn);
        Choose(Battle.Nobody);
    }

    private void FinishChosen()
    {
        if (Chosen != Battle.Nobody)
        {
            Do(BattleCommand.Finish(Chosen));
            Choose(Battle.Nobody);
        }
    }

    private void SwitchSpecial()
    {
        Proposal = null;

        if (IsUsingSpecial)
        {
            LeaveSpecial();
        }
        else if (CanUseSpecial)
        {
            IsUsingSpecial = true;
            ChooseTileToDigUp(null);
        }
    }

    private void LeaveSpecial()
    {
        IsUsingSpecial = false;
        tileToDigUp = null;
        specialTiles.Clear();
    }

    private void ChooseTileToDigUp(GridPlace? tile)
    {
        tileToDigUp = tile;
        specialTiles.Clear();
        specialTiles.AddRange(FindSpecialTiles(Chosen, tile));
    }

    /// <summary>Finds the tiles that somebody can use their special on.</summary>
    /// <param name="piece">Who uses it.</param>
    /// <param name="digUp">The tile to dig up, when only the tiles for its earth are wanted.</param>
    private IEnumerable<GridPlace> FindSpecialTiles(int piece, GridPlace? digUp)
    {
        if (Battle.GetKind(piece).Special is not Special special || Specials.CheckReady(Battle, piece, special.Kind) != Refusal.None)
        {
            return [];
        }

        GridArea area = Battle.GetArea(piece);
        IEnumerable<GridPlace> beside = Enumerable.Range(0, area.BesideCount).Select(area.GetBeside);

        return special.Kind switch
        {
            SpecialKind.Dig when digUp is GridPlace tile => beside.Where(onto => CanDig(piece, tile, onto)),
            SpecialKind.Dig => beside.Where(tile => beside.Any(onto => CanDig(piece, tile, onto))),
            _ => Enumerable.Range(0, Battle.PieceCount).Where(friend => CanHelp(piece, friend)).Select(friend => Battle.GetPiece(friend).Place),
        };
    }

    private bool CanDig(int piece, GridPlace tile, GridPlace onto)
    {
        return Specials.CheckDig(Battle, piece, tile, onto) == Refusal.None;
    }

    private bool CanHelp(int piece, int friend)
    {
        return (Battle.GetKind(piece).Special!.Kind == SpecialKind.Feed
            ? Specials.CheckFeed(Battle, piece, friend)
            : Specials.CheckWhistle(Battle, piece, friend)) == Refusal.None;
    }

    private void Watch(int piece)
    {
        Watched = piece == Watched ? Battle.Nobody : piece;
        FindDanger();
    }

    private void FindDanger()
    {
        if (Watched != Battle.Nobody || IsDangerShown)
        {
            dangerFinder.Find(View, Watched, danger);
        }
        else
        {
            Array.Clear(danger);
        }
    }

    private void ChooseNext(int direction)
    {
        int count = Battle.PieceCount;

        // Without anybody chosen, forward begins with the first one and backward with the last one.
        int start = Chosen != Battle.Nobody ? Chosen : direction > 0 ? -1 : count;

        for (int step = 1; step <= count; step++)
        {
            int piece = (((start + (step * Math.Sign(direction))) % count) + count) % count;

            if (IsIdle(piece))
            {
                Choose(piece);
                return;
            }
        }
    }

    private void ChooseTile(GridPlace? tile)
    {
        Offer offer = FindOffer(tile);

        if (Proposal is Offer proposal)
        {
            Proposal = null;

            if (offer == proposal)
            {
                Accept(offer);
                return;
            }

            // A press beside everything only cancels, and so does any press while the end of the turn waits for its own button.
            if (offer.Kind == OfferKind.Nothing || proposal.Kind == OfferKind.EndTurn)
            {
                return;
            }
        }

        if (NeedsConfirming(offer))
        {
            Proposal = offer;
            return;
        }

        Accept(offer);
    }

    private bool NeedsConfirming(in Offer offer)
    {
        return offer.Kind switch
        {
            OfferKind.Go => confirming.Going || (confirming.Uncovering && offer.IsUncovering),
            OfferKind.Strike => confirming.Striking,
            OfferKind.Feed or OfferKind.Whistle => confirming.Helping,
            _ => false,
        };
    }

    private void Accept(in Offer offer)
    {
        switch (offer.Kind)
        {
            case OfferKind.Nothing:
                LeaveOneThing();
                break;

            case OfferKind.Choose:
                Choose(offer.Piece);
                break;

            case OfferKind.Watch:
                Watch(offer.Target);
                break;

            case OfferKind.Go:
                Do(BattleCommand.Go(offer.Piece, offer.Place));
                Choose(offer.Piece);
                break;

            case OfferKind.Strike:
                if (offer.Place != Battle.GetPiece(offer.Piece).Place)
                {
                    Do(BattleCommand.Go(offer.Piece, offer.Place));
                }

                Do(BattleCommand.Strike(offer.Piece, offer.Target));
                Choose(Battle.Nobody);
                break;

            case OfferKind.ChooseDig:
                ChooseTileToDigUp(offer.Place);
                break;

            case OfferKind.Announce:
                Do(offer.Announcement.Deed == AnnouncedDeed.Charge
                    ? BattleCommand.AnnounceCharge(offer.Piece, offer.Place)
                    : BattleCommand.DigIn(offer.Piece, offer.Place));
                Choose(Battle.Nobody);
                break;

            case OfferKind.Dig:
                Do(BattleCommand.Dig(offer.Piece, offer.Place, offer.Onto));
                Choose(Battle.Nobody);
                break;

            case OfferKind.Feed:
                Do(BattleCommand.Feed(offer.Piece, offer.Target));
                Choose(Battle.Nobody);
                break;

            case OfferKind.Whistle:
                Do(BattleCommand.Whistle(offer.Piece, offer.Target));
                Choose(offer.Target);
                break;
        }
    }

    /// <summary>Answers a press on a tile that offers nothing: it leaves the special first, and then whoever is chosen.</summary>
    private void LeaveOneThing()
    {
        if (tileToDigUp is not null)
        {
            ChooseTileToDigUp(null);
        }
        else if (IsUsingSpecial)
        {
            LeaveSpecial();
        }
        else
        {
            Choose(Battle.Nobody);
        }
    }

    private void Do(BattleCommand command)
    {
        (Side turn, int round, bool isLed) = (Battle.Turn, Battle.Round, IsLed);
        DoneCommand witnessed = Witness.Describe(Battle, rules, command, Viewer ?? turn);
        rules.Do(Battle, command);
        done.Add(witnessed);

        if (isLed && (Battle.Turn, Battle.Round) != (turn, round))
        {
            TellEndOfOwnTurn(round, witnessed.EndOfTurn);
        }

        villagersView.Update(Battle);
        raidersView.Update(Battle);

        if ((turn != Battle.Turn && Viewer is null) || View.FindPiece(Watched) is null)
        {
            Watched = Battle.Nobody;
        }

        FindDanger();
    }

    /// <summary>
    /// Puts what the end of the turn of a person brought into the list of what happened, before everything that the others do then.
    /// </summary>
    private void TellEndOfOwnTurn(int round, DoneEndOfTurn endOfTurn)
    {
        ForgetOlderRounds(round);

        if (endOfTurn.IsAnything)
        {
            happened.Add(new DoneCommand(BattleCommand.EndTurn, [], null) { EndOfTurn = endOfTurn });
        }
    }

    private void Choose(int piece)
    {
        Proposal = null;
        LeaveSpecial();
        Chosen = piece != Battle.Nobody && CanAct(piece) ? piece : Battle.Nobody;
        places.Clear();
        targets.Clear();

        if (Chosen == Battle.Nobody)
        {
            return;
        }

        if (Chosen == Battle.Setup.Badger)
        {
            places.AddRange(ListPlacesOfBadger());
            return;
        }

        rules.ListPlaces(Battle, Chosen, places);
        targets.AddRange(Enumerable.Range(0, Battle.PieceCount).Where(target => FindPlaceToStrikeFrom(target) is not null));
    }

    private void LookAt(GridPlace? tile)
    {
        Offer = Proposal ?? FindOffer(tile);
        way.Clear();

        if (Offer.Kind is OfferKind.Go or OfferKind.Strike && Offer.Steps > 0)
        {
            rules.FindWay(Battle, Offer.Piece, Offer.Place, way);
        }
    }

    private Offer FindOffer(GridPlace? pointed)
    {
        if (pointed is not GridPlace tile || Battle.Winner is not null)
        {
            return Offer.Nothing;
        }

        if (IsUsingSpecial && FindSpecialOffer(tile) is Offer special)
        {
            return special;
        }

        if (Chosen != Battle.Nobody && Chosen == Battle.Setup.Badger && View.FindPieceAt(tile)?.Side != View.Side)
        {
            return OfferToAnnounce(tile);
        }

        if (View.FindPieceAt(tile) is not SeenPiece there)
        {
            return Chosen != Battle.Nobody && !IsUsingSpecial && FindPlaceOver(tile) is GridPlace place ? OfferToGo(place) : Offer.Nothing;
        }

        if (there.Number != Chosen && CanAct(there.Number))
        {
            return Offer.Nothing with { Kind = OfferKind.Choose, Piece = there.Number };
        }

        if (there.Side == View.Side)
        {
            return Offer.Nothing;
        }

        return !IsUsingSpecial && targets.Contains(there.Number)
            ? OfferToStrike(there.Number)
            : Offer.Nothing with { Kind = OfferKind.Watch, Target = there.Number };
    }

    /// <summary>Lists every place that the badger can announce to come to: each step of a charge, and wherever it can burst up.</summary>
    private IEnumerable<GridPlace> ListPlacesOfBadger()
    {
        return ListAnnouncements()
            .SelectMany(announcement => Enumerable.Range(announcement.Steps > 0 ? 1 : 0, Math.Max(announcement.Steps, 1))
                .Select(step => announcement.From.Move(announcement.Direction, step).Place))
            .Distinct();
    }

    private IEnumerable<Announcement> ListAnnouncements()
    {
        List<BattleCommand> commands = [];
        Badgers.AddAnnouncements(Battle, commands);
        return commands.Select(command => command.Kind == CommandKind.AnnounceCharge
            ? Badgers.FindChargeTo(Battle, command.Place)
            : Badgers.CreateBurst(Battle, command.Place));
    }

    /// <summary>Offers the charge that goes over a tile, or else to burst up there.</summary>
    private Offer OfferToAnnounce(GridPlace tile)
    {
        Announcement[] all = [.. ListAnnouncements()];
        Announcement chosen = all.FirstOrDefault(
            announcement => announcement.Deed == AnnouncedDeed.Charge && announcement.Contains(tile),
            all.FirstOrDefault(announcement => announcement.Deed == AnnouncedDeed.Burst && announcement.From.Place == tile));
        return chosen.Deed == AnnouncedDeed.None
            ? Offer.Nothing
            : Offer.Nothing with { Kind = OfferKind.Announce, Piece = Chosen, Place = chosen.EndsAt.Place, Announcement = chosen };
    }

    private Offer? FindSpecialOffer(GridPlace tile)
    {
        // Somebody large is fed on any of their tiles, but the list has only their place.
        int friend = Battle.FindPieceAt(tile);
        GridPlace place = friend != Battle.Nobody ? Battle.GetPiece(friend).Place : tile;

        if (!specialTiles.Contains(place))
        {
            return null;
        }

        Offer offer = Offer.Nothing with { Piece = Chosen, Target = friend };

        return Battle.GetKind(Chosen).Special!.Kind switch
        {
            SpecialKind.Dig when tileToDigUp is GridPlace digUp =>
                offer with { Kind = OfferKind.Dig, Place = digUp, Onto = tile, Digging = Specials.ForeseeDig(Battle, digUp, tile) },
            SpecialKind.Dig => offer with { Kind = OfferKind.ChooseDig, Place = tile },
            SpecialKind.Feed => offer with { Kind = OfferKind.Feed, HeartsBack = Specials.ForeseeFeed(Battle, Chosen, friend) },
            _ => offer with { Kind = OfferKind.Whistle },
        };
    }

    private Offer OfferToGo(GridPlace place)
    {
        TryToGo(place);
        GridArea area = new(place, Battle.GetKind(Chosen).Size);
        return Offer.Nothing with
        {
            Kind = OfferKind.Go,
            Piece = Chosen,
            Place = place,
            Steps = CountSteps(place),
            IsUncovering = !trial.GetPiece(Chosen).CanGoBack,
            IsInWayOfBadger = Battle.Announced.Touches(area),
            IsInCloud = Battle.IsInCloud(area),
        };
    }

    private Offer OfferToStrike(int target)
    {
        GridPlace from = FindPlaceToStrikeFrom(target) ?? Battle.GetPiece(Chosen).Place;
        Offer way = from == Battle.GetPiece(Chosen).Place ? Offer.Nothing with { Piece = Chosen, Place = from } : OfferToGo(from);
        return way with { Kind = OfferKind.Strike, Target = target, Blow = Blows.Foresee(Battle, Chosen, from, target) };
    }

    private int CountSteps(GridPlace place)
    {
        return rules.FindWay(Battle, Chosen, place, way);
    }

    /// <summary>Lets the chosen one go somewhere in the second battle.</summary>
    private void TryToGo(GridPlace place)
    {
        trial.CopyFrom(Battle);
        rules.Do(trial, BattleCommand.Go(Chosen, place));
    }

    /// <summary>
    /// Finds where the chosen one stands to cover a tile. Somebody of one tile stands on it. For somebody larger, this is the place
    /// whose lower left tile it is, or else the nearest one that covers it.
    /// </summary>
    private GridPlace? FindPlaceOver(GridPlace tile)
    {
        if (places.Contains(tile))
        {
            return tile;
        }

        int size = Battle.GetKind(Chosen).Size;
        return places.Where(place => new GridArea(place, size).Contains(tile)).Cast<GridPlace?>().FirstOrDefault();
    }

    /// <summary>
    /// Finds where to strike somebody from: where the chosen one stands, or else the nearest place. Nobody goes somewhere only for a
    /// charge that something stops. It is offered from where they stand, when nothing better is possible.
    /// </summary>
    private GridPlace? FindPlaceToStrikeFrom(int target)
    {
        GridPlace standsAt = Battle.GetPiece(Chosen).Place;

        if (HitsFrom(Chosen, standsAt, target))
        {
            return standsAt;
        }

        foreach (GridPlace place in places)
        {
            if (HitsFrom(Chosen, place, target) && CanStrikeAfterGoing(place, target))
            {
                return place;
            }
        }

        return Blows.Check(Battle, Chosen, standsAt, target) == Refusal.None ? standsAt : null;
    }

    /// <summary>Says whether somebody can still be struck from a place. From there, the chosen one may not see them any more.</summary>
    private bool CanStrikeAfterGoing(GridPlace place, int target)
    {
        TryToGo(place);
        return rules.Check(trial, BattleCommand.Strike(Chosen, target)) == Refusal.None;
    }
}

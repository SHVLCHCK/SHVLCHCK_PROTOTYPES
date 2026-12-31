// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>
/// One situation of a battle: who stands where, how many hearts they have, what digging has made of the ground, what each side has
/// seen, and whose turn it is. It only answers questions. <see cref="BattleRules"/> changes it, with commands.
/// </summary>
/// <remarks>
/// It knows everything, also what is hidden from a side. Whoever draws or plans for a side uses <see cref="SideView"/> instead.
/// <para>
/// <see cref="CopyFrom"/> takes over another situation without making garbage, so that somebody can try thousands of commands. When
/// something new can change during a battle, it belongs in here, in <see cref="CopyFrom"/>, in <see cref="IsSameAs"/> and in
/// <see cref="ContinueWith"/>.
/// </para>
/// </remarks>
internal sealed class Battle
{
    /// <summary>The number of nobody.</summary>
    public const int Nobody = -1;

    private const int SideCount = 2;

    private readonly PieceState[] pieces;

    /// <summary>Who stands on each tile. It follows from the pieces, and is here because the rules ask for it all the time.</summary>
    private readonly short[] standing;

    /// <summary>What digging has made of each tile.</summary>
    private readonly Earth[] earth;

    /// <summary>True for each tile with a hole that earth has closed for good.</summary>
    private readonly bool[] isHoleClosed;

    /// <summary>What each side sees and remembers.</summary>
    private readonly SideMemory[] memories;

    /// <summary>True for a side that has to look around again, because something has changed that it could see.</summary>
    private readonly bool[] hasToLook = new bool[SideCount];

    /// <summary>Begins a battle.</summary>
    /// <exception cref="ArgumentException">Thrown when the battle is impossible. The message lists the reasons.</exception>
    public Battle(BattleSetup setup)
    {
        // Whoever imagines a battle may know nobody of the other side.
        IReadOnlyList<string> mistakes = setup.SideWithHiddenPeople is null ? setup.FindMistakes() : [];

        if (mistakes.Count > 0)
        {
            throw new ArgumentException(string.Join(' ', mistakes), nameof(setup));
        }

        Setup = setup;
        int tileCount = setup.Map.Columns * setup.Map.Rows;
        pieces = [.. setup.Pieces.Select(CreateState)];
        standing = new short[tileCount];
        earth = new Earth[tileCount];
        isHoleClosed = new bool[tileCount];
        memories = [new SideMemory(tileCount), new SideMemory(tileCount)];
        Array.Fill(standing, (short)Nobody);

        for (int piece = 0; piece < pieces.Length; piece++)
        {
            if (!pieces[piece].IsWaiting)
            {
                Occupy(piece, piece);
            }
        }

        GrainLeft = setup.Goal?.Sacks ?? 0;
        RememberTheGoal();
        Array.Fill(hasToLook, true);
        LookAround();
    }

    public BattleSetup Setup { get; }

    /// <summary>Whose turn it is.</summary>
    public Side Turn { get; private set; } = Side.Villagers;

    /// <summary>Counts from 1. Both sides together have one turn in each round.</summary>
    public int Round { get; private set; } = 1;

    public int PieceCount => pieces.Length;

    /// <summary>How many sacks of grain are left. Both sides know it.</summary>
    public int GrainLeft { get; private set; }

    /// <summary>What the badger will do next, or nothing. Both sides know it.</summary>
    public Announcement Announced { get; private set; }

    /// <summary>What the badger did last, or nothing. It never does the same thing in the same place twice in a row.</summary>
    public Announcement LastDeed { get; private set; }

    /// <summary>The stink cloud that the badger left last. It can be gone already, which <see cref="IsInCloud"/> knows.</summary>
    public StinkCloud Cloud { get; private set; }

    /// <summary>True when the badger has to do now what it announced, before anybody else of its side can do anything.</summary>
    public bool HasToCarryOut => Announced.Deed != AnnouncedDeed.None && Turn == Side.Raiders && Announced.Round <= Round;

    /// <summary>
    /// Who has won, or null while both sides have somebody left. Whoever has not come out of a hole yet counts as somebody. When the
    /// badger is driven off, all others of its side run after it.
    /// </summary>
    public Side? Winner =>
        End switch
        {
            BattleEnd.None => null,
            BattleEnd.RaidersDrivenOff or BattleEnd.HolesClosed or BattleEnd.GrainKept => Side.Villagers,
            _ => Side.Raiders,
        };

    /// <summary>Why the battle is over, or <see cref="BattleEnd.None"/> while it goes on.</summary>
    public BattleEnd End
    {
        get
        {
            if (Setup.Goal is { Protects: string protects } && IsAnyOut(protects))
            {
                return BattleEnd.ProtectedIsOut;
            }

            if (!HasAnybody(Side.Raiders))
            {
                return BattleEnd.RaidersDrivenOff;
            }

            if (!HasAnybody(Side.Villagers))
            {
                return BattleEnd.VillagersGone;
            }

            if (Setup.Goal is not BattleGoal goal)
            {
                return BattleEnd.None;
            }

            if (goal.Kind == GoalKind.DriveOffRaiders)
            {
                return Round > goal.LastRound ? BattleEnd.RoundsRanOut : BattleEnd.None;
            }

            return GrainLeft <= 0 ? BattleEnd.GrainGone
                : goal.HoleCount > 0 && CountClosedHoles() >= goal.HoleCount ? BattleEnd.HolesClosed
                : Round > goal.LastRound ? BattleEnd.GrainKept
                : BattleEnd.None;
        }
    }

    /// <summary>Counts the holes that earth has closed for good.</summary>
    public int CountClosedHoles()
    {
        int closed = 0;

        for (int index = 0; index < Setup.Holes.Count; index++)
        {
            closed += isHoleClosed[Setup.Map.GetIndex(Setup.Holes[index])] ? 1 : 0;
        }

        return closed;
    }

    /// <summary>Says whether a raider would take a sack of grain now, if its turn ended here.</summary>
    public bool TakesGrain(int piece)
    {
        PieceState state = pieces[piece];

        if (Setup.Goal is not { Kind: GoalKind.KeepTheGrain } goal
            || GetSide(piece) != Side.Raiders
            || !state.IsHere
            || state.IsDazed
            || state.IsStuck
            || state.CameUnseen
            || piece == Setup.Badger)
        {
            return false;
        }

        GridArea area = GetArea(piece);

        for (int index = 0; index < goal.Grain.Count; index++)
        {
            if (area.FindSideOf(new GridArea(goal.Grain[index], Size: 1)) is not null)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Gives what changes about somebody.</summary>
    public PieceState GetPiece(int piece)
    {
        return pieces[piece];
    }

    public PieceKind GetKind(int piece)
    {
        return Setup.Pieces[piece].Kind;
    }

    public Side GetSide(int piece)
    {
        return Setup.Pieces[piece].Side;
    }

    /// <summary>Gives the tiles that somebody stands on.</summary>
    public GridArea GetArea(int piece)
    {
        return new GridArea(pieces[piece].Place, GetKind(piece).Size);
    }

    /// <summary>Says who stands on a tile.</summary>
    /// <returns>The number of the piece, or <see cref="Nobody"/>. That is also the answer for a tile outside the map.</returns>
    public int FindPieceAt(GridPlace tile)
    {
        return Setup.Map.Contains(tile) ? standing[Setup.Map.GetIndex(tile)] : Nobody;
    }

    /// <summary>Says what digging has made of a tile of the map.</summary>
    public Earth GetEarth(GridPlace tile)
    {
        return earth[Setup.Map.GetIndex(tile)];
    }

    /// <summary>Says what digging has made of a tile with a number of <see cref="BattleMap.GetIndex"/>.</summary>
    public Earth GetEarth(int tile)
    {
        return earth[tile];
    }

    /// <summary>
    /// Finds the next tile that is not level, by its number. Most of the ground is level, so this is much faster than asking for
    /// each tile.
    /// </summary>
    /// <param name="fromTile">The first number to look at.</param>
    /// <returns>The number of the tile, or -1 when everything from there on is level.</returns>
    public int FindNextDugTile(int fromTile)
    {
        int offset = earth.AsSpan(fromTile).IndexOfAnyExcept(Earth.Level);
        return offset < 0 ? -1 : fromTile + offset;
    }

    /// <summary>Says whether a tile, with a number of <see cref="BattleMap.GetIndex"/>, has a hole that is closed for good.</summary>
    public bool IsHoleClosed(int tile)
    {
        return isHoleClosed[tile];
    }

    /// <summary>Says whether a tile has a hole, open or closed.</summary>
    public bool IsHole(GridPlace tile)
    {
        // A loop over the numbers makes no garbage, which looking through an interface would.
        for (int index = 0; index < Setup.Holes.Count; index++)
        {
            if (Setup.Holes[index] == tile)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Says whether a tile of the map has a hole that somebody can still come out of.</summary>
    public bool HasOpenHole(GridPlace tile)
    {
        return IsHole(tile) && !isHoleClosed[Setup.Map.GetIndex(tile)];
    }

    /// <summary>Finds who comes out of a hole next.</summary>
    /// <param name="hole">The tile of the hole.</param>
    /// <param name="round">Only whoever comes in this round or before counts.</param>
    /// <returns>The number of the piece, or <see cref="Nobody"/>.</returns>
    public int FindNextOutOf(GridPlace hole, int round)
    {
        int next = Nobody;

        for (int piece = 0; piece < pieces.Length; piece++)
        {
            if (pieces[piece].IsWaiting
                && pieces[piece].Place == hole
                && pieces[piece].ComesInRound <= round
                && (next == Nobody || pieces[piece].ComesInRound < pieces[next].ComesInRound))
            {
                next = piece;
            }
        }

        return next;
    }

    /// <summary>Says whether the stink cloud is on one of the tiles of an area now.</summary>
    public bool IsInCloud(GridArea area)
    {
        if (Cloud.LastRound < Round)
        {
            return false;
        }

        for (int index = 0; index < area.TileCount; index++)
        {
            if (Cloud.Area.Contains(area.GetTile(index)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Gives what a side sees and remembers of a tile of the map.</summary>
    public TileMemory GetMemory(Side side, GridPlace tile)
    {
        return memories[(int)side][Setup.Map.GetIndex(tile)];
    }

    /// <summary>Says whether somebody of a side sees a tile now. Nobody sees anything outside the map.</summary>
    public bool Sees(Side side, GridPlace tile)
    {
        return Setup.Map.Contains(tile) && GetMemory(side, tile).IsSeen;
    }

    /// <summary>Says whether somebody of a side sees a piece now. One of its tiles is enough.</summary>
    public bool SeesPiece(Side side, int piece)
    {
        if (!pieces[piece].IsHere)
        {
            return false;
        }

        GridArea area = GetArea(piece);

        for (int index = 0; index < area.TileCount; index++)
        {
            if (Sees(side, area.GetTile(index)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Makes the situation that a side can imagine from what it knows.</summary>
    /// <param name="setup">The map and the people as far as the side knows them, with <see cref="BattleSetup.SideWithHiddenPeople"/>.</param>
    /// <param name="view">What the side knows.</param>
    /// <param name="states">What the side knows of what changes about each of the people.</param>
    public static Battle Imagine(BattleSetup setup, SideView view, IReadOnlyList<PieceState> states)
    {
        Battle battle = new(setup)
        {
            Turn = view.Turn,
            Round = view.Round,
            Announced = view.Announced,
            LastDeed = view.LastDeed,
            Cloud = view.Cloud,
            GrainLeft = view.GrainLeft,
        };
        battle.ImagineGround(view);
        Array.Fill(battle.standing, (short)Nobody);

        for (int piece = 0; piece < states.Count; piece++)
        {
            battle.pieces[piece] = states[piece];

            if (states[piece].IsHere)
            {
                battle.Occupy(piece, piece);
            }
        }

        Array.Fill(battle.hasToLook, true);
        battle.LookAround();
        return battle;
    }

    /// <summary>Makes a second situation that is the same now, and that can change without changing this one.</summary>
    public Battle Copy()
    {
        Battle copy = new(Setup);
        copy.CopyFrom(this);
        return copy;
    }

    /// <summary>Becomes the same as another situation of the same battle. It makes no garbage.</summary>
    public void CopyFrom(Battle other)
    {
        if (!ReferenceEquals(Setup, other.Setup))
        {
            throw new ArgumentException("Only situations of the same battle can be copied into each other.", nameof(other));
        }

        other.pieces.AsSpan().CopyTo(pieces);
        CopyGroundTo(this, other);
        CopyBadgerTo(this, other);
        GrainLeft = other.GrainLeft;
        Turn = other.Turn;
        Round = other.Round;
    }

    /// <summary>Says whether two situations are the same in everything that can change.</summary>
    public bool IsSameAs(Battle other)
    {
        return ReferenceEquals(Setup, other.Setup)
            && Turn == other.Turn
            && Round == other.Round
            && GrainLeft == other.GrainLeft
            && Announced == other.Announced
            && LastDeed == other.LastDeed
            && Cloud == other.Cloud
            && pieces.AsSpan().SequenceEqual(other.pieces)
            && standing.AsSpan().SequenceEqual(other.standing)
            && earth.AsSpan().SequenceEqual(other.earth)
            && isHoleClosed.AsSpan().SequenceEqual(other.isHoleClosed)
            && memories[0].IsSameAs(other.memories[0])
            && memories[1].IsSameAs(other.memories[1]);
    }

    /// <summary>
    /// Makes the situation with other numbers, such as after a data file was changed. Whoever has lost hearts has lost as many of the
    /// new ones, but nobody goes out this way.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when <see cref="BattleSetup.CanTakeOver"/> is false.</exception>
    public Battle ContinueWith(BattleSetup newSetup)
    {
        if (!newSetup.CanTakeOver(Setup))
        {
            throw new ArgumentException("Other people or another map need a new battle.", nameof(newSetup));
        }

        Battle next = new(newSetup) { Turn = Turn, Round = Round };

        // Whatever was taken stays taken, also when the number of sacks has changed.
        next.GrainLeft = Math.Max((newSetup.Goal?.Sacks ?? 0) - ((Setup.Goal?.Sacks ?? 0) - GrainLeft), 0);
        CopyGroundTo(next, this);
        CopyBadgerTo(next, this);

        for (int piece = 0; piece < pieces.Length; piece++)
        {
            int lostHearts = GetKind(piece).Hearts - pieces[piece].Hearts;
            int hearts = pieces[piece].IsOut ? 0 : Math.Max(next.GetKind(piece).Hearts - lostHearts, 1);
            int uses = (GetKind(piece).Special?.Uses ?? 0) - pieces[piece].UsesLeft;
            int usesLeft = Math.Max((next.GetKind(piece).Special?.Uses ?? 0) - uses, 0);
            next.pieces[piece] = pieces[piece] with { Hearts = hearts, UsesLeft = usesLeft };
        }

        // Everybody may see farther now, or less far.
        Array.Fill(next.hasToLook, true);
        next.LookAround();
        return next;
    }

    /// <summary>
    /// Only for reading a saved battle: makes this one, which has just begun, into the one that was saved. The caller has checked that
    /// everything fits the map.
    /// </summary>
    internal void Restore(SavedSituation saved)
    {
        Turn = saved.Turn;
        Round = saved.Round;
        GrainLeft = saved.GrainLeft;
        Announced = saved.Announced;
        LastDeed = saved.LastDeed;
        Cloud = saved.Cloud;
        saved.Pieces.CopyTo(pieces);
        saved.Earth.CopyTo(earth);
        saved.ClosedHoles.CopyTo(isHoleClosed);

        for (int side = 0; side < SideCount; side++)
        {
            for (int tile = 0; tile < earth.Length; tile++)
            {
                memories[side].Remember(tile, saved.Memories[side][tile]);
            }

            hasToLook[side] = false;
        }

        Array.Fill(standing, (short)Nobody);

        for (int piece = 0; piece < pieces.Length; piece++)
        {
            if (pieces[piece].IsHere)
            {
                Occupy(piece, piece);
            }
        }
    }

    /// <summary>Only for the rules: puts somebody somewhere, and remembers that they went there.</summary>
    internal void Go(int piece, GridPlace place)
    {
        GridPlace placeBefore = pieces[piece].Place;
        MoveTo(piece, place);
        bool uncoversSomething = LookAround();
        pieces[piece] = pieces[piece] with { PlaceBefore = placeBefore, HasGone = true, CanGoBack = !uncoversSomething };
    }

    /// <summary>Only for the rules: puts somebody back to where they were before they went.</summary>
    internal void TakeBack(int piece)
    {
        MoveTo(piece, pieces[piece].PlaceBefore);
        pieces[piece] = pieces[piece] with { HasGone = false, CanGoBack = false };
    }

    /// <summary>Only for the rules: puts somebody somewhere who did not go there.</summary>
    internal void MoveTo(int piece, GridPlace place)
    {
        Occupy(piece, Nobody);
        pieces[piece] = pieces[piece] with { Place = place, PlaceBefore = place };
        Occupy(piece, piece);
        hasToLook[(int)GetSide(piece)] = true;
    }

    /// <summary>Only for the rules: changes something about somebody that is not their place.</summary>
    internal void Change(int piece, PieceState state)
    {
        pieces[piece] = state;
    }

    /// <summary>Only for the rules: takes hearts away. Whoever has none left is out and off the map.</summary>
    internal void TakeHearts(int piece, int hearts)
    {
        pieces[piece] = pieces[piece] with { Hearts = Math.Max(pieces[piece].Hearts - hearts, 0) };

        if (pieces[piece].IsOut)
        {
            Occupy(piece, Nobody);
            hasToLook[(int)GetSide(piece)] = true;
        }
        else if (piece == Setup.Badger)
        {
            CallRaiders();
        }
    }

    /// <summary>Only for the rules: the badger says what it will do in its next turn.</summary>
    internal void Announce(Announcement announcement)
    {
        Announced = announcement;

        if (announcement.Deed == AnnouncedDeed.Burst)
        {
            Occupy(Setup.Badger, Nobody);
            pieces[Setup.Badger] = pieces[Setup.Badger] with { IsUnderground = true };
            hasToLook[(int)GetSide(Setup.Badger)] = true;
        }
    }

    /// <summary>Only for the rules: the badger begins to do what it announced, so that nothing is announced any more.</summary>
    internal void TakeUpAnnouncement()
    {
        LastDeed = Announced;
        Announced = Announcement.Nothing;
    }

    /// <summary>Only for the rules: puts somebody on the map who was below the ground. Nobody may stand there.</summary>
    internal void ComeUp(int piece, GridPlace place)
    {
        pieces[piece] = pieces[piece] with { Place = place, PlaceBefore = place, IsUnderground = false };
        Occupy(piece, piece);
        hasToLook[(int)GetSide(piece)] = true;
    }

    /// <summary>Only for the rules: lets somebody do nothing more in this turn.</summary>
    internal void Finish(int piece)
    {
        pieces[piece] = pieces[piece] with { IsFinished = true };
    }

    /// <summary>Only for the rules: changes the earth of a tile. A heap on a hole closes it for good, with everybody in it.</summary>
    internal void SetEarth(GridPlace tile, Earth newEarth)
    {
        if (newEarth == Earth.Heap && HasOpenHole(tile))
        {
            CloseHole(tile);
        }

        earth[Setup.Map.GetIndex(tile)] = newEarth;
        Array.Fill(hasToLook, true);

        // Nobody goes back to a place that is not what it was.
        for (int piece = 0; piece < pieces.Length; piece++)
        {
            if (pieces[piece].CanGoBack && new GridArea(pieces[piece].PlaceBefore, GetKind(piece).Size).Contains(tile))
            {
                pieces[piece] = pieces[piece] with { CanGoBack = false };
            }
        }
    }

    /// <summary>Only for the rules: lets the other side begin its turn.</summary>
    internal void PassTurn()
    {
        LoseHeartsInCloud();

        if (Turn == Side.Raiders)
        {
            TakeGrain();
        }

        for (int piece = 0; piece < pieces.Length; piece++)
        {
            if (GetSide(piece) == Turn)
            {
                EndTurnOf(piece);
            }
        }

        Turn = Turn.GetOther();

        if (Turn == Side.Villagers)
        {
            Round++;
            LetSomebodyOutOfEachHole();
        }

        LookAround();

        for (int piece = 0; piece < pieces.Length; piece++)
        {
            // Only raiders can come unseen. It is the one rule that is different for the two sides.
            bool cameUnseen = Turn == Side.Raiders && GetSide(piece) == Turn && pieces[piece].IsHere && !SeesPiece(Side.Villagers, piece);
            pieces[piece] = pieces[piece] with { CameUnseen = cameUnseen };
        }
    }

    /// <summary>Only for the rules: lets everybody look around for whom something has changed.</summary>
    /// <returns>True when the side whose turn it is sees a tile that it did not see just before.</returns>
    internal bool LookAround()
    {
        bool uncoversSomething = false;

        for (int side = 0; side < SideCount; side++)
        {
            if (hasToLook[side])
            {
                hasToLook[side] = false;
                uncoversSomething |= memories[side].Look(this, (Side)side) && side == (int)Turn;
            }
        }

        return uncoversSomething;
    }

    private void TakeGrain()
    {
        for (int piece = 0; piece < pieces.Length && GrainLeft > 0; piece++)
        {
            if (TakesGrain(piece))
            {
                GrainLeft--;
            }
        }
    }

    /// <summary>Lets both sides know from the start where the holes and the grain are, which the battle is about.</summary>
    private void RememberTheGoal()
    {
        if (Setup.Goal is not { Kind: GoalKind.KeepTheGrain } goal)
        {
            return;
        }

        foreach (GridPlace tile in Setup.Holes.Concat(goal.Grain))
        {
            TileMemory memory = new(IsSeen: false, WasSeen: true, Earth.Level, IsHoleClosed: false);
            memories[0].Remember(Setup.Map.GetIndex(tile), memory);
            memories[1].Remember(Setup.Map.GetIndex(tile), memory);
        }
    }

    private bool IsAnyOut(string kind)
    {
        for (int piece = 0; piece < pieces.Length; piece++)
        {
            if (pieces[piece].IsOut && Setup.Pieces[piece].Kind.Key == kind)
            {
                return true;
            }
        }

        return false;
    }

    private static PieceState CreateState(BattlePiece piece)
    {
        return new PieceState
        {
            Place = piece.Start,
            PlaceBefore = piece.Start,
            Hearts = piece.Kind.Hearts,
            IsWaiting = piece.ComesLater,
            ComesInRound = piece.ComesInRound ?? (piece.CalledInStage is not null ? PieceState.NotCalled : 0),
            UsesLeft = piece.Kind.Special?.Uses ?? 0,
        };
    }

    /// <summary>Copies everything about the badger that does not belong to a piece.</summary>
    private static void CopyBadgerTo(Battle target, Battle source)
    {
        target.Announced = source.Announced;
        target.LastDeed = source.LastDeed;
        target.Cloud = source.Cloud;
    }

    /// <summary>Copies everything that belongs to tiles.</summary>
    private static void CopyGroundTo(Battle target, Battle source)
    {
        source.standing.AsSpan().CopyTo(target.standing);
        source.earth.AsSpan().CopyTo(target.earth);
        source.isHoleClosed.AsSpan().CopyTo(target.isHoleClosed);

        for (int side = 0; side < SideCount; side++)
        {
            target.memories[side].CopyFrom(source.memories[side]);
        }
    }

    /// <summary>Takes over what a side knows of the ground. It takes for granted that the others know as much.</summary>
    private void ImagineGround(SideView view)
    {
        for (int index = 0; index < earth.Length; index++)
        {
            SeenTile tile = view.GetTile(new GridPlace(index % view.Columns, index / view.Columns));
            earth[index] = tile.Earth;
            isHoleClosed[index] = tile.Hole == HoleKind.Closed;
            TileMemory memory = new(IsSeen: false, tile.Sight != TileSight.Hidden, tile.Earth, isHoleClosed[index]);
            memories[0].Remember(index, memory);
            memories[1].Remember(index, memory);
        }
    }

    private void CloseHole(GridPlace hole)
    {
        isHoleClosed[Setup.Map.GetIndex(hole)] = true;

        for (int piece = 0; piece < pieces.Length; piece++)
        {
            if (pieces[piece].IsWaiting && pieces[piece].Place == hole)
            {
                pieces[piece] = pieces[piece] with { Hearts = 0, IsWaiting = false };
            }
        }
    }

    private void EndTurnOf(int piece)
    {
        PieceState state = pieces[piece];
        pieces[piece] = state with
        {
            PlaceBefore = state.Place,
            HasGone = false,
            CanGoBack = false,
            IsFinished = false,
            TurnsHeld = Math.Max(state.TurnsHeld - 1, 0),
            TurnsDazed = Math.Max(state.TurnsDazed - 1, 0),
            TurnsStuck = Math.Max(state.TurnsStuck - 1, 0),
            StepsTaken = 0,
        };

        if (state.IsStuck && !pieces[piece].IsStuck && !state.IsOut)
        {
            ClimbOut(piece);
        }
    }

    /// <summary>Lets the ditch fall in that held the badger, so that the ground can be dug again. When it is angry, it leaves a cloud.</summary>
    private void ClimbOut(int badger)
    {
        GridArea area = GetArea(badger);

        for (int index = 0; index < area.TileCount; index++)
        {
            if (GetEarth(area.GetTile(index)) != Earth.Level)
            {
                SetEarth(area.GetTile(index), Earth.Level);
            }
        }

        BadgerKind kind = GetKind(badger).Badger!;

        if (kind.Stages[kind.FindStage(pieces[badger].Hearts)].LeavesCloud)
        {
            GridPlace corner = new(area.Place.Column - kind.Cloud.Reach, area.Place.Row - kind.Cloud.Reach);
            Cloud = new StinkCloud(new GridArea(corner, area.Size + (2 * kind.Cloud.Reach)), Round + kind.Cloud.Rounds);
        }
    }

    /// <summary>Takes hearts from everybody who ends their turn in the stink cloud. The badger does not mind its own stink.</summary>
    private void LoseHeartsInCloud()
    {
        if (Cloud.LastRound < Round)
        {
            return;
        }

        for (int piece = 0; piece < pieces.Length; piece++)
        {
            if (GetSide(piece) == Turn && piece != Setup.Badger && pieces[piece].IsHere && IsInCloud(GetArea(piece)))
            {
                TakeHearts(piece, GetKind(Setup.Badger).Badger!.Cloud.Hearts);
            }
        }
    }

    /// <summary>
    /// Lets everybody come whom the badger calls when it is as angry as now. Their hole shows them one round before, as always.
    /// </summary>
    private void CallRaiders()
    {
        int stage = GetKind(Setup.Badger).Badger!.FindStage(pieces[Setup.Badger].Hearts);

        for (int piece = 0; piece < pieces.Length; piece++)
        {
            if (pieces[piece].IsWaiting && pieces[piece].ComesInRound == PieceState.NotCalled && Setup.Pieces[piece].CalledInStage <= stage)
            {
                pieces[piece] = pieces[piece] with { ComesInRound = Round + 2 };
            }
        }
    }

    private void LetSomebodyOutOfEachHole()
    {
        for (int index = 0; index < Setup.Holes.Count; index++)
        {
            GridPlace hole = Setup.Holes[index];
            int next = FindNextOutOf(hole, Round);

            if (next == Nobody || !IsFree(GetArea(next)))
            {
                continue;
            }

            pieces[next] = pieces[next] with { IsWaiting = false };
            Occupy(next, next);
            hasToLook[(int)GetSide(next)] = true;
        }
    }

    private bool IsFree(GridArea area)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            if (FindPieceAt(area.GetTile(index)) != Nobody)
            {
                return false;
            }
        }

        return true;
    }

    private void Occupy(int piece, int number)
    {
        GridArea area = GetArea(piece);

        for (int index = 0; index < area.TileCount; index++)
        {
            standing[Setup.Map.GetIndex(area.GetTile(index))] = (short)number;
        }
    }

    private bool HasAnybody(Side side)
    {
        if (Setup.Badger != Nobody && GetSide(Setup.Badger) == side && pieces[Setup.Badger].IsOut)
        {
            return false;
        }

        if (side == Setup.SideWithHiddenPeople)
        {
            return true;
        }

        for (int piece = 0; piece < pieces.Length; piece++)
        {
            if (!pieces[piece].IsOut && GetSide(piece) == side)
            {
                return true;
            }
        }

        return false;
    }
}

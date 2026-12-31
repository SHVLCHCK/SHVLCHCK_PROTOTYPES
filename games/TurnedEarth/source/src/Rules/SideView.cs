// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>How well a side knows a tile.</summary>
internal enum TileSight : byte
{
    /// <summary>Nobody of the side has ever seen it.</summary>
    Hidden,

    /// <summary>Somebody has seen it, but nobody sees it now. Whoever stands there now is unknown.</summary>
    Remembered,

    /// <summary>Somebody sees it now.</summary>
    Seen,
}

/// <summary>Whether a tile has a hole that raiders come out of.</summary>
internal enum HoleKind : byte
{
    None,
    Open,

    /// <summary>A heap has closed it for good.</summary>
    Closed,
}

/// <summary>What a side knows about a tile.</summary>
/// <param name="Sight">How well it knows the tile. When it is hidden, everything else says nothing.</param>
/// <param name="Ground">The ground, or null when the tile is hidden.</param>
/// <param name="Earth">What digging had made of it when the side last saw it.</param>
/// <param name="Hole">The hole there, as the side last saw it.</param>
internal readonly record struct SeenTile(TileSight Sight, GroundKind? Ground, Earth Earth, HoleKind Hole);

/// <summary>Somebody whom a side knows about.</summary>
/// <param name="Number">Their number in the battle, for commands.</param>
/// <param name="Name">Their name for the player.</param>
/// <param name="Kind">What they can do.</param>
/// <param name="Side">Who they belong to.</param>
/// <param name="State">What the side knows of what changes about them.</param>
internal readonly record struct SeenPiece(int Number, string Name, PieceKind Kind, Side Side, PieceState State)
{
    /// <summary>The tiles that they stand on.</summary>
    public GridArea Area => new(State.Place, Kind.Size);
}

/// <summary>Somebody who is about to come out of a hole.</summary>
/// <param name="Hole">The tile of the hole.</param>
/// <param name="Name">Their name for the player.</param>
/// <param name="Kind">What they can do.</param>
/// <param name="Side">Who they belong to.</param>
internal readonly record struct SeenArrival(GridPlace Hole, string Name, PieceKind Kind, Side Side);

/// <summary>
/// A battle as one side knows it: what it sees now, what it remembers, and nothing else. Whoever draws for a player or plans for
/// the computer gets this and never the <see cref="Battle"/>.
/// </summary>
/// <remarks>
/// <see cref="Update"/> takes over a battle and makes no garbage, so keep one and use it again. Everything about its own side is in
/// here. Of the other side, only whoever stands on a tile that is seen is, and without what cannot be seen on them, such as how many
/// honey cakes they have left. The badger is the only one whom both sides always know about. When something new can change during a battle, <see cref="Update"/> has to decide whether it can be
/// seen, and <see cref="IsSameAs"/> has to compare it.
/// </remarks>
internal sealed class SideView
{
    private readonly SeenTile[] tiles;
    private readonly short[] standing;
    private readonly SeenPiece[] pieces;
    private readonly SeenArrival[] arrivals;
    private int pieceCount;
    private int arrivalCount;

    /// <param name="battle">The battle. The view does not keep it.</param>
    /// <param name="side">Whose view it is.</param>
    public SideView(Battle battle, Side side)
    {
        Side = side;
        Columns = battle.Setup.Map.Columns;
        Rows = battle.Setup.Map.Rows;
        tiles = new SeenTile[Columns * Rows];
        standing = new short[Columns * Rows];
        pieces = new SeenPiece[battle.PieceCount];
        arrivals = new SeenArrival[battle.Setup.Holes.Count];
        Numbers = battle.Setup.Numbers;
        HasHiddenAreas = battle.Setup.HasHiddenAreas;
        Update(battle);
    }

    public Side Side { get; }

    /// <summary>How many tiles the map is wide.</summary>
    public int Columns { get; }

    /// <summary>How many tiles the map is high.</summary>
    public int Rows { get; }

    public Side Turn { get; private set; }

    public int Round { get; private set; }

    public Side? Winner { get; private set; }

    /// <summary>Why the battle is over, or <see cref="BattleEnd.None"/>.</summary>
    public BattleEnd End { get; private set; }

    /// <summary>How many sacks of grain are left. Both sides know it.</summary>
    public int GrainLeft { get; private set; }

    /// <summary>How many holes are closed, as far as the side knows.</summary>
    public int ClosedHoles { get; private set; }

    /// <summary>What the battle is about, or null.</summary>
    public BattleGoal? Goal { get; private set; }

    /// <summary>True when each side knows only what it sees or has seen.</summary>
    public bool HasHiddenAreas { get; }

    /// <summary>The numbers that count for everybody.</summary>
    public BattleNumbers Numbers { get; private set; }

    /// <summary>What the badger will do next, or nothing. Both sides know it, also where nobody sees anything.</summary>
    public Announcement Announced { get; private set; }

    /// <summary>What the badger did last, or nothing. It will not do the same thing in the same place next.</summary>
    public Announcement LastDeed { get; private set; }

    /// <summary>The stink cloud, which everybody can smell. When it is gone, its last round is 0.</summary>
    public StinkCloud Cloud { get; private set; }

    /// <summary>
    /// Everybody whom the side knows about: all of its own, the others who are in sight, and always the badger, which is so large and
    /// loud that both sides know where it is.
    /// </summary>
    public ReadOnlySpan<SeenPiece> Pieces => pieces.AsSpan(0, pieceCount);

    /// <summary>Whoever comes out of a hole at the beginning of the next round, unless somebody stands on it.</summary>
    public ReadOnlySpan<SeenArrival> Arrivals => arrivals.AsSpan(0, arrivalCount);

    /// <summary>
    /// Gives what a side knows about somebody while it sees them, such as in the middle of a way that ends out of its sight.
    /// </summary>
    public static SeenPiece Describe(Battle battle, int number, Side side)
    {
        PieceKind kind = battle.GetKind(number);
        Side sideOfPiece = battle.GetSide(number);
        PieceState state = battle.GetPiece(number);
        return new SeenPiece(number, battle.Setup.Pieces[number].Name, kind, sideOfPiece, sideOfPiece == side ? state : HideFromOthers(state, kind));
    }

    public bool Contains(GridPlace tile)
    {
        return tile.Column >= 0 && tile.Column < Columns && tile.Row >= 0 && tile.Row < Rows;
    }

    /// <summary>Gives what the side knows about a tile of the map.</summary>
    public SeenTile GetTile(GridPlace tile)
    {
        return tiles[GetIndex(tile)];
    }

    /// <summary>Finds who stands on a tile, as far as the side knows.</summary>
    /// <returns>The piece, or null. That is also the answer for a tile outside the map.</returns>
    public SeenPiece? FindPieceAt(GridPlace tile)
    {
        return Contains(tile) && standing[GetIndex(tile)] is short index and not Battle.Nobody ? pieces[index] : null;
    }

    /// <summary>Finds somebody by their number.</summary>
    /// <returns>The piece, or null when the side does not know about them now.</returns>
    public SeenPiece? FindPiece(int number)
    {
        foreach (SeenPiece piece in Pieces)
        {
            if (piece.Number == number)
            {
                return piece;
            }
        }

        return null;
    }

    /// <summary>Finds who comes out of a hole at the beginning of the next round.</summary>
    /// <returns>Who comes, or null when nobody does or the side does not know.</returns>
    public SeenArrival? FindArrivalAt(GridPlace hole)
    {
        foreach (SeenArrival arrival in Arrivals)
        {
            if (arrival.Hole == hole)
            {
                return arrival;
            }
        }

        return null;
    }

    /// <summary>Becomes what the side knows about a situation of the same battle.</summary>
    public void Update(Battle battle)
    {
        Turn = battle.Turn;
        Round = battle.Round;
        Winner = battle.Winner;
        End = battle.End;
        GrainLeft = battle.GrainLeft;
        Goal = battle.Setup.Goal;
        Numbers = battle.Setup.Numbers;
        Announced = battle.Announced;
        LastDeed = battle.LastDeed;
        Cloud = battle.Cloud.LastRound >= battle.Round ? battle.Cloud : default;
        UpdateTiles(battle);
        ClosedHoles = CountClosedHoles();
        UpdatePieces(battle);
        UpdateArrivals(battle);
    }

    /// <summary>Says whether two views of the same side say the same. Then nobody can tell the two situations apart.</summary>
    public bool IsSameAs(SideView other)
    {
        return Side == other.Side
            && Turn == other.Turn
            && Round == other.Round
            && Winner == other.Winner
            && GrainLeft == other.GrainLeft
            && Numbers == other.Numbers
            && Announced == other.Announced
            && LastDeed == other.LastDeed
            && Cloud == other.Cloud
            && Columns == other.Columns
            && tiles.AsSpan().SequenceEqual(other.tiles)
            && standing.AsSpan().SequenceEqual(other.standing)
            && Pieces.SequenceEqual(other.Pieces)
            && Arrivals.SequenceEqual(other.Arrivals);
    }

    /// <summary>Leaves out what nobody can see on somebody of the other side.</summary>
    private static PieceState HideFromOthers(PieceState state, PieceKind kind)
    {
        return state with
        {
            PlaceBefore = state.Place,
            HasGone = false,
            CanGoBack = false,
            IsFinished = false,
            UsesLeft = kind.Special?.Uses ?? 0,
            ReadyInRound = 0,
        };
    }

    private void UpdateTiles(Battle battle)
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                GridPlace tile = new(column, row);
                TileMemory memory = battle.GetMemory(Side, tile);
                tiles[GetIndex(tile)] = memory.WasSeen
                    ? new SeenTile(
                        memory.IsSeen ? TileSight.Seen : TileSight.Remembered, battle.Setup.Map.GetGround(tile), memory.Earth, FindHoleKind(battle, tile, memory))
                    : default;
            }
        }
    }

    private static HoleKind FindHoleKind(Battle battle, GridPlace tile, TileMemory memory)
    {
        return memory.IsHoleClosed ? HoleKind.Closed
            : battle.IsHole(tile) ? HoleKind.Open
            : HoleKind.None;
    }

    private void UpdatePieces(Battle battle)
    {
        pieceCount = 0;
        Array.Fill(standing, (short)Battle.Nobody);

        for (int number = 0; number < battle.PieceCount; number++)
        {
            if (battle.GetSide(number) != Side && number != battle.Setup.Badger && !battle.SeesPiece(Side, number))
            {
                continue;
            }

            pieces[pieceCount] = Describe(battle, number, Side);

            if (pieces[pieceCount].State.IsHere)
            {
                Occupy(pieces[pieceCount].Area, pieceCount);
            }

            pieceCount++;
        }
    }

    private void Occupy(GridArea area, int index)
    {
        for (int tile = 0; tile < area.TileCount; tile++)
        {
            standing[GetIndex(area.GetTile(tile))] = (short)index;
        }
    }

    private void UpdateArrivals(Battle battle)
    {
        arrivalCount = 0;

        for (int index = 0; index < battle.Setup.Holes.Count; index++)
        {
            GridPlace hole = battle.Setup.Holes[index];
            int next = battle.FindNextOutOf(hole, battle.Round + 1);

            if (next != Battle.Nobody && (battle.GetSide(next) == Side || battle.Sees(Side, hole)))
            {
                arrivals[arrivalCount] = new SeenArrival(hole, battle.Setup.Pieces[next].Name, battle.GetKind(next), battle.GetSide(next));
                arrivalCount++;
            }
        }
    }

    /// <summary>A loop, because a query would make garbage.</summary>
    private int CountClosedHoles()
    {
        int closed = 0;

        for (int index = 0; index < tiles.Length; index++)
        {
            closed += tiles[index].Hole == HoleKind.Closed ? 1 : 0;
        }

        return closed;
    }

    private int GetIndex(GridPlace tile)
    {
        return (tile.Row * Columns) + tile.Column;
    }
}

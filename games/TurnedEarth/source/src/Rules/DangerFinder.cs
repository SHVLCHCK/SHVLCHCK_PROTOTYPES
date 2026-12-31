// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>
/// Finds every tile on which somebody can be struck in the next turn of the other side, by everybody of it who is in sight or by one
/// of them. It asks only a <see cref="SideView"/>, so it tells nobody what is hidden.
/// </summary>
/// <remarks>
/// It rather marks a tile too many than one too few. So it takes for granted that the others see everything, that they make room for
/// each other when they can, and that hidden ground is easy to walk on.
/// </remarks>
internal sealed class DangerFinder
{
    private readonly GridWays ways;

    /// <param name="columns">How many tiles the map is wide.</param>
    /// <param name="rows">How many tiles the map is high.</param>
    public DangerFinder(int columns, int rows)
    {
        ways = new GridWays(columns, rows);
    }

    /// <summary>Marks the tiles.</summary>
    /// <param name="view">What the side in danger knows.</param>
    /// <param name="onlyPiece">The number of the one who counts, or <see cref="Battle.Nobody"/> for everybody in sight.</param>
    /// <param name="marks">A mark for each tile of the map, row after row. The marks that were in it are gone.</param>
    public void Find(SideView view, int onlyPiece, Span<bool> marks)
    {
        marks.Clear();

        foreach (SeenPiece piece in view.Pieces)
        {
            if (piece.Side == view.Side || (onlyPiece != Battle.Nobody && onlyPiece != piece.Number))
            {
                continue;
            }

            if (piece.Kind.Badger is not null)
            {
                MarkAnnounced(view, marks);
            }
            else if (piece.State.IsHere && !piece.State.IsDazed)
            {
                MarkFrom(view, piece, marks);
            }
        }
    }

    /// <summary>Marks what the badger has announced. It never does anything else in its next turn.</summary>
    private static void MarkAnnounced(SideView view, Span<bool> marks)
    {
        Announcement announced = view.Announced;

        for (int index = 0; index < announced.TileCount; index++)
        {
            Mark(view, announced.GetTile(index), marks);
        }
    }

    private static bool CanMakeRoom(SeenPiece piece)
    {
        return !piece.State.IsDazed && !piece.State.IsHeld && !piece.State.IsStuck;
    }

    /// <summary>Says whether somebody could end their way on an area, because nobody stands there who would stay.</summary>
    private static bool CanStandOn(SideView view, SeenPiece piece, GridArea area)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            if (view.FindPieceAt(area.GetTile(index)) is SeenPiece other && other.Number != piece.Number && !CanMakeRoom(other))
            {
                return false;
            }
        }

        return true;
    }

    private static void MarkBeside(SideView view, GridArea area, Span<bool> marks)
    {
        for (int index = 0; index < area.BesideCount; index++)
        {
            Mark(view, area.GetBeside(index), marks);
        }
    }

    private static void MarkThrows(SideView view, GridArea area, int reach, Span<bool> marks)
    {
        KnownCover knownCover = new(view);

        for (int index = 0; index < area.TileCount; index++)
        {
            GridPlace from = area.GetTile(index);

            for (int rows = -reach; rows <= reach; rows++)
            {
                int mostColumns = reach - Math.Abs(rows);

                for (int columns = -mostColumns; columns <= mostColumns; columns++)
                {
                    GridPlace to = new(from.Column + columns, from.Row + rows);

                    if (view.Contains(to) && !area.Contains(to) && GridLine.IsClear(knownCover, from, to))
                    {
                        Mark(view, to, marks);
                    }
                }
            }
        }
    }

    private static void MarkCharges(SideView view, SeenPiece piece, GridArea area, Span<bool> marks)
    {
        if (HasEarth(view, area, Earth.Ditch))
        {
            return;
        }

        for (int direction = 0; direction < 4; direction++)
        {
            GridArea runner = area;

            for (int step = 0; step < piece.Kind.Blow.Reach; step++)
            {
                // Somebody on a heap or in a ditch is struck too, because whoever charges stops right beside them.
                if (MarkInFront(view, piece, runner, (GridDirection)direction, marks))
                {
                    break;
                }

                runner = runner.Next((GridDirection)direction);
            }
        }
    }

    /// <summary>Marks the tiles that somebody enters with their next step.</summary>
    /// <returns>True when a charge ends there.</returns>
    private static bool MarkInFront(SideView view, SeenPiece piece, GridArea runner, GridDirection direction, Span<bool> marks)
    {
        bool endsThere = false;

        for (int index = 0; index < runner.Size; index++)
        {
            GridPlace tile = runner.GetBeside(direction, index);
            Mark(view, tile, marks);
            endsThere |= StopsCharge(view, piece, tile);
        }

        return endsThere;
    }

    private static bool StopsCharge(SideView view, SeenPiece piece, GridPlace tile)
    {
        return !view.Contains(tile)
            || view.GetTile(tile).Ground is { Steps: < 0 }
            || view.GetTile(tile).Earth != Earth.Level
            || (view.FindPieceAt(tile) is SeenPiece other && other.Number != piece.Number && (other.Side == view.Side || !CanMakeRoom(other)));
    }

    private static bool HasEarth(SideView view, GridArea area, Earth earth)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            if (view.GetTile(area.GetTile(index)).Earth == earth)
            {
                return true;
            }
        }

        return false;
    }

    private static void Mark(SideView view, GridPlace tile, Span<bool> marks)
    {
        if (view.Contains(tile) && view.GetTile(tile).Ground is not { Steps: < 0 })
        {
            marks[(tile.Row * view.Columns) + tile.Column] = true;
        }
    }

    private void MarkFrom(SideView view, SeenPiece piece, Span<bool> marks)
    {
        Blow blow = piece.Kind.Blow;
        int steps = piece.State.IsHeld ? 0 : Math.Max(piece.Kind.Steps - piece.State.StepsTaken, 0);
        ways.Find(new KnownGround(view), new GridArea(piece.State.Place, piece.Kind.Size), steps);

        foreach (GridPlace place in ways.Reached)
        {
            GridArea area = new(place, piece.Kind.Size);

            if (!CanStandOn(view, piece, area))
            {
                continue;
            }

            MarkBeside(view, area, marks);

            if (blow.Way == BlowWay.Throw)
            {
                MarkThrows(view, area, blow.Reach, marks);
            }
            else if (blow.Way == BlowWay.Charge)
            {
                MarkCharges(view, piece, area, marks);
            }
        }
    }

    /// <summary>The ground as the others find it, as far as the side in danger knows.</summary>
    private readonly struct KnownGround(SideView view) : IGridGround
    {
        public int GetSteps(GridPlace tile)
        {
            if (view.FindPieceAt(tile) is SeenPiece piece && piece.Side == view.Side)
            {
                return GridWays.Closed;
            }

            SeenTile seen = view.GetTile(tile);
            int steps = seen.Ground?.Steps ?? 1;
            return steps >= 0 && seen.Earth == Earth.Heap ? Math.Max(steps, view.Numbers.HeapSteps) : steps;
        }

        public bool EndsWay(GridPlace tile)
        {
            return view.GetTile(tile).Earth == Earth.Ditch;
        }
    }

    /// <summary>What hides something, as far as the side in danger knows.</summary>
    private readonly struct KnownCover(SideView view) : IGridCover
    {
        public bool Contains(GridPlace tile)
        {
            return view.Contains(tile);
        }

        public bool Hides(GridPlace tile)
        {
            SeenTile seen = view.GetTile(tile);
            return seen.Ground is { Hides: true } || seen.Earth == Earth.Heap;
        }
    }
}

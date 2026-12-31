// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>
/// Which tiles somebody can strike in a turn, with the way that they can go first. It works out each answer once and remembers it, and
/// also what can be struck from each single place, because most ways of a side lead over the same places.
/// </summary>
/// <remarks>
/// It takes for granted that nobody stands in the way, so it rather says yes too often than too rarely. The rules themselves say
/// exactly what is possible, but they would take a hundred times as long. <see cref="DangerFinder"/> answers the same question for the
/// player, with everybody who stands in the way.
/// </remarks>
internal sealed class StrikeTable
{
    private const int BitsPerPart = 64;

    private readonly Dictionary<(int Kind, GridPlace Place, int Steps, ulong Earth), ulong[]> tilesByStriker = [];
    private readonly Dictionary<(int Kind, GridPlace Place, ulong Earth), ulong[]> tilesByPlace = [];
    private readonly GridWays ways;
    private readonly BattleMap map;

    /// <summary>The number of the first piece of the same kind, for each piece. Comparing whole kinds would take much longer.</summary>
    private readonly int[] kinds;

    public StrikeTable(BattleSetup setup)
    {
        map = setup.Map;
        PieceKind[] kindsOfPieces = [.. setup.Pieces.Select(piece => piece.Kind)];
        kinds = [.. kindsOfPieces.Select(kind => Array.IndexOf(kindsOfPieces, kind))];
        ways = new GridWays(map.Columns, map.Rows);
    }

    /// <summary>Finds the tiles that somebody can strike.</summary>
    /// <param name="battle">The situation. Only its ground counts, and where the piece stands.</param>
    /// <param name="earthKey">A number that is different when digging has changed the ground.</param>
    /// <param name="piece">Who strikes.</param>
    /// <param name="steps">How many steps they can go first.</param>
    /// <returns>One bit for each tile, for <see cref="Contains"/>.</returns>
    public ulong[] Find(Battle battle, ulong earthKey, int piece, int steps)
    {
        (int, GridPlace, int, ulong) key = (kinds[piece], battle.GetPiece(piece).Place, steps, earthKey);

        if (!tilesByStriker.TryGetValue(key, out ulong[]? tiles))
        {
            tiles = CreateTiles();
            MarkTiles(battle, earthKey, piece, steps, tiles);
            tilesByStriker.Add(key, tiles);
        }

        return tiles;
    }

    /// <summary>Says whether one of the tiles of an area is among those that were found.</summary>
    public bool Contains(ulong[] tiles, GridArea area)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            int tile = map.GetIndex(area.GetTile(index));

            if ((tiles[tile / BitsPerPart] & (1UL << (tile % BitsPerPart))) != 0)
            {
                return true;
            }
        }

        return false;
    }

    private ulong[] CreateTiles()
    {
        return new ulong[((map.Columns * map.Rows) + BitsPerPart - 1) / BitsPerPart];
    }

    private void MarkTiles(Battle battle, ulong earthKey, int piece, int steps, ulong[] tiles)
    {
        PieceKind kind = battle.GetKind(piece);
        ways.Find(new GroundForStriker(battle), new GridArea(battle.GetPiece(piece).Place, kind.Size), steps);

        foreach (GridPlace place in ways.Reached)
        {
            ulong[] fromPlace = FindFromPlace(battle, earthKey, piece, place);

            for (int part = 0; part < tiles.Length; part++)
            {
                tiles[part] |= fromPlace[part];
            }
        }
    }

    private ulong[] FindFromPlace(Battle battle, ulong earthKey, int piece, GridPlace place)
    {
        if (tilesByPlace.TryGetValue((kinds[piece], place, earthKey), out ulong[]? tiles))
        {
            return tiles;
        }

        tiles = CreateTiles();
        tilesByPlace.Add((kinds[piece], place, earthKey), tiles);
        PieceKind kind = battle.GetKind(piece);
        GridArea area = new(place, kind.Size);

        for (int index = 0; index < area.BesideCount; index++)
        {
            Mark(area.GetBeside(index), tiles);
        }

        if (kind.Blow.Way == BlowWay.Throw)
        {
            MarkThrows(battle, area, kind.Blow.Reach, tiles);
        }
        else if (kind.Blow.Way == BlowWay.Charge && battle.GetEarth(place) != Earth.Ditch)
        {
            MarkCharges(battle, area, kind.Blow.Reach, tiles);
        }

        return tiles;
    }

    private void MarkThrows(Battle battle, GridArea area, int reach, ulong[] tiles)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            GridPlace from = area.GetTile(index);

            for (int rows = -reach; rows <= reach; rows++)
            {
                int mostColumns = reach - Math.Abs(rows);

                for (int columns = -mostColumns; columns <= mostColumns; columns++)
                {
                    GridPlace to = new(from.Column + columns, from.Row + rows);

                    if (map.Contains(to) && !IsMarked(to, tiles) && GridLine.IsClear(new BattleCover(battle), from, to))
                    {
                        Mark(to, tiles);
                    }
                }
            }
        }
    }

    private void MarkCharges(Battle battle, GridArea area, int reach, ulong[] tiles)
    {
        for (int direction = 0; direction < 4; direction++)
        {
            GridArea runner = area;

            for (int step = 0; step < reach && MarkInFront(battle, runner, (GridDirection)direction, tiles); step++)
            {
                runner = runner.Next((GridDirection)direction);
            }
        }
    }

    /// <summary>Marks the tiles that somebody enters with their next step.</summary>
    /// <returns>True when a charge can go on there.</returns>
    private bool MarkInFront(Battle battle, GridArea runner, GridDirection direction, ulong[] tiles)
    {
        bool goesOn = true;

        for (int index = 0; index < runner.Size; index++)
        {
            GridPlace tile = runner.GetBeside(direction, index);
            Mark(tile, tiles);
            goesOn &= !map.IsClosed(tile) && battle.GetEarth(tile) == Earth.Level;
        }

        return goesOn;
    }

    private bool IsMarked(GridPlace place, ulong[] tiles)
    {
        int tile = map.GetIndex(place);
        return (tiles[tile / BitsPerPart] & (1UL << (tile % BitsPerPart))) != 0;
    }

    private void Mark(GridPlace place, ulong[] tiles)
    {
        if (map.Contains(place))
        {
            int tile = map.GetIndex(place);
            tiles[tile / BitsPerPart] |= 1UL << (tile % BitsPerPart);
        }
    }

    /// <summary>The ground with nobody on it, as somebody goes on it within one turn.</summary>
    private readonly struct GroundForStriker(Battle battle) : IGridGround
    {
        public int GetSteps(GridPlace tile)
        {
            int steps = battle.Setup.Map.GetGround(tile).Steps;
            return steps >= 0 && battle.GetEarth(tile) == Earth.Heap ? Math.Max(steps, battle.Setup.Numbers.HeapSteps) : steps;
        }

        public bool EndsWay(GridPlace tile)
        {
            return battle.GetEarth(tile) == Earth.Ditch;
        }
    }
}

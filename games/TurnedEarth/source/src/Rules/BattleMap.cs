// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>
/// The ground of a battle. It never changes while the battle goes on. What digging makes of it is in <see cref="Battle"/>.
/// </summary>
internal sealed class BattleMap
{
    private readonly GroundKind[] tiles;

    /// <param name="columns">How many tiles it is wide.</param>
    /// <param name="tiles">The ground of each tile, row after row, beginning with the lowest row.</param>
    public BattleMap(int columns, IReadOnlyList<GroundKind> tiles)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);

        if (tiles.Count == 0 || tiles.Count % columns != 0)
        {
            throw new ArgumentException($"{tiles.Count} tiles do not make full rows of {columns}.", nameof(tiles));
        }

        this.tiles = [.. tiles];
        Columns = columns;
        Rows = tiles.Count / columns;
    }

    public int Columns { get; }

    public int Rows { get; }

    public bool Contains(GridPlace tile)
    {
        return tile.Column >= 0 && tile.Column < Columns && tile.Row >= 0 && tile.Row < Rows;
    }

    /// <summary>Gives the ground of a tile of the map.</summary>
    public GroundKind GetGround(GridPlace tile)
    {
        return tiles[GetIndex(tile)];
    }

    /// <summary>Says whether nobody can ever stand on a tile, because its ground is closed or it is outside the map.</summary>
    public bool IsClosed(GridPlace tile)
    {
        return !Contains(tile) || GetGround(tile).Steps < 0;
    }

    /// <summary>Gives a number for a tile, from 0 to one less than the number of tiles.</summary>
    public int GetIndex(GridPlace tile)
    {
        return (tile.Row * Columns) + tile.Column;
    }
}

/// <summary>A kind of ground.</summary>
/// <param name="Key">Its name in the data files, such as <c>grass</c>.</param>
/// <param name="Name">Its name for the player.</param>
/// <param name="Steps">How many steps it takes to enter it, or <see cref="GridWays.Closed"/>.</param>
/// <param name="Hides">True when nobody can see or throw past it.</param>
/// <param name="IsSoft">True when it can be dug up.</param>
/// <param name="IsGrain">True for the sacks of grain that raiders want.</param>
internal sealed record GroundKind(string Key, string Name, int Steps, bool Hides = false, bool IsSoft = false, bool IsGrain = false);

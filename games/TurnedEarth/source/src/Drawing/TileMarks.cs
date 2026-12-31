// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Finds out which tiles the chosen one can go to, each of them once, and what lies on the way.</summary>
/// <param name="columns">The columns of the map.</param>
/// <param name="rows">The rows of the map.</param>
internal sealed class TileMarks(int columns, int rows)
{
    private readonly bool[] isInReach = new bool[columns * rows];
    private readonly bool[] matters = new bool[columns * rows];

    /// <summary>Reads everything anew for the next picture.</summary>
    public void Update(Commander commander, GridPlace? pointed)
    {
        Array.Clear(isInReach);
        Array.Clear(matters);

        if (!commander.IsUsingSpecial && commander.View.FindPiece(commander.Chosen) is SeenPiece chosen)
        {
            foreach (GridPlace place in commander.Places)
            {
                Mark(isInReach, new GridArea(place, chosen.Kind.Size));
                Mark(matters, new GridArea(place, chosen.Kind.Size));
            }
        }

        if (pointed is GridPlace tile)
        {
            Mark(matters, new GridArea(tile, 1));
        }

        foreach (SeenPiece piece in commander.View.Pieces)
        {
            if (piece.State.IsHere)
            {
                Mark(matters, piece.Area);
            }
        }

        foreach (GridPlace place in commander.SpecialTiles)
        {
            Mark(matters, new GridArea(place, 1));
        }

        for (int index = 0; index < commander.View.Announced.TileCount; index++)
        {
            Mark(matters, new GridArea(commander.View.Announced.GetTile(index), 1));
        }
    }

    /// <summary>Says whether the chosen one can go to a tile, or with a part of them when they are large.</summary>
    public bool IsInReach(int column, int row)
    {
        return Contains(column, row) && isInReach[(row * columns) + column];
    }

    /// <summary>Says whether there is something on a tile that nothing may hide.</summary>
    public bool Matters(int column, int row)
    {
        return Contains(column, row) && matters[(row * columns) + column];
    }

    private bool Contains(int column, int row)
    {
        return column >= 0 && column < columns && row >= 0 && row < rows;
    }

    private void Mark(bool[] marks, GridArea area)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            GridPlace tile = area.GetTile(index);

            if (Contains(tile.Column, tile.Row))
            {
                marks[(tile.Row * columns) + tile.Column] = true;
            }
        }
    }
}

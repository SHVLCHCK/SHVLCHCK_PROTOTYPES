// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>What a side knows about the ground of a tile.</summary>
/// <param name="IsSeen">True when somebody of the side sees the tile now.</param>
/// <param name="WasSeen">True when somebody of the side sees it now or has seen it before.</param>
/// <param name="Earth">What the earth was like when they last saw it.</param>
/// <param name="IsHoleClosed">Whether they saw a hole there that is closed.</param>
internal readonly record struct TileMemory(bool IsSeen, bool WasSeen, Earth Earth, bool IsHoleClosed);

/// <summary>What one side sees and remembers of the ground. It belongs to a <see cref="Battle"/>, which keeps it up to date.</summary>
internal sealed class SideMemory(int tileCount)
{
    private readonly TileMemory[] tiles = new TileMemory[tileCount];

    /// <summary>Room to work in. It says nothing between two looks.</summary>
    private readonly bool[] seenNow = new bool[tileCount];

    public TileMemory this[int tile] => tiles[tile];

    public void CopyFrom(SideMemory other)
    {
        other.tiles.AsSpan().CopyTo(tiles);
    }

    public bool IsSameAs(SideMemory other)
    {
        return tiles.AsSpan().SequenceEqual(other.tiles);
    }

    /// <summary>Sets what the side remembers of a tile. Only a battle that somebody imagines begins with memories.</summary>
    public void Remember(int tile, TileMemory memory)
    {
        tiles[tile] = memory;
    }

    /// <summary>Lets everybody of a side look around, and remembers what they see.</summary>
    /// <returns>True when they see a tile that nobody of the side saw just before.</returns>
    public bool Look(Battle battle, Side side)
    {
        MarkWhatIsSeen(battle, side);
        bool uncoversSomething = false;

        for (int tile = 0; tile < tiles.Length; tile++)
        {
            if (seenNow[tile])
            {
                uncoversSomething |= !tiles[tile].IsSeen;
                tiles[tile] = new TileMemory(true, true, battle.GetEarth(tile), battle.IsHoleClosed(tile));
            }
            else if (tiles[tile].IsSeen)
            {
                tiles[tile] = tiles[tile] with { IsSeen = false };
            }
        }

        return uncoversSomething;
    }

    private void MarkWhatIsSeen(Battle battle, Side side)
    {
        if (!battle.Setup.HasHiddenAreas)
        {
            Array.Fill(seenNow, true);
            return;
        }

        Array.Clear(seenNow);

        for (int piece = 0; piece < battle.PieceCount; piece++)
        {
            if (battle.GetSide(piece) == side && battle.GetPiece(piece).IsHere)
            {
                GridSight.MarkSeen(
                    new BattleCover(battle), battle.GetArea(piece), battle.GetKind(piece).Sight, battle.Setup.Map.Columns, seenNow);
            }
        }
    }
}

/// <summary>What hides something in a battle: walls, trees and heaps.</summary>
internal readonly struct BattleCover(Battle battle) : IGridCover
{
    public bool Contains(GridPlace tile)
    {
        return battle.Setup.Map.Contains(tile);
    }

    public bool Hides(GridPlace tile)
    {
        return battle.Setup.Map.GetGround(tile).Hides || battle.GetEarth(tile) == Earth.Heap;
    }
}

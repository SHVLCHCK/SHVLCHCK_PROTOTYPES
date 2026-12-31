// 261226_code
// 261226_documentation
using System.Numerics;
using Shvlchck.TopDown;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>How the hero begins in an area.</summary>
/// <param name="Feet">Where her feet are, in tiles. There must be room for her.</param>
/// <param name="Facing">The side to which she looks.</param>
internal sealed record AreaBeginning(Vector2 Feet, Facing Facing)
{
    /// <summary>Gets how many hits she can still take, or null for all.</summary>
    public int? HitsLeft { get; init; }

    /// <summary>Gets the tiles of the enemies that she beat before, and that are no longer there.</summary>
    public IReadOnlySet<(int Column, int Row)> BeatenHomes { get; init; } = new HashSet<(int Column, int Row)>();

    /// <summary>Gets the tiles where she has dug before.</summary>
    public IReadOnlySet<(int Column, int Row)> DugTiles { get; init; } = new HashSet<(int Column, int Row)>();

    /// <summary>Gets the tiles with the chests and doors that she has opened before.</summary>
    public IReadOnlySet<(int Column, int Row)> OpenedTiles { get; init; } = new HashSet<(int Column, int Row)>();

    /// <summary>Gets how many more hits than usual she can take.</summary>
    public int ExtraHits { get; init; }

    /// <summary>Gives the beginning at the start of an area, with all hits and all enemies.</summary>
    public static AreaBeginning AtStartOf(Area area)
    {
        return new AreaBeginning(area.Start, Facing.Down);
    }
}

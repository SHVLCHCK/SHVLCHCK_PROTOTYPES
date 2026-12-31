// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>Somebody who takes part in a battle, and where they begin.</summary>
/// <param name="Name">The name for the player. No two in a battle have the same.</param>
/// <param name="Kind">What they can do.</param>
/// <param name="Side">Who they belong to.</param>
/// <param name="Start">
/// Where they stand at first, or the hole that they come out of. For somebody larger than a tile, this is the lower left one.
/// </param>
/// <param name="ComesInRound">
/// The round at whose beginning they come out of the hole, or null when they are there from the start.
/// </param>
internal sealed record BattlePiece(string Name, PieceKind Kind, Side Side, GridPlace Start, int? ComesInRound = null)
{
    /// <summary>
    /// The stage of the badger's anger in which it calls them out of their hole, or null when it never does. See <see cref="BadgerKind.Stages"/>.
    /// </summary>
    public int? CalledInStage { get; init; }

    /// <summary>True when they are in a hole at first.</summary>
    public bool ComesLater => ComesInRound is not null || CalledInStage is not null;

    public GridArea StartArea => new(Start, Kind.Size);
}

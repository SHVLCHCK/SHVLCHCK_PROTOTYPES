// 261226_code
// 261226_documentation
using Shvlchck.Games.DeepSett.Fighting;

namespace Shvlchck.Games.DeepSett;

/// <summary>A villager in an area.</summary>
/// <param name="Mark">Who it is, which is the mark of the tile.</param>
/// <param name="Tile">The tile where the villager stands.</param>
internal readonly record struct VillagerPlace(string Mark, GroundBox Tile);

// 261227_code
// 261227_documentation
namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>Everything about a battle that can change, as it is read from a saved game.</summary>
/// <param name="Turn">Whose turn it is.</param>
/// <param name="Round">The round.</param>
/// <param name="GrainLeft">How many sacks are left.</param>
/// <param name="Announced">What the badger will do next.</param>
/// <param name="LastDeed">What it did last.</param>
/// <param name="Cloud">The stink cloud.</param>
/// <param name="Pieces">What changes about each of the people, in the order of their numbers.</param>
/// <param name="Earth">What digging has made of each tile.</param>
/// <param name="ClosedHoles">True for each tile with a closed hole.</param>
/// <param name="Memories">What each side sees and remembers of each tile.</param>
internal sealed record SavedSituation(
    Side Turn,
    int Round,
    int GrainLeft,
    Announcement Announced,
    Announcement LastDeed,
    StinkCloud Cloud,
    PieceState[] Pieces,
    Earth[] Earth,
    bool[] ClosedHoles,
    TileMemory[][] Memories);

// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>The cloud that an angry badger leaves when it climbs out of a ditch. Both sides know where it is.</summary>
/// <param name="Area">The square that it covers. A part of it can lie outside the map.</param>
/// <param name="LastRound">The last round in which it is there. 0 is no cloud.</param>
internal readonly record struct StinkCloud(GridArea Area, int LastRound);

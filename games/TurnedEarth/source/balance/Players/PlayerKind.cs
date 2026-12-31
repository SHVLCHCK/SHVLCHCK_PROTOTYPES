// 261227_code
// 261227_documentation
namespace Shvlchck.Games.TurnedEarth.Balance.Players;

/// <summary>How a test player chooses what to do.</summary>
internal enum PlayerKind
{
    /// <summary>Does anything that is allowed.</summary>
    Random,

    /// <summary>
    /// Plans like the computer of the game. On easy it is the beginner, who does not think about an answer, and on normal the careful
    /// player.
    /// </summary>
    Planner,

    /// <summary>Plans how to get away, and never strikes.</summary>
    Run,

    /// <summary>Stays behind heaps, goes to nobody and strikes whoever comes.</summary>
    Hide,

    /// <summary>Sends only the heroine. The others stay on their tile and defend themselves there.</summary>
    Alone,
}

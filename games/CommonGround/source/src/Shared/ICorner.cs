// 261230_code
// 261230_documentation
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>
/// A place of the game that shows one kind of enemy, move or fight. It knows nothing about the other corners and nothing about the menus.
/// </summary>
internal interface ICorner : IDisposable
{
    // Only with the green or the hillside.
    /// <summary>
    /// The result of what has just ended well, until the player begins again. It is null in the meantime, and always in a corner without a list.
    /// </summary>
    CornerResult? Result => null;

    /// <summary>Whether the player has won here, which the story of the game remembers.</summary>
    bool IsWon { get; }

    /// <summary>Goes on by one step. Nobody calls it while the game is paused.</summary>
    void Step(InputState input);

    /// <param name="frame">The frame.</param>
    /// <param name="blend">How far the picture is between the last two steps. It is 1 while the game is paused.</param>
    void Draw(Frame frame, float blend);

    void ReportState(GameState state);
}

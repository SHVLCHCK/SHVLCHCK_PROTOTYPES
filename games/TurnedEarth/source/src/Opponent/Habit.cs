// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>
/// Says whether somebody would ever do something. A test player that never strikes or never sends anybody is a computer player with a
/// habit. It gets only an imagined battle, so it cannot know what is hidden. It must allow everybody to stay and finish.
/// </summary>
/// <param name="imagined">The situation, as the side imagines it.</param>
/// <param name="action">What somebody could do in it.</param>
internal delegate bool Habit(Battle imagined, PieceAction action);

// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Rules;

/// <summary>How much each card without a number of its own does.</summary>
/// <param name="HeapDepth">How much deeper a treasure is after a heap.</param>
/// <param name="CakeHoney">How much more honey a treasure is worth after a honey cake.</param>
/// <param name="HammerDepth">How deep the hammer digs in each hole.</param>
/// <param name="ClawLeast">The least that the claw can dig.</param>
/// <param name="ClawMost">The most that the claw can dig.</param>
internal sealed record CardNumbers(int HeapDepth, int CakeHoney, int HammerDepth, int ClawLeast, int ClawMost);

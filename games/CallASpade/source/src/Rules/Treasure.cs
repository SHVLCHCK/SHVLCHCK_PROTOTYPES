// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Rules;

/// <summary>Something that lies in the ground.</summary>
/// <param name="Name">What it is.</param>
/// <param name="Depth">How deep it lies.</param>
/// <param name="Worth">How much honey it is worth.</param>
internal sealed record Treasure(string Name, int Depth, int Worth);

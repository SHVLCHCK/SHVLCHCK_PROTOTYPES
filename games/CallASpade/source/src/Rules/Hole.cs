// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Rules;

/// <summary>One of the holes, as both can see it.</summary>
/// <param name="Treasure">The number of the treasure in <see cref="DuelSetup.Treasures"/>, or <see cref="None"/>.</param>
/// <param name="Dug">How deep the hole is.</param>
/// <param name="Depth">How deep the treasure lies, with all heaps.</param>
/// <param name="Worth">How much honey the treasure is worth, with all honey cakes.</param>
/// <param name="LastTool">The tool of the last digging card in this hole, since this treasure is here.</param>
/// <param name="ClosedInTurn">The number of the turn in which bees close the hole, or <see cref="None"/>.</param>
internal readonly record struct Hole(int Treasure, int Dug, int Depth, int Worth, Tool LastTool, int ClosedInTurn)
{
    public const int None = -1;

    /// <summary>A place whose treasure is gone, when no other one is left. It is never used again.</summary>
    public static Hole Empty { get; } = new(None, 0, 0, 0, Tool.None, None);

    public bool HasTreasure => Treasure != None;

    /// <summary>How much is still to dig.</summary>
    public int Left => Depth - Dug;
}

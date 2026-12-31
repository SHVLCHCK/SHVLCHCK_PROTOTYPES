// 261227_code
// 261227_documentation
using System.Runtime.CompilerServices;

namespace Shvlchck.Games.CallASpade.Rules;

/// <summary>What a card does to a hole.</summary>
internal enum HoleChangeKind
{
    None,

    /// <summary>The hole gets deeper, and the treasure stays in it.</summary>
    Digs,

    /// <summary>The hole is exactly as deep as the treasure, so whoever played the card gets it.</summary>
    Takes,

    /// <summary>The hole is too deep and caves in, so the other one gets the treasure.</summary>
    CavesIn,

    /// <summary>The treasure is deeper than before.</summary>
    ThrowsBack,

    /// <summary>The treasure is worth more.</summary>
    Sweetens,

    /// <summary>The other one cannot use the hole in the next turn.</summary>
    Closes,
}

/// <summary>What a card does to one hole, with the numbers that come out.</summary>
/// <param name="Kind">What it does.</param>
/// <param name="Dug">How deep the hole is then, also when it caves in or the treasure is taken.</param>
/// <param name="Depth">How deep the treasure lies then.</param>
/// <param name="Worth">How much honey it is worth then.</param>
internal readonly record struct HoleChange(HoleChangeKind Kind, int Dug, int Depth, int Worth)
{
    /// <summary>True when another treasure comes to this place.</summary>
    public bool EmptiesHole => Kind is HoleChangeKind.Takes or HoleChangeKind.CavesIn;
}

/// <summary>What a card does to each hole.</summary>
[InlineArray(Duel.HoleCount)]
internal struct HoleChanges
{
    private HoleChange first;
}

/// <summary>What playing a card does. The same calculation says it before and does it, so the two are always the same.</summary>
internal struct PlayOutcome
{
    /// <summary>Who plays the card.</summary>
    public Side Side { get; init; }

    /// <summary>What was played.</summary>
    public DuelCommand Command { get; init; }

    /// <summary>What happens to each hole.</summary>
    public HoleChanges Holes;

    /// <summary>True when the same one must play once more in this turn.</summary>
    public bool PlaysOnceMore { get; set; }

    /// <summary>True when the duel is over afterwards.</summary>
    public bool EndsDuel { get; set; }
}

// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Rules;

/// <summary>What a digging card digs with. Two cards with the same tool in one hole let somebody play once more.</summary>
internal enum Tool
{
    /// <summary>A heap or a special card has no tool.</summary>
    None,
    Shovel,
    Pick,
    Hoe,
}

/// <summary>What a card does.</summary>
internal enum CardKind
{
    /// <summary>Digs as deep as its number, with a tool.</summary>
    Digging,

    /// <summary>Throws earth back, so that a treasure is deeper than before.</summary>
    Heap,

    /// <summary>Makes a treasure worth more honey. The baker brings it.</summary>
    HoneyCake,

    /// <summary>Close a hole to the other one for a turn. The beekeeper brings them.</summary>
    Bees,

    /// <summary>Digs in all holes at once. The smith brings it.</summary>
    Hammer,

    /// <summary>Show the other hand for this turn, and let somebody play once more. Grandmother brings them.</summary>
    Spectacles,

    /// <summary>Digs as deep as somebody chooses. The badger brings it.</summary>
    Claw,
}

/// <summary>What is on the front of a card.</summary>
/// <param name="Kind">What it does.</param>
/// <param name="Number">How deep a digging card digs, or 0 for all others.</param>
/// <param name="Tool">The tool of a digging card.</param>
internal readonly record struct Card(CardKind Kind, int Number = 0, Tool Tool = Tool.None)
{
    /// <summary>
    /// True for a card that does the same in whichever hole it is put. Its command names <see cref="Duel.EveryHole"/> and no single one.
    /// </summary>
    public bool IsForEveryHole => Kind is CardKind.Hammer or CardKind.Spectacles;

    /// <summary>True for a card with which one chooses how deep it digs.</summary>
    public bool NeedsDepth => Kind == CardKind.Claw;
}

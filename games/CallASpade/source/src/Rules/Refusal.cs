// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Rules;

/// <summary>Why a command is not allowed.</summary>
internal enum Refusal
{
    /// <summary>It is allowed.</summary>
    None,
    DuelIsOver,

    /// <summary>The card is not in the hand of the one whose turn it is.</summary>
    NotInHand,

    /// <summary>The command names a hole that does not exist, or a single hole for a card that needs none, or the other way around.</summary>
    WrongHole,

    /// <summary>No treasure is left for this hole.</summary>
    NoTreasure,

    /// <summary>The bees of the other one close the hole in this turn.</summary>
    ClosedByBees,

    /// <summary>The claw cannot dig that deep, or another card was told how deep to dig.</summary>
    WrongDepth,
}

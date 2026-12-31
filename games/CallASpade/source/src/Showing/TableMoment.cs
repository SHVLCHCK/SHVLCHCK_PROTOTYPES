// 261227_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Showing;

/// <summary>Something that can be seen on the table just now, which a sound, a tune or a guest can react to.</summary>
internal enum TableMomentKind
{
    /// <summary>A new game is dealt.</summary>
    Dealt,

    /// <summary>A card left the pile and flies to a hand.</summary>
    Drawn,

    /// <summary>The computer takes a card out of its hand and turns it over.</summary>
    CardShown,

    /// <summary>A card hit the ground, so what it does is seen now.</summary>
    CardHit,
}

/// <param name="Kind">What happened.</param>
/// <param name="Outcome">What the card did, for <see cref="TableMomentKind.CardHit"/>.</param>
internal readonly record struct TableMoment(TableMomentKind Kind, PlayOutcome Outcome = default);

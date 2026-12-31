// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Commanding;

/// <summary>What choosing a tile would do.</summary>
internal enum OfferKind
{
    /// <summary>Nothing. When somebody is chosen, they are not chosen any more.</summary>
    Nothing,

    /// <summary>Chooses somebody.</summary>
    Choose,

    /// <summary>Shows what one of the others can strike in their next turn, or stops showing it.</summary>
    Watch,

    /// <summary>The chosen one goes there.</summary>
    Go,

    /// <summary>The chosen one strikes somebody, after going to a better place when that is needed.</summary>
    Strike,

    /// <summary>Chooses the tile to dig up. Nothing happens before the player has said where the earth goes.</summary>
    ChooseDig,

    /// <summary>The chosen one digs up the tile that was chosen before, and throws the earth here.</summary>
    Dig,

    /// <summary>The chosen one gives hearts back to a friend.</summary>
    Feed,

    /// <summary>The chosen one gives a friend another turn.</summary>
    Whistle,

    /// <summary>The badger announces what it does in the next round. Only whoever leads both sides ever gets this.</summary>
    Announce,

    /// <summary>The turn ends, although somebody could still do something. No tile offers this, only its button.</summary>
    EndTurn,
}

/// <summary>What the player can do with one press, and exactly what will happen then.</summary>
internal readonly record struct Offer
{
    public static Offer Nothing { get; } = new() { Kind = OfferKind.Nothing, Piece = Battle.Nobody, Target = Battle.Nobody };

    public static Offer EndTurn { get; } = Nothing with { Kind = OfferKind.EndTurn };

    public required OfferKind Kind { get; init; }

    /// <summary>Who is chosen or does it.</summary>
    public required int Piece { get; init; }

    /// <summary>Who is struck, fed, whistled for or watched.</summary>
    public required int Target { get; init; }

    /// <summary>Where they go, where they strike from, or which tile they dig up.</summary>
    public GridPlace Place { get; init; }

    /// <summary>How many steps the way takes. It is 0 when they do not go.</summary>
    public int Steps { get; init; }

    /// <summary>True when the way uncovers something, so that it cannot be taken back.</summary>
    public bool IsUncovering { get; init; }

    /// <summary>What the blow does.</summary>
    public BlowResult Blow { get; init; }

    /// <summary>Where the earth is thrown.</summary>
    public GridPlace Onto { get; init; }

    /// <summary>What digging does.</summary>
    public DigResult Digging { get; init; }

    /// <summary>What the badger would announce.</summary>
    public Announcement Announcement { get; init; }

    /// <summary>True when the badger has announced to come to where the way ends.</summary>
    public bool IsInWayOfBadger { get; init; }

    /// <summary>True when the way ends in the stink cloud.</summary>
    public bool IsInCloud { get; init; }

    /// <summary>How many hearts a friend gets back.</summary>
    public int HeartsBack { get; init; }
}

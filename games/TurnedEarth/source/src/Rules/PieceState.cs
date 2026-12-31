// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>What changes about somebody during a battle.</summary>
internal readonly record struct PieceState
{
    /// <summary>The round of somebody whom the badger has not called yet.</summary>
    public const int NotCalled = int.MaxValue;

    /// <summary>Where they stand, or where they stood last when they are out. Whoever waits in a hole has the place of the hole.</summary>
    public GridPlace Place { get; init; }

    /// <summary>Where they stood before they went in this turn. It is the same as the place while they have not gone.</summary>
    public GridPlace PlaceBefore { get; init; }

    /// <summary>How many hearts they have left. Whoever has none is out.</summary>
    public int Hearts { get; init; }

    /// <summary>True while they have not come out of their hole yet.</summary>
    public bool IsWaiting { get; init; }

    /// <summary>
    /// The round at whose beginning they come out of their hole, or <see cref="NotCalled"/> when they wait until the badger calls them.
    /// </summary>
    public int ComesInRound { get; init; }

    /// <summary>True while they are below the ground, where nobody sees or reaches them. Only the badger can do that.</summary>
    public bool IsUnderground { get; init; }

    /// <summary>True when they have gone somewhere in this turn.</summary>
    public bool HasGone { get; init; }

    /// <summary>True when the way that they went can still be taken back, as far as it depends on them.</summary>
    public bool CanGoBack { get; init; }

    /// <summary>True when they can do nothing more in this turn.</summary>
    public bool IsFinished { get; init; }

    /// <summary>True when nobody of the other side saw them as this turn began. Then they cannot strike in it.</summary>
    public bool CameUnseen { get; init; }

    /// <summary>For how many of their own turns a ditch still holds them. This one counts.</summary>
    public int TurnsHeld { get; init; }

    /// <summary>At the end of how many of their own turns they are no longer dazed. This one counts.</summary>
    public int TurnsDazed { get; init; }

    /// <summary>
    /// At the end of how many of their own turns the badger climbs out of the ditch that holds it. This one counts. Until then every
    /// blow counts, and it can do nothing.
    /// </summary>
    public int TurnsStuck { get; init; }

    /// <summary>How many steps fewer they have in their next turn, or in this one when it is theirs.</summary>
    public int StepsTaken { get; init; }

    /// <summary>How often they can still use their special in this battle, when that is limited.</summary>
    public int UsesLeft { get; init; }

    /// <summary>The first round in which they can use their special again, when it needs rest.</summary>
    public int ReadyInRound { get; init; }

    public bool IsOut => Hearts == 0;

    /// <summary>True when they stand on the map.</summary>
    public bool IsHere => Hearts > 0 && !IsWaiting && !IsUnderground;

    public bool IsHeld => TurnsHeld > 0;

    public bool IsDazed => TurnsDazed > 0;

    /// <summary>True while a ditch holds the badger.</summary>
    public bool IsStuck => TurnsStuck > 0;
}

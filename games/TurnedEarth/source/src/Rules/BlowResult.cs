// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>What ends a charge before it gets to whoever it is meant for.</summary>
internal enum ChargeStop
{
    Nothing,

    /// <summary>Whoever charges falls into it.</summary>
    Ditch,

    /// <summary>Whoever charges flattens it.</summary>
    Heap,

    /// <summary>A wall, water, a tree or the edge of the map.</summary>
    Wall,
}

/// <summary>Exactly what a blow does. The rules use the same answer for showing it before and for doing it.</summary>
internal readonly record struct BlowResult
{
    /// <summary>How many hearts the blow itself takes away.</summary>
    public int HeartsFromBlow { get; init; }

    /// <summary>How many more are lost, because another one of the same kind is beside whoever is struck.</summary>
    public int HeartsTogether { get; init; }

    /// <summary>How many more are lost, because whoever is struck is dazed.</summary>
    public int HeartsFromDaze { get; init; }

    /// <summary>How many more are lost, because whoever is struck is pushed against something.</summary>
    public int HeartsFromPush { get; init; }

    /// <summary>True when the blow does nothing, because the badger is not stuck and its thick skin shrugs off everything.</summary>
    public bool IsShruggedOff { get; init; }

    /// <summary>True when no hearts are left. Nobody who is out is pushed.</summary>
    public bool IsOut { get; init; }

    /// <summary>Where whoever is struck stands afterwards, or null when they stay where they are.</summary>
    public GridPlace? PushedTo { get; init; }

    /// <summary>True when they are pushed, but something solid or somebody is behind them.</summary>
    public bool IsPushedAgainst { get; init; }

    /// <summary>True when they are pushed into a ditch, which holds them.</summary>
    public bool IsHeld { get; init; }

    /// <summary>How many steps fewer they have in their next turn.</summary>
    public int StepsTaken { get; init; }

    /// <summary>Where whoever strikes ends up, or null when they do not leave their place.</summary>
    public GridPlace? StrikerGoesTo { get; init; }

    /// <summary>What ended the charge. When it is not nothing, nobody is struck, and whoever charged is dazed.</summary>
    public ChargeStop StoppedBy { get; init; }

    /// <summary>All hearts that whoever is struck loses.</summary>
    public int Hearts => HeartsFromBlow + HeartsTogether + HeartsFromDaze + HeartsFromPush;
}

/// <summary>Exactly what digging does.</summary>
/// <param name="Dug">What the tile is afterwards that was dug up.</param>
/// <param name="Covered">What the tile is afterwards on which the earth was thrown.</param>
/// <param name="ClosesHole">True when the earth closes a hole for good.</param>
internal readonly record struct DigResult(Earth Dug, Earth Covered, bool ClosesHole);

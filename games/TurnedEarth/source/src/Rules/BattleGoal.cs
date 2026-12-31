// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>What a battle is about, besides not losing everybody.</summary>
[JsonConverter(typeof(DataEnumConverter<GoalKind>))]
internal enum GoalKind
{
    /// <summary>The villagers win when no raider is left, and lose when that is not done after the last round.</summary>
    DriveOffRaiders,

    /// <summary>
    /// The villagers win when every hole is closed, or when some grain is still there after the last round. They lose when it is gone.
    /// </summary>
    KeepTheGrain,
}

/// <summary>Why a battle is over.</summary>
internal enum BattleEnd
{
    /// <summary>It goes on.</summary>
    None,
    RaidersDrivenOff,
    VillagersGone,

    /// <summary>Somebody is out who has to stay.</summary>
    ProtectedIsOut,
    RoundsRanOut,
    HolesClosed,
    GrainKept,
    GrainGone,
}

/// <summary>The goal of one battle. It never changes while the battle goes on.</summary>
/// <param name="Kind">What it is about.</param>
/// <param name="LastRound">The battle is over after this round.</param>
internal sealed record BattleGoal(GoalKind Kind, int LastRound)
{
    /// <summary>The name of the kind of piece whose loss loses the battle, or null.</summary>
    public string? Protects { get; init; }

    /// <summary>How many sacks of grain there are at the start.</summary>
    public int Sacks { get; init; }

    /// <summary>The tiles with grain. A raider that ends its turn beside one takes a sack.</summary>
    public IReadOnlyList<GridPlace> Grain { get; init; } = [];

    /// <summary>How many holes there are to close. A side that imagines a battle may not know where all of them are.</summary>
    public int HoleCount { get; init; }
}

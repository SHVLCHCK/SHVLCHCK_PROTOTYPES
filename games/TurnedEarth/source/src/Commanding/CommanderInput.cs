// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Commanding;

/// <summary>What the player wants in one step. It does not say with which key or button.</summary>
internal readonly record struct CommanderInput
{
    /// <summary>The tile that the player points at, or null.</summary>
    public GridPlace? Tile { get; init; }

    /// <summary>True when the player chooses this tile, or confirms what choosing it will do.</summary>
    public bool IsChoosePressed { get; init; }

    /// <summary>True when the player wants to undo the last thing that can be undone.</summary>
    public bool IsBackPressed { get; init; }

    /// <summary>True when the chosen one should do nothing more in this turn.</summary>
    public bool IsFinishPressed { get; init; }

    public bool IsEndTurnPressed { get; init; }

    /// <summary>True when the player begins to use the special of the chosen one, or stops it.</summary>
    public bool IsSpecialPressed { get; init; }

    /// <summary>True when the player wants to see what all others in sight can strike, or not to see it any more.</summary>
    public bool IsDangerPressed { get; init; }

    /// <summary>1 for the next one who can still do something, -1 for the one before, and 0 for neither.</summary>
    public int StepsToNext { get; init; }
}

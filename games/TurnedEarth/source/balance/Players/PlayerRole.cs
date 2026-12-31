// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Balance.Players;

/// <summary>Who leads a side in a test, and what is different about its people.</summary>
/// <param name="Kind">How they choose what to do.</param>
/// <param name="Level">How much they compare. Somebody who plays by chance does not need it.</param>
internal sealed record PlayerRole(PlayerKind Kind, ComputerLevel Level)
{
    /// <summary>Somebody who thinks about every turn, as the computer does on normal.</summary>
    public static PlayerRole Careful { get; } = new(PlayerKind.Planner, ComputerLevel.Normal);

    /// <summary>Somebody who does what helps most right now.</summary>
    public static PlayerRole Beginner { get; } = new(PlayerKind.Planner, ComputerLevel.Easy);

    /// <summary>The key of the one who has to do without what makes them special, or null.</summary>
    public string? Without { get; init; }

    /// <summary>The key of the one who has one heart more, or null.</summary>
    public string? WithOneHeartMore { get; init; }

    /// <summary>Says whether somebody of a kind has something that can be left out: a special, a push or a sting that slows down.</summary>
    public static bool IsSpecial(PieceKind kind)
    {
        return kind.Special is not null || kind.Blow.Pushes || kind.Blow.StepsTaken > 0;
    }

    /// <summary>Gives what somebody of the side can do in this test.</summary>
    public PieceKind Change(PieceKind kind)
    {
        PieceKind changed = kind.Key == Without
            ? kind with { Special = null, Blow = kind.Blow with { Pushes = false, StepsTaken = 0 } }
            : kind;
        return kind.Key == WithOneHeartMore ? changed with { Hearts = changed.Hearts + 1 } : changed;
    }
}

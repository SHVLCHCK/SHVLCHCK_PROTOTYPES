// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Balance.Playing;

/// <summary>How a battle went.</summary>
internal sealed record PlayedBattle
{
    public required int Number { get; init; }

    /// <summary>The side that has won, or null when the last round was over before anybody had.</summary>
    public required Side? Winner { get; init; }

    /// <summary>True when the tested player has won.</summary>
    public required bool IsWon { get; init; }

    /// <summary>The round in which it ended.</summary>
    public required int Round { get; init; }

    /// <summary>What the rules said about a command that they did not allow, or null when all were allowed.</summary>
    public string? BrokenRule { get; init; }

    /// <summary>A number that is different when the commands were.</summary>
    public required ulong Fingerprint { get; init; }

    /// <summary>How many hearts the villagers have left.</summary>
    public required int VillagerHeartsLeft { get; init; }

    /// <summary>How many hearts the raiders have left.</summary>
    public required int RaiderHeartsLeft { get; init; }

    /// <summary>How often the badger was stuck in a ditch. It is 0 in a battle without it.</summary>
    public int TimesBadgerStuck { get; init; }

    /// <summary>What each one of the battle did, in the order of their numbers.</summary>
    public required IReadOnlyList<PieceDeeds> Deeds { get; init; }
}

/// <summary>What somebody did in a battle.</summary>
/// <param name="Key">Their name in <c>pieces.json</c>.</param>
/// <param name="Side">Whose side they were on.</param>
internal sealed record PieceDeeds(string Key, Side Side)
{
    public int HeartsTaken { get; set; }

    public int HeartsLost { get; set; }

    /// <summary>How often they dug, fed or whistled.</summary>
    public int Specials { get; set; }

    /// <summary>How often they pushed somebody, also against something.</summary>
    public int Pushes { get; set; }

    /// <summary>How often they slowed somebody down.</summary>
    public int Slowed { get; set; }

    /// <summary>How often something stopped their charge.</summary>
    public int StoppedCharges { get; set; }

    public bool IsOut { get; set; }
}

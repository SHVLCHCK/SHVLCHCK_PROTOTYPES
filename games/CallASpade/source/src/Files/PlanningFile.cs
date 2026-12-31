// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>planning.json</c>: how the computer thinks, and how it shows what it plays.</summary>
internal sealed record PlanningFile
{
    public const string FileName = "planning.json";

    public static DataFormat<PlanningFile> Format { get; } = new(
        "planning", version: 1, "How the computer thinks, and how it shows what it plays.", CallASpadeJson.Default.PlanningFile);

    [DataValue("How well the computer plays when the game starts. The player can change it in the pause menu.")]
    public required ComputerLevel Level { get; init; }

    [DataValue("How the computer thinks on each level. It never gets other rules or better cards, and never sees what is hidden.")]
    public required LevelEntries Levels { get; init; }

    [DataValue("What one honey is worth that the computer has more than the player. All other numbers are compared with it.", Minimum = 1, Maximum = 10_000)]
    public required int Honey { get; init; }

    [DataValue("What it is worth to win the game.", Minimum = 0, Maximum = 1_000_000)]
    public required int Won { get; init; }

    [DataValue(
        "How many situations it looks at in one step of the game, of which there are 120 in a second. More makes it think for a shorter time, "
            + "but too many make the picture stutter.",
        Minimum = 1,
        Maximum = 100_000)]
    public required int SituationsPerStep { get; init; }

    [DataValue("How long the player sees each part of the computer's turn.")]
    public required PaceEntry Pace { get; init; }

    /// <summary>Makes a player for a level.</summary>
    /// <param name="setup">The cards and treasures.</param>
    /// <param name="level">How well it thinks.</param>
    /// <param name="guest">What is important to it, or null for nobody in particular.</param>
    public DuelPlanner CreatePlanner(DuelSetup setup, ComputerLevel level, GuestWeights? guest = null)
    {
        LevelEntry entry = Levels.Get(level);
        GuestWeights character = guest ?? GuestWeights.Plain;
        JudgeWeights weights = new(Honey, character.ReachPercent * entry.CarePercent / 100, Won)
        {
            DigPercent = character.DigPercent,
            KeepPercent = character.KeepPercent,
            DeepPercent = character.DeepPercent,
        };
        return new DuelPlanner(setup, entry.Search, entry.Guesses, weights);
    }

    /// <summary>Counts how many steps of the game are enough to think on a level.</summary>
    public int CountSteps(ComputerLevel level)
    {
        return ((Levels.Get(level).Search.MostSituations - 1) / SituationsPerStep) + 1;
    }
}

/// <summary>The three levels.</summary>
internal sealed record LevelEntries
{
    [DataValue("The level for beginners. The computer takes what it can get now.")]
    public required LevelEntry Easy { get; init; }

    [DataValue("The level for most players. The computer also avoids leaving a treasure that one card can reach.")]
    public required LevelEntry Normal { get; init; }

    [DataValue("The hardest level. The computer guesses hands that the player could have, and thinks about the best answer of each.")]
    public required LevelEntry Hard { get; init; }

    public LevelEntry Get(ComputerLevel level)
    {
        return level switch
        {
            ComputerLevel.Easy => Easy,
            ComputerLevel.Normal => Normal,
            ComputerLevel.Hard => Hard,
            _ => throw new ArgumentOutOfRangeException(nameof(level), level, "There is no such level."),
        };
    }
}

/// <summary>How the computer thinks on one level.</summary>
internal sealed record LevelEntry
{
    [DataValue("How much it compares.")]
    public required TurnPlannerSettings Search { get; init; }

    [DataValue(
        "In how many guesses of the player's hand it tries each turn. The limit of the search is for all of them together. Without answers, "
            + "one is enough.",
        Minimum = 1,
        Maximum = 100)]
    public required int Guesses { get; init; }

    [DataValue(
        "How much of each guest's care about a treasure that whoever plays next could reach counts, in percent. 0 does not think about it.",
        Minimum = 0,
        Maximum = 100)]
    public required int CarePercent { get; init; }
}

/// <summary>How long the player sees each part of the computer's turn.</summary>
internal sealed record PaceEntry
{
    [DataValue("How long the computer waits at least before it shows a card, in seconds. It has nothing to do with how long it calculates.", Minimum = 0, Maximum = 30)]
    public required float ThinkSeconds { get; init; }

    [DataValue("How long its card is shown above the hole before it is played, in seconds.", Minimum = 0, Maximum = 30)]
    public required float ShowSeconds { get; init; }

    [DataValue("How long it waits after a card when another one follows in the same turn, in seconds.", Minimum = 0, Maximum = 30)]
    public required float NextSeconds { get; init; }
}

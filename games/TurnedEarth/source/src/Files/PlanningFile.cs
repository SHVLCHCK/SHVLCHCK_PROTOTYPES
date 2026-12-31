// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>planning.json</c>: how the computer thinks and what is important to it.</summary>
internal sealed record PlanningFile
{
    public const string FileName = "planning.json";

    public static DataFormat<PlanningFile> Format { get; } = new(
        "planning", version: 3, "How the computer plans its turns.", TurnedEarthJson.Default.PlanningFile);

    [DataValue("How well the computer plays when the game starts. The player can change it in the pause menu.")]
    public required ComputerLevel Level { get; init; }

    [DataValue("How much the computer compares. It never gets other rules, more hearts or more steps.")]
    public required LevelEntries Levels { get; init; }

    [DataValue(
        "How many situations it looks at in one step of the game, of which there are 60 in a second. More makes it think for a shorter time, "
            + "but too many make the picture stutter.",
        Minimum = 1,
        Maximum = 100_000)]
    public required int SituationsPerStep { get; init; }

    [DataValue("How far a plan may be below the best one, so that chance can still choose it. 0 always takes the best one.", Minimum = 0, Maximum = 100_000)]
    public required int AlmostEqual { get; init; }

    [DataValue(
        "How much the hearts of the others count, in percent, compared with the own ones. More than 100 makes the computer attack instead of waiting.",
        Minimum = 0,
        Maximum = 1000)]
    public required int AttackPercent { get; init; }

    [DataValue(
        "How much danger counts, in percent, for a side that can still go away before anybody strikes.", Minimum = 0, Maximum = 100)]
    public required int LaterPercent { get; init; }

    [DataValue("More steps to the goal than this do not make a situation worse.", Minimum = 0, Maximum = 1000)]
    public required int FarthestSteps { get; init; }

    [DataValue("How many tiles away a friend counts as near.", Minimum = 1, Maximum = 100)]
    public required int NearSteps { get; init; }

    [DataValue(
        "For how many rounds everybody is as careful as 'cautionPercent' says. Afterwards they dare more and more, so that every battle ends.",
        Minimum = 0,
        Maximum = 1000)]
    public required int PatientRounds { get; init; }

    [DataValue("How much of their caution everybody loses in each round after 'patientRounds', in percent. 0 never makes them bolder.", Minimum = 0, Maximum = 100)]
    public required int CautionLostEachRound { get; init; }

    [DataValue(
        "What is important to everybody, by the names in pieces.json. Only the relations between the numbers count. The villagers are here too, "
            + "because the computer imagines what they answer.")]
    public required IReadOnlyDictionary<string, WeightsEntry> Pieces { get; init; }

    [DataValue("What is important about the goal of a battle, for whichever side plans.")]
    public required GoalWeightsEntry Goals { get; init; }

    public JudgeSettings ToJudgeSettings()
    {
        return new JudgeSettings(
            AttackPercent,
            LaterPercent,
            FarthestSteps,
            NearSteps,
            PatientRounds,
            CautionLostEachRound,
            Pieces.ToDictionary(entry => entry.Key, entry => entry.Value.ToWeights()))
        {
            Goal = new GoalWeights(Goals.Won, Goals.Sack, Goals.HoleClosed, Goals.StepToGrain, Goals.StepToHole),
        };
    }

    /// <summary>Gives how much the computer compares on a level.</summary>
    public TurnPlannerSettings GetPlannerSettings(ComputerLevel level)
    {
        LevelEntry entry = level switch
        {
            ComputerLevel.Easy => Levels.Easy,
            ComputerLevel.Normal => Levels.Normal,
            ComputerLevel.Hard => Levels.Hard,
            _ => throw new ArgumentOutOfRangeException(nameof(level), level, "There is no such level."),
        };

        return new TurnPlannerSettings
        {
            PlansKept = entry.PlansKept,
            PlansAnswered = entry.PlansAnswered,
            AnswersKept = entry.AnswersKept,
            MostSituations = entry.MostSituations,
            AlmostEqual = AlmostEqual,
        };
    }
}

/// <summary>What is important about the goal of a battle.</summary>
internal sealed record GoalWeightsEntry
{
    [DataValue("What it is worth that the battle is won.", Minimum = 0, Maximum = 100_000)]
    public required int Won { get; init; }

    [DataValue("What a sack of grain that is gone costs the villagers, and is worth to the raiders.", Minimum = 0, Maximum = 10_000)]
    public required int Sack { get; init; }

    [DataValue("What a closed hole is worth to the villagers.", Minimum = 0, Maximum = 10_000)]
    public required int HoleClosed { get; init; }

    [DataValue("What each step costs that a raider is from the grain.", Minimum = 0, Maximum = 10_000)]
    public required int StepToGrain { get; init; }

    [DataValue("What each step costs that whoever digs is from the next open hole.", Minimum = 0, Maximum = 10_000)]
    public required int StepToHole { get; init; }
}

/// <summary>The three levels.</summary>
internal sealed record LevelEntries
{
    [DataValue("The level for beginners.")]
    public required LevelEntry Easy { get; init; }

    [DataValue("The level for most players.")]
    public required LevelEntry Normal { get; init; }

    [DataValue("The level for whoever wins on the others.")]
    public required LevelEntry Hard { get; init; }
}

/// <summary>How much the computer compares.</summary>
internal sealed record LevelEntry
{
    [DataValue("How many beginnings of a turn it keeps after everything that somebody does.", Minimum = 1, Maximum = 1000)]
    public required int PlansKept { get; init; }

    [DataValue("For how many whole turns it imagines the best answer of the player. 0 does not think about an answer.", Minimum = 0, Maximum = 1000)]
    public required int PlansAnswered { get; init; }

    [DataValue("How many beginnings of an answer it keeps. Without answers it does not matter.", Minimum = 1, Maximum = 1000)]
    public required int AnswersKept { get; init; }

    [DataValue(
        "How many situations it looks at in one turn at the most. Divided by 'situationsPerStep' and by 60, this is how many seconds it thinks.",
        Minimum = 100,
        Maximum = 10_000_000)]
    public required int MostSituations { get; init; }
}

/// <summary>What is important to one kind of piece.</summary>
internal sealed record WeightsEntry
{
    [DataValue("What it is worth that one of them is not out.", Minimum = 0, Maximum = 10_000)]
    public required int Standing { get; init; }

    [DataValue("What each of their hearts is worth.", Minimum = 0, Maximum = 10_000)]
    public required int Heart { get; init; }

    [DataValue("What a turn is worth that they miss. When they only cannot go, it counts half.", Minimum = 0, Maximum = 10_000)]
    public required int MissedTurn { get; init; }

    [DataValue(
        "How careful they are: how much of what they could lose in the next turn counts, in percent. Somebody who dares a lot has a small number.",
        Minimum = 0,
        Maximum = 1000)]
    public required int CautionPercent { get; init; }

    [DataValue("What each step costs that is missing until they can strike somebody.", Minimum = 0, Maximum = 10_000)]
    public required int StepToGoal { get; init; }

    [DataValue("What it is worth to them to have a friend near.", Minimum = 0, Maximum = 10_000)]
    public required int FriendNear { get; init; }

    public PieceWeights ToWeights()
    {
        return new PieceWeights(Standing, Heart, MissedTurn, CautionPercent, StepToGoal, FriendNear);
    }
}

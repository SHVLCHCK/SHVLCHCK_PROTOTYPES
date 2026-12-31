// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.TurnedEarth.Balance.Files;

/// <summary>The contents of <c>fairness.json</c>: which battles are played how often, and what the results should be.</summary>
internal sealed record FairnessFile
{
    public const string FileName = "fairness.json";

    public static DataFormat<FairnessFile> Format { get; } = new(
        "fairness", version: 1, "How fair the battles should be, and how that is measured.", BalanceJson.Default.FairnessFile);

    [DataValue(
        "How many battles are played for each share in the report. With 1000 a share is right to about 3 of 100, and with 250 to about 6.",
        Minimum = 1,
        Maximum = 1_000_000)]
    public required int BattlesForEachShare { get; init; }

    [DataValue("How many processor cores stay free, so that somebody can still use the computer.", Minimum = 0, Maximum = 1000)]
    public required int CoresLeftFree { get; init; }

    [DataValue("How many steps away from their tile on the map somebody can begin. 0 always begins with the same battle.", Minimum = 0, Maximum = 20)]
    public required int StepsFromStart { get; init; }

    [DataValue("The battle with the same people on both sides, on a map that looks the same after half a turn.")]
    public required MeasuredBattleEntry Mirror { get; init; }

    [DataValue("The battles that the player should be able to win, by a short name for the commands and the report.")]
    public required IReadOnlyDictionary<string, MeasuredBattleEntry> Battles { get; init; }

    [DataValue("How the test players that try to beat the game with one trick differ from a careful one.")]
    public required TricksEntry Tricks { get; init; }

    [DataValue("What the results should be. Change them only when the game should be something else, and never to meet them.")]
    public required TargetsEntry Targets { get; init; }

    /// <summary>Lists what the schema cannot find.</summary>
    public IEnumerable<string> FindMistakes()
    {
        if (Battles.Count == 0)
        {
            yield return "'battles' needs at least one battle.";
        }

        foreach ((string name, TargetEntry target) in Targets.List())
        {
            if (target.Least is null && target.Most is null)
            {
                yield return $"'{name}' in 'targets' needs 'least', 'most' or both.";
            }

            if (target.Least > target.Most)
            {
                yield return $"'{name}' in 'targets' has a 'least' of {target.Least}, which is more than its 'most' of {target.Most}.";
            }
        }
    }
}

/// <summary>A battle that is played many times.</summary>
internal sealed record MeasuredBattleEntry
{
    [DataValue("The file of the battle in the data of the game, such as battles/test-orchard.json.")]
    public required string File { get; init; }

    [DataValue("The last round. When nobody has won after it, the villagers have lost, and in the mirrored battle nobody has won.", Minimum = 1, Maximum = 1000)]
    public required int LastRound { get; init; }
}

/// <summary>The test players with a trick. "Never digs" is a careful player whose heroine cannot dig, so it needs no numbers.</summary>
internal sealed record TricksEntry
{
    [DataValue("Runs away and never strikes.")]
    public required TrickEntry Run { get; init; }

    [DataValue("Stays together behind heaps, goes to nobody and strikes whoever comes.")]
    public required TrickEntry Hide { get; init; }

    [DataValue("Sends only the heroine. The others stay on their tile and defend themselves there.")]
    public required TrickEntry Alone { get; init; }
}

/// <summary>What is more or less important to a test player than planning.json says. 100 changes nothing.</summary>
internal sealed record TrickEntry
{
    [DataValue("How careful they are, in percent of 'cautionPercent' in planning.json.", Minimum = 0, Maximum = 10_000)]
    public required int CautionPercent { get; init; }

    [DataValue("How much they want to get to somebody to strike, in percent of 'stepToGoal' in planning.json.", Minimum = 0, Maximum = 10_000)]
    public required int StepToGoalPercent { get; init; }

    [DataValue("How much they want to stay together, in percent of 'friendNear' in planning.json.", Minimum = 0, Maximum = 10_000)]
    public required int FriendNearPercent { get; init; }
}

/// <summary>What the results should be.</summary>
internal sealed record TargetsEntry
{
    [DataValue("Of 100 mirrored battles that somebody wins, how many whoever begins should win.")]
    public required TargetEntry WhoeverBegins { get; init; }

    [DataValue("Of 100 battles, how many a careful player should win on normal.")]
    public required TargetEntry CarefulOnNormal { get; init; }

    [DataValue("Of 100 battles, how many a careful player should win on hard.")]
    public required TargetEntry CarefulOnHard { get; init; }

    [DataValue("Of 100 battles, how many a beginner should win on easy.")]
    public required TargetEntry BeginnerOnEasy { get; init; }

    [DataValue("Of 100 battles, how many a beginner should win on normal.")]
    public required TargetEntry BeginnerOnNormal { get; init; }

    [DataValue("Of 100 battles, how many somebody should win on normal who does anything that is allowed.")]
    public required TargetEntry RandomOnNormal { get; init; }

    [DataValue("How many fewer of 100 battles a careful player should win without digging.")]
    public required TargetEntry FewerWithoutDigging { get; init; }

    [DataValue("How often a trick should win, in percent of how often a careful player does.")]
    public required TargetEntry TrickPercentOfCareful { get; init; }

    [DataValue("Of 100 battles that a careful player wins on normal, how many should have a good length.")]
    public required TargetEntry WonWithGoodLength { get; init; }

    [DataValue("The rounds of a good length.")]
    public required TargetEntry RoundsOfGoodLength { get; init; }

    /// <summary>Lists all targets with their names in the file.</summary>
    public IEnumerable<(string Name, TargetEntry Target)> List()
    {
        yield return ("whoeverBegins", WhoeverBegins);
        yield return ("carefulOnNormal", CarefulOnNormal);
        yield return ("carefulOnHard", CarefulOnHard);
        yield return ("beginnerOnEasy", BeginnerOnEasy);
        yield return ("beginnerOnNormal", BeginnerOnNormal);
        yield return ("randomOnNormal", RandomOnNormal);
        yield return ("fewerWithoutDigging", FewerWithoutDigging);
        yield return ("trickPercentOfCareful", TrickPercentOfCareful);
        yield return ("wonWithGoodLength", WonWithGoodLength);
        yield return ("roundsOfGoodLength", RoundsOfGoodLength);
    }
}

/// <summary>From where to where a result is good.</summary>
internal sealed record TargetEntry
{
    [DataValue("The smallest number that is good. Leave it out when there is none.", Minimum = 0, Maximum = 1000)]
    public int? Least { get; init; }

    [DataValue("The largest number that is good. Leave it out when there is none.", Minimum = 0, Maximum = 1000)]
    public int? Most { get; init; }
}

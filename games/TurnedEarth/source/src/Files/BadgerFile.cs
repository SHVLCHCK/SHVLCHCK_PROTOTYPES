// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>badger.json</c>: everything about the giant honey badger, which has rules of its own.</summary>
internal sealed record BadgerFile
{
    public const string FileName = "badger.json";

    /// <summary>The name of the badger in the maps, in <c>look.json</c> and in <c>planning.json</c>.</summary>
    public const string Key = "badger";

    /// <summary>How many tiles it is wide and high. Its rules, its pictures and the maps are made for this.</summary>
    private const int Size = 2;

    public static DataFormat<BadgerFile> Format { get; } = new(
        "badger", version: 1, "The giant honey badger, which announces what it does and is hurt only while it is stuck.", TurnedEarthJson.Default.BadgerFile);

    [DataValue("The name that the player reads.")]
    public required string Name { get; init; }

    [DataValue("How many tiles far it sees. Walls, trees and heaps hide what is behind them.", Minimum = 1, Maximum = GridSight.MostDistance)]
    public required int Sight { get; init; }

    [DataValue("How many hearts somebody loses whom it runs into.", Minimum = 0, Maximum = 100)]
    public required int HeartsForCharge { get; init; }

    [DataValue("How many hearts somebody loses who stands where it bursts up.", Minimum = 0, Maximum = 100)]
    public required int HeartsForBurst { get; init; }

    [DataValue("How many of its turns it misses in a ditch before it climbs out. Every blow counts until then.", Minimum = 1, Maximum = 100)]
    public required int TurnsStuck { get; init; }

    [DataValue("How it gets angrier, from the calmest stage to the angriest. The 'hearts' of the first one are those with which it begins.")]
    public required IReadOnlyList<BadgerStageEntry> Stages { get; init; }

    [DataValue("The stink cloud that it leaves when it climbs out of a ditch and is angry enough.")]
    public required CloudEntry Cloud { get; init; }

    [DataValue("How the computer chooses what the badger announces. It never thinks of a ditch that somebody could still dig.")]
    public required ChoosingEntry Choosing { get; init; }

    /// <summary>Lists what the schema cannot find.</summary>
    /// <param name="pieces">What everybody else can do. The badger calls some of them.</param>
    public IEnumerable<string> FindMistakes(PiecesFile pieces)
    {
        if (Stages.Count == 0)
        {
            yield return "'stages' needs at least one stage, because the first one says how many hearts the badger has.";
        }

        for (int stage = 1; stage < Stages.Count; stage++)
        {
            if (Stages[stage].Hearts >= Stages[stage - 1].Hearts)
            {
                yield return $"Stage {stage + 1} of 'stages' begins at {Stages[stage].Hearts} hearts. It needs fewer than the one before, "
                    + $"which has {Stages[stage - 1].Hearts}.";
            }
        }

        if (Stages.Count > 0 && Stages[0].Calls is { Count: > 0 })
        {
            yield return "The first stage of 'stages' cannot have 'calls', because the badger calls when it gets angrier. "
                + "Whoever is there from the start belongs on the map.";
        }

        foreach (string unknown in Stages.SelectMany(stage => stage.Calls ?? []).Where(called => !pieces.Pieces.ContainsKey(called)).Distinct())
        {
            yield return $"'calls': {DataMistake.DescribeUnknown("piece", unknown, pieces.Pieces.Keys)}";
        }

        if (pieces.Pieces.ContainsKey(Key))
        {
            yield return $"{PiecesFile.FileName} has a piece '{Key}' too. Everything about the badger is in this file, so remove it there.";
        }
    }

    public PieceKind ToKind()
    {
        return new PieceKind(Key, Name, Size, Stages[0].Hearts, Steps: 0, Sight, new Blow(string.Empty, Hearts: 0, Pushes: false))
        {
            Badger = new BadgerKind(
                HeartsForCharge,
                HeartsForBurst,
                TurnsStuck,
                [.. Stages.Select(stage => new BadgerStage(stage.Hearts, stage.ChargeSteps, stage.BurrowSteps, stage.LeavesCloud))],
                new CloudNumbers(Cloud.Hearts, Cloud.Reach, Cloud.Rounds),
                Choosing.ToNumbers()),
        };
    }
}

/// <summary>One stage of the badger's anger.</summary>
internal sealed record BadgerStageEntry
{
    [DataValue("The stage begins as soon as the badger has this many hearts left.", Minimum = 1, Maximum = 100)]
    public required int Hearts { get; init; }

    [DataValue("How many tiles far it charges. A wall, the edge of the map and ground that no raider has ever seen end the way earlier.", Minimum = 1, Maximum = 100)]
    public required int ChargeSteps { get; init; }

    [DataValue("How many tiles away it can burst up after it has dug itself in, counted like steps.", Minimum = 1, Maximum = 100)]
    public required int BurrowSteps { get; init; }

    [DataValue(
        "Whom it calls when the stage begins. They are names from pieces.json. They come out of the holes of the map, one after the other, "
            + "and a hole shows them one round before. Leave it out when it calls nobody.")]
    public IReadOnlyList<string>? Calls { get; init; }

    [DataValue("True when it leaves a stink cloud each time it climbs out of a ditch.")]
    public required bool LeavesCloud { get; init; }
}

/// <summary>The stink cloud.</summary>
internal sealed record CloudEntry
{
    [DataValue("How many hearts somebody loses who ends a turn in it, raiders too.", Minimum = 0, Maximum = 100)]
    public required int Hearts { get; init; }

    [DataValue("How many tiles far it goes around the badger, also diagonally. 0 is only where the badger stands.", Minimum = 0, Maximum = 10)]
    public required int Reach { get; init; }

    [DataValue("For how many rounds it stays. A new cloud takes the place of the old one.", Minimum = 1, Maximum = 100)]
    public required int Rounds { get; init; }
}

/// <summary>How the computer chooses for the badger.</summary>
internal sealed record ChoosingEntry
{
    [DataValue("What each heart is worth that a villager would lose by staying where they are.", Minimum = 0, Maximum = 10_000)]
    public required int HeartTaken { get; init; }

    [DataValue("What it is worth more when a villager would be out.", Minimum = 0, Maximum = 10_000)]
    public required int SomebodyOut { get; init; }

    [DataValue("What each heart costs that one of its own raiders would lose by staying where they are.", Minimum = 0, Maximum = 10_000)]
    public required int HeartOfFriend { get; init; }

    [DataValue(
        "What it is worth for each raider who is near a villager whom it would hit. The villager has to run, and the raider is there already.",
        Minimum = 0,
        Maximum = 10_000)]
    public required int FriendNear { get; init; }

    [DataValue("How many tiles away counts as near.", Minimum = 1, Maximum = 100)]
    public required int NearSteps { get; init; }

    [DataValue("What each tile costs between the place where it ends up and the nearest villager.", Minimum = 0, Maximum = 10_000)]
    public required int StepAway { get; init; }

    [DataValue("What it costs to come to a ditch that is there already. It never thinks of one that somebody could still dig.", Minimum = 0, Maximum = 10_000)]
    public required int DitchInTheWay { get; init; }

    [DataValue("How far a choice may be below the best one, so that chance can still choose it. 0 always takes the best one.", Minimum = 0, Maximum = 10_000)]
    public required int AlmostEqual { get; init; }

    public ChoosingNumbers ToNumbers()
    {
        return new ChoosingNumbers(HeartTaken, SomebodyOut, HeartOfFriend, FriendNear, NearSteps, StepAway, DitchInTheWay, AlmostEqual);
    }
}

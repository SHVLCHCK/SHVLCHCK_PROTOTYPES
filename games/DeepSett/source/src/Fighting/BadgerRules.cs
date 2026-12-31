// 261226_code
// 261226_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.TopDown;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>The contents of <c>badger.json</c>: how the giant honey badger fights.</summary>
internal sealed record BadgerRules
{
    public const string FileName = "badger.json";

    /// <summary>The clouds together may cover at most this part of the smallest den that an area can have.</summary>
    private const float MostShareOfDenInClouds = 0.25f;

    public static DataFormat<BadgerRules> Format { get; } = new(
        "badger",
        version: 1,
        "How the giant honey badger fights. Its den is in an area, around the mark 'badger'. Distances are in tiles, and times in seconds.",
        DeepSettJson.Default.BadgerRules);

    [DataValue("The box on the ground that it covers. The shovel must touch it, and it hurts her while it charges.")]
    public required BoxSize Box { get; init; }

    [DataValue("How near she must come until the fight begins.", Minimum = 0, Maximum = 100)]
    public required float NoticesWithinTiles { get; init; }

    [DataValue("How long it roars at the start and before each new stage. It does nothing else meanwhile.", Minimum = 0.1, Maximum = 10)]
    public required float SecondsOfRoar { get; init; }

    [DataValue("How far from her it waits between two attacks.", Minimum = 0, Maximum = 50)]
    public required float WaitsAtTiles { get; init; }

    [DataValue("The charge. It runs straight ahead and cannot turn.")]
    public required BadgerChargeRules Charge { get; init; }

    [DataValue("The way below the ground. A mound shows where it is, and nothing can hit it there.")]
    public required BadgerTunnelRules Tunnel { get; init; }

    [DataValue("How it bursts up, out of the ground or out of a hole in which it was stuck.")]
    public required BadgerBurstRules Burst { get; init; }

    [DataValue("How it gets stuck while it charges. Only then can the shovel hurt it.")]
    public required BadgerStuckRules Stuck { get; init; }

    [DataValue("The stink clouds that it leaves where it digs in, in the stages with 'leavesClouds'.")]
    public required StinkCloudRules Cloud { get; init; }

    [DataValue("How long it lies there at the end before it digs in and flees.", Minimum = 0.1, Maximum = 10)]
    public required float SecondsOfDefeat { get; init; }

    [DataValue("How fast it flees below the ground at the end, in tiles per second.", Minimum = 0.5, Maximum = 50)]
    public required float TilesPerSecondOfFlight { get; init; }

    [DataValue("The stages of the fight, one after the other. After the last one it is driven off.")]
    public required IReadOnlyList<BadgerStage> Stages { get; init; }

    /// <summary>Reads the file, and makes sure that the fight can always be won.</summary>
    /// <exception cref="ShvlchckException">Thrown when the file has a mistake.</exception>
    public static BadgerRules Read(GameData data)
    {
        BadgerRules rules = data.Read(FileName, Format);
        string[] mistakes = [.. rules.FindMistakes()];
        return mistakes.Length == 0 ? rules : throw DataMistake.In(FileName, mistakes);
    }

    private IEnumerable<string> FindMistakes()
    {
        if (Stages.Count == 0)
        {
            yield return "'stages' is empty, so there is no fight. Add at least one stage.";
        }

        foreach ((int index, BadgerStage stage) in Stages.Index())
        {
            if (!stage.Attacks.Contains(BadgerAttack.Charge))
            {
                yield return $"Stage {index + 1} never charges, so the badger never gets stuck and nobody can win. Add 'charge' to its 'attacks'.";
            }

            if (stage.SecondsOfChargeWarning <= Charge.SecondsWithoutAiming)
            {
                yield return $"Stage {index + 1} warns of a charge for {stage.SecondsOfChargeWarning} seconds, but it must be longer than "
                    + $"'secondsWithoutAiming', which is {Charge.SecondsWithoutAiming}. Make 'secondsOfChargeWarning' larger.";
            }

            if (stage.SecondsStuckInHole <= Stuck.SecondsInSoftGround)
            {
                yield return $"In stage {index + 1} a hole holds it for {stage.SecondsStuckInHole} seconds, and soft ground alone for "
                    + $"{Stuck.SecondsInSoftGround}. Digging would be of no use. Make 'secondsStuckInHole' larger.";
            }
        }

        if (Tunnel.MostSeconds < Tunnel.LeastSeconds)
        {
            yield return "In 'tunnel', 'mostSeconds' is below 'leastSeconds'. Swap them.";
        }

        if (Box.TilesWide > BadgerDen.LeastColumns / 3f || Box.TilesHigh > BadgerDen.LeastRows / 3f)
        {
            yield return $"The box is too large for the smallest den, which has {BadgerDen.LeastColumns} x {BadgerDen.LeastRows} tiles. Make 'box' smaller.";
        }

        float tilesInClouds = Cloud.MostAtOnce * MathF.PI * Cloud.Tiles * Cloud.Tiles;

        if (tilesInClouds > BadgerDen.LeastColumns * BadgerDen.LeastRows * MostShareOfDenInClouds)
        {
            yield return $"The clouds can cover {tilesInClouds:0} tiles together, which leaves too little safe ground. Make 'tiles' or 'mostAtOnce' in "
                + "'cloud' smaller.";
        }
    }
}

/// <summary>How the badger charges.</summary>
internal sealed record BadgerChargeRules
{
    [DataValue(
        "How long before a charge it stops aiming. From then on it runs to where she was, so she can step aside. Less is harder.",
        Minimum = 0.2,
        Maximum = 5)]
    public required float SecondsWithoutAiming { get; init; }

    [DataValue("How far it runs when nothing stops it.", Minimum = 1, Maximum = 100)]
    public required float Tiles { get; init; }

    [DataValue("How far beyond its box it hurts her.", Minimum = 0, Maximum = 5)]
    public required float TilesOfReach { get; init; }

    [DataValue("How long it stands still after a charge that did not end in a hole or in soft ground.", Minimum = 0, Maximum = 20)]
    public required float SecondsAfter { get; init; }

    [DataValue("How a charge pushes her away.")]
    public required KnockBackRules KnockBack { get; init; }
}

/// <summary>How the badger goes below the ground.</summary>
internal sealed record BadgerTunnelRules
{
    [DataValue("How long it takes to dig in.", Minimum = 0.1, Maximum = 10)]
    public required float SecondsToDigIn { get; init; }

    [DataValue("How long the mound moves at least.", Minimum = 0, Maximum = 20)]
    public required float LeastSeconds { get; init; }

    [DataValue("How long the mound follows her at most. Then it stops wherever it is.", Minimum = 0.1, Maximum = 20)]
    public required float MostSeconds { get; init; }

    [DataValue("How near to her the mound stops.", Minimum = 0.05, Maximum = 10)]
    public required float StopsWithinTiles { get; init; }
}

/// <summary>How the badger bursts up.</summary>
internal sealed record BadgerBurstRules
{
    [DataValue("How far from its middle it hurts her.", Minimum = 0.1, Maximum = 5)]
    public required float Tiles { get; init; }

    [DataValue("How long that takes.", Minimum = 0.05, Maximum = 5)]
    public required float Seconds { get; init; }

    [DataValue("How long it stands still afterward.", Minimum = 0, Maximum = 20)]
    public required float SecondsAfter { get; init; }

    [DataValue("How it pushes her away.")]
    public required KnockBackRules KnockBack { get; init; }
}

/// <summary>What stops a charge so that the shovel can hurt the badger.</summary>
internal sealed record BadgerStuckRules
{
    [DataValue("How near to the middle of a hole its own middle must come to fall in. More is easier.", Minimum = 0.3, Maximum = 5)]
    public required float HoleCatchesWithinTiles { get; init; }

    [DataValue(
        "How far it must have run before anything catches it. Without this, it could get stuck again right where it came free.",
        Minimum = 0,
        Maximum = 10)]
    public required float TilesBefore { get; init; }

    [DataValue("How long soft ground without a hole holds it. A hole holds it as long as the stage says.", Minimum = 0.8, Maximum = 20)]
    public required float SecondsInSoftGround { get; init; }

    [DataValue(
        "How long it heaves itself out before it bursts up. She stands right beside it then, so this is longer than other warnings. Less is harder.",
        Minimum = 0.6,
        Maximum = 10)]
    public required float SecondsToBreakFree { get; init; }
}

/// <summary>The stink clouds.</summary>
internal sealed record StinkCloudRules
{
    [DataValue("How far a cloud goes from its middle.", Minimum = 0.2, Maximum = 5)]
    public required float Tiles { get; init; }

    [DataValue("How long it grows before it can hurt her.", Minimum = 0.5, Maximum = 10)]
    public required float SecondsToGrow { get; init; }

    [DataValue("How long it then stays.", Minimum = 0, Maximum = 30)]
    public required float Seconds { get; init; }

    [DataValue("How many there are at most. The oldest one goes first.", Minimum = 1, Maximum = 10)]
    public required int MostAtOnce { get; init; }

    [DataValue("How it pushes her away, so that she does not stay in it.")]
    public required KnockBackRules KnockBack { get; init; }
}

/// <summary>One stage of the fight.</summary>
internal sealed record BadgerStage
{
    [DataValue("How many blows end this stage.", Minimum = 1, Maximum = 100)]
    public required int Hits { get; init; }

    [DataValue("Its attacks, one after the other and then from the first one again. One of them must be 'charge'.")]
    public required IReadOnlyList<BadgerAttack> Attacks { get; init; }

    [DataValue("How long it walks around her between two attacks. She can dig meanwhile.", Minimum = 0.1, Maximum = 20)]
    public required float SecondsBetweenAttacks { get; init; }

    [DataValue("How fast it walks.", Minimum = 0.1, Maximum = 20)]
    public required float TilesPerSecondOfWalk { get; init; }

    [DataValue("How long it warns before it charges. Less is harder.", Minimum = 0.6, Maximum = 10)]
    public required float SecondsOfChargeWarning { get; init; }

    [DataValue("How fast it charges. She runs 5 tiles in a second.", Minimum = 0.5, Maximum = 30)]
    public required float TilesPerSecondOfCharge { get; init; }

    [DataValue("How fast the mound follows her. Keep it below her own speed, so that she can get away.", Minimum = 0.5, Maximum = 30)]
    public required float TilesPerSecondOfTunnel { get; init; }

    [DataValue("How long the ground shakes before it bursts up. Less is harder.", Minimum = 0.5, Maximum = 10)]
    public required float SecondsOfBurstWarning { get; init; }

    [DataValue("How long a hole holds it. Less is harder.", Minimum = 0.8, Maximum = 20)]
    public required float SecondsStuckInHole { get; init; }

    [DataValue("Whether it leaves a stink cloud where it digs in.")]
    public required bool LeavesClouds { get; init; }
}

/// <summary>The attacks that a stage can have.</summary>
[JsonConverter(typeof(DataEnumConverter<BadgerAttack>))]
internal enum BadgerAttack
{
    /// <summary>It runs straight at her.</summary>
    Charge,

    /// <summary>It digs in, follows her below the ground and bursts up.</summary>
    Dig,
}

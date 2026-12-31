// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Particles;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>effects.json</c>: what flies, drifts and shakes. It changes nothing in the rules. One tile is one unit.</summary>
internal sealed record EffectsFile
{
    public const string FileName = "effects.json";

    public static DataFormat<EffectsFile> Format { get; } = new(
        "effects", version: 1, "What flies, drifts and shakes in the picture.", TurnedEarthJson.Default.EffectsFile);

    [DataValue("The most little squares at once. 0 turns all of them off.", Minimum = 0, Maximum = 5000)]
    public required int MostAtOnce { get; init; }

    [DataValue("How far somebody goes until they raise dust again, in tiles.", Minimum = 0.1, Maximum = 10)]
    public required float TilesBetweenSteps { get; init; }

    [DataValue("The dust of somebody who walks or is pushed.")]
    public required ParticleBurst Step { get; init; }

    [DataValue("How far somebody charges until they raise dust again, in tiles.", Minimum = 0.05, Maximum = 10)]
    public required float TilesBetweenCharge { get; init; }

    [DataValue("The dust of somebody who charges.")]
    public required ParticleBurst Charge { get; init; }

    [DataValue("The earth when the shovel enters the ground.")]
    public required ParticleBurst Dig { get; init; }

    [DataValue("The earth that flies to the heap. It needs 'gravity', which decides with 'upwardSpeed' how long it flies.")]
    public required ParticleBurst Throw { get; init; }

    [DataValue("The dust when that earth lands.")]
    public required ParticleBurst Land { get; init; }

    [DataValue("The sparks when metal hits something solid.")]
    public required ParticleBurst Sparks { get; init; }

    [DataValue("Who strikes with metal, by their names in pieces.json.")]
    public required IReadOnlyList<string> Metal { get; init; }

    [DataValue("Who is solid enough for sparks, such as a boar with its tusks, by their names in pieces.json, or badger.")]
    public required IReadOnlyList<string> Solid { get; init; }

    [DataValue("The earth when the badger bursts up.")]
    public required ParticleBurst BurstUp { get; init; }

    [DataValue("The dust when the badger gets stuck in a ditch.")]
    public required ParticleBurst Stuck { get; init; }

    [DataValue("The earth when the badger digs itself in or climbs out of a ditch.")]
    public required ParticleBurst DigIn { get; init; }

    [DataValue("How the view shakes when the badger bursts up.")]
    public required ShakeLook BurstUpShake { get; init; }

    [DataValue("How the view shakes when the badger gets stuck.")]
    public required ShakeLook StuckShake { get; init; }

    [DataValue("What drifts through the air of each place, by its name in look.json. A place that is not here has nothing.")]
    public required IReadOnlyDictionary<string, IReadOnlyList<DriftLook>> Drifts { get; init; }

    [DataValue("How much of what drifts is left for a player who wants a calm picture. 1 is all of it.", Minimum = 0, Maximum = 1)]
    public required float CalmShare { get; init; }

    /// <summary>For how long thrown earth is in the air, in seconds.</summary>
    [JsonIgnore]
    public float ThrowSeconds => 2f * Throw.UpwardSpeed / Throw.Gravity;

    /// <summary>Lists what is wrong and what no schema can find.</summary>
    /// <param name="look">The places.</param>
    /// <param name="grounds">The kinds of ground.</param>
    /// <param name="pieces">The names of everybody.</param>
    public IEnumerable<string> FindMistakes(LookFile look, GroundFile grounds, IReadOnlyCollection<string> pieces)
    {
        if (Throw.Gravity <= 0f || Throw.UpwardSpeed <= 0f)
        {
            yield return "'throw' needs a 'gravity' and an 'upwardSpeed' above 0, or its earth never lands.";
        }

        foreach (string piece in Metal.Concat(Solid).Except(pieces))
        {
            yield return $"'metal' or 'solid' names '{piece}', but {PiecesFile.FileName} has nobody with this name.";
        }

        foreach (string place in Drifts.Keys.Except(look.Places.Keys))
        {
            yield return $"'drifts' has an entry for '{place}', but {LookFile.FileName} has no such place.";
        }

        foreach (string ground in Drifts.Values.SelectMany(drifts => drifts).SelectMany(drift => drift.Over).Distinct().Except(grounds.Grounds.Keys))
        {
            yield return $"'over' names the ground '{ground}', but {GroundFile.FileName} has no such ground.";
        }

        ParticleLook[] all =
            [Step, Charge, Dig, Throw, Land, Sparks, BurstUp, Stuck, DigIn, .. Drifts.Values.SelectMany(drifts => drifts).Select(drift => drift.Look)];

        if (all.Any(particles => particles.Part is not null))
        {
            yield return "'part' cannot be used here, because everything that flies in this game is a plain square.";
        }
    }
}

/// <summary>How the view shakes.</summary>
internal sealed record ShakeLook
{
    [DataValue("How far the view moves to a side at most, in tiles. 0 turns it off.", Minimum = 0, Maximum = 1)]
    public required float Strength { get; init; }

    [DataValue("After how many seconds it is calm again.", Minimum = 0.05, Maximum = 3)]
    public required float Seconds { get; init; }
}

/// <summary>Something that drifts through the air all the time, such as fireflies.</summary>
internal sealed record DriftLook
{
    [DataValue("The kinds of ground above which it begins, by their names in ground.json.")]
    public required IReadOnlyList<string> Over { get; init; }

    [DataValue("What it looks like. 'perSecond' is for 100 tiles.")]
    public required ParticleStream Look { get; init; }

    [DataValue("How high above the ground it begins at least, in tiles.", Minimum = 0, Maximum = 10)]
    public required float LowestHeight { get; init; }

    [DataValue("How high above the ground it begins at most, in tiles.", Minimum = 0, Maximum = 10)]
    public required float HighestHeight { get; init; }

    [DataValue("Whether it goes away with the light after a victory, such as fireflies in the morning. Left out, it stays.")]
    public bool? EndsWithVictory { get; init; }
}

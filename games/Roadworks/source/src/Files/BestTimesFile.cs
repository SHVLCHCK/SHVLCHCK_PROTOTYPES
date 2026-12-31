// 261227_code
// 261230_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>best-times.json</c>, in which the game kept its times before the engine did. It is only read.</summary>
internal sealed record BestTimesFile
{
    public const string FileName = "best-times.json";

    public static DataFormat<BestTimesFile> Format { get; } = new(
        "best-times", version: 1, "The best lap and race times of a player.", RoadworksJson.Default.BestTimesFile);

    [DataValue("The shortest lap on each track, in seconds, by the name of the track's file.", Minimum = 0)]
    public required IReadOnlyDictionary<string, double> Seconds { get; init; }

    [DataValue("The shortest races. Files from before there were any do not have it.")]
    public IReadOnlyList<BestRace>? Races { get; init; }
}

/// <summary>The shortest race on a track.</summary>
internal sealed record BestRace
{
    [DataValue("The name of the track's file.")]
    public required string Track { get; init; }

    [DataValue("How many laps the race had. Races with another number of laps cannot be compared.", Minimum = 1)]
    public required int Laps { get; init; }

    [DataValue("How long it took, in seconds.", Minimum = 0)]
    public required double Seconds { get; init; }
}

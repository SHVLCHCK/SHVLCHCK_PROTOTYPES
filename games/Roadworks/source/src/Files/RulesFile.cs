// 261226_code
// 261226_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>rules.json</c>: the rules for laps.</summary>
internal sealed record RulesFile
{
    public const string FileName = "rules.json";

    public static DataFormat<RulesFile> Format { get; } = new(
        "rules", version: 1, "The rules for laps.", RoadworksJson.Default.RulesFile);

    [DataValue("How far behind the start line the car starts, in meters.", Minimum = 1, Maximum = 1000)]
    public required float StartDistance { get; init; }

    [DataValue(
        "How far beside the road a checkpoint still counts, in meters. Then a car that slides over the edge does not miss it.",
        Minimum = 0,
        Maximum = 100)]
    public required float CheckpointReach { get; init; }

    [DataValue("How fast a car must drive against the direction of the road to be told so, in meters per second.", Minimum = 0.1, Maximum = 100)]
    public required float WrongWaySpeed { get; init; }

    [DataValue("How many seconds it must do so. Then a spin does not count.", Minimum = 0, Maximum = 60)]
    public required float WrongWaySeconds { get; init; }
}

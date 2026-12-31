// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Art;
using Shvlchck.Games.Roadworks.Effects;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>buggy.json</c>: what the cars and their drivers look like. Nothing here changes how they drive.</summary>
internal sealed record BuggyFile
{
    public const string FileName = "buggy.json";

    public static DataFormat<BuggyFile> Format { get; } = new(
        "buggy",
        version: 1,
        "What the cars and their drivers look like. Nothing here changes how they drive. One unit is one meter.",
        RoadworksJson.Default.BuggyFile);

    [DataValue("The sizes of the car. The colors of the paint are in race.json and drivers.json.")]
    public required BuggySizes Sizes { get; init; }

    [DataValue("The colors of everything that is not painted.")]
    public required BuggyColors Colors { get; init; }

    [DataValue("The wheels.")]
    public required WheelLook Wheels { get; init; }

    [DataValue("The driver of the player's car.")]
    public required DriverLook Hero { get; init; }

    [DataValue("The drivers of all other cars.")]
    public required DriverLook Others { get; init; }

    [DataValue("How drivers move with the car.")]
    public required DriverMoves Moves { get; init; }

    /// <summary>Finds the mistakes that the schema cannot express.</summary>
    /// <exception cref="ShvlchckException">Thrown when a painted part has too few slices, or its slices are out of order.</exception>
    public static BuggyFile Read(GameData data)
    {
        BuggyFile file = data.Read(FileName, Format);
        Check(file.Sizes.Nose, "sizes.nose");
        Check(file.Sizes.Tail, "sizes.tail");
        return file;
    }

    private static void Check(IReadOnlyList<HullSlice> slices, string name)
    {
        if (slices.Count < 2)
        {
            throw DataMistake.In(FileName, $"'{name}' needs at least two slices.");
        }

        for (int index = 1; index < slices.Count; index++)
        {
            if (slices[index].Back <= slices[index - 1].Back)
            {
                throw DataMistake.In(FileName, $"'{name}[{index}].back' must be above the 'back' of the slice before it.");
            }
        }
    }
}

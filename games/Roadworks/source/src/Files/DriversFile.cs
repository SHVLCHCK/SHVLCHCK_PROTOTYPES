// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Racing;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>drivers.json</c>: the computer drivers. This is the file that makes a race easier or harder.</summary>
internal sealed record DriversFile
{
    public const string FileName = "drivers.json";

    public static DataFormat<DriversFile> Format { get; } = new(
        "drivers", version: 2, "The computer drivers. This file makes a race easier or harder.", RoadworksJson.Default.DriversFile);

    [DataValue("The drivers of a race besides the player, from the front of the start to the back.")]
    public required IReadOnlyList<DriverSettings> Drivers { get; init; }

    [DataValue("What all of them do in the same way.")]
    public required DriverHabits Habits { get; init; }

    [DataValue("Lets them wait for a player who is behind, and try harder when the player is ahead.")]
    public required CatchUpSettings CatchUp { get; init; }

    /// <summary>Finds the mistakes that the schema cannot express.</summary>
    /// <exception cref="ShvlchckException">Thrown when there is no driver.</exception>
    public static DriversFile Read(GameData data)
    {
        DriversFile file = data.Read(FileName, Format);
        return file.Drivers.Count > 0
            ? file
            : throw DataMistake.In(FileName, "'drivers' is empty. A race needs at least one computer driver.");
    }
}

// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>race.json</c>: the rules of a race. How good the computer drivers are is in <c>drivers.json</c>.</summary>
internal sealed record RaceFile
{
    public const string FileName = "race.json";

    public static DataFormat<RaceFile> Format { get; } = new(
        "race", version: 2, "The rules of a race.", RoadworksJson.Default.RaceFile);

    [DataValue("How many laps a race has.", Minimum = 1, Maximum = 100)]
    public required int Laps { get; init; }

    [DataValue("How many seconds the countdown before the start takes.", Minimum = 0, Maximum = 60)]
    public required float CountdownSeconds { get; init; }

    [DataValue("How far behind each other the cars stand at the start, in meters. They stand to the left and to the right in turn.", Minimum = 2, Maximum = 50)]
    public required float StartGap { get; init; }

    [DataValue("How far beside the middle of the road they stand, in meters.", Minimum = 0, Maximum = 10)]
    public required float StartSide { get; init; }

    [DataValue("The player's place at the start. 1 is the front. The last place is one more than the number of computer drivers.", Minimum = 1, Maximum = 100)]
    public required int PlayerStartPlace { get; init; }

    [DataValue("When a car is put back, it is at least this far away from all others, in meters.", Minimum = 0, Maximum = 100)]
    public required float PutBackGap { get; init; }

    [DataValue("The player's name in the result list.")]
    public required string PlayerName { get; init; }

    /// <summary>Finds the mistakes that the schema cannot express.</summary>
    /// <param name="data">The data of the game.</param>
    /// <param name="drivers">The computer drivers.</param>
    /// <exception cref="ShvlchckException">Thrown when the player's place does not exist.</exception>
    public static RaceFile Read(GameData data, DriversFile drivers)
    {
        RaceFile race = data.Read(FileName, Format);
        int places = drivers.Drivers.Count + 1;
        return race.PlayerStartPlace <= places
            ? race
            : throw DataMistake.In(
                FileName, $"'playerStartPlace' is {race.PlayerStartPlace}, but with the drivers of {DriversFile.FileName} there are only {places} places.");
    }
}

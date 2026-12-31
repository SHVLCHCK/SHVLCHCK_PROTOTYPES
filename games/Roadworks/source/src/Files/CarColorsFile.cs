// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>car-colors.json</c>: the colors that cars can have.</summary>
internal sealed record CarColorsFile
{
    public const string FileName = "car-colors.json";

    public static DataFormat<CarColorsFile> Format { get; } = new(
        "car-colors", version: 1, "The colors that cars can have.", RoadworksJson.Default.CarColorsFile);

    [DataValue(
        "The colors in the order of the menu. A new player has the first one. When the player takes the color of a computer driver, "
            + "that driver gets the first one that nobody has.")]
    public required IReadOnlyList<CarColor> Colors { get; init; }

    /// <summary>Finds the mistakes that the schema cannot express.</summary>
    /// <param name="data">The data of the game.</param>
    /// <param name="drivers">The computer drivers, who all need a color of their own.</param>
    /// <exception cref="ShvlchckException">Thrown when a color is missing or there twice, or there are too few of them.</exception>
    public static CarColorsFile Read(GameData data, DriversFile drivers)
    {
        CarColorsFile file = data.Read(FileName, Format);
        string[] ids = [.. file.Colors.Select(color => color.Id)];

        if (ids.GroupBy(id => id).FirstOrDefault(group => group.Count() > 1) is IGrouping<string, string> twice)
        {
            throw DataMistake.In(FileName, $"The color '{twice.Key}' is in the list more than once. Give one of them another 'id'.");
        }

        if (ids.Length <= drivers.Drivers.Count)
        {
            throw DataMistake.In(
                FileName,
                $"There are {ids.Length} colors, but the player and the drivers of {DriversFile.FileName} need "
                    + $"{drivers.Drivers.Count + 1}. Add more colors.");
        }

        if (drivers.Drivers.FirstOrDefault(driver => !ids.Contains(driver.Color)) is { } lost)
        {
            throw DataMistake.In(DriversFile.FileName, DataMistake.DescribeUnknown("color", lost.Color, ids));
        }

        return file;
    }
}

/// <summary>A color that a car can have.</summary>
internal sealed record CarColor
{
    [DataValue("Its name in drivers.json and in the player's own file. Players never see it. When it changes, a player who chose it gets the first color.")]
    public required string Id { get; init; }

    [DataValue("Its name in the menu.")]
    public required string Name { get; init; }

    [DataValue("The color itself.")]
    public required Color Color { get; init; }
}

// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Art;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>scenery.json</c>: the sizes and colors of everything that stands beside the roads.</summary>
internal sealed record SceneryFile
{
    public const string FileName = "scenery.json";

    public static DataFormat<SceneryFile> Format { get; } = new(
        "scenery",
        version: 1,
        "The sizes and colors of everything that stands beside the roads. One unit is one meter.",
        RoadworksJson.Default.SceneryFile);

    [DataValue(
        "How far from the edge of the road a solid thing must be at least, so that it never stops a race.", Minimum = 0, Maximum = 100)]
    public required float LeastSolidGap { get; init; }

    [DataValue("The kinds of things, by the names that the tracks use.")]
    public required IReadOnlyDictionary<string, ThingKind> Kinds { get; init; }

    [DataValue("What houses look like, by the names of the surfaces that they are made of. Others are plain blocks.")]
    public required IReadOnlyDictionary<string, HouseStyle> Houses { get; init; }

    [DataValue("The arch over the start line.")]
    public required ArchLook Arch { get; init; }

    /// <summary>Finds the mistakes that the schema cannot express.</summary>
    /// <exception cref="ShvlchckException">Thrown when a list of colors is empty.</exception>
    public static SceneryFile Read(GameData data)
    {
        SceneryFile file = data.Read(FileName, Format);

        foreach ((string name, ThingKind kind) in file.Kinds)
        {
            ThrowIfEmpty(kind.Colors, $"kinds.{name}.colors");
        }

        foreach ((string name, HouseStyle style) in file.Houses)
        {
            ThrowIfEmpty(style.Walls, $"houses.{name}.walls");
            ThrowIfEmpty(style.Roofs, $"houses.{name}.roofs");
            ThrowIfEmpty(style.Doors, $"houses.{name}.doors");
            ThrowIfEmpty(style.Awnings, $"houses.{name}.awnings");
        }

        return file;
    }

    private static void ThrowIfEmpty(IReadOnlyList<Color>? colors, string name)
    {
        if (colors is { Count: 0 })
        {
            throw DataMistake.In(FileName, $"'{name}' is empty. It needs at least one color.");
        }
    }
}

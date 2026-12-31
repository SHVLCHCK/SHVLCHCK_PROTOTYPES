// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>look.json</c>: the skies, the light, the markings of the roads, the dust and other colors.</summary>
internal sealed record LookFile
{
    public const string FileName = "look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look",
        version: 2,
        "The skies, the light, the markings of the roads, the dust and other colors. One unit is one meter.",
        RoadworksJson.Default.LookFile);

    [DataValue("The skies with their light and haze, by the names that the tracks use.")]
    public required IReadOnlyDictionary<string, SkyLook> Skies { get; init; }

    [DataValue("The sky of the test area.")]
    public required string AreaSky { get; init; }

    [DataValue("The country outside of the fence of each track.")]
    public required BackdropLook Backdrop { get; init; }

    [DataValue("The markings on the roads.")]
    public required MarkingLook Markings { get; init; }

    [DataValue("What can stand along the fence, by the names that the tracks use.")]
    public required IReadOnlyDictionary<string, FenceLook> Fences { get; init; }

    [DataValue("The dust and smoke behind the wheels.")]
    public required DustLook Dust { get; init; }

    [DataValue("The colors of the test area.")]
    public required AreaLook Area { get; init; }

    /// <summary>Finds the mistakes that the schema cannot express.</summary>
    /// <exception cref="ShvlchckException">Thrown when the test area has a sky that is not there.</exception>
    public static LookFile Read(GameData data)
    {
        LookFile look = data.Read(FileName, Format);
        return look.Skies.ContainsKey(look.AreaSky)
            ? look
            : throw DataMistake.In(
                FileName, DataMistake.DescribeUnknown("sky", look.AreaSky, look.Skies.Keys));
    }
}

/// <summary>A sky with the light and the haze that belong to it.</summary>
internal sealed record SkyLook
{
    [DataValue("The color straight up.")]
    public required Color Top { get; init; }

    [DataValue("The color at the horizon. The haze has it too.")]
    public required Color Horizon { get; init; }

    [DataValue("The color below the horizon, where no land is.")]
    public required Color Below { get; init; }

    [DataValue("At how many degrees above the horizon half of its color is gone.", Minimum = 0.5, Maximum = 80)]
    public required float HorizonDegrees { get; init; }

    [DataValue("The haze in the distance.")]
    public required HazeLook Haze { get; init; }

    [DataValue("The light on everything.")]
    public required LightLook Light { get; init; }

    [DataValue("The clouds.")]
    public required CloudLook Clouds { get; init; }
}

/// <summary>The haze that hides what is far away.</summary>
internal sealed record HazeLook
{
    [DataValue("How far away it begins.", Minimum = 0, Maximum = 10000)]
    public required float Start { get; init; }

    [DataValue("How much farther half of a thing's color is gone.", Minimum = 1, Maximum = 100000)]
    public required float Half { get; init; }

    [DataValue("How much of the color can be gone at most. 1 is all of it.", Minimum = 0, Maximum = 1)]
    public required float Most { get; init; }
}

/// <summary>Clouds that stand still far above the land.</summary>
internal sealed record CloudLook
{
    [DataValue("How many there are.", Minimum = 0, Maximum = 200)]
    public required int Count { get; init; }

    [DataValue("Their height above the land.", Minimum = 50, Maximum = 5000)]
    public required float Height { get; init; }

    [DataValue("How far away the last ones are.", Minimum = 100, Maximum = 20000)]
    public required float Distance { get; init; }

    [DataValue("How wide they are.", Minimum = 5, Maximum = 3000)]
    public required float Width { get; init; }

    [DataValue("Their color where the light is.")]
    public required Color Top { get; init; }

    [DataValue("The color of their lower side.")]
    public required Color Bottom { get; init; }
}

/// <summary>The country outside of the fence.</summary>
internal sealed record BackdropLook
{
    [DataValue("How far it goes.", Minimum = 100, Maximum = 20000)]
    public required float Distance { get; init; }

    [DataValue("How high the hills are.", Minimum = 0, Maximum = 500)]
    public required float HillHeight { get; init; }

    [DataValue("About how far it is from one hill to the next.", Minimum = 10, Maximum = 5000)]
    public required float HillSize { get; init; }

    [DataValue("How high the mountains behind the hills are.", Minimum = 0, Maximum = 3000)]
    public required float MountainHeight { get; init; }

    [DataValue("About how far it is from one mountain to the next.", Minimum = 10, Maximum = 10000)]
    public required float MountainSize { get; init; }

    [DataValue("How far away the mountains begin.", Minimum = 10, Maximum = 10000)]
    public required float MountainDistance { get; init; }

    [DataValue("The colors of the fields. They change from place to place.")]
    public required IReadOnlyList<Color> Fields { get; init; }

    [DataValue("The color of the mountains.")]
    public required Color Mountains { get; init; }
}

/// <summary>The lines on a road, and the traces that wheels and repairs have left.</summary>
internal sealed record MarkingLook
{
    [DataValue("The color of the lines.")]
    public required Color Lines { get; init; }

    [DataValue("How wide the lines are.", Minimum = 0.02, Maximum = 2)]
    public required float LineWidth { get; init; }

    [DataValue("How far the outer lines are from the edge.", Minimum = 0, Maximum = 5)]
    public required float LineDistance { get; init; }

    [DataValue("How many pieces of the road each dash of the middle line is long. The length of a piece is in roads.json.", Minimum = 1, Maximum = 50)]
    public required int DashPieces { get; init; }

    [DataValue("How many pieces are between two dashes.", Minimum = 0, Maximum = 50)]
    public required int GapPieces { get; init; }

    [DataValue("How much darker the road is where most wheels go.", Minimum = 0, Maximum = 1)]
    public required float Wear { get; init; }

    [DataValue("How many of all pieces have been repaired, as a share. The dark spots show how fast one drives.", Minimum = 0, Maximum = 1)]
    public required float Repairs { get; init; }

    [DataValue("How much darker a repaired piece is.", Minimum = 0, Maximum = 1)]
    public required float RepairShade { get; init; }

    [DataValue("The color of the light squares of the start line.")]
    public required Color StartLineLight { get; init; }

    [DataValue("The color of its dark squares.")]
    public required Color StartLineDark { get; init; }
}

/// <summary>What stands where the fence of a track is. It is only a picture: the car touches the fence of roads.json.</summary>
internal sealed record FenceLook
{
    [DataValue("The color of its lower side.")]
    public required Color Bottom { get; init; }

    [DataValue("The color of its upper side.")]
    public required Color Top { get; init; }

    [DataValue("How uneven its top is.", Minimum = 0, Maximum = 3)]
    public required float Bumps { get; init; }
}

/// <summary>Dust and smoke. Its color depends on the ground, and is in roads.json.</summary>
internal sealed record DustLook
{
    [DataValue("The most clouds of dust at once, for all cars together.", Minimum = 0, Maximum = 5000)]
    public required int Most { get; init; }

    [DataValue("How many of them a wheel makes in one second at most.", Minimum = 0, Maximum = 200)]
    public required float PerSecond { get; init; }

    [DataValue("The color of smoke from a tire that slides on a hard road.")]
    public required Color Smoke { get; init; }

    [DataValue("How much a tire must slip to smoke, as a part of the speed.", Minimum = 0.01, Maximum = 5)]
    public required float SmokeSlip { get; init; }

    [DataValue("The speed at which there is the most dust, in meters per second.", Minimum = 1, Maximum = 200)]
    public required float FullSpeed { get; init; }

    [DataValue("How long a cloud lasts, in seconds.", Minimum = 0.05, Maximum = 20)]
    public required float Seconds { get; init; }

    [DataValue("How large a cloud is at first.", Minimum = 0.01, Maximum = 20)]
    public required float Size { get; init; }

    [DataValue("How large it is at the end.", Minimum = 0.01, Maximum = 50)]
    public required float EndSize { get; init; }

    [DataValue("How fast it rises, in meters per second.", Minimum = 0, Maximum = 20)]
    public required float Rising { get; init; }

    [DataValue("How much of the car's speed it keeps.", Minimum = 0, Maximum = 1)]
    public required float SpeedShare { get; init; }

    [DataValue("How solid it is at first. 0 cannot be seen.", Minimum = 0, Maximum = 1)]
    public required float Strength { get; init; }
}

/// <summary>The colors of the test area.</summary>
internal sealed record AreaLook
{
    [DataValue("The color of the light squares of the ground.")]
    public required Color LightGround { get; init; }

    [DataValue("The color of the dark squares of the ground.")]
    public required Color DarkGround { get; init; }

    [DataValue("The color of the light squares of rough ground.")]
    public required Color LightRoughGround { get; init; }

    [DataValue("The color of the dark squares of rough ground.")]
    public required Color DarkRoughGround { get; init; }

    [DataValue("The color of the walls and the fence.")]
    public required Color Walls { get; init; }
}

/// <summary>A light that shines from one direction, like the sun, and a softer one from everywhere.</summary>
internal sealed record LightLook
{
    [DataValue("How far the light is to the right. Below 0, it comes from the left.", Minimum = -100, Maximum = 100)]
    public required float Right { get; init; }

    [DataValue("How far the light is up. The higher it is, the shorter the shadows are.", Minimum = 0.1, Maximum = 100)]
    public required float Up { get; init; }

    [DataValue("How far the light is to the near side. Below 0, it comes from the far side.", Minimum = -100, Maximum = 100)]
    public required float Near { get; init; }

    [DataValue("The color of the light.")]
    public required Color Color { get; init; }

    [DataValue("How strong the light is.", Minimum = 0, Maximum = 10)]
    public required float Strength { get; init; }

    [DataValue("The color of the light from everywhere. It is what colors the shadows.")]
    public required Color AmbientColor { get; init; }

    [DataValue("How strong the light from everywhere is. With less of it, the shadows are darker.", Minimum = 0, Maximum = 10)]
    public required float AmbientStrength { get; init; }

    [DataValue("How far from the car shadows are drawn. A smaller distance makes their edges sharper.", Minimum = 1, Maximum = 1000)]
    public required float ShadowDistance { get; init; }
}

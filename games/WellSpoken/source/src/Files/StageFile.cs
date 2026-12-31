// 261228_code
// 261228_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>The contents of <c>stage.json</c>: where people stand, and in which light.</summary>
internal sealed record StageFile
{
    public const string FileName = "stage.json";

    public static DataFormat<StageFile> Format { get; } = new(
        "stage", version: 1, "Where people stand, and in which light.", WellSpokenJson.Default.StageFile);

    [DataValue("The width of the picture that all places and sizes of people and places are for.", Minimum = 100, Maximum = 10000)]
    public required float DesignWidth { get; init; }

    [DataValue("The height of that picture.", Minimum = 100, Maximum = 10000)]
    public required float DesignHeight { get; init; }

    [DataValue("How many of these units one pixel of a painted picture is wide and high.", Minimum = 0.1, Maximum = 100)]
    public required float UnitsPerPixel { get; init; }

    [DataValue("The place behind the title screen, by its name in places.json.")]
    public required string TitlePlace { get; init; }

    [DataValue("Where the middle of somebody is at each spot, from the left edge.")]
    public required SpotPlaces Spots { get; init; }

    [DataValue("How far the picture is behind when it gets bright after a change of the place, in seconds.", Minimum = 0.01, Maximum = 5)]
    public required float SecondsOfPlaceChange { get; init; }

    [DataValue("How dark everybody is who does not speak. 1 is as bright as the speaker.", Minimum = 0, Maximum = 1)]
    public required float BrightnessOfListeners { get; init; }

    [DataValue("How strong the soft light around everything that shines is.", Minimum = 0, Maximum = 10)]
    public required float HaloStrength { get; init; }

    [DataValue("How far that light reaches, as a share of the height of the window.", Minimum = 0.001, Maximum = 1)]
    public required float HaloReach { get; init; }

    [DataValue("How far the view goes toward whoever speaks, in pixels of the picture. What is far away moves less.", Minimum = 0, Maximum = 100)]
    public required float ViewSway { get; init; }

    [DataValue("How far the view is behind then, in seconds.", Minimum = 0.01, Maximum = 10)]
    public required float SecondsOfViewSway { get; init; }

    [DataValue("How fast people move when the view moves. 1 is as fast as the jars in front of them.", Minimum = 0, Maximum = 1)]
    public required float SpeedOfPeople { get; init; }

    [DataValue("How far the view is behind when it travels up or down in a high place, in seconds.", Minimum = 0.01, Maximum = 10)]
    public required float SecondsOfViewTravel { get; init; }

    [DataValue("How far the light is behind when it changes in a place, such as in the evening, in seconds.", Minimum = 0.01, Maximum = 10)]
    public required float SecondsOfLightChange { get; init; }

    [DataValue("How far things are behind that appear, fade or move in a place, in seconds.", Minimum = 0.01, Maximum = 10)]
    public required float SecondsOfThingChange { get; init; }

    /// <summary>The width of the design picture in pixels of the painted pictures.</summary>
    [JsonIgnore]
    public float WidthInPixels => DesignWidth / UnitsPerPixel;

    /// <summary>The height of the design picture in pixels of the painted pictures.</summary>
    [JsonIgnore]
    public float HeightInPixels => DesignHeight / UnitsPerPixel;

    /// <summary>Finds where somebody stands, in the unit of the design picture.</summary>
    public float FindPlace(StagePerson person)
    {
        return person.Spot switch
        {
            StageSpot.FarLeft => Spots.FarLeft,
            StageSpot.Left => Spots.Left,
            StageSpot.Middle => Spots.Middle,
            StageSpot.Right => Spots.Right,
            StageSpot.FarRight => Spots.FarRight,
            _ => throw new ArgumentOutOfRangeException(nameof(person), person, "There is no such spot."),
        };
    }

    /// <summary>Turns a place in the unit of the design picture into pixels from the middle of the stage.</summary>
    public float ToPixel(float place)
    {
        return (place - (DesignWidth / 2f)) / UnitsPerPixel;
    }
}

/// <summary>Where the spots of the stage are.</summary>
internal sealed record SpotPlaces
{
    [DataValue("The spot farLeft.", Minimum = 0, Maximum = 10000)]
    public required float FarLeft { get; init; }

    [DataValue("The spot left.", Minimum = 0, Maximum = 10000)]
    public required float Left { get; init; }

    [DataValue("The spot middle.", Minimum = 0, Maximum = 10000)]
    public required float Middle { get; init; }

    [DataValue("The spot right.", Minimum = 0, Maximum = 10000)]
    public required float Right { get; init; }

    [DataValue("The spot farRight.", Minimum = 0, Maximum = 10000)]
    public required float FarRight { get; init; }
}

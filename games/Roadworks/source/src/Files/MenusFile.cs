// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>What a line of a menu does.</summary>
[JsonConverter(typeof(DataEnumConverter<MenuAction>))]
internal enum MenuAction
{
    Continue,
    PutBack,

    /// <summary>Goes back to the start on the same track. After a race, it is the same race again.</summary>
    StartAgain,

    /// <summary>Opens the choice of a track for a race.</summary>
    Race,

    /// <summary>Opens the choice of a track for driving alone against the clock.</summary>
    TimeTrial,

    /// <summary>Opens the choice of a track for what the player does now: a race or a time trial.</summary>
    OtherTrack,

    /// <summary>Starts the track of the same line. The game adds these lines by itself.</summary>
    StartTrack,

    /// <summary>Opens the choice of a color for the player's car.</summary>
    Colors,

    /// <summary>Takes the color of the same line. The game adds these lines by itself.</summary>
    ChooseColor,

    Settings,
    Title,
    Back,
    Licenses,
    Quit,
}

/// <summary>The contents of <c>menus.json</c>: the texts, places, sizes and colors of all menus.</summary>
internal sealed record MenusFile
{
    public const string FileName = "menus.json";

    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 2, "The menus of the game.", RoadworksJson.Default.MenusFile);

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue("What covers the game behind the title, the colors and the results, in place of the 'shade' of the style. There, the cars stay in sight.")]
    public required Color LightShade { get; init; }

    [DataValue("The width of a line on the title and the choice of a color, in place of the 'rowWidth' of the style. It leaves room for the car.", Minimum = 10, Maximum = 10000)]
    public required float NarrowRowWidth { get; init; }

    [DataValue("The first screen.")]
    public required MenuScreen<MenuAction> Title { get; init; }

    [DataValue("The pause menu.")]
    public required MenuScreen<MenuAction> Paused { get; init; }

    [DataValue("The choice of a track for a race. The game puts a line for each track above these lines, with its best times.")]
    public required MenuScreen<MenuAction> RaceTracks { get; init; }

    [DataValue("The choice of a track for driving alone against the clock. The game adds the same lines.")]
    public required MenuScreen<MenuAction> TimeTrialTracks { get; init; }

    [DataValue("The best times beside the tracks.")]
    public required BestTimeColumns BestTimes { get; init; }

    [DataValue("The line for the test area, below the tracks for driving alone.")]
    public required string TestArea { get; init; }

    [DataValue("The choice of a color for the player's car. The game puts a line for each color above these lines.")]
    public required MenuScreen<MenuAction> Colors { get; init; }

    [DataValue("The width of the colored field in the line of a color.", Minimum = 1, Maximum = 1000)]
    public required float ColorFieldWidth { get; init; }

    [DataValue("The settings.")]
    public required MenuScreen<MenuAction> Settings { get; init; }

    [DataValue("The screen after a race. {place} in its heading is replaced by the player's place, and {best} in its note by the best race time.")]
    public required MenuScreen<MenuAction> Results { get; init; }

    [DataValue("What this screen shows besides its lines.")]
    public required ResultTexts ResultList { get; init; }

    [DataValue("What the menus say when the player's settings are damaged or cannot be saved.")]
    public required PlayerFileTexts PlayerFiles { get; init; }

    /// <summary>All screens as they are in the file.</summary>
    public IEnumerable<MenuScreen<MenuAction>> GetScreens()
    {
        return [Title, Paused, RaceTracks, TimeTrialTracks, Colors, Settings, Results];
    }
}

/// <summary>Where the best times beside the tracks are.</summary>
internal sealed record BestTimeColumns
{
    [DataValue("The words above the best races.")]
    public required string RaceHeading { get; init; }

    [DataValue("The words above the best laps.")]
    public required string LapHeading { get; init; }

    [DataValue("How these words look.")]
    public required TextStyle HeadingStyle { get; init; }

    [DataValue("How far the best races are to the left of the best laps, which are at the right end of a line.", Minimum = 0, Maximum = 10000)]
    public required float Distance { get; init; }

    [DataValue("Shown for a track that has no best time yet.")]
    public required string None { get; init; }
}

/// <summary>What the screen after a race shows besides its lines.</summary>
internal sealed record ResultTexts
{
    [DataValue("The heading when the player won.")]
    public required string Won { get; init; }

    [DataValue("The note when this race was the player's best one on the track. {best} is replaced by its time.")]
    public required string NewBest { get; init; }

    [DataValue("A line of the list. {place} and {name} are replaced. The time is at the right end.")]
    public required string Row { get; init; }

    [DataValue("Shown in place of the time of a driver who is not at the finish yet.")]
    public required string StillDriving { get; init; }

    [DataValue("Where the top of the list is. It ends above the lines of the menu.", Minimum = 0, Maximum = 10000)]
    public required float Top { get; init; }

    [DataValue("The height of a line of the list. With many drivers, the lines are lower, so that all of them fit.", Minimum = 1, Maximum = 1000)]
    public required float RowHeight { get; init; }

    [DataValue("The width of the list.", Minimum = 10, Maximum = 10000)]
    public required float Width { get; init; }

    [DataValue("The text of the other drivers.")]
    public required TextStyle Text { get; init; }

    [DataValue("The color of the player's line.")]
    public required Color PlayerColor { get; init; }

    [DataValue(
        "How many seconds after the finish the menu begins to listen. The player is still steering then, and would choose something "
            + "by mistake.",
        Minimum = 0,
        Maximum = 10)]
    public required float SecondsBeforeMenu { get; init; }
}

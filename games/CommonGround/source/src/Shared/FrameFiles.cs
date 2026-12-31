// 261231_code
// 261230_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>What a line of a menu does. Each corner has one of its own.</summary>
[JsonConverter(typeof(DataEnumConverter<MenuAction>))]
internal enum MenuAction
{
    Green,
    Hillside,
    Yard,
    Cellar,
    Lane,
    Continue,
    Again,
    Title,
    Manual,
    Settings,
    Licenses,
    Quit,

    // Only with the green or the hillside.
    Results,

    // Only with the lane.
    Quests,
    StartStory,
    BackToLane,
}

/// <summary>The contents of <c>menus.json</c>: the texts, places, sizes and colors of all menus.</summary>
internal sealed record MenusFile
{
    public const string FileName = "menus.json";

    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 1, "The menus of the game.", FrameJson.Default.MenusFile);

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue("The first screen, with a line for each corner.")]
    public required MenuScreen<MenuAction> Title { get; init; }

    [DataValue("The pause menu.")]
    public required MenuScreen<MenuAction> Paused { get; init; }

    // Only with the lane.
    [DataValue("The pause menu in the lane.")]
    public required MenuScreen<MenuAction> PausedInLane { get; init; }

    // Only with the lane.
    [DataValue("The pause menu in a corner that was entered from the lane.")]
    public required MenuScreen<MenuAction> PausedFromLane { get; init; }

    // Only with the lane.
    [DataValue("The page with what is open and what is done. It opens from the pause menu of the lane, and with its key.")]
    public required QuestsScreen Quests { get; init; }

    [DataValue("The page on which players choose their keys and buttons. It opens on the page for settings.")]
    public required ControlsScreen Keys { get; init; }

    // Only with the green or the hillside.
    [DataValue("The page with the best results. It opens from the title screen, and after a round.")]
    public required ResultsScreen Results { get; init; }

    // Only with the green or the hillside.
    [DataValue("The lists on the page with the best results, in their order.")]
    public required IReadOnlyList<ShownResults> ResultLists { get; init; }

    [DataValue("What the menus say when the player's settings are damaged or cannot be saved.")]
    public required PlayerFileTexts PlayerFiles { get; init; }

    [DataValue("The color behind the menus on the title screen and on the pages.")]
    public required Color Background { get; init; }

    [DataValue("The sound when another line is selected.", FileExtension = ".wav")]
    public required string MoveSound { get; init; }

    [DataValue("The sound when a line is chosen.", FileExtension = ".wav")]
    public required string SelectSound { get; init; }
}

/// <summary>The code that .NET generates for reading and writing the files that all corners share.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(MenusFile))]
internal sealed partial class FrameJson : JsonSerializerContext;

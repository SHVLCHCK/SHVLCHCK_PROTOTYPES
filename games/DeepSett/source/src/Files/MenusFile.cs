// 261226_code
// 261226_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>What a line of a menu does.</summary>
[JsonConverter(typeof(DataEnumConverter<MenuAction>))]
internal enum MenuAction
{
    /// <summary>Begins a new game in the first empty slot.</summary>
    Play,

    /// <summary>Goes on after a pause.</summary>
    Continue,

    /// <summary>Goes on with the game that was saved last.</summary>
    ContinueNewest,

    /// <summary>Shows all slots.</summary>
    Slots,

    /// <summary>Shows what can be done with a slot. The game makes these lines itself.</summary>
    ChooseSlot,

    /// <summary>Goes on with the game of the chosen slot.</summary>
    ContinueSlot,

    /// <summary>Begins a new game in the chosen slot.</summary>
    StartOver,
    Title,
    Licenses,
    Quit,
}

/// <summary>The contents of <c>menus.json</c>: the texts, places, sizes and colors of all menus.</summary>
internal sealed record MenusFile
{
    public const string FileName = "menus.json";

    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 1, "The menus of the game.", DeepSettJson.Default.MenusFile);

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue(
        "The first screen. The line 'play' shows only while there is no saved game, 'continueNewest' only when there is one, and 'slots' only "
            + "when a slot is in use.")]
    public required MenuScreen<MenuAction> Title { get; init; }

    [DataValue("The screen with all slots. The game puts a line for each slot before these lines.")]
    public required SlotsScreen Slots { get; init; }

    [DataValue("The screen for a slot that is in use. {slot} becomes its number, and {title} the place where the game was saved.")]
    public required MenuScreen<MenuAction> Slot { get; init; }

    [DataValue("The pause menu.")]
    public required MenuScreen<MenuAction> Paused { get; init; }

    [DataValue("The screen that shows once, when the story has ended.")]
    public required EndingScreen Ending { get; init; }

    [DataValue("What the menus say when the player's settings are damaged or cannot be saved.")]
    public required PlayerFileTexts PlayerFiles { get; init; }

    [DataValue("What the menus say when a saved game is damaged or cannot be saved.")]
    public required PlayerFileTexts SaveFiles { get; init; }
}

/// <summary>The screen at the end of the story.</summary>
internal sealed record EndingScreen : MenuScreen<MenuAction>
{
    [DataValue(
        "For how many seconds nothing can be chosen, so that a press that was meant for the conversation does not skip the screen.",
        Minimum = 0,
        Maximum = 10)]
    public required float SecondsBeforeChoosing { get; init; }
}

/// <summary>The screen with all slots.</summary>
internal sealed record SlotsScreen : MenuScreen<MenuAction>
{
    [DataValue("The line for a slot. {slot} becomes its number.")]
    public required string Line { get; init; }

    [DataValue("The text at the right end of the line when the slot is empty.")]
    public required string Empty { get; init; }

    [DataValue("The text at the right end of the line when the file of the slot is damaged or from another version of the game.")]
    public required string Unreadable { get; init; }
}

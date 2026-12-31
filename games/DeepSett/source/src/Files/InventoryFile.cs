// 261226_code
// 261226_documentation
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of <c>inventory.json</c>: how the inventory and the quest page look, and their words.</summary>
internal sealed record InventoryFile
{
    public const string FileName = "inventory.json";

    public static DataFormat<InventoryFile> Format { get; } = new(
        "inventory", version: 1, "The screen with the inventory and the quest page.", DeepSettJson.Default.InventoryFile);

    [DataValue("The font.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue(
        "The width of the picture that all places and sizes here are for. On other screens the box grows or shrinks.",
        Minimum = 100,
        Maximum = 10000)]
    public required float DesignWidth { get; init; }

    [DataValue("The height of that picture.", Minimum = 100, Maximum = 10000)]
    public required float DesignHeight { get; init; }

    [DataValue("The width of the box. It is in the middle of the picture.", Minimum = 50, Maximum = 10000)]
    public required float Width { get; init; }

    [DataValue("The height of the box.", Minimum = 50, Maximum = 10000)]
    public required float Height { get; init; }

    [DataValue("The space between the edges of the box and what is in it.", Minimum = 0, Maximum = 1000)]
    public required float Margin { get; init; }

    [DataValue("The color that covers the game.")]
    public required Color Shade { get; init; }

    [DataValue("The color of the box.")]
    public required Color Panel { get; init; }

    [DataValue("The names of the two pages at the top. The one that shows has this color.")]
    public required TextStyle Heading { get; init; }

    [DataValue("The color of the name of the other page.")]
    public required Color OtherHeadingColor { get; init; }

    [DataValue("What is said about the selected item, and what a quest asks for.")]
    public required TextStyle Words { get; init; }

    [DataValue("The names of the quests and the short lines that say which buttons do what.")]
    public required TextStyle Small { get; init; }

    [DataValue("The list of items.")]
    public required ScrollingListStyle List { get; init; }

    [DataValue("The words.")]
    public required InventoryTexts Texts { get; init; }
}

/// <summary>The words of the inventory and the quest page.</summary>
internal sealed record InventoryTexts
{
    [DataValue("The name of the page with the items.")]
    public required string ItemsHeading { get; init; }

    [DataValue("The name of the page with the quests.")]
    public required string QuestsHeading { get; init; }

    [DataValue("What the list of items says when she has nothing.")]
    public required string Empty { get; init; }

    [DataValue("Which buttons do what on the page with the items.")]
    public required string ItemsHelp { get; init; }

    [DataValue("Which buttons do what on the page with the quests.")]
    public required string QuestsHelp { get; init; }

    [DataValue("The words above the main quest.")]
    public required string MainQuest { get; init; }

    [DataValue("The words above the side quest.")]
    public required string SideQuest { get; init; }

    [DataValue("What the page says in place of a quest that has not begun yet.")]
    public required string NoQuest { get; init; }

    [DataValue("What it says after she has eaten something.")]
    public required string Ate { get; init; }

    [DataValue("What it says when she wants to eat but has all her hits.")]
    public required string NotHungry { get; init; }
}

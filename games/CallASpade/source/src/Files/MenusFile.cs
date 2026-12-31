// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Menus;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>What a line of a menu does.</summary>
[JsonConverter(typeof(DataEnumConverter<MenuAction>))]
internal enum MenuAction
{
    /// <summary>Goes on with the game, from the pause menu.</summary>
    Continue,

    /// <summary>Goes on with a game that was interrupted. The game makes this line itself.</summary>
    ContinueSaved,

    /// <summary>Plays against the next guest of the evening. The game makes this line itself.</summary>
    Evening,

    /// <summary>Lets the evening begin again. The game makes this line itself.</summary>
    NewEvening,

    /// <summary>Begins a free game. The game makes this line itself.</summary>
    FreeGame,

    /// <summary>Chooses the guest in this line. The game makes these lines itself.</summary>
    Guest,

    /// <summary>Begins the same game anew.</summary>
    PlayAgain,

    /// <summary>Shows cards: those that are still out, or after a game all that stayed hidden.</summary>
    LookAtCards,

    /// <summary>Goes on to the next level of the computer.</summary>
    ChangeLevel,

    /// <summary>Makes all movements short and calm, or lively again.</summary>
    ToggleCalm,

    /// <summary>Tells the story again.</summary>
    Story,

    /// <summary>Shows the rules.</summary>
    Rules,

    /// <summary>Shows the second page of the rules.</summary>
    MoreRules,

    /// <summary>Shows the settings.</summary>
    Settings,

    /// <summary>Gives up the game on the table, which counts as lost.</summary>
    GiveUp,

    /// <summary>Lets the guests talk during a game, or be quiet.</summary>
    ToggleLines,

    /// <summary>Goes back to the menu before.</summary>
    Back,

    /// <summary>Goes to the first menu.</summary>
    MainMenu,
    Licenses,
    Quit,
}

/// <summary>The contents of <c>menus.json</c>: the texts, places, sizes and colors of all menus.</summary>
internal sealed record MenusFile
{
    public const string FileName = "menus.json";

    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 1, "The menus of the game.", CallASpadeJson.Default.MenusFile);

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue(
        "The first menu. {beaten}, {guests}, {won} and {lost} in its note are replaced by how far the evening has come and by the games "
            + "that were won and lost. The lines of the game come before the lines in this file.")]
    public required MenuScreen<MenuAction> Title { get; init; }

    [DataValue("The texts of the lines that the game makes for the first menu.")]
    public required TitleLines TitleLines { get; init; }

    [DataValue("The pause menu. {opponent} and {level} in its note are replaced by the guest and how well the computer plays now.")]
    public required MenuScreen<MenuAction> Paused { get; init; }

    [DataValue("The names of the levels of the computer, for {level}.")]
    public required LevelNames Levels { get; init; }

    [DataValue("Chooses who lends cards, before a game that needs that. The lines with the guests come first.")]
    public required MenuScreen<MenuAction> Neighbor { get; init; }

    [DataValue("Chooses against whom a free game is played. The lines with the guests come first.")]
    public required MenuScreen<MenuAction> ChooseOpponent { get; init; }

    [DataValue("Chooses whose cards are in the deck of a free game. The lines with the guests come first.")]
    public required MenuScreen<MenuAction> ChooseCards { get; init; }

    [DataValue(
        "The screen after the player won. {near} and {far} in its note are replaced by the honey of both, and {opponent} by the name of "
            + "the guest.")]
    public required MenuScreen<MenuAction> Won { get; init; }

    [DataValue("The screen after the last game of the evening was won, with the same names in braces.")]
    public required MenuScreen<MenuAction> EveningWon { get; init; }

    [DataValue("The screen after the guest won, with the same names in braces. Its heading can have {opponent} too.")]
    public required MenuScreen<MenuAction> Lost { get; init; }

    [DataValue("The screen after a game that the player in front won, when one person plays both sides. {near} and {far} in its note are replaced by the honey of both.")]
    public required MenuScreen<MenuAction> NearWon { get; init; }

    [DataValue("The screen after a game that the player at the back won, when one person plays both sides. {near} and {far} in its note are replaced by the honey of both.")]
    public required MenuScreen<MenuAction> FarWon { get; init; }

    [DataValue("The page with cards. The game writes the list where its note would be.")]
    public required MenuScreen<MenuAction> Cards { get; init; }

    [DataValue("The settings.")]
    public required MenuScreen<MenuAction> Settings { get; init; }

    [DataValue("The first page of the rules, one line of its note after the other.")]
    public required MenuScreen<MenuAction> Rules { get; init; }

    [DataValue("The second page of the rules.")]
    public required MenuScreen<MenuAction> MoreRules { get; init; }

    [DataValue("The words of the lists of cards.")]
    public required CardListPage CardList { get; init; }

    [DataValue("What the menus say when the player's files are damaged or cannot be saved.")]
    public required PlayerFileTexts PlayerFiles { get; init; }
}

/// <summary>The lines of the first menu that change.</summary>
internal sealed record TitleLines
{
    [DataValue("Goes on with a game that was interrupted. {opponent} is replaced by the name of the guest.")]
    public required string ContinueGame { get; init; }

    [DataValue("Plays the next game of the evening. {opponent} is replaced by the name of the guest.")]
    public required string Evening { get; init; }

    [DataValue("Begins a free game, once the evening is over.")]
    public required string FreeGame { get; init; }

    [DataValue("Lets the evening begin again, once it is over.")]
    public required string NewEvening { get; init; }

    [DataValue("Goes on to the next guest, after a game of the evening was won. {opponent} is replaced by the name of the guest.")]
    public required string NextGuest { get; init; }
}

/// <summary>The words of the lists of cards.</summary>
internal sealed record CardListPage
{
    [DataValue("Stands over the cards that are still out.")]
    public required string Unseen { get; init; }

    [DataValue("Stands over one hand. {side} is replaced by whose it is.")]
    public required string HandOf { get; init; }

    [DataValue("Stands over the cards that nobody has drawn.")]
    public required string NotDrawn { get; init; }

    [DataValue("Stands for a list without any card.")]
    public required string Nothing { get; init; }

    [DataValue("The digging cards of one tool. {tool} is its name, and {numbers} how deep each of the cards digs.")]
    public required string ToolLine { get; init; }

    [DataValue("Other cards of one kind. {count} is how many, and {card} their name.")]
    public required string Others { get; init; }
}
/// <summary>The names of the levels for the player.</summary>
internal sealed record LevelNames
{
    [DataValue("The name of the level for beginners.")]
    public required string Easy { get; init; }

    [DataValue("The name of the level for most players.")]
    public required string Normal { get; init; }

    [DataValue("The name of the hardest level.")]
    public required string Hard { get; init; }

    public string GetName(ComputerLevel level)
    {
        return level switch
        {
            ComputerLevel.Easy => Easy,
            ComputerLevel.Normal => Normal,
            ComputerLevel.Hard => Hard,
            _ => throw new ArgumentOutOfRangeException(nameof(level), level, "There is no such level."),
        };
    }
}

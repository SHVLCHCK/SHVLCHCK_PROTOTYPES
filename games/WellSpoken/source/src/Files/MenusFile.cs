// 261228_code
// 261228_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>What a line of a menu does.</summary>
[JsonConverter(typeof(DataEnumConverter<MenuAction>))]
internal enum MenuAction
{
    /// <summary>Begins the story anew.</summary>
    NewStory,

    /// <summary>Goes on with the story that was saved last. The line is only there when one was saved.</summary>
    ContinueStory,

    /// <summary>Opens the list of saved stories. The line is only there when one was saved.</summary>
    SavedStories,

    /// <summary>Opens the list of chapters that were reached. The line is only there when one was reached.</summary>
    Chapters,

    /// <summary>Opens the list of endings.</summary>
    Endings,

    /// <summary>Opens the settings.</summary>
    Settings,

    /// <summary>Goes back from the pause to the story.</summary>
    GoOn,

    /// <summary>Goes from the end of the story back to its last choice.</summary>
    GoBack,

    /// <summary>Leaves the settings or a list.</summary>
    Back,
    Title,
    Licenses,
    Quit,

    /// <summary>Changes whether voices say words, murmur or are silent.</summary>
    ChangeVoices,

    /// <summary>Changes how fast silent words appear.</summary>
    ChangeSpeed,

    /// <summary>Changes how large the words are.</summary>
    ChangeSize,

    /// <summary>Changes whether the picture stays still.</summary>
    ChangeCalm,

    /// <summary>Says the example on the first screen.</summary>
    HearExample,

    /// <summary>Leaves the screen for the first start.</summary>
    Done,

    /// <summary>A saved story in a list. The game makes these lines itself.</summary>
    Slot,

    /// <summary>A chapter in a list. The game makes these lines itself.</summary>
    Chapter,

    /// <summary>A line that only shows something. The game makes these lines itself.</summary>
    Nothing,
}

/// <summary>The contents of <c>menus.json</c>: the texts, places, sizes and colors of all menus.</summary>
internal sealed record MenusFile
{
    public const string FileName = "menus.json";

    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 1, "The menus of the game.", WellSpokenJson.Default.MenusFile);

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue("The first screen.")]
    public required MenuScreen<MenuAction> Title { get; init; }

    [DataValue("The pause menu.")]
    public required MenuScreen<MenuAction> Paused { get; init; }

    [DataValue("The settings.")]
    public required MenuScreen<MenuAction> Settings { get; init; }

    [DataValue("The screen at the very first start, which shows the choices for voices and words once, with an example.")]
    public required MenuScreen<MenuAction> FirstStart { get; init; }

    [DataValue("What is said when the player asks to hear the example on the first screen.")]
    public required VoiceExample Example { get; init; }

    [DataValue("The list of saved stories. The lines of the stories come before the lines in this file.")]
    public required MenuScreen<MenuAction> Stories { get; init; }

    [DataValue("The list when all places are used and a new story needs one. The lines of the stories come before the lines in this file.")]
    public required MenuScreen<MenuAction> GiveUp { get; init; }

    [DataValue("The list of chapters. The lines of the chapters come before the lines in this file.")]
    public required MenuScreen<MenuAction> ChapterList { get; init; }

    [DataValue("The list of endings. The lines of the endings come before the lines in this file.")]
    public required MenuScreen<MenuAction> EndingList { get; init; }

    [DataValue("The screens after the story, by the name of the ending in the last scene. Each ending needs one.")]
    public required IReadOnlyDictionary<string, MenuScreen<MenuAction>> Ended { get; init; }

    [DataValue("The chapters, which the player can begin again once they were reached.")]
    public required ChapterTexts Chapters { get; init; }

    [DataValue("The names of the choices in the settings.")]
    public required ChoiceNames Names { get; init; }

    [DataValue("What the menus say when the player's files are damaged or cannot be saved.")]
    public required PlayerFileTexts PlayerFiles { get; init; }
}

/// <summary>An example of a voice for the first screen.</summary>
internal sealed record VoiceExample
{
    [DataValue("Which voice says it, by its name in voices/voices.json.", IsVoiceName = true)]
    public required string Voice { get; init; }

    [DataValue("The words.", IsSpoken = true, Pattern = @"\S", PatternMeaning = "text that is not blank")]
    public required string Says { get; init; }

    [DataValue("The echo, by its name in sounds.json.")]
    public required string Echo { get; init; }

    [DataValue("Where the top of the words is on the screen, in the unit of reading.json.", Minimum = 0, Maximum = 10000)]
    public required float Top { get; init; }
}

/// <summary>The chapters of the story.</summary>
internal sealed record ChapterTexts
{
    [DataValue("The chapters in their order.")]
    public required IReadOnlyList<ChapterName> Items { get; init; }

    [DataValue("What stands in the list for a story that has no chapter yet in a place, and for a place without a story.")]
    public required string Empty { get; init; }

    [DataValue("What stands in the list of endings for one that was not found yet.")]
    public required string NotFound { get; init; }
}

/// <summary>One chapter.</summary>
internal sealed record ChapterName
{
    [DataValue("The file of the scene that begins it.", FileExtension = ".json")]
    public required string Scene { get; init; }

    [DataValue("Its name, which must not give away how the story ends.")]
    public required string Name { get; init; }
}

/// <summary>The names of the choices in the settings.</summary>
internal sealed record ChoiceNames
{
    [DataValue("Some people say words and others murmur.")]
    public required string WordsAndMurmurs { get; init; }

    [DataValue("Everybody murmurs.")]
    public required string OnlyMurmurs { get; init; }

    [DataValue("Nobody is heard.")]
    public required string Silent { get; init; }

    [DataValue("Silent words appear slowly.")]
    public required string Slow { get; init; }

    [DataValue("Silent words appear at the usual speed.")]
    public required string Normal { get; init; }

    [DataValue("Silent words appear quickly.")]
    public required string Fast { get; init; }

    [DataValue("A silent line is there at once.")]
    public required string AtOnce { get; init; }

    [DataValue("Words of the usual size.")]
    public required string Small { get; init; }

    [DataValue("Large words.")]
    public required string Large { get; init; }
}

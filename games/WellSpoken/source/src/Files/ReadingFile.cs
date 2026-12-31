// 261228_code
// 261228_documentation
using System.Text.Json.Serialization;
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Menus;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>The contents of <c>reading.json</c>: how the text looks and how fast the story goes on.</summary>
internal sealed record ReadingFile
{
    public const string FileName = "reading.json";

    public static DataFormat<ReadingFile> Format { get; } = new(
        "reading", version: 1, "How the text looks, and how fast the story goes on.", WellSpokenJson.Default.ReadingFile);

    [DataValue("The box with the words. The speed in it is for texts without a voice.")]
    public required ConversationStyle Box { get; init; }

    [DataValue("The box when the player chose large words.")]
    public required ConversationStyle LargeBox { get; init; }

    [DataValue("The page with everything that was said, when the player chose large words.")]
    public required SaidPageStyle LargeSaidPage { get; init; }

    /// <summary>How much larger the words are than the usual ones. It is 1 for the usual ones.</summary>
    [JsonIgnore]
    public float TextScale { get; private init; } = 1f;

    /// <summary>Gives the looks for the size and speed that the player chose.</summary>
    public ReadingFile For(TextSize size, TextSpeed speed)
    {
        bool isLarge = size == TextSize.Large;
        ConversationStyle box = isLarge ? LargeBox : Box;
        float letters = speed switch
        {
            TextSpeed.Slow => box.Typing.LettersPerSecond * 0.6f,
            TextSpeed.Fast => box.Typing.LettersPerSecond * 2f,
            TextSpeed.AtOnce => MostLettersPerSecond,
            _ => box.Typing.LettersPerSecond,
        };
        TypingSpeed typing = box.Typing with
        {
            LettersPerSecond = letters,
            SecondsAfterSentence = speed == TextSpeed.AtOnce ? 0f : box.Typing.SecondsAfterSentence,
        };
        return this with
        {
            Box = box with { Typing = typing },
            SaidPage = isLarge ? LargeSaidPage : SaidPage,
            TextScale = box.Text.LineHeight / Box.Text.LineHeight,
        };
    }

    [DataValue("How the story goes on by itself.")]
    public required SelfReadingStyle SelfReading { get; init; }

    [DataValue("How long each line shows while lines are skipped that were read before, in seconds.", Minimum = 0.02, Maximum = 5)]
    public required float SecondsPerSkippedLine { get; init; }

    [DataValue("The buttons for the mouse.")]
    public required ReadingButtonsStyle Buttons { get; init; }

    [DataValue("The page with everything that was said so far.")]
    public required SaidPageStyle SaidPage { get; init; }

    private const float MostLettersPerSecond = 10000f;
}

/// <summary>The row of buttons below the box, in the unit of its design size.</summary>
internal sealed record ReadingButtonsStyle
{
    [DataValue("The buttons from left to right.")]
    public required IReadOnlyList<ReadingButton> Items { get; init; }

    [DataValue("Where the left side of the first button is.", Minimum = 0, Maximum = 10000)]
    public required float X { get; init; }

    [DataValue("Where the top of the buttons is.", Minimum = 0, Maximum = 10000)]
    public required float Y { get; init; }

    [DataValue("The width of each button.", Minimum = 10, Maximum = 10000)]
    public required float Width { get; init; }

    [DataValue("The height of the buttons.", Minimum = 10, Maximum = 1000)]
    public required float Height { get; init; }

    [DataValue("The space between two buttons.", Minimum = 0, Maximum = 1000)]
    public required float Space { get; init; }

    [DataValue("The color of a button.")]
    public required Color Color { get; init; }

    [DataValue("The color of the button below the mouse.")]
    public required Color PointedColor { get; init; }

    [DataValue("The color of a button that is switched on.")]
    public required Color OnColor { get; init; }

    [DataValue("The words on the buttons.")]
    public required TextStyle Text { get; init; }

    [DataValue("The color of the words when the button does nothing now.")]
    public required Color UselessTextColor { get; init; }
}

/// <summary>One button of the row.</summary>
internal sealed record ReadingButton
{
    [DataValue("What it does.")]
    public required SceneCommand Command { get; init; }

    [DataValue("The words on it.")]
    public required string Text { get; init; }
}

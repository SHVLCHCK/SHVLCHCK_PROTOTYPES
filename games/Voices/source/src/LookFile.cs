// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.Voices;

/// <summary>The contents of <c>look.json</c>. The unit is the engine's unit, and the picture is 10 units high.</summary>
internal sealed record LookFile
{
    public const string FileName = "look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 1, "The places, sizes, colors and texts of everything in the picture.", VoicesJson.Default.LookFile);

    [DataValue("The color behind everything.")]
    public required Color Background { get; init; }

    [DataValue("The width that is always visible, also in a narrow window.", Minimum = 1, Maximum = 100)]
    public required float Width { get; init; }

    [DataValue("The font of all texts.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue("The buttons for the speakers.")]
    public required ColumnLook Speakers { get; init; }

    [DataValue("The buttons for the lines of the speaker.")]
    public required ColumnLook Lines { get; init; }

    [DataValue("The buttons for the feeling, the pitch, the speed, the echo, what is heard, and the music.")]
    public required ColumnLook Choices { get; init; }

    [DataValue("What all buttons have in common.")]
    public required ButtonLook Buttons { get; init; }

    [DataValue("The face of the speaker, whose mouth moves with the voice.")]
    public required FaceLook Face { get; init; }

    [DataValue("The words that the speaker says, which appear one after another.")]
    public required TextLook Words { get; init; }

    [DataValue("What went wrong when the files were read again.")]
    public required TextLook Mistake { get; init; }

    [DataValue("The texts.")]
    public required ScreenTexts Texts { get; init; }
}

/// <summary>Buttons below each other.</summary>
internal sealed record ColumnLook
{
    [DataValue("The left side. 0 is the middle of the picture.", Minimum = -100, Maximum = 100)]
    public required float Left { get; init; }

    [DataValue("The top. 5 is the top of the picture, and -5 is the bottom.", Minimum = -100, Maximum = 100)]
    public required float Top { get; init; }

    [DataValue("The width.", Minimum = 0.1, Maximum = 100)]
    public required float Width { get; init; }

    [DataValue("The height of a button.", Minimum = 0.1, Maximum = 10)]
    public required float RowHeight { get; init; }

    [DataValue("The space between two buttons.", Minimum = 0, Maximum = 10)]
    public required float Gap { get; init; }
}

/// <summary>What all buttons have in common.</summary>
internal sealed record ButtonLook
{
    [DataValue("The height of a line of text.", Minimum = 0.1, Maximum = 10)]
    public required float TextHeight { get; init; }

    [DataValue("The space on the left and right of a text.", Minimum = 0, Maximum = 10)]
    public required float TextMargin { get; init; }

    [DataValue("The color of the texts.")]
    public required Color TextColor { get; init; }

    [DataValue("The color of the lines above the buttons.")]
    public required Color HeadingColor { get; init; }

    [DataValue("The color of a button.")]
    public required Color Color { get; init; }

    [DataValue("The color of a button whose choice counts now.")]
    public required Color OnColor { get; init; }

    [DataValue("The color of the frame around the button that the keyboard and the gamepad press.")]
    public required Color FrameColor { get; init; }

    [DataValue("The width of that frame.", Minimum = 0.01, Maximum = 1)]
    public required float FrameWidth { get; init; }
}

/// <summary>A face of four rectangles.</summary>
internal sealed record FaceLook
{
    [DataValue("The middle, from the left to the right.", Minimum = -100, Maximum = 100)]
    public required float X { get; init; }

    [DataValue("The middle, from the bottom to the top.", Minimum = -100, Maximum = 100)]
    public required float Y { get; init; }

    [DataValue("The width and the height.", Minimum = 0.1, Maximum = 10)]
    public required float Size { get; init; }

    [DataValue("The color of the eyes and the mouth.")]
    public required Color DarkColor { get; init; }
}

/// <summary>A text over several lines.</summary>
internal sealed record TextLook
{
    [DataValue("The left side. 0 is the middle of the picture.", Minimum = -100, Maximum = 100)]
    public required float Left { get; init; }

    [DataValue("The top. 5 is the top of the picture, and -5 is the bottom.", Minimum = -100, Maximum = 100)]
    public required float Top { get; init; }

    [DataValue("The width.", Minimum = 0.1, Maximum = 100)]
    public required float Width { get; init; }

    [DataValue("The height of a line.", Minimum = 0.1, Maximum = 10)]
    public required float LineHeight { get; init; }

    [DataValue("The color.")]
    public required Color Color { get; init; }
}

/// <summary>The texts of the program.</summary>
internal sealed record ScreenTexts
{
    [DataValue("The line above the speakers.")]
    public required string Speakers { get; init; }

    [DataValue("The line above what they say.")]
    public required string Lines { get; init; }

    [DataValue("The button that says all lines one after another.")]
    public required string AllLines { get; init; }

    [DataValue("The line above the feelings.")]
    public required string Feelings { get; init; }

    [DataValue("The button for the voice without a feeling.")]
    public required string NoFeeling { get; init; }

    [DataValue("The line for the pitch. {percent} is how high it is, and 100 is as in the voice editor.")]
    public required string Pitch { get; init; }

    [DataValue("The line for the speed. {percent} is how fast it is, and 100 is as in the voice editor.")]
    public required string Speed { get; init; }

    [DataValue("The button for lower or slower.")]
    public required string Less { get; init; }

    [DataValue("The button for higher or faster.")]
    public required string More { get; init; }

    [DataValue("The line above the echoes.")]
    public required string Echo { get; init; }

    [DataValue("The line above the choice of what is heard.")]
    public required string Modes { get; init; }

    [DataValue("The button for real words and murmuring, each for those who have such a voice.")]
    public required string WordsAndMurmurs { get; init; }

    [DataValue("The button that makes everybody murmur.")]
    public required string OnlyMurmurs { get; init; }

    [DataValue("The button for no voices.")]
    public required string Silent { get; init; }

    [DataValue("The button that turns the music on and off.")]
    public required string Music { get; init; }
}

/// <summary>The code that .NET generates for reading and writing these files. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(CastFile))]
[JsonSerializable(typeof(ListeningFile))]
[JsonSerializable(typeof(LookFile))]
internal sealed partial class VoicesJson : JsonSerializerContext;

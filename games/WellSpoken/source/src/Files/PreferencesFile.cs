// 261228_code
// 261228_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Voices;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>How fast words appear that nobody says.</summary>
[JsonConverter(typeof(DataEnumConverter<TextSpeed>))]
internal enum TextSpeed
{
    Slow,
    Normal,
    Fast,

    /// <summary>The whole line is there at once.</summary>
    AtOnce,
}

/// <summary>How large the words of the story are.</summary>
[JsonConverter(typeof(DataEnumConverter<TextSize>))]
internal enum TextSize
{
    Normal,
    Large,
}

/// <summary>
/// What the player chose besides the settings that every game has. It is a file of the player and not of the game. Without it, the player
/// starts the game for the first time.
/// </summary>
internal sealed record PreferencesFile
{
    public const string FileName = "preferences.json";

    public static DataFormat<PreferencesFile> Format { get; } = new(
        "preferences", version: 1, "What the player chose about voices, words and movements.", WellSpokenJson.Default.PreferencesFile);

    [DataValue("Whether people say words and murmur, only murmur, or are not heard.")]
    public required VoiceMode Voices { get; init; }

    [DataValue("How fast words appear that nobody says.")]
    public required TextSpeed Speed { get; init; }

    [DataValue("How large the words of the story are.")]
    public required TextSize Size { get; init; }

    [DataValue("Whether the picture stays still: no swaying, traveling, shaking or flickering, and less in the air.")]
    public required bool IsCalm { get; init; }

    /// <summary>What somebody gets who has not chosen yet.</summary>
    public static PreferencesFile AtFirst { get; } = new()
    {
        Voices = VoiceMode.WordsAndMurmurs,
        Speed = TextSpeed.Normal,
        Size = TextSize.Normal,
        IsCalm = false,
    };
}

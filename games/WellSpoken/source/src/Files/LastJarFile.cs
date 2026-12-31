// 261228_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>What was said into the jar at the end of the last story. It is a file of the player and not of the game.</summary>
internal sealed record LastJarFile
{
    public const string FileName = "last-jar.json";

    public static DataFormat<LastJarFile> Format { get; } = new(
        "last-jar", version: 1, "The jar that the next story begins with.", WellSpokenJson.Default.LastJarFile);

    [DataValue(
        "The facts that the next story begins with, one for each sentence in the jar.",
        Pattern = SceneFormat.NamePattern,
        PatternMeaning = SceneFormat.NamePatternMeaning)]
    public required IReadOnlyList<string> Facts { get; init; }
}

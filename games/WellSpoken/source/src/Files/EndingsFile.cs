// 261228_code
// 261228_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>Which endings this player has found. It is a file of the player and not of the game.</summary>
internal sealed record EndingsFile
{
    public const string FileName = "endings.json";

    public static DataFormat<EndingsFile> Format { get; } = new(
        "endings", version: 1, "The endings that were found.", WellSpokenJson.Default.EndingsFile);

    [DataValue("The names of the endings, as in the last scenes.")]
    public required IReadOnlyList<string> Found { get; init; }
}

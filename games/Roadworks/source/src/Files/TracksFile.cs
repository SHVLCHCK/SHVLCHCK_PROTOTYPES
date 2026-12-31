// 261226_code
// 261226_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>tracks.json</c>: which tracks there are.</summary>
internal sealed record TracksFile
{
    public const string FileName = "tracks.json";

    public static DataFormat<TracksFile> Format { get; } = new(
        "tracks", version: 1, "The tracks of the game.", RoadworksJson.Default.TracksFile);

    [DataValue(
        "The files of the tracks, in the order of the menu. The game starts on the first one. Without any, it starts in the test area.",
        FileExtension = ".json")]
    public required IReadOnlyList<string> Tracks { get; init; }
}

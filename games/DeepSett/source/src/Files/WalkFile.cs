// 261226_code
// 261226_documentation
using Shvlchck.Core;
using Shvlchck.TopDown;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>Reads <c>walk.json</c>, which has everything that changes how the hero walks.</summary>
internal static class WalkFile
{
    public const string FileName = "walk.json";

    public static DataFormat<WalkSettings> Format { get; } = new(
        "walk", version: 1, "How the hero walks. Distances are in tiles, and times in seconds.", DeepSettJson.Default.WalkSettings);
}

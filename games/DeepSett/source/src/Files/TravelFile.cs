// 261226_code
// 261226_documentation
using Shvlchck.Core;
using Shvlchck.Travel;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of <c>travel.json</c>: how she goes from one area to another, and how she rests on the way.</summary>
internal sealed record TravelFile
{
    public const string FileName = "travel.json";

    public static DataFormat<TravelFile> Format { get; } = new(
        "travel", version: 1, "How the hero goes from one area to another, and rests at campfires.", DeepSettJson.Default.TravelFile);

    [DataValue("How the picture disappears and comes back between two areas.")]
    public required FadeSettings Fade { get; init; }

    [DataValue("How far from a campfire she can rest, in tiles between the edge of its tile and the box at her feet.", Minimum = 0.05, Maximum = 5)]
    public required float RestsWithinTiles { get; init; }
}

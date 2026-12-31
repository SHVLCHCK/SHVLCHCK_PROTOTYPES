// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>The arch over a start line.</summary>
internal sealed record ArchLook
{
    [DataValue("How high the lower side of its banner is above the road.", Minimum = 4, Maximum = 30)]
    public required float Clearance { get; init; }

    [DataValue("How high the banner is.", Minimum = 0.3, Maximum = 10)]
    public required float BannerHeight { get; init; }

    [DataValue("How far its feet are from the edge of the road.", Minimum = 0.5, Maximum = 30)]
    public required float Distance { get; init; }

    [DataValue("The width of its two towers.", Minimum = 0.3, Maximum = 5)]
    public required float TowerWidth { get; init; }

    [DataValue("The color of the towers.")]
    public required Color Towers { get; init; }

    [DataValue("The light squares of the banner.")]
    public required Color LightSquares { get; init; }

    [DataValue("The dark squares of the banner.")]
    public required Color DarkSquares { get; init; }

    [DataValue("The stripes above and below the squares.")]
    public required Color Stripes { get; init; }
}

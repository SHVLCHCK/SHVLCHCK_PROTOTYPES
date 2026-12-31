// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>How the map of the track looks. All sizes are for a picture that is 1280 wide and 720 high.</summary>
internal sealed record TrackMapSettings
{
    [DataValue("Its longer side, in a picture that is 1280 wide and 720 high. In every window it takes the same share.", Minimum = 20, Maximum = 700)]
    public required float Size { get; init; }

    [DataValue("The space between it and the edges of the window.", Minimum = 0, Maximum = 360)]
    public required float Margin { get; init; }

    [DataValue("How wide the road is on it.", Minimum = 0.5, Maximum = 50)]
    public required float RoadWidth { get; init; }

    [DataValue("How wide the dark edge on each side of the road is.", Minimum = 0, Maximum = 50)]
    public required float EdgeWidth { get; init; }

    [DataValue("The color of the road.")]
    public required Color RoadColor { get; init; }

    [DataValue("The color of its edge, which keeps it visible in front of bright places.")]
    public required Color EdgeColor { get; init; }

    [DataValue("The color of the start line.")]
    public required Color StartColor { get; init; }

    [DataValue("The size of a car.", Minimum = 1, Maximum = 100)]
    public required float CarSize { get; init; }

    [DataValue("The size of the player's car, which is drawn on top of the others.", Minimum = 1, Maximum = 100)]
    public required float PlayerSize { get; init; }

    [DataValue("The color of the ring around the player's car.")]
    public required Color PlayerRingColor { get; init; }
}

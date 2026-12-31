// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>How the round speed display looks. All sizes are for a picture that is 1280 wide and 720 high.</summary>
internal sealed record DialSettings
{
    [DataValue("Its radius, in a picture that is 1280 wide and 720 high. In every window it takes the same share.", Minimum = 10, Maximum = 360)]
    public required float Radius { get; init; }

    [DataValue("The space between it and the edges of the window.", Minimum = 0, Maximum = 360)]
    public required float Margin { get; init; }

    [DataValue("The speed at its last mark, in the unit of the number.", Minimum = 1, Maximum = 10000)]
    public required float MostSpeed { get; init; }

    [DataValue("How much speed is between two long marks.", Minimum = 1, Maximum = 10000)]
    public required float MarkStep { get; init; }

    [DataValue("From this speed on, the marks have the color for high speeds.", Minimum = 0, Maximum = 10000)]
    public required float HighSpeed { get; init; }

    [DataValue("The color of the disc.")]
    public required Color FaceColor { get; init; }

    [DataValue("The color of the marks.")]
    public required Color MarkColor { get; init; }

    [DataValue("The color of the marks at high speeds.")]
    public required Color HighMarkColor { get; init; }

    [DataValue("The color of the needle.")]
    public required Color NeedleColor { get; init; }

    [DataValue("How high the number is.", Minimum = 1, Maximum = 360)]
    public required float NumberLineHeight { get; init; }

    [DataValue("How high the unit and the gear are.", Minimum = 1, Maximum = 360)]
    public required float SmallLineHeight { get; init; }
}

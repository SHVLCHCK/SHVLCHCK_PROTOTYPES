// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Cameras;

/// <summary>How a <see cref="TitleCamera"/> shows the car behind the title.</summary>
internal sealed record TitleCameraSettings
{
    [DataValue("How far the camera is away from the car.", Minimum = 0.5, Maximum = 1000)]
    public required float Distance { get; init; }

    [DataValue("How far the camera is above the middle of the car.", Minimum = 0, Maximum = 1000)]
    public required float Height { get; init; }

    [DataValue("From where it looks at the car, in degrees. 0 is from the front, and 90 is from the car's right side.", Minimum = -180, Maximum = 180)]
    public required float Degrees { get; init; }

    [DataValue("How far it goes to each side from there, in degrees.", Minimum = 0, Maximum = 180)]
    public required float SwayDegrees { get; init; }

    [DataValue("How many seconds it takes to both sides and back.", Minimum = 1, Maximum = 600)]
    public required float SwaySeconds { get; init; }

    [DataValue("The angle between the bottom and the top of the picture.", Minimum = 10, Maximum = 120)]
    public required float DegreesOfView { get; init; }

    [DataValue(
        "How far beside the car it looks, in meters. More moves the car to the right in the picture, away from the lines of the menu.",
        Minimum = -100,
        Maximum = 100)]
    public required float LookBeside { get; init; }

    [DataValue("How far above the middle of the car it looks, in meters. More moves the car down in the picture.", Minimum = -100, Maximum = 100)]
    public required float LookAbove { get; init; }
}

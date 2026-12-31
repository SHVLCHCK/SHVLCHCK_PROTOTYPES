// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>The sizes of the buggy's picture, in meters from the middle of its weight.</summary>
internal sealed record BuggySizes
{
    [DataValue(
        "The painted nose, from the front to the back. Between two slices it is straight. Keep it close to the bars in car.json, "
            + "because those are what the car touches with.")]
    public required IReadOnlyList<HullSlice> Nose { get; init; }

    [DataValue("The painted tail below the engine, from the front to the back.")]
    public required IReadOnlyList<HullSlice> Tail { get; init; }

    [DataValue("How wide the space for the driver is.", Minimum = 0.4, Maximum = 2)]
    public required float CockpitWidth { get; init; }

    [DataValue("Where the space for the driver begins. Below 0, it is in front of the middle.", Minimum = -3, Maximum = 3)]
    public required float CockpitFront { get; init; }

    [DataValue("Where the space for the driver ends.", Minimum = -3, Maximum = 3)]
    public required float CockpitBack { get; init; }

    [DataValue("How high its floor is.", Minimum = -2, Maximum = 2)]
    public required float Floor { get; init; }

    [DataValue("How high the painted sides beside the driver are.", Minimum = -2, Maximum = 2)]
    public required float Sides { get; init; }

    [DataValue("How high the bars over the driver are.", Minimum = 0, Maximum = 3)]
    public required float CageTop { get; init; }

    [DataValue("How wide these bars are at the top.", Minimum = 0.2, Maximum = 3)]
    public required float CageWidth { get; init; }

    [DataValue("How thick the bars are.", Minimum = 0.01, Maximum = 0.2)]
    public required float BarThickness { get; init; }

    [DataValue("How far the fenders are from the wheels.", Minimum = 0.01, Maximum = 0.5)]
    public required float FenderGap { get; init; }

    [DataValue("How wide the fenders are.", Minimum = 0.05, Maximum = 1)]
    public required float FenderWidth { get; init; }

    [DataValue("The steering wheel's radius.", Minimum = 0.05, Maximum = 0.5)]
    public required float SteeringWheelRadius { get; init; }

    [DataValue("How far the steering wheel turns to each side, in degrees.", Minimum = 0, Maximum = 360)]
    public required float SteeringWheelDegrees { get; init; }
}

/// <summary>A slice through a painted part of the buggy.</summary>
internal sealed record HullSlice
{
    [DataValue("Where it is. Below 0, it is in front of the middle.", Minimum = -3, Maximum = 3)]
    public required float Back { get; init; }

    [DataValue("How wide it is.", Minimum = 0.02, Maximum = 3)]
    public required float Width { get; init; }

    [DataValue("The height of its lower side.", Minimum = -2, Maximum = 2)]
    public required float Bottom { get; init; }

    [DataValue("The height of its upper side.", Minimum = -2, Maximum = 2)]
    public required float Top { get; init; }
}

/// <summary>The colors of everything on the buggy that is not painted. The paint has the color of the driver's car.</summary>
internal sealed record BuggyColors
{
    [DataValue("The bars around the driver, and the bumpers.")]
    public required Color Bars { get; init; }

    [DataValue("The floor and everything below the paint.")]
    public required Color Inside { get; init; }

    [DataValue("The seat.")]
    public required Color Seat { get; init; }

    [DataValue("The steering wheel.")]
    public required Color SteeringWheel { get; init; }

    [DataValue("The engine.")]
    public required Color Engine { get; init; }

    [DataValue("The exhaust pipes and other bright metal.")]
    public required Color Metal { get; init; }

    [DataValue("The stripe over the nose.")]
    public required Color Stripe { get; init; }

    [DataValue("The lamps at the front.")]
    public required Color Headlights { get; init; }

    [DataValue("The lamps at the back.")]
    public required Color TailLights { get; init; }
}

/// <summary>How the wheels look. Their radius comes from the car.</summary>
internal sealed record WheelLook
{
    [DataValue("How wide a wheel is.", Minimum = 0.05, Maximum = 1)]
    public required float Width { get; init; }

    [DataValue("How round a wheel is: the number of sides around it.", Minimum = 6, Maximum = 64)]
    public required int Sides { get; init; }

    [DataValue("How many blocks the tread has around the wheel. They make the rolling visible.", Minimum = 4, Maximum = 48)]
    public required int TreadBlocks { get; init; }

    [DataValue("How high the blocks are.", Minimum = 0, Maximum = 0.2)]
    public required float TreadHeight { get; init; }

    [DataValue("How many spokes a wheel has.", Minimum = 3, Maximum = 12)]
    public required int Spokes { get; init; }

    [DataValue("The color of the tires.")]
    public required Color Tire { get; init; }

    [DataValue("The color of the blocks of the tread.")]
    public required Color Tread { get; init; }

    [DataValue("The color of the rim behind the spokes.")]
    public required Color Rim { get; init; }

    [DataValue("The color of the spokes.")]
    public required Color Spoke { get; init; }
}

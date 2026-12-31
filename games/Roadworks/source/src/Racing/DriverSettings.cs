// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Racing;

/// <summary>How good a computer driver is. It has the same car as the player, so only these values make it faster or slower.</summary>
internal sealed record DriverSettings
{
    [DataValue("The name in the result list.")]
    public required string Name { get; init; }

    [DataValue("The color of the car, as the 'id' of a color in car-colors.json. When the player takes it, the driver gets another one.")]
    public required string Color { get; init; }

    [DataValue(
        "How fast it dares to drive through corners: the push to the side in meters per second and second, on a road with the friction 1. "
            + "More is faster. The tires of the car hold up to about 14.",
        Minimum = 0.5,
        Maximum = 20)]
    public required float Cornering { get; init; }

    [DataValue(
        "How strongly it plans to brake before a corner, in meters per second and second. With more, it brakes later. The car can do "
            + "about 12.",
        Minimum = 0.5,
        Maximum = 20)]
    public required float Braking { get; init; }

    [DataValue("Its highest speed on a straight road, in meters per second.", Minimum = 3, Maximum = 100)]
    public required float TopSpeed { get; init; }

    [DataValue("How far beside the middle of the road it likes to drive, in meters. Below 0, it is on the left.", Minimum = -10, Maximum = 10)]
    public required float Side { get; init; }

    [DataValue(
        "How much its speed changes from lap to lap, as a part of the speed. With 0.02, a lap is up to 2 percent faster or slower.",
        Minimum = 0,
        Maximum = 0.5)]
    public required float Variation { get; init; }

    [DataValue("How many seconds it needs at the start before it drives off.", Minimum = 0, Maximum = 10)]
    public required float StartDelay { get; init; }
}

/// <summary>What all computer drivers do in the same way.</summary>
internal sealed record DriverHabits
{
    [DataValue(
        "How far ahead on the road the place is that it steers toward, in meters, when the car stands still. With less, it follows the "
            + "road more exactly but wobbles.",
        Minimum = 1,
        Maximum = 50)]
    public required float LookAhead { get; init; }

    [DataValue("How many seconds of driving are added to that distance.", Minimum = 0, Maximum = 5)]
    public required float LookAheadSeconds { get; init; }

    [DataValue("How far it turns the steering wheel toward that place. More turns faster.", Minimum = 0.1, Maximum = 20)]
    public required float SteeringStrength { get; init; }

    [DataValue("How far it stays away from the edge of the road, in meters from the middle of the car.", Minimum = 0, Maximum = 10)]
    public required float RoadMargin { get; init; }

    [DataValue("How far beside another car it drives past, in meters from middle to middle.", Minimum = 1, Maximum = 10)]
    public required float SideGap { get; init; }

    [DataValue("How far behind another car it stays when there is no room to pass, in meters from middle to middle.", Minimum = 3, Maximum = 50)]
    public required float FollowGap { get; init; }

    [DataValue("How many seconds before it would reach a slower car it begins to look for a way around.", Minimum = 0.1, Maximum = 20)]
    public required float AvoidSeconds { get; init; }

    [DataValue("How fast it changes from one side of the road to the other, in meters per second.", Minimum = 0.1, Maximum = 20)]
    public required float SideSpeed { get; init; }

    [DataValue("After this many seconds of standing at an obstacle it drives backward.", Minimum = 0.1, Maximum = 20)]
    public required float StuckSeconds { get; init; }

    [DataValue("How many seconds it then drives backward.", Minimum = 0.1, Maximum = 20)]
    public required float BackSeconds { get; init; }

    [DataValue("After this many seconds without getting ahead on the road, its car is put back, as the player can do it.", Minimum = 1, Maximum = 120)]
    public required float GiveUpSeconds { get; init; }

    [DataValue("How fast the cars drive on after the finish, as a part of their speed.", Minimum = 0.1, Maximum = 1)]
    public required float SpeedAfterFinish { get; init; }
}

/// <summary>Lets the computer drivers wait for a player who is behind, and try harder when the player is ahead.</summary>
/// <remarks>It only changes how fast they want to drive. Their cars never get stronger than the player's.</remarks>
internal sealed record CatchUpSettings
{
    [DataValue("Whether it is on.")]
    public required bool IsOn { get; init; }

    [DataValue("At this distance to the player, in meters, it works fully. Closer, it works less.", Minimum = 1, Maximum = 10000)]
    public required float FullDistance { get; init; }

    [DataValue("How much slower the drivers ahead of the player get at most, as a part of their speed.", Minimum = 0, Maximum = 0.5)]
    public required float Slower { get; init; }

    [DataValue("How much faster the drivers behind the player get at most, as a part of their speed.", Minimum = 0, Maximum = 0.5)]
    public required float Faster { get; init; }
}

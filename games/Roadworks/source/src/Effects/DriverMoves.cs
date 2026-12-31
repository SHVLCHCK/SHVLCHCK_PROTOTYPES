// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Effects;

/// <summary>How drivers move with their car. It is only for the eye.</summary>
internal sealed record DriverMoves
{
    [DataValue("How far a driver leans into a corner at most, in degrees.", Minimum = 0, Maximum = 45)]
    public required float LeanDegrees { get; init; }

    [DataValue("The push to the side at which they lean the most, in meters per second in each second.", Minimum = 0.1, Maximum = 100)]
    public required float FullLeanPush { get; init; }

    [DataValue("How long it takes them to lean, in seconds.", Minimum = 0.01, Maximum = 5)]
    public required float SecondsToLean { get; init; }

    [DataValue("How far the steering wheel turns with the arms at most, in degrees. The arms cannot follow much more than 90.", Minimum = 0, Maximum = 120)]
    public required float ArmDegrees { get; init; }

    [DataValue("The speed at which a ponytail flies straight to the back, in meters per second.", Minimum = 1, Maximum = 200)]
    public required float FlyingSpeed { get; init; }

    [DataValue("How often a ponytail swings in one second.", Minimum = 0.1, Maximum = 10)]
    public required float SwingsPerSecond { get; init; }

    [DataValue("How soon it stops swinging. 1 stops it at once.", Minimum = 0.01, Maximum = 1)]
    public required float SwingCalming { get; init; }
}

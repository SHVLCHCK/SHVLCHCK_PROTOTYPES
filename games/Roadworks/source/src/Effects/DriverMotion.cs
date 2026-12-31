// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Cars;

namespace Shvlchck.Games.Roadworks.Effects;

/// <summary>Moves a driver with the car: into the corner, and the ponytail in the wind. The car does not feel it.</summary>
internal sealed class DriverMotion
{
    /// <summary>How far a ponytail hangs down when the car stands still, in radians.</summary>
    private const float Hanging = -1.25f;

    /// <summary>How far it still hangs down at the flying speed, in radians.</summary>
    private const float Flying = -0.2f;

    /// <summary>How far it is pushed aside by a full push, in radians.</summary>
    private const float MostAside = 0.9f;

    /// <summary>How fast and how far it flutters in the wind.</summary>
    private const float FlutterSpeed = 23f;
    private const float FlutterStrength = 0.09f;

    private DriverPose previous = new(0f, 0f, 0f, Hanging);
    private DriverPose current = new(0f, 0f, 0f, Hanging);
    private Vector3 lastVelocity;
    private float push;
    private float tailSpeed;
    private float seconds;

    /// <summary>The pose to draw.</summary>
    /// <param name="blend">How far the drawn moment is between the last two steps.</param>
    public DriverPose GetPose(float blend)
    {
        return DriverPose.Blend(previous, current, blend);
    }

    /// <summary>Follows the car for one step.</summary>
    public void Step(Car car, DriverMoves moves, float stepSeconds)
    {
        previous = current;
        seconds += stepSeconds;
        Vector3 toRight = car.Body.GetDirection(Vector3.UnitX);
        float pushNow = Vector3.Dot(car.Body.Velocity - lastVelocity, toRight) / stepSeconds;
        lastVelocity = car.Body.Velocity;

        // A crash is a huge push for one step. Nobody leans that fast.
        float limited = Math.Clamp(pushNow, -moves.FullLeanPush, moves.FullLeanPush);
        push += (limited - push) * stepSeconds / (moves.SecondsToLean + stepSeconds);
        float share = push / moves.FullLeanPush;

        float wind = Math.Clamp(car.ForwardSpeed / moves.FlyingSpeed, 0f, 1f);
        float flutter = MathF.Sin(seconds * FlutterSpeed) * FlutterStrength * wind;
        float aside = SwingTail(share * MostAside, moves, stepSeconds);
        current = new DriverPose(
            -share * float.DegreesToRadians(moves.LeanDegrees), car.Steering, aside, float.Lerp(Hanging, Flying, wind) + flutter);
    }

    /// <summary>In a corner to the right, the ponytail stays behind on the left. It swings there like a weight on a spring.</summary>
    private float SwingTail(float wanted, DriverMoves moves, float stepSeconds)
    {
        float swing = MathF.Tau * moves.SwingsPerSecond;
        tailSpeed += ((wanted - current.TailAside) * swing * swing * stepSeconds) - (2f * moves.SwingCalming * swing * tailSpeed * stepSeconds);
        return current.TailAside + (tailSpeed * stepSeconds);
    }
}

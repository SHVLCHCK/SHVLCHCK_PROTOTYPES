// 261227_code
// 261227_documentation
using Shvlchck.Cars;
using Shvlchck.Games.Roadworks.Files;

namespace Shvlchck.Games.Roadworks.Playback;

/// <summary>
/// How fast an engine turns and how hard it pulls, for the ear only. The car itself knows a speed and a gear, but no engine that turns.
/// </summary>
/// <param name="settings">How the engine sounds.</param>
/// <param name="gears">The gears of the car.</param>
internal sealed class EngineRevs(EngineSounds settings, CarEngineSettings gears)
{
    /// <summary>From 0 for an engine that stands still to 1 for the top speed of a gear.</summary>
    public float Revs { get; private set; } = settings.IdleRevs;

    /// <summary>How hard the engine pulls, from 0 to 1.</summary>
    public float Load { get; private set; }

    /// <summary>How high the engine sounds.</summary>
    public float Pitch => float.Lerp(settings.LowestPitch, settings.HighestPitch, Revs);

    /// <summary>How loud it is because of how fast it turns, from 0 to 1.</summary>
    public float Loudness => float.Lerp(settings.SlowShare, 1f, Revs);

    /// <summary>Follows a car for one step.</summary>
    /// <param name="car">The car.</param>
    /// <param name="controls">What its driver does.</param>
    /// <param name="isWaiting">Whether the car has to wait for the start. The driver can already play with the throttle.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(Car car, in CarControls controls, bool isWaiting, float seconds)
    {
        // Backward, the brake is the throttle.
        bool isBackward = car.Gear == 0;
        float throttle = isBackward ? controls.Brake : controls.Throttle;
        float topSpeed = isBackward ? gears.Reverse.TopSpeed : gears.Gears[car.Gear - 1].TopSpeed;
        bool isFree = isWaiting || car.WheelsOnGround == 0;

        // At the start the wheels are still slow, and the engine turns faster than they do.
        float fromWheels = isFree ? 0f : MathF.Abs(car.ForwardSpeed) / topSpeed;
        float fromThrottle = float.Lerp(settings.IdleRevs, isFree ? settings.FreeRevs : settings.LaunchRevs, throttle);
        float wantedRevs = Math.Clamp(MathF.Max(fromWheels, fromThrottle), 0f, 1f);
        Revs += (wantedRevs - Revs) * GetShare(settings.SecondsToTurn, seconds);

        // While a gear changes, the engine does not pull for a moment, and that is what makes it sound like a new gear.
        float wantedLoad = isFree || car.IsPulling ? throttle : 0f;
        Load += (wantedLoad - Load) * GetShare(settings.SecondsToPull, seconds);
    }

    /// <summary>The part of the way that a value goes in one step.</summary>
    private static float GetShare(float secondsNeeded, float seconds)
    {
        return seconds / (secondsNeeded + seconds);
    }
}

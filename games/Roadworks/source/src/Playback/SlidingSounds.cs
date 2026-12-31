// 261227_code
// 261227_documentation
using Shvlchck.Audio;
using Shvlchck.Cars;
using Shvlchck.Games.Roadworks.Effects;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Physics;

namespace Shvlchck.Games.Roadworks.Playback;

/// <summary>The tires of the player's car: a squeal when they slide on a hard road, and a rustle on loose ground.</summary>
internal sealed class SlidingSounds(TireSounds settings, SurfaceFinder surfaces, SoundMixer mixer, Func<SoundEntry, Sound> load)
{
    /// <summary>In most slides only the front or only the rear wheels slide. That is already as loud as it gets.</summary>
    private const float SlidingWheels = 2f;

    public ChangingSound Sliding { get; } = new(load(settings.Sliding), mixer, settings.FadeSeconds);

    public ChangingSound Loose { get; } = new(load(settings.Loose), mixer, settings.FadeSeconds);

    /// <summary>Follows the wheels for one step.</summary>
    /// <param name="car">The player's car.</param>
    /// <param name="loudness">How loud everything is, from 0 to 1.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(Car car, float loudness, float seconds)
    {
        float speed = car.Body.Velocity.Length();
        float speedShare = GetShare(speed, settings.SlowestSpeed, settings.FullSpeed);
        float sliding = 0f;
        float loose = 0f;

        for (int index = 0; index < car.Wheels.Count; index++)
        {
            Wheel wheel = car.Wheels[index];

            if (wheel.Ground is not SurfaceMaterial ground)
            {
                continue;
            }

            float slipShare = GetShare(wheel.Slip, settings.SmallestSlip, settings.FullSlip);

            if (surfaces.IsLoose(ground))
            {
                loose += float.Lerp(settings.RollingShare, 1f, slipShare) / car.Wheels.Count;
            }
            else
            {
                sliding += slipShare / SlidingWheels;
            }
        }

        float pitch = float.Lerp(settings.LowestPitch, settings.HighestPitch, speedShare);
        float volume = speedShare * loudness;
        Sliding.Step(settings.Sliding.Volume * MathF.Min(sliding, 1f) * volume, pitch, pan: 0f, seconds);
        Loose.Step(settings.Loose.Volume * loose * volume, pitch, pan: 0f, seconds);
    }

    public void Stop()
    {
        Sliding.Stop();
        Loose.Stop();
    }

    private static float GetShare(float value, float lowest, float highest)
    {
        return Math.Clamp((value - lowest) / (highest - lowest), 0f, 1f);
    }
}

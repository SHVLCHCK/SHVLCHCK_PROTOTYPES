// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Audio;
using Shvlchck.Cars;
using Shvlchck.Games.Roadworks.Files;

namespace Shvlchck.Games.Roadworks.Playback;

/// <summary>Plays a sound when the player's car hits something hard enough.</summary>
internal sealed class HitSounds(HitSettings settings, SoundMixer mixer, Func<SoundEntry, Sound> load)
{
    private readonly KindOfHit[] kinds =
    [
        new(HitKind.OtherBody, settings.Car, load(settings.Car)),
        new(HitKind.Wall, settings.Wall, load(settings.Wall)),
        new(HitKind.Ground, settings.Ground, load(settings.Ground)),
    ];

    /// <summary>Plays the hits of one step.</summary>
    /// <param name="hits">What the car hit in the step.</param>
    /// <param name="right">The direction that is right on the screen.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(HardestHits hits, Vector3 right, float seconds)
    {
        foreach (KindOfHit kind in kinds)
        {
            kind.SecondsToWait -= seconds;
            Hit hit = hits.Get(kind.Kind);

            if (kind.SecondsToWait <= 0f && hit.Strength >= settings.WeakestHit && hit.Strength > 0f)
            {
                Play(kind, hit, right);
                kind.SecondsToWait = settings.SecondsBetween;
            }
        }
    }

    private void Play(KindOfHit kind, in Hit hit, Vector3 right)
    {
        float share = Math.Min((hit.Strength - settings.WeakestHit) / (settings.StrongestHit - settings.WeakestHit), 1f);
        float volume = kind.Entry.Volume * float.Lerp(settings.QuietestShare, 1f, share);
        float pitch = float.Lerp(settings.WeakestPitch, settings.StrongestPitch, share);

        // A wall on the right pushes to the left.
        float pan = Math.Clamp(-Vector3.Dot(hit.Push, right) * settings.SideWidth, -1f, 1f);
        mixer.PlayEffect(kind.Sound, volume, pan, pitch);
    }

    /// <summary>One thing that can be hit, with its sound.</summary>
    private sealed class KindOfHit(HitKind kind, SoundEntry entry, Sound sound)
    {
        public HitKind Kind { get; } = kind;

        public SoundEntry Entry { get; } = entry;

        public Sound Sound { get; } = sound;

        /// <summary>How long this kind stays silent. A car that scrapes along a wall would sound like a machine.</summary>
        public float SecondsToWait { get; set; }
    }
}

// 261227_code
// 261227_documentation
using Shvlchck.Audio;

namespace Shvlchck.Games.Roadworks.Playback;

/// <summary>A sound that goes on and changes. While it is silent, it uses no voice of the mixer.</summary>
/// <param name="sound">The sound, which repeats.</param>
/// <param name="mixer">What plays it.</param>
/// <param name="fadeSeconds">How long it takes from silent to the full volume or back.</param>
internal sealed class ChangingSound(Sound sound, SoundMixer mixer, float fadeSeconds)
{
    private SoundLoop? loop;

    public bool IsPlaying => loop is not null;

    /// <summary>How loud it is now.</summary>
    public float Volume { get; private set; }

    /// <summary>How high it is now, or was when it was last heard.</summary>
    public float Pitch { get; private set; } = 1f;

    /// <summary>Changes the sound for one step.</summary>
    /// <param name="wantedVolume">How loud it should be. It gets there bit by bit, so that it neither clicks nor stutters.</param>
    /// <param name="pitch">How high it is. While it fades out, it keeps its last one.</param>
    /// <param name="pan">Where it is, from -1 for the left to 1 for the right.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(float wantedVolume, float pitch, float pan, float seconds)
    {
        float largestChange = fadeSeconds == 0f ? 1f : seconds / fadeSeconds;
        Volume += Math.Clamp(wantedVolume - Volume, -largestChange, largestChange);

        if (wantedVolume > 0f)
        {
            Pitch = Math.Clamp(pitch, SoundMixer.LowestPitch, SoundMixer.HighestPitch);
        }

        if (Volume == 0f)
        {
            Stop();
            return;
        }

        loop ??= mixer.PlayLoop(sound, Volume, pan, Pitch);
        loop.Volume = Volume;
        loop.Pan = pan;
        loop.Pitch = Pitch;
    }

    /// <summary>Stops it at once, such as when a menu opens. The next step begins from silence.</summary>
    public void Stop()
    {
        loop?.Stop();
        loop = null;
        Volume = 0f;
    }
}

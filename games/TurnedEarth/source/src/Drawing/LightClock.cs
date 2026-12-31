// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Knows how the light changes over time: the flames, the flash of a burst, and the other light after a victory.</summary>
/// <remarks>It only follows the battle and never changes it, so a recorded battle stays the same.</remarks>
internal sealed class LightClock
{
    private float wonSeconds;
    private float secondsSinceFlash = float.PositiveInfinity;

    /// <summary>
    /// True for whoever wants a calm picture: no flame flickers, and nothing flashes. The light after a victory still comes, because it
    /// is slow.
    /// </summary>
    public bool IsCalm { get; set; }

    /// <summary>For how long the flames have been burning.</summary>
    public double Seconds { get; private set; }

    /// <summary>How far the light has changed since the villagers won, from 0 to 1.</summary>
    public float WonShare { get; private set; }

    /// <summary>How strong the flash still is, from 0 to 1.</summary>
    public float FlashShare { get; private set; }

    /// <summary>Begins with the light of a new battle. A flash still fades, because ending it early would let the next one begin too soon.</summary>
    public void BeginBattle()
    {
        wonSeconds = 0f;
        WonShare = 0f;
    }

    /// <summary>Plays one step.</summary>
    /// <param name="lighting">How long everything takes.</param>
    /// <param name="hasWon">Whether the villagers have won and the picture has shown it.</param>
    /// <param name="done">The commands of this step.</param>
    /// <param name="seconds">The length of the step.</param>
    public void Step(LightingFile lighting, bool hasWon, IReadOnlyList<DoneCommand> done, float seconds)
    {
        Seconds += seconds;
        secondsSinceFlash += seconds;

        if (hasWon)
        {
            wonSeconds += seconds;
        }

        // It begins and ends gently.
        float way = Math.Min(1f, wonSeconds / lighting.SecondsToWonLight);
        WonShare = way * way * (3f - (2f * way));

        if (IsBurst(done) && secondsSinceFlash >= LightingFile.FewestSecondsBetweenFlashes)
        {
            secondsSinceFlash = 0f;
        }

        FlashShare = IsCalm ? 0f : Math.Max(0f, 1f - (secondsSinceFlash / lighting.BurstFlash.Seconds));
    }

    private static bool IsBurst(IReadOnlyList<DoneCommand> done)
    {
        for (int index = 0; index < done.Count; index++)
        {
            if (done[index] is { Actor: not null, Deed.Announced.Deed: AnnouncedDeed.Burst })
            {
                return true;
            }
        }

        return false;
    }
}

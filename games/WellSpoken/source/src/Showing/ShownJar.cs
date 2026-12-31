// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.WellSpoken.Showing;

/// <summary>What happens to a jar in the picture: its wax comes off, it shines while it speaks, and it falls into two halves.</summary>
internal sealed class ShownJar
{
    private readonly JarsFile file;
    private int stepsOfHalvesLeft;

    public ShownJar(JarsFile file, int stepsPerSecond, bool isOpen)
    {
        this.file = file;
        WaxAway = new BlendedValue(file.Opening.SecondsBehind, stepsPerSecond);
        Glow = new BlendedValue(file.VoiceLight.SecondsBehind, stepsPerSecond);
        Apart = new BlendedValue(file.Breaking.SecondsBehind, stepsPerSecond);
        stepsOfHalvesLeft = (int)(file.Breaking.SecondsOfHalves * stepsPerSecond);
        IsOpen = isOpen;
        WaxAway.JumpTo(isOpen ? 1f : 0f);
    }

    /// <summary>Where the wax is, from 0 for on the jar to 1 for gone.</summary>
    public BlendedValue WaxAway { get; }

    /// <summary>How bright the opening is, from 0 for dark to 1. It follows the voice.</summary>
    public BlendedValue Glow { get; }

    /// <summary>How far the halves are apart, from 0 to 1.</summary>
    public BlendedValue Apart { get; }

    /// <summary>How far the player has pulled the wax to somewhere else, in pixels.</summary>
    public Vector2 WaxShift { get; private set; }

    public bool IsOpen { get; private set; }

    public bool IsBroken { get; private set; }

    /// <summary>True as long as the halves lie there.</summary>
    public bool AreHalvesThere => IsBroken && stepsOfHalvesLeft > 0;

    /// <summary>Whether it is open and whole, so that it has something to say.</summary>
    public bool CanSpeak => IsOpen && !IsBroken;

    /// <summary>Follows the story for one step.</summary>
    /// <param name="isOpen">Whether it is open now.</param>
    /// <param name="isLeaving">Whether it goes away. An open jar has said everything then, and breaks.</param>
    /// <param name="mouthOpenness">How loud it speaks, from 0 to 1.</param>
    /// <param name="wax">What the player does with its wax.</param>
    /// <param name="isAtOnce">True to be there at once.</param>
    /// <returns>What happened to it just now.</returns>
    public JarEvent Step(bool isOpen, bool isLeaving, float mouthOpenness, in WaxMovement wax, bool isAtOnce)
    {
        JarEvent happened = JarEvent.None;

        if (isLeaving && CanSpeak)
        {
            IsBroken = true;
            happened = JarEvent.Broke;
        }
        else if (!isLeaving && isOpen != IsOpen)
        {
            IsOpen = isOpen;
            happened = isOpen ? JarEvent.Opened : JarEvent.Closed;
        }

        // The wax flies on from where the player let go of it.
        WaxShift = IsOpen ? WaxShift : wax.Shift + new Vector2(0f, wax.Loose * file.Opening.Lift);
        WaxAway.MoveTo(IsOpen ? 1f : 0f, isAtOnce);
        Glow.MoveTo(CanSpeak ? float.Lerp(file.VoiceLight.Silent, 1f, mouthOpenness) : 0f, isAtOnce);
        Apart.MoveTo(IsBroken ? 1f : 0f, isAtOnce);
        stepsOfHalvesLeft -= AreHalvesThere ? 1 : 0;
        return happened;
    }
}

/// <summary>What the player does with the wax of a jar.</summary>
/// <param name="Jar">The jar, or null when none is being opened.</param>
/// <param name="Loose">How loose the wax is, from 0 to 1.</param>
/// <param name="Shift">How far it is pulled to somewhere else, in pixels, with Y up.</param>
internal readonly record struct WaxMovement(string? Jar, float Loose = 0f, Vector2 Shift = default);

/// <summary>What can happen to a jar.</summary>
internal enum JarEvent
{
    None,
    Opened,
    Closed,
    Broke,
}

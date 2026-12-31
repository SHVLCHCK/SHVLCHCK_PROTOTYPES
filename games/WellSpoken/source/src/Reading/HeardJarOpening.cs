// 261228_code
// 261228_documentation
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Games.WellSpoken.Playback;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Reading;

/// <summary>Lets the player open a jar in the middle of a scene. The wax creaks while it gets loose.</summary>
/// <param name="opening">What the player does with the wax.</param>
/// <param name="cues">The names of the sounds.</param>
/// <param name="speaker">Plays them.</param>
/// <param name="place">Where the jar stands, for the echo.</param>
/// <param name="stepsPerSecond">How often <see cref="Step"/> is called.</param>
internal sealed class HeardJarOpening(JarOpening opening, SoundCues cues, LineSpeaker speaker, string? place, int stepsPerSecond) : ISceneTask
{
    private const float SecondsBetweenCreaks = 0.3f;

    /// <summary>For how many steps no more wax is heard.</summary>
    private int stepsUntilWaxIsHeard;
    private float waxLoose;

    public JarOpening Opening => opening;

    public bool Step(in SceneInput input, bool isReadingBySelf)
    {
        bool isOpen = opening.Step(input, isReadingBySelf);
        HearWax();

        if (isOpen)
        {
            speaker.PlaySound(cues.WaxOff, place);
        }

        return isOpen;
    }

    private void HearWax()
    {
        stepsUntilWaxIsHeard = Math.Max(0, stepsUntilWaxIsHeard - 1);

        if (opening.Movement.Loose > waxLoose && stepsUntilWaxIsHeard == 0)
        {
            speaker.PlaySound(cues.WaxLoose, place);
            stepsUntilWaxIsHeard = (int)MathF.Round(SecondsBetweenCreaks * stepsPerSecond);
        }

        waxLoose = opening.Movement.Loose;
    }
}

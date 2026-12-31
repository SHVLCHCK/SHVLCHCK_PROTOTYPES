// 261230_code
// 261228_documentation
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Games.WellSpoken.Reading;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Playback;

/// <summary>Does what the directions of the story mean beside the picture: sounds, tunes, and jars that the player opens by hand.</summary>
internal sealed class SceneDirections(GameFiles files, LineSpeaker speaker, int stepsPerSecond) : IDirectionHandler
{
    /// <summary>Whether somebody came in already, so that steps are heard only once at a time.</summary>
    private bool hasStepped;

    /// <summary>The tunes that scenes asked for, which the music has not played yet.</summary>
    public Queue<string> Tunes { get; } = new();

    /// <summary>Call this before each step of the reader.</summary>
    public void BeginStep()
    {
        hasStepped = false;
    }

    public void Handle(StageDirection direction, Stage stage)
    {
        if (direction.PlaySound is string sound)
        {
            speaker.PlaySound(sound, stage.Place);
        }

        if (direction is WellSpokenDirection { PlayStinger: string tune })
        {
            Tunes.Enqueue(tune);
        }

        if (direction.Enter is string enters)
        {
            HearArrival(enters, stage.Place);
        }
    }

    /// <summary>Lets the player open a jar, unless it opens by itself. A jar that is not there cannot be opened by hand.</summary>
    public ISceneTask? CreateTask(StageDirection direction, Stage stage)
    {
        return direction is WellSpokenDirection { Open: string name }
            && files.Cast.People[name].Jar!.OpensByItself != true
            && stage.TryFind(name, out StagePerson jar)
                ? new HeardJarOpening(
                    new JarOpening(files, name, files.Stage.FindPlace(jar), stepsPerSecond), files.Sounds.Cues, speaker, stage.Place, stepsPerSecond)
                : null;
    }

    private void HearArrival(string name, string? place)
    {
        if (files.Cast.People[name].Jar is not null)
        {
            speaker.PlaySound(files.Sounds.Cues.JarArrives, place);
        }
        else if (!hasStepped && place is not null && files.Places.Places[place].Steps is string steps)
        {
            hasStepped = true;
            speaker.PlaySound(steps, place);
        }
    }
}

// 261228_code
// 261228_documentation
using Shvlchck.Figures;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Graphics;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Showing;

/// <summary>
/// Turns the stage of the story into movement. The people are a <see cref="FigureGroup"/>, and this adds the jars and the place around
/// them. It only follows the story and never changes it.
/// </summary>
internal sealed class StageShow
{
    /// <summary>People look at the opening of a jar, which is at this part of its height.</summary>
    private const float JarLookPart = 0.9f;

    /// <summary>Jars are in front of everybody. The depth of a person in <c>cast.json</c> is at most 100.</summary>
    private const int JarDepth = 1000;

    private readonly GameFiles files;
    private readonly int stepsPerSecond;
    private readonly FigureGroup group;

    /// <summary>The jars that can be seen, by their names.</summary>
    private readonly SortedList<string, ShownJar> jars = new(StringComparer.Ordinal);
    private FigurePlace[] people = new FigurePlace[8];

    public StageShow(GameFiles files, int stepsPerSecond)
    {
        this.files = files;
        this.stepsPerSecond = stepsPerSecond;
        PlaceBrightness = new BlendedValue(files.Stage.SecondsOfPlaceChange, stepsPerSecond);
        Scenery = new PlaceShow(files, stepsPerSecond);
        FigureStage stage = new()
        {
            Width = files.Stage.DesignWidth,
            UnitsPerPixel = files.Stage.UnitsPerPixel,
            BrightnessOfListeners = files.Stage.BrightnessOfListeners,
        };
        Dictionary<string, FigureMember> members = files.Cast.People.Keys.ToDictionary(name => name, CreateMember, StringComparer.Ordinal);
        group = new FigureGroup(members, files.Faces, files.Movement, stage, stepsPerSecond);
    }

    /// <summary>Everybody who can be seen, from the back to the front. Jars are in front.</summary>
    public IReadOnlyList<ShownFigure> Figures => group.Figures;

    /// <summary>The name of the place in the story, or null before the first one. What happened can let it look like another one.</summary>
    public string? Place { get; private set; }

    /// <summary>How the place looks.</summary>
    public PlaceShow Scenery { get; }

    /// <summary>How bright the picture is, from 0 for black to 1. A new place begins dark.</summary>
    public BlendedValue PlaceBrightness { get; }

    /// <summary>Whether the player wants calm movements: nobody sways, bobs or swings.</summary>
    public bool IsCalm
    {
        get => group.IsCalm;
        set => group.IsCalm = value;
    }

    /// <summary>Follows the stage for one step.</summary>
    /// <param name="stage">The stage.</param>
    /// <param name="speech">Who speaks, and how.</param>
    /// <param name="wax">What the player does with the wax of a jar.</param>
    /// <param name="facts">What happened in the story, on which the look of some places depends.</param>
    public void Step(Stage stage, in FigureSpeech speech, in WaxMovement wax = default, IReadOnlySet<string>? facts = null)
    {
        ReadOnlySpan<FigurePlace> there = ListPeople(stage);

        if (GoToPlace(stage.Place, facts, isAtOnce: false))
        {
            PlaceBrightness.JumpTo(0f);

            // Whoever did not come along is not seen walking away through another place.
            group.RemoveAbsent(there);
            RemoveJarsThatAreGone();
        }

        PlaceBrightness.StepTo(1f);
        AddNewJars(stage);
        MoveJars(stage, speech, wax, isAtOnce: false);
        group.Step(there, speech);
        RemoveJarsThatAreGone();
        Scenery.Step(FindSpeakerSide(speech.Speaker), HasOpenJar(), IsCalm, isAtOnce: false);
    }

    /// <summary>Shows the stage at once, with everybody in their place, because the story jumped there.</summary>
    /// <param name="stage">The stage.</param>
    /// <param name="speech">Who speaks, and how.</param>
    /// <param name="facts">What happened in the story, on which the look of some places depends.</param>
    public void Jump(Stage stage, in FigureSpeech speech, IReadOnlySet<string>? facts = null)
    {
        Place = null;
        GoToPlace(stage.Place, facts, isAtOnce: true);
        PlaceBrightness.JumpTo(1f);
        jars.Clear();
        AddNewJars(stage);
        MoveJars(stage, speech, default, isAtOnce: true);
        group.Jump(ListPeople(stage), speech);
        Scenery.Step(FindSpeakerSide(speech.Speaker), HasOpenJar(), IsCalm, isAtOnce: true);
    }

    /// <summary>Finds somebody who can be seen, also on their way out.</summary>
    public ShownFigure? Find(string? name)
    {
        return group.Find(name);
    }

    /// <summary>Finds a jar that can be seen, also when it is broken.</summary>
    public ShownJar? FindJar(string name)
    {
        return jars.GetValueOrDefault(name);
    }

    /// <summary>Finds where to draw somebody, in pixels from the middle of the stage.</summary>
    public float FindPixel(ShownFigure figure, float viewWidth, float blend)
    {
        return group.FindPixel(figure, viewWidth, blend);
    }

    private FigureMember CreateMember(string name)
    {
        return files.Cast.People[name].Person is PersonOnStage person
            ? new FigureMember { Figure = files.Figures[name], Room = person.Room, Depth = person.Depth }
            : new FigureMember { Depth = JarDepth, EyesY = files.Scenery.Jars[name].OpeningY * JarLookPart };
    }

    private ReadOnlySpan<FigurePlace> ListPeople(Stage stage)
    {
        if (stage.People.Length > people.Length)
        {
            people = new FigurePlace[stage.People.Length];
        }

        for (int index = 0; index < stage.People.Length; index++)
        {
            StagePerson person = stage.People[index];
            people[index] = new FigurePlace(
                person.Name, files.Stage.FindPlace(person), stage.FindLook(person.Name), stage.FindFeeling(person.Name));
        }

        return people.AsSpan(0, stage.People.Length);
    }

    /// <summary>Goes to the place of the stage.</summary>
    /// <returns>True when the picture changes, so that it has to get dark for a moment.</returns>
    private bool GoToPlace(string? place, IReadOnlySet<string>? facts, bool isAtOnce)
    {
        if (place == Place || place is null)
        {
            return false;
        }

        Place = place;
        return Scenery.GoTo(files.Places.FindShown(place, facts), isAtOnce);
    }

    private void AddNewJars(Stage stage)
    {
        foreach (StagePerson person in stage.People)
        {
            if (files.Cast.People[person.Name].Jar is not null && !jars.ContainsKey(person.Name))
            {
                jars.Add(person.Name, new ShownJar(files.Jars, stepsPerSecond, WellSpokenDirection.IsOpen(stage, person.Name)));
            }
        }
    }

    private void RemoveJarsThatAreGone()
    {
        for (int index = jars.Count - 1; index >= 0; index--)
        {
            if (Find(jars.GetKeyAtIndex(index)) is null)
            {
                jars.RemoveAt(index);
            }
        }
    }

    private void MoveJars(Stage stage, in FigureSpeech speech, in WaxMovement wax, bool isAtOnce)
    {
        for (int index = 0; index < jars.Count; index++)
        {
            string name = jars.GetKeyAtIndex(index);
            MoveJar(name, jars.GetValueAtIndex(index), stage, speech.Speaker == name ? speech.MouthOpenness : 0f, wax, isAtOnce);
        }
    }

    /// <summary>Opens, closes and breaks a jar, and lets crumbs and pieces fly from it.</summary>
    private void MoveJar(string name, ShownJar jar, Stage stage, float mouthOpenness, in WaxMovement wax, bool isAtOnce)
    {
        bool isThere = stage.TryFind(name, out StagePerson person);
        WaxMovement own = wax.Jar == name ? wax : default;
        JarEvent happened = jar.Step(WellSpokenDirection.IsOpen(stage, name), !isThere, mouthOpenness, own, isAtOnce);
        ShownFigure? figure = Find(name);

        // The halves of a broken jar lie there for a moment.
        if (figure is not null)
        {
            figure.IsHeld = jar.AreHalvesThere;
        }

        if (isAtOnce || happened is JarEvent.None or JarEvent.Closed)
        {
            return;
        }

        PaintedJar painted = files.Scenery.Jars[name];
        float middle = figure?.Spot.Value ?? files.Stage.FindPlace(person);
        float left = ((middle - (files.Stage.DesignWidth / 2f)) / files.Stage.UnitsPerPixel) - (painted.Width / 4f);

        if (happened == JarEvent.Opened)
        {
            Scenery.AddBurst(files.Jars.Opening.Crumbs, new AirArea { Left = left, Bottom = painted.OpeningY, Width = painted.Width / 2f, Height = 8f });
        }
        else
        {
            JarBreaking breaking = files.Jars.Breaking;
            Scenery.AddBurst(breaking.Pieces, new AirArea { Left = left, Bottom = painted.OpeningY / 2f, Width = painted.Width / 2f, Height = painted.OpeningY / 2f });
            Scenery.Shake(breaking.Shake, breaking.SecondsOfShake);
        }
    }

    /// <summary>Says where the speaker stands, from -1 for left to 1 for right. The view goes a little that way.</summary>
    private float FindSpeakerSide(string? speaker)
    {
        float half = files.Stage.DesignWidth / 2f;
        return Find(speaker) is ShownFigure figure ? Math.Clamp((figure.Spot.Value - half) / half, -1f, 1f) : 0f;
    }

    private bool HasOpenJar()
    {
        for (int index = 0; index < jars.Count; index++)
        {
            if (jars.GetValueAtIndex(index).CanSpeak)
            {
                return true;
            }
        }

        return false;
    }
}

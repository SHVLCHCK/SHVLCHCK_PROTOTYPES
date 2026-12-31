// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Dragging;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Games.WellSpoken.Showing;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Reading;

/// <summary>
/// Lets the player open a jar: they pull the wax off with the mouse, click on it and beside it, hold the button for reading, or press it twice.
/// Nobody can fail, and while the story goes on by itself the jar opens by itself too.
/// </summary>
/// <remarks>The wax is the only thing that can be carried, and everything beside the jar is the only place for it.</remarks>
internal sealed class JarOpening : IDragGame<JarOpening.Wax, JarOpening.Beside>
{
    private readonly JarOpeningStyle style;
    private readonly StageView view;
    private readonly DragAndDrop<Wax, Beside> dragging;
    private readonly int stepsPerSecond;
    private readonly Vector2 waxMiddle;
    private readonly Vector2 waxReach;
    private int stepsBySelf;
    private bool hasBegun;

    /// <param name="files">The files of the game.</param>
    /// <param name="jar">The jar, by its name in <c>cast.json</c>.</param>
    /// <param name="place">Where it stands, in the unit of <c>stage.json</c>.</param>
    /// <param name="stepsPerSecond">How often <see cref="Step"/> is called.</param>
    public JarOpening(GameFiles files, string jar, float place, int stepsPerSecond)
    {
        Jar = jar;
        style = files.Jars.Opening;
        view = new StageView(files.Stage);
        this.stepsPerSecond = stepsPerSecond;
        dragging = new DragAndDrop<Wax, Beside>(style.Dragging);
        PaintedJar painted = files.Scenery.Jars[jar];
        waxMiddle = new Vector2(files.Stage.ToPixel(place), (painted.OpeningY + painted.Height) / 2f);
        waxReach = new Vector2(painted.Width / 2f, (painted.Height - painted.OpeningY) / 2f) + new Vector2(style.Nearness);
    }

    /// <summary>The wax, of which there is only one.</summary>
    public enum Wax
    {
        /// <summary>The wax on the jar.</summary>
        OnJar,
    }

    /// <summary>Where the wax can go.</summary>
    public enum Beside
    {
        /// <summary>Anywhere but on the jar.</summary>
        Jar,
    }

    /// <summary>The name of the jar.</summary>
    public string Jar { get; }

    /// <summary>How loose the wax is, from 0 to 1.</summary>
    public float Loose { get; private set; }

    /// <summary>Whether the mouse is on the wax or carries it.</summary>
    public bool IsPointed => dragging.Pointed is not null || dragging.Carried is not null;

    /// <summary>What the picture shows of it.</summary>
    public WaxMovement Movement { get; private set; }

    IReadOnlyList<Wax> IDragGame<Wax, Beside>.Things { get; } = [Wax.OnJar];

    IReadOnlyList<Beside> IDragGame<Wax, Beside>.Places { get; } = [Beside.Jar];

    /// <summary>Follows the player for one step.</summary>
    /// <returns>True when the jar is open.</returns>
    public bool Step(in SceneInput input, bool isReadingBySelf)
    {
        DragResult<Wax, Beside> result = dragging.Step(CreateDragInput(input), this);

        // Whoever clicks on the wax twice wants to open it as well.
        bool isPulledOff = result.End is DragEnd.Dropped or DragEnd.TakenBack;
        bool isClickBeside = input.Words.IsClickPressed && dragging.Carried is null && result.End == DragEnd.None;
        bool isPressed = input.Words.IsGoOnPressed || isClickBeside;
        bool isPressedAgain = isPressed && hasBegun;
        hasBegun |= isPressed;
        stepsBySelf = isReadingBySelf ? stepsBySelf + 1 : 0;

        if (hasBegun && (isPressed || input.IsGoOnDown))
        {
            Loose = MathF.Min(1f, Loose + (1f / (style.SecondsToHold * stepsPerSecond)));
        }

        // The wax comes up a little under the mouse, and more when it was taken, so everybody sees that it can be taken.
        float least = dragging.Carried is not null ? 0.5f : IsPointed ? 0.2f : 0f;
        Movement = new WaxMovement(Jar, MathF.Max(Loose, least), FindShift(input));
        return isPulledOff || isPressedAgain || Loose >= 1f || stepsBySelf > style.SecondsBySelf * stepsPerSecond;
    }

    Wax? IDragGame<Wax, Beside>.FindThing(Vector2 mouse, ScreenSize screen)
    {
        return IsOnWax(mouse, screen) ? Wax.OnJar : null;
    }

    Beside? IDragGame<Wax, Beside>.FindPlace(Vector2 mouse, ScreenSize screen)
    {
        return IsOnWax(mouse, screen) ? null : Beside.Jar;
    }

    bool IDragGame<Wax, Beside>.CanDrop(Wax thing, Beside place)
    {
        return true;
    }

    private static DragInput CreateDragInput(in SceneInput input)
    {
        bool hasScreen = input.Words.ScreenSize is { Width: > 0, Height: > 0 };
        return new DragInput
        {
            MousePosition = hasScreen ? input.Words.Pointer : null,
            HasMouseMoved = input.Words.HasMouseMoved,
            ScreenSize = input.Words.ScreenSize,
            IsGrabPressed = input.Words.IsClickPressed,
            IsGrabReleased = !input.IsClickDown,
        };
    }

    private bool IsOnWax(Vector2 mouse, ScreenSize screen)
    {
        Vector2 way = Vector2.Abs(view.FindPixel(mouse, screen) - waxMiddle);
        return way.X <= waxReach.X && way.Y <= waxReach.Y;
    }

    private Vector2 FindShift(in SceneInput input)
    {
        return dragging.FollowsMouse && input.Words.Pointer is Vector2 mouse
            ? view.FindPixel(mouse, input.Words.ScreenSize) - view.FindPixel(dragging.GrabbedAt, input.Words.ScreenSize)
            : Vector2.Zero;
    }
}

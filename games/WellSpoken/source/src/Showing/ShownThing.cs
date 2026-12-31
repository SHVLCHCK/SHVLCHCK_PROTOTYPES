// 261228_code
// 261228_documentation
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.WellSpoken.Showing;

/// <summary>A thing at a place. It appears and fades softly, and glides when it is somewhere else in the next place.</summary>
internal sealed class ShownThing
{
    private const float AlmostAway = 0.01f;

    /// <param name="use">What the place says about it.</param>
    /// <param name="painted">Its pictures.</param>
    /// <param name="stage">How fast things change.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <param name="isThere">True when it is there from the start, and false to let it appear.</param>
    public ShownThing(ThingOnPlace use, PaintedThing painted, StageFile stage, int stepsPerSecond, bool isThere)
    {
        Use = use;
        Painted = painted;
        Presence = new BlendedValue(stage.SecondsOfThingChange, stepsPerSecond);
        X = new BlendedValue(stage.SecondsOfThingChange, stepsPerSecond);
        Y = new BlendedValue(stage.SecondsOfThingChange, stepsPerSecond);
        Presence.JumpTo(isThere ? 1f : 0f);
        X.JumpTo(use.X ?? painted.X);
        Y.JumpTo(use.Y ?? painted.Y);
    }

    public string Name => Use.Thing;

    public ThingOnPlace Use { get; set; }

    public PaintedThing Painted { get; }

    /// <summary>How much of it can be seen, from 0 to 1.</summary>
    public BlendedValue Presence { get; }

    /// <summary>Where its middle is on its layer.</summary>
    public BlendedValue X { get; }

    /// <summary>Where its lower edge is on its layer.</summary>
    public BlendedValue Y { get; }

    public bool IsLeaving { get; set; }

    public bool IsAway => IsLeaving && Presence.Value < AlmostAway;

    public void Step()
    {
        Presence.StepTo(IsLeaving ? 0f : 1f);
        X.StepTo(Use.X ?? Painted.X);
        Y.StepTo(Use.Y ?? Painted.Y);
    }
}

// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.Dragging;
using Shvlchck.Particles;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>The contents of <c>jars.json</c>: how a jar is opened, how it shines while it speaks, and how it breaks.</summary>
internal sealed record JarsFile
{
    public const string FileName = "jars.json";

    public static DataFormat<JarsFile> Format { get; } = new(
        "jars", version: 1, "How a jar is opened, how it shines while it speaks, and how it breaks.", WellSpokenJson.Default.JarsFile);

    [DataValue("How the player opens a jar.")]
    public required JarOpeningStyle Opening { get; init; }

    [DataValue("How it shines while it speaks.")]
    public required JarVoiceLight VoiceLight { get; init; }

    [DataValue("How it breaks.")]
    public required JarBreaking Breaking { get; init; }
}

/// <summary>How the player opens a jar. Nobody can fail.</summary>
internal sealed record JarOpeningStyle
{
    [DataValue("How the wax is carried with the mouse.")]
    public required DragSettings Dragging { get; init; }

    [DataValue("How far around the wax the mouse can still take it, in pixels of the picture.", Minimum = 0, Maximum = 200)]
    public required float Nearness { get; init; }

    [DataValue("How long the button has to be held, in seconds. Pressing it twice opens the jar too.", Minimum = 0.05, Maximum = 5)]
    public required float SecondsToHold { get; init; }

    [DataValue("After how many seconds a jar opens while the story goes on by itself.", Minimum = 0, Maximum = 60)]
    public required float SecondsBySelf { get; init; }

    [DataValue("How far the wax comes up while the button is held, in pixels of the picture.", Minimum = 0, Maximum = 100)]
    public required float Lift { get; init; }

    [DataValue("How far the wax is behind when it goes away or on, in seconds.", Minimum = 0.01, Maximum = 5)]
    public required float SecondsBehind { get; init; }

    [DataValue("The crumbs that fly when the wax comes off.")]
    public required ParticleBurst Crumbs { get; init; }

    [DataValue("The words that say how it works. In place of {closing} comes what is pulled off that jar, from cast.json.")]
    public required string Help { get; init; }

    [DataValue("The same words for somebody who plays with a gamepad.")]
    public required string GamepadHelp { get; init; }

    [DataValue("What is pulled off a jar when cast.json does not say anything else.")]
    public required string UsualClosing { get; init; }

    [DataValue("How the words look, in the unit of reading.json.")]
    public required HelpStyle HelpText { get; init; }
}

/// <summary>How the words that say how to open a jar look, in the unit of <c>reading.json</c>.</summary>
internal sealed record HelpStyle
{
    [DataValue("Where the top of the words is.", Minimum = 0, Maximum = 10000)]
    public required float Top { get; init; }

    [DataValue("The height of the words.", Minimum = 1, Maximum = 1000)]
    public required float LineHeight { get; init; }

    [DataValue("The space around them.", Minimum = 0, Maximum = 1000)]
    public required float Margin { get; init; }

    [DataValue("Their color.")]
    public required Color Color { get; init; }

    [DataValue("The color behind them.")]
    public required Color Panel { get; init; }
}

/// <summary>How a jar shines while it speaks, and how dark it gets around it.</summary>
internal sealed record JarVoiceLight
{
    [DataValue("The light that falls on everybody.")]
    public required LampOnThing Lamp { get; init; }

    [DataValue("How bright the jar is while it is open and silent, as a part of its brightest.", Minimum = 0, Maximum = 1)]
    public required float Silent { get; init; }

    [DataValue("How strong the soft light around the opening is.", Minimum = 0, Maximum = 1)]
    public required float Halo { get; init; }

    [DataValue("How far the light is behind the voice, in seconds.", Minimum = 0.01, Maximum = 5)]
    public required float SecondsBehind { get; init; }

    [DataValue("Which part of the light of the place is left while a jar is open.", Minimum = 0, Maximum = 1)]
    public required float PlaceLightLeft { get; init; }

    [DataValue("How much darker the corners of the picture are then.", Minimum = 0, Maximum = 1)]
    public required float DarkerCorners { get; init; }

    [DataValue("How far the light of the place is behind, in seconds.", Minimum = 0.01, Maximum = 5)]
    public required float SecondsOfPlaceLight { get; init; }
}

/// <summary>How a jar falls into two halves.</summary>
internal sealed record JarBreaking
{
    [DataValue("How far each half moves to its side, in pixels of the picture.", Minimum = 0, Maximum = 500)]
    public required float Aside { get; init; }

    [DataValue("How far each half sinks.", Minimum = 0, Maximum = 500)]
    public required float Down { get; init; }

    [DataValue("How far the halves are behind, in seconds.", Minimum = 0.01, Maximum = 5)]
    public required float SecondsBehind { get; init; }

    [DataValue("How long the halves lie there, in seconds.", Minimum = 0, Maximum = 60)]
    public required float SecondsOfHalves { get; init; }

    [DataValue("How far the view shakes at most, in pixels.", Minimum = 0, Maximum = 20)]
    public required float Shake { get; init; }

    [DataValue("How long it shakes, in seconds.", Minimum = 0.05, Maximum = 5)]
    public required float SecondsOfShake { get; init; }

    [DataValue("The pieces that fly.")]
    public required ParticleBurst Pieces { get; init; }
}

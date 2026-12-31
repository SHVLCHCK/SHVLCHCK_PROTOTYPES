// 261228_code
// 261228_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Particles;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>The contents of <c>places.json</c>: where the story happens, with which light and which things.</summary>
/// <remarks>All sizes and places are in pixels of the painted pictures, which <c>scenery.json</c> describes.</remarks>
internal sealed record PlacesFile
{
    public const string FileName = "places.json";

    /// <summary>Facts that nobody set.</summary>
    private static readonly IReadOnlySet<string> NoFacts = new HashSet<string>();

    public static DataFormat<PlacesFile> Format { get; } = new(
        "places", version: 1, "The places where the story happens, with their light and their things.", WellSpokenJson.Default.PlacesFile);

    [DataValue("The lights by names of your own, such as evening.")]
    public required IReadOnlyDictionary<string, PlaceLight> Lights { get; init; }

    [DataValue("What flies and falls through the air, by names of your own, such as snow.")]
    public required IReadOnlyDictionary<string, AirStream> Air { get; init; }

    [DataValue("The places by their names.")]
    public required IReadOnlyDictionary<string, StoryPlace> Places { get; init; }

    /// <summary>Finds what a place looks like in this story, because some of them depend on what happened.</summary>
    /// <param name="name">The name in a scene.</param>
    /// <param name="facts">The facts of the story, or null for none.</param>
    /// <returns>The name of the place that shows.</returns>
    public string FindShown(string name, IReadOnlySet<string>? facts)
    {
        PlaceInstead? instead = Places[name].Instead?.FirstOrDefault(other => other.IsRight(facts ?? NoFacts));
        return instead?.Place ?? name;
    }
}

/// <summary>Which music a place has, unless somebody there brings their own.</summary>
[JsonConverter(typeof(DataEnumConverter<PlaceMusic>))]
internal enum PlaceMusic
{
    Village,
    Well,
    Badger,
}

/// <summary>A place at one time of the day and of the story. Several of them can share a painted picture.</summary>
internal sealed record StoryPlace
{
    [DataValue("The painted place, by its name in scenery.json. Between two places with the same picture nothing gets dark: only the light and the things change.")]
    public required string Picture { get; init; }

    [DataValue("The light, by its name above.")]
    public required string Light { get; init; }

    [DataValue("Which music belongs here: the village, the inside of the well, or the badger's.")]
    public required PlaceMusic Music { get; init; }

    [DataValue("A quiet sound that goes on here, by its name in sounds.json, such as rain. Without it there is none.")]
    public string? Sound { get; init; }

    [DataValue("The sound of somebody's steps who comes in, by its name in sounds.json. Without it they make none.")]
    public string? Steps { get; init; }

    [DataValue("The echo of everybody who speaks here, by its name in sounds.json. Without it there is none.")]
    public string? Echo { get; init; }

    [DataValue("How high the lower edge of the view is in the picture. Without it, it is at the lower edge.", Minimum = 0, Maximum = 8192)]
    public int? Up { get; init; }

    [DataValue("Where the view begins when the story comes here from another picture, before it moves to 'up'. Without it, it stands still.", Minimum = 0, Maximum = 8192)]
    public int? UpAtFirst { get; init; }

    [DataValue("The things that are there. What needs nothing else is in the picture already.")]
    public IReadOnlyList<ThingOnPlace>? Things { get; init; }

    [DataValue("What flies and falls through the air, by the names above.")]
    public IReadOnlyList<string>? Air { get; init; }

    [DataValue("What happens in the moment when the story comes here, such as a stone that falls.")]
    public PlaceArrival? Arrival { get; init; }

    [DataValue("Other places that show in place of this one, depending on what happened. The first one whose facts are right counts. When none is, this one shows.")]
    public IReadOnlyList<PlaceInstead>? Instead { get; init; }
}

/// <summary>Another look of a place, for stories in which something happened.</summary>
internal sealed record PlaceInstead
{
    [DataValue("The facts that must all be set.", Pattern = SceneFormat.NamePattern, PatternMeaning = SceneFormat.NamePatternMeaning)]
    public required IReadOnlyList<string> Needs { get; init; }

    [DataValue("The name of the place that shows then. It has to be a place with the same echo.")]
    public required string Place { get; init; }

    public bool IsRight(IReadOnlySet<string> facts)
    {
        return Needs.All(facts.Contains);
    }
}

/// <summary>The light of a place, which falls on everything and everybody there.</summary>
internal sealed record PlaceLight
{
    [DataValue("The light that is everywhere. White leaves the pictures as they were painted. Lamps add to it.")]
    public required Color Light { get; init; }

    [DataValue("A color over the finished picture, such as a little blue for the night. White changes nothing.")]
    public Color? Tint { get; init; }

    [DataValue("How strong the colors are. 1 leaves them as they are, and 0 makes them gray.", Minimum = 0, Maximum = 2)]
    public float? Colorfulness { get; init; }

    [DataValue("How far bright and dark are apart. 1 leaves them as they are.", Minimum = 0, Maximum = 2)]
    public float? Contrast { get; init; }

    [DataValue("How dark the corners of the picture are.", Minimum = 0, Maximum = 1)]
    public float? DarkCorners { get; init; }
}

/// <summary>A thing of <c>scenery.json</c> that is at a place.</summary>
internal sealed record ThingOnPlace
{
    [DataValue("Its name in scenery.json.")]
    public required string Thing { get; init; }

    [DataValue("Where its middle is, when it is somewhere else than usual. It glides there when it was in sight before.", Minimum = -4096, Maximum = 4096)]
    public int? X { get; init; }

    [DataValue("Where its lower edge is, when it is somewhere else than usual.", Minimum = -4096, Maximum = 4096)]
    public int? Y { get; init; }

    [DataValue("How much of its brightness it keeps in the dark. 1 is all of it. Without it, it is as dark as the place.", Minimum = 0, Maximum = 1)]
    public float? Shine { get; init; }

    [DataValue("How strong the soft light around it is.", Minimum = 0, Maximum = 1)]
    public float? Halo { get; init; }

    [DataValue("The light that comes from it and falls on everybody.")]
    public LampOnThing? Lamp { get; init; }
}

/// <summary>The light of a thing.</summary>
internal sealed record LampOnThing
{
    [DataValue("Its color.")]
    public required Color Color { get; init; }

    [DataValue("How far it reaches, in pixels.", Minimum = 1, Maximum = 4096)]
    public required float Reach { get; init; }

    [DataValue("How bright it is.", Minimum = 0, Maximum = 10)]
    public required float Strength { get; init; }

    [DataValue("Which part of the brightness comes and goes, such as 0.2 for a fire. Without it, the light is steady.", Minimum = 0, Maximum = 1)]
    public float? Flicker { get; init; }
}

/// <summary>Something that flies or falls through the air all the time.</summary>
internal sealed record AirStream
{
    [DataValue("How it looks and moves.")]
    public required ParticleStream Look { get; init; }

    [DataValue("Where it begins.")]
    public required AirArea From { get; init; }

    [DataValue("How many times it is as long as it is wide, such as 8 for rain. Without it, it is a square.", Minimum = 1, Maximum = 100)]
    public float? Length { get; init; }

    [DataValue("How fast all of it moves to the side, in pixels each second. Below 0 it goes left.", Minimum = -1000, Maximum = 1000)]
    public float? Wind { get; init; }

    [DataValue("Whether it is outside, behind the wall of a room, so that it only shows in the window.")]
    public bool? IsOutside { get; init; }
}

/// <summary>A part of the view, from the middle of its lower edge.</summary>
internal sealed record AirArea
{
    [DataValue("The left side.", Minimum = -4096, Maximum = 4096)]
    public required float Left { get; init; }

    [DataValue("The lower side.", Minimum = -4096, Maximum = 4096)]
    public required float Bottom { get; init; }

    [DataValue("The width.", Minimum = 0, Maximum = 8192)]
    public required float Width { get; init; }

    [DataValue("The height.", Minimum = 0, Maximum = 8192)]
    public required float Height { get; init; }
}

/// <summary>What happens when the story comes to a place.</summary>
internal sealed record PlaceArrival
{
    [DataValue("How far the view shakes at most, in pixels.", Minimum = 0, Maximum = 20)]
    public required float Shake { get; init; }

    [DataValue("How long it shakes, in seconds.", Minimum = 0.05, Maximum = 5)]
    public required float SecondsOfShake { get; init; }

    [DataValue("What flies up.")]
    public required ParticleBurst Burst { get; init; }

    [DataValue("Where it flies up, in the view.")]
    public required AirArea From { get; init; }
}

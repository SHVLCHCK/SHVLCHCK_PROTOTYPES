// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>lighting.json</c>: how bright each place is, and how its lamps shine. Light changes nothing in the rules.</summary>
internal sealed record LightingFile
{
    public const string FileName = "lighting.json";

    /// <summary>So long after a flash, no other one begins. More than three flashes in a second can make people ill.</summary>
    public const double FewestSecondsBetweenFlashes = 0.5;

    public static DataFormat<LightingFile> Format { get; } = new(
        "lighting", version: 1, "How bright each place is, and how its lamps shine.", TurnedEarthJson.Default.LightingFile);

    [DataValue("The light of each place, by its name in look.json.")]
    public required IReadOnlyDictionary<string, PlaceLighting> Places { get; init; }

    [DataValue("How many seconds the light needs to change after the villagers have won.", Minimum = 0.1, Maximum = 60)]
    public required float SecondsToWonLight { get; init; }

    [DataValue("How much of their own brightness people keep in the dark. 0 makes them as dark as the ground, and 1 as bright as by day.", Minimum = 0, Maximum = 1)]
    public required float PeopleShine { get; init; }

    [DataValue("The same for areas that were seen before, which are gray. It keeps them from looking like night.", Minimum = 0, Maximum = 1)]
    public required float SeenBeforeShines { get; init; }

    [DataValue("How strong the soft light around everything that shines is. 0 turns it off.", Minimum = 0, Maximum = 5)]
    public required float HaloStrength { get; init; }

    [DataValue("How far that soft light reaches, in tiles.", Minimum = 0.05, Maximum = 5)]
    public required float HaloReach { get; init; }

    [DataValue("The kinds of lamps. The name of each is the 'light' of a decoration in look.json, which also says where they are.")]
    public required IReadOnlyDictionary<string, LampLook> Lamps { get; init; }

    [DataValue("The flash when the badger bursts up.")]
    public required FlashLook BurstFlash { get; init; }

    /// <summary>Lists what is wrong and what no schema can find.</summary>
    /// <param name="look">The places and the decorations.</param>
    public IEnumerable<string> FindMistakes(LookFile look)
    {
        foreach (string place in look.Places.Keys.Except(Places.Keys))
        {
            yield return $"'places' has no light for '{place}' of {LookFile.FileName}.";
        }

        IEnumerable<string> lights = look.Battles.Values.SelectMany(battle => battle.Decorations).Select(decoration => decoration.Light).OfType<string>();

        foreach (string light in lights.Distinct().Except(Lamps.Keys))
        {
            yield return $"'lamps' has no entry for the light '{light}' of {LookFile.FileName}.";
        }
    }
}

/// <summary>The light of a place.</summary>
internal sealed record PlaceLighting
{
    [DataValue("The light while the battle goes on.")]
    public required LightLook Battle { get; init; }

    [DataValue("The light after the villagers have won, such as the morning. It comes slowly.")]
    public required LightLook Won { get; init; }
}

/// <summary>How bright a place is, and what its colors look like.</summary>
internal sealed record LightLook
{
    [DataValue("The light where no lamp shines. White is a bright day, and a darker color is a darker night.")]
    public required Color Light { get; init; }

    [DataValue("A color that everything is multiplied with at the end, also the light of the lamps. White changes nothing.")]
    public required Color Tint { get; init; }

    [DataValue("How strong the colors are. 1 changes nothing, and 0 is gray.", Minimum = 0, Maximum = 3)]
    public required float Colorfulness { get; init; }

    [DataValue("How far bright and dark are apart. 1 changes nothing.", Minimum = 0, Maximum = 3)]
    public required float Contrast { get; init; }

    [DataValue("How much darker the corners of the picture are. 0 changes nothing.", Minimum = 0, Maximum = 1)]
    public required float DarkCorners { get; init; }

    [DataValue("How bright the pattern over areas is that nobody has seen. No light falls on it. 1 is as bright as its picture.", Minimum = 0, Maximum = 1)]
    public required float Unknown { get; init; }

    [DataValue("How strongly the lamps shine. 1 is as strong as 'lamps' says, and 0 turns them off, such as in the morning.", Minimum = 0, Maximum = 1)]
    public required float Lamps { get; init; }
}

/// <summary>How one kind of lamp shines.</summary>
internal sealed record LampLook
{
    [DataValue("The color of its light.")]
    public required Color Color { get; init; }

    [DataValue("How bright its middle is. 1 is as bright as day.", Minimum = 0, Maximum = 5)]
    public required float Strength { get; init; }

    [DataValue("How far its light reaches to the left and the right, in tiles.", Minimum = 0.1, Maximum = 30)]
    public required float Reach { get; init; }

    [DataValue("How high its light is for its width. 1 is a circle, and less looks like light on the ground.", Minimum = 0.1, Maximum = 2)]
    public required float HeightForWidth { get; init; }

    [DataValue("How far the middle of its light on the ground is below the lamp, in tiles.", Minimum = 0, Maximum = 5)]
    public required float Below { get; init; }

    [DataValue("How strong the soft light around the lamp itself is.", Minimum = 0, Maximum = 1)]
    public required float Halo { get; init; }

    [DataValue("How much of its light goes away at most when it flickers. 0 is a steady light.", Minimum = 0, Maximum = 1)]
    public required float Flicker { get; init; }

    [DataValue("How often it changes its brightness in a second when it flickers.", Minimum = 0.1, Maximum = LampFlicker.MostChangesPerSecond)]
    public required float ChangesPerSecond { get; init; }
}

/// <summary>A color over the whole place that fades at once.</summary>
internal sealed record FlashLook
{
    [DataValue("The color.")]
    public required Color Color { get; init; }

    [DataValue("How much of the place it covers at the beginning. 0 turns it off.", Minimum = 0, Maximum = 1)]
    public required float Strength { get; init; }

    [DataValue("How many seconds it takes to fade.", Minimum = 0.1, Maximum = 5)]
    public required float Seconds { get; init; }
}

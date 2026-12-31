// 261231_code
// 261231_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.LevelPlans;
using Shvlchck.MapRooms;
using Shvlchck.Numbers;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;

namespace Shvlchck.Games.CommonGround.Cellar;

/// <summary>The contents of <c>cellar/placeholder_cellar.json</c>: the rules, the plan and the rooms.</summary>
internal sealed record CellarFile
{
    public const string FileName = "cellar/placeholder_cellar.json";

    public static DataFormat<CellarFile> Format { get; } = new(
        "cellar", version: 1, "The rules of the cellar, and its rooms.", CellarJson.Default.CellarFile);

    [DataValue("How somebody walks. The number 'speed' takes the place of 'tilesPerSecond'.")]
    public required WalkSettings Walk { get; init; }

    [DataValue("How near something on the ground must be to be picked up, and a way to go through it, in tiles.", Minimum = 0.1, Maximum = 5)]
    public required float WithinTiles { get; init; }

    [DataValue("How near the chest must be to be open, in tiles.", Minimum = 0.1, Maximum = 5)]
    public required float OpensWithinTiles { get; init; }

    [DataValue("The thing that belongs in the chest.")]
    public required string WantedThing { get; init; }

    [DataValue("How many of it belong there.", Minimum = 1, Maximum = 99)]
    public required int WantedCount { get; init; }

    [DataValue("The numbers that worn things change. There have to be 'speed', in tiles per second, and 'light', which is how many tiles the lamp reaches.")]
    public required IReadOnlyDictionary<string, NumberSettings> Numbers { get; init; }

    [DataValue("What each thing changes while somebody wears it. The names are in the file with the things.")]
    public required IReadOnlyDictionary<string, IReadOnlyList<NumberChange>> Worn { get; init; }

    [DataValue("What can lie in each kind of room. Something of which there is only one does not come again. An empty list is for a room with nothing.")]
    public required IReadOnlyDictionary<string, IReadOnlyList<string>> Lying { get; init; }

    [DataValue("How the rooms are put together.")]
    public required LevelPlanRules Plan { get; init; }

    [DataValue("What the characters in 'rows' of the rooms mean. The marks are 'start', 'way', 'thing', 'chest' and 'pillar'.")]
    public required IReadOnlyDictionary<string, TileEntry> Legend { get; init; }

    [DataValue("The rooms, by names of your own.")]
    public required IReadOnlyDictionary<string, CellarRoom> Rooms { get; init; }
}

/// <summary>One room, seen from above.</summary>
internal sealed record CellarRoom
{
    [DataValue("Its kind, which is one of 'kinds' in 'plan'.")]
    public required string Kind { get; init; }

    [DataValue("The rows of the room, the farthest first. All have the same length.")]
    public required IReadOnlyList<string> Rows { get; init; }
}

/// <summary>The contents of <c>cellar/placeholder_look.json</c>: how the cellar looks and sounds, and what it says.</summary>
internal sealed record CellarLook
{
    public const string FileName = "cellar/placeholder_look.json";

    public static DataFormat<CellarLook> Format { get; } = new(
        "cellar-look", version: 1, "How the cellar looks and sounds.", CellarJson.Default.CellarLook);

    [DataValue("The camera, which follows the player.")]
    public required FollowCameraSettings Camera { get; init; }

    [DataValue("The color where nothing is.")]
    public required Color Background { get; init; }

    [DataValue("The color of the weak light that is everywhere.")]
    public required Color LightColor { get; init; }

    [DataValue("How strong that light is.", Minimum = 0, Maximum = 4)]
    public required float LightStrength { get; init; }

    [DataValue("The color of the lamp that the player carries. How far it reaches is the number 'light' in the rules.")]
    public required Color LampColor { get; init; }

    [DataValue("How strong that lamp is.", Minimum = 0, Maximum = 10)]
    public required float LampStrength { get; init; }

    [DataValue("The walls and the ground.")]
    public required RoomLook Room { get; init; }

    [DataValue("The file with the models. It needs 'chest' and 'way'.", FileExtension = ".json")]
    public required string Models { get; init; }

    [DataValue("The models that stand and hang along the walls.")]
    public required IReadOnlyList<WallThing> AlongWalls { get; init; }

    [DataValue("The player. The command 'figures' makes the file from its blocks.", FileExtension = ".json")]
    public required string Person { get; init; }

    [DataValue("The movements of the player. They need 'stand', 'walk' and 'pick-up'.", FileExtension = ".json")]
    public required string Movements { get; init; }

    [DataValue("How high the player is, in tiles.", Minimum = 0.1, Maximum = 10)]
    public required float PersonTilesHigh { get; init; }

    [DataValue("How high things on the ground are, in tiles.", Minimum = 0.05, Maximum = 5)]
    public required float ThingTilesHigh { get; init; }

    [DataValue("The effect where something is picked up.", FileExtension = ".json")]
    public required string Taken { get; init; }

    [DataValue("The sounds: 'step', 'taken', 'moved', 'refused', 'enter' and 'won'. Leave one out for silence.", FileExtension = ".wav")]
    public required IReadOnlyDictionary<string, string> Sounds { get; init; }

    [DataValue("The texts.")]
    public required CellarTexts Texts { get; init; }
}

/// <summary>What the cellar says.</summary>
internal sealed record CellarTexts
{
    [DataValue("What to do. The name of a control in braces becomes its key.")]
    public required string Help { get; init; }

    [DataValue("When something on the ground does not fit into the bag.")]
    public required string NoRoom { get; init; }

    [DataValue("Beside the chest.")]
    public required string Chest { get; init; }

    [DataValue("When everything is in the chest.")]
    public required string Won { get; init; }

    [DataValue("What the page with the bag says about a thing that changes each of the numbers.")]
    public required IReadOnlyDictionary<string, string> Numbers { get; init; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(CellarFile))]
[JsonSerializable(typeof(CellarLook))]
internal sealed partial class CellarJson : JsonSerializerContext;

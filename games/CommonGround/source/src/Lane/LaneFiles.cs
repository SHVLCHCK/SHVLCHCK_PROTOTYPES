// 261230_code
// 261230_documentation
using System.Text.Json.Serialization;
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Graphics;
using Shvlchck.MapViews;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;

namespace Shvlchck.Games.CommonGround.Lane;

/// <summary>The contents of <c>lane/lane.json</c>: the map of the lane, its ways and who is there.</summary>
internal sealed record LaneFile
{
    public const string FileName = "lane/lane.json";
    public const string FindsFileName = "lane/finds.json";
    public const string QuestsFileName = "lane/quests.json";

    public static DataFormat<LaneFile> Format { get; } = new(
        "lane", version: 1, "The lane: its map, its ways and who is there.", LaneJson.Default.LaneFile);

    [DataValue("How the heroine walks.")]
    public required WalkSettings Walk { get; init; }

    [DataValue("How near somebody has to be to talk or to open, in tiles.", Minimum = 0.1, Maximum = 3)]
    public required float WithinTiles { get; init; }

    [DataValue("The ways that lead out, by their marks of the map, with the name of the corner to which each one leads.")]
    public required IReadOnlyDictionary<string, string> Ways { get; init; }

    [DataValue("Who is there, by their marks of the map, with the file of what each one says.")]
    public required IReadOnlyDictionary<string, string> People { get; init; }

    [DataValue(
        "The map. The mark 'heroine' is where she begins, the marks of 'ways' lead out, the marks of 'people' stand there, and the chests and "
            + "doors of lane/finds.json have their names as marks. The marks of grounds and things are in ground/ground.json.")]
    public required TileMapEntry Map { get; init; }
}

/// <summary>What the lane says on the screen.</summary>
internal sealed record LaneTexts
{
    [DataValue("How to play, at the bottom. {use}, {quests} and {pause} become keys.")]
    public required string Help { get; init; }

    [DataValue("What she carries, where {things} is the list.")]
    public required string Carries { get; init; }

    [DataValue("After opening a chest, where {things} is what was in it.")]
    public required string Found { get; init; }

    [DataValue("When somebody gives something, where {things} is what.")]
    public required string Given { get; init; }

    [DataValue("When something is taken away, where {things} is what.")]
    public required string Taken { get; init; }

    [DataValue("At a chest that is open already.")]
    public required string Empty { get; init; }

    [DataValue("At something that stays shut and has no sentence of its own in finds.json.")]
    public required string Locked { get; init; }

    [DataValue("When a quest has a new step, where {says} is its sentence.")]
    public required string New { get; init; }

    [DataValue("Beside somebody, where {use} becomes a key and {name} is who it is.")]
    public required string TalkTo { get; init; }

    [DataValue("Beside a chest, where {use} becomes a key.")]
    public required string OpenChest { get; init; }

    [DataValue("Beside a gate, where {use} becomes a key.")]
    public required string OpenGate { get; init; }
}

/// <summary>The contents of <c>lane/look.json</c>: how the lane looks and sounds.</summary>
internal sealed record LaneLook
{
    public const string FileName = "lane/look.json";

    public static DataFormat<LaneLook> Format { get; } = new(
        "lane-look", version: 1, "How the lane looks and sounds.", LaneJson.Default.LaneLook);

    [DataValue("How many tiles the picture is wide at least.", Minimum = 5, Maximum = 200)]
    public required float ViewTilesWide { get; init; }

    [DataValue("How many tiles the picture is high.", Minimum = 5, Maximum = 200)]
    public required float ViewTilesHigh { get; init; }

    [DataValue("How the view follows the heroine.")]
    public required LevelCameraSettings Camera { get; init; }

    [DataValue("The heroine.")]
    public required MapFigureLook Heroine { get; init; }

    [DataValue("How the people look, by their marks of the map.")]
    public required IReadOnlyDictionary<string, MapFigureLook> People { get; init; }

    [DataValue("The box in which they speak.")]
    public required ConversationStyle Box { get; init; }

    [DataValue("How long a message stays, in seconds.", Minimum = 1, Maximum = 60)]
    public required float SecondsOfMessage { get; init; }

    [DataValue("The sounds.")]
    public required StorySoundFiles Sounds { get; init; }

    [DataValue("The words.")]
    public required LaneTexts Texts { get; init; }
}

/// <summary>The code that .NET generates for reading the files of the lane.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(LaneFile))]
[JsonSerializable(typeof(LaneLook))]
internal sealed partial class LaneJson : JsonSerializerContext;

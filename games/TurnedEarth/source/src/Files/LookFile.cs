// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>look.json</c>: which pictures the battles use, and where. One tile is one unit.</summary>
internal sealed record LookFile
{
    public const string FileName = "look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 5, "Which pictures the battles use, and where.", TurnedEarthJson.Default.LookFile);

    [DataValue("The color around the map.")]
    public required Color Background { get; init; }

    [DataValue("How high walls are, in tiles. Low walls hide less of who is behind them.", Minimum = 0.125, Maximum = 1)]
    public required float WallHeight { get; init; }

    [DataValue("How much higher somebody stands on a heap, in tiles.", Minimum = 0, Maximum = 1)]
    public required float HeightOnHeap { get; init; }

    [DataValue("How much higher somebody stands on the mound of the badger, in tiles.", Minimum = 0, Maximum = 1)]
    public required float HeightOnMound { get; init; }

    [DataValue("How much a tree covers when somebody or a mark is behind it. 1 hides them.", Minimum = 0, Maximum = 1)]
    public required float TreeOpacity { get; init; }

    [DataValue("How many pictures of moving water show in a second.", Minimum = 0, Maximum = 60)]
    public required float WaterPicturesPerSecond { get; init; }

    [DataValue("How the ground, the walls and the trees look, by a name that 'battles' uses.")]
    public required IReadOnlyDictionary<string, PlaceLook> Places { get; init; }

    [DataValue("The place of every battle that is not in 'battles'.")]
    public required string UsualPlace { get; init; }

    [DataValue("Where the battles are, by the name of their file.")]
    public required IReadOnlyDictionary<string, BattleLook> Battles { get; init; }

    [DataValue("The picture of each kind of ground, by its name in ground.json.")]
    public required IReadOnlyDictionary<string, GroundLook> Grounds { get; init; }

    [DataValue("The pictures of each kind of piece, by its name in pieces.json.")]
    public required IReadOnlyDictionary<string, PieceLook> Pieces { get; init; }

    [DataValue("How everybody is drawn.")]
    public required FigureLook Figure { get; init; }

    /// <summary>Gives the name of the place where a battle is.</summary>
    /// <param name="battleName">The file of the battle.</param>
    public string GetPlaceName(string battleName)
    {
        return Battles.TryGetValue(battleName, out BattleLook? battle) ? battle.Place : UsualPlace;
    }

    /// <summary>Gives the look of the place where a battle is.</summary>
    /// <param name="battleName">The file of the battle.</param>
    public PlaceLook GetPlace(string battleName)
    {
        return Places[GetPlaceName(battleName)];
    }

    /// <summary>Lists what stands or hangs in a battle only for its look.</summary>
    /// <param name="battleName">The file of the battle.</param>
    public IReadOnlyList<DecorationLook> GetDecorations(string battleName)
    {
        return Battles.TryGetValue(battleName, out BattleLook? battle) ? battle.Decorations : [];
    }
}

/// <summary>What a place, such as the mill, looks like.</summary>
internal sealed record PlaceLook
{
    [DataValue("The name of the place in world/grounds.json.")]
    public required string Pictures { get; init; }

    [DataValue("The kind of ground that is everywhere below the others. It is one of 'grounds'.")]
    public required string UsualGround { get; init; }

    [DataValue("What stands on every tile of a kind of ground, such as a tree. Both names count: that of the ground, and that in world/things.json.")]
    public required IReadOnlyDictionary<string, string> Stands { get; init; }
}

/// <summary>The look of one battle.</summary>
internal sealed record BattleLook
{
    [DataValue("One of 'places'.")]
    public required string Place { get; init; }

    [DataValue("What stands or hangs there only for its look. Put it on walls, or let it lie flat, because it changes nothing in the rules.")]
    public required IReadOnlyList<DecorationLook> Decorations { get; init; }
}

/// <summary>Something that is there only for its look. It shows as soon as its tile has been seen.</summary>
internal sealed record DecorationLook
{
    [DataValue("Its name in world/things.json.")]
    public required string Thing { get; init; }

    [DataValue("The part of it that shines, such as the glass of a lantern. It is another name in world/things.json, and lighting.json says how it shines.")]
    public string? Light { get; init; }

    [DataValue("The line of its tile in the drawing of the map. The upper one is 1.", Minimum = 1, Maximum = 200)]
    public required int Line { get; init; }

    [DataValue("The character in that line. The left one is 1.", Minimum = 1, Maximum = 200)]
    public required int Character { get; init; }

    [DataValue("How far it is moved to the right, in tiles. Left out, it is not.", Minimum = -4, Maximum = 4)]
    public float? Right { get; init; }

    [DataValue("How far it is moved up, in tiles. Left out, it is not.", Minimum = -4, Maximum = 4)]
    public float? Up { get; init; }

    [DataValue("Whether it lies flat on the ground, below everybody. Left out, it stands.")]
    public bool? IsFlat { get; init; }
}

/// <summary>What a kind of ground looks like.</summary>
internal sealed record GroundLook
{
    [DataValue("The name of its picture among the 'marks' of every place in world/grounds.json. Left out, only the usual ground shows.")]
    public string? Laid { get; init; }

    [DataValue("Whether it is drawn as a wall. Left out, it is not.")]
    public bool? IsWall { get; init; }
}

/// <summary>The pictures of a kind of piece.</summary>
internal sealed record PieceLook
{
    [DataValue("The file with its movements, in the folder animations and without .json.")]
    public required string Movements { get; init; }

    [DataValue("The file of what it throws, such as bees. Left out, it throws nothing.")]
    public string? Throws { get; init; }
}

/// <summary>How somebody is drawn, and how fast. Nothing here ever makes the player wait.</summary>
internal sealed record FigureLook
{
    [DataValue("How far the feet are above the lower edge of the tile, in tiles.", Minimum = 0, Maximum = 1)]
    public required float FeetHeight { get; init; }

    [DataValue("The same for somebody who covers four tiles.", Minimum = 0, Maximum = 2)]
    public required float LargeFeetHeight { get; init; }

    [DataValue("How bright those are who can do nothing more in this turn.", Minimum = 0, Maximum = 1)]
    public required float FinishedBrightness { get; init; }

    [DataValue("How far the signs are above the lower edge of the tile, in tiles.", Minimum = 0, Maximum = 4)]
    public required float SignHeight { get; init; }

    [DataValue("How large whoever comes out of a hole next is in the sign above it. 1 is as large as they are.", Minimum = 0.1, Maximum = 1)]
    public required float ArrivalSize { get; init; }

    [DataValue("How fast somebody goes in the picture, in tiles per second. It never makes the player wait.", Minimum = 1, Maximum = 1000)]
    public required float TilesPerSecond { get; init; }

    [DataValue("How fast something flies that is thrown, in tiles per second.", Minimum = 1, Maximum = 1000)]
    public required float ThrownTilesPerSecond { get; init; }

    [DataValue("How far a villager who goes home still walks before they are gone, in tiles.", Minimum = 0, Maximum = 3)]
    public required float TilesHome { get; init; }
}

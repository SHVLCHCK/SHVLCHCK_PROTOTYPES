// 261226_code
// 261226_documentation
using Shvlchck.Core;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;
using Shvlchck.Travel;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of a file in <c>areas/</c>.</summary>
internal sealed record AreaFile
{
    /// <summary>The name of the property with the map, for finding the place of a mistake.</summary>
    public const string MapPath = "map";

    /// <summary>The names of the groups with the exits and places, for the same reason.</summary>
    public const string ExitsPath = "exits";
    public const string PlacesPath = "places";
    public const string BuriedPath = "buried";
    public const string ChestsPath = "chests";
    public const string DoorsPath = "doors";

    public static DataFormat<AreaFile> Format { get; } = new(
        "area", version: 1, "One area that the hero walks through, seen from above.", DeepSettJson.Default.AreaFile);

    [DataValue("The name of the area.")]
    public required string Name { get; init; }

    [DataValue("What it looks like there, which is a name from 'places' in world/grounds.json, such as 'forest'.")]
    public required string Place { get; init; }

    [DataValue(
        "The ways to other areas, by the mark of their tiles. She leaves as soon as her feet are on one of them. An exit can have several "
            + "tiles, such as the end of a wide path. The mark of a thing that lies flat, such as 'burrow-hole', can be an exit too.")]
    public IReadOnlyDictionary<string, AreaExit>? Exits { get; init; }

    [DataValue(
        "The places where she arrives from other areas, by the mark of their tile. Each has exactly one tile, which is not an exit. The "
            + "place 'start' is always there and needs no entry.")]
    public IReadOnlyDictionary<string, AreaPlaceEntry>? Places { get; init; }

    [DataValue(
        "What lies below soft ground, by the mark of the tile, with the item from items.json. Such a tile looks like any other soft ground. "
            + "She finds the item when she digs there. Each mark has exactly one tile.")]
    public IReadOnlyDictionary<string, string>? Buried { get; init; }

    [DataValue(
        "The chests, by the mark of their tile, with the item from items.json that is inside. Each mark has exactly one tile, which is "
            + "solid.")]
    public IReadOnlyDictionary<string, string>? Chests { get; init; }

    [DataValue(
        "The doors that can be opened, by the mark of their tile, with the item from items.json that she needs for it. Each mark has "
            + "exactly one tile, which is solid. She keeps the item.")]
    public IReadOnlyDictionary<string, string>? Doors { get; init; }

    [DataValue(
        "What the honeyguide says here when she talks to it, as a conversation file, such as 'conversations/honeyguide-village.json'. It needs "
            + "a mark 'honeyguide' in the map. Without it the bird cannot be talked to.",
        FileExtension = ".json")]
    public string? HoneyguideSays { get; init; }

    [DataValue(
        "The tiles of the area. Use only the shapes 'empty', where she can walk, and 'solid', where she cannot. The mark 'start' is where "
            + "she stands at first, and the map needs exactly one. The marks 'rat', 'boar' and 'toad' are where enemies live, 'badger' is where the "
            + "giant honey badger waits, on open ground with soft ground in it, and 'honeyguide' is where the bird sits. At a 'campfire' she can rest. The names in 'exits', 'places', 'buried', 'chests' and 'doors' are marks too. An 'earth-heap' is in the way until she digs it away. All other marks are names "
            + "of grounds from world/grounds.json, of things from world/things.json or of villagers from look.json. A thing that covers several tiles has its mark on the lower left one, and the others have the mark "
            + "'covered'. A solid tile without a mark is a wall.")]
    public required TileMapEntry Map { get; init; }

    /// <summary>Lists all places where she can arrive, with the start.</summary>
    public IEnumerable<(string Name, Facing Facing)> ListPlaces()
    {
        return (Places ?? new Dictionary<string, AreaPlaceEntry>())
            .Select(place => (place.Key, place.Value.Facing))
            .Prepend((AreaMark.Start, Facing.Down));
    }
}

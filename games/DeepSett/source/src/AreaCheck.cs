// 261226_code
// 261226_documentation
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett;

/// <summary>Finds mistakes in an area that no schema can find.</summary>
/// <param name="file">The file of the area.</param>
/// <param name="contents">The same file as bytes, for finding the line of a mistake.</param>
/// <param name="map">Its tiles.</param>
/// <param name="pictures">Everything that can be in an area.</param>
internal sealed class AreaCheck(AreaFile file, byte[] contents, TileMap map, AreaPictures pictures)
{
    private readonly Dictionary<(int Column, int Row), string> marks = map.Marks.ToDictionary(mark => (mark.Column, mark.Row), mark => mark.Name);
    private readonly ICollection<string> exits = [.. file.Exits?.Keys ?? []];
    private readonly ICollection<string> places = [.. file.Places?.Keys ?? []];

    /// <summary>The marks that stand for something to find or to open, with the name of their group and what their tile must be.</summary>
    private readonly (string Group, IReadOnlyDictionary<string, string> Items, TileShape Shape, string Meaning)[] finds =
    [
        (AreaFile.BuriedPath, file.Buried ?? new Dictionary<string, string>(), TileShape.Empty, "soft ground with something below"),
        (AreaFile.ChestsPath, file.Chests ?? new Dictionary<string, string>(), TileShape.Solid, "a chest"),
        (AreaFile.DoorsPath, file.Doors ?? new Dictionary<string, string>(), TileShape.Solid, "a door"),
    ];

    /// <summary>Says what is wrong and how to correct it. It is empty when everything is right.</summary>
    public IReadOnlyList<string> FindMistakes()
    {
        if (!pictures.Grounds.Places.TryGetValue(file.Place, out PlacePictures? place))
        {
            return [$"There is no place '{file.Place}' in {GroundsFile.FileName}. The places are {ListNames(pictures.Grounds.Places.Keys)}."];
        }

        return
        [
            .. FindUnknownMarks(place),
            .. FindTilesOfSideView(),
            .. FindWrongShapes(place),
            .. FindWrongCovers(),
            .. FindWrongStart(),
            .. FindWrongExits(place),
            .. FindWrongPlaces(place),
            .. FindWrongFinds(place),
            .. FindWrongDen(),
            .. FindHintsWithoutBird(),
        ];
    }

    private IEnumerable<string> FindUnknownMarks(PlacePictures place)
    {
        HashSet<string> known =
        [
            .. ListMarksWithMeaning(place), .. pictures.Things.Things.Keys, .. exits, .. places, .. finds.SelectMany(group => group.Items.Keys),
        ];

        return map.Marks
            .Where(mark => !known.Contains(mark.Name))
            .DistinctBy(mark => mark.Name)
            .Select(mark => $"{mark.Place}: No picture is known for the mark '{mark.Name}'. Correct it in the legend. The grounds of the place "
                + $"'{file.Place}' are {ListNames(place.Marks.Keys)}. The things are in {ThingsFile.FileName}, the villagers are "
                + $"{ListNames(pictures.Villagers)}, and the animals are {ListNames([.. AreaMark.Enemies.Keys, AreaMark.Badger, AreaMark.Honeyguide])}. "
                + "A way to another area needs an entry in 'exits', and a place to arrive at one in 'places'.");
    }

    /// <summary>Lists all marks that already mean something, but the things.</summary>
    private IEnumerable<string> ListMarksWithMeaning(PlacePictures place)
    {
        return [AreaMark.Start, AreaMark.Covered, AreaMark.Honeyguide, AreaMark.Badger, .. AreaMark.Enemies.Keys, .. place.Marks.Keys, .. pictures.Villagers];
    }

    private IEnumerable<string> FindHintsWithoutBird()
    {
        if (file.HoneyguideSays is not null && !marks.ContainsValue(AreaMark.Honeyguide))
        {
            yield return $"'honeyguideSays' is set, but the map has no honeyguide. Give one empty tile the mark '{AreaMark.Honeyguide}', or "
                + "remove 'honeyguideSays'.";
        }
    }

    /// <summary>A slope or a ledge would stop her at places that nobody can see from above.</summary>
    private IEnumerable<string> FindTilesOfSideView()
    {
        return file.Map.Legend
            .Where(tile => tile.Value.Shape is not (TileShape.Empty or TileShape.Solid))
            .Select(tile => $"The tile '{tile.Key}' of the legend is a slope or a ledge. Seen from above, use only 'empty' and 'solid'.");
    }

    /// <summary>Whoever looks at the picture must be able to say where she can walk.</summary>
    private IEnumerable<string> FindWrongShapes(PlacePictures place)
    {
        return map.Marks
            .DistinctBy(mark => mark.Name)
            .Select(mark => (Mark: mark, Shape: map.GetShape(mark.Column, mark.Row), Needed: FindNeededShape(mark.Name, place)))
            .Where(tile => tile.Shape is TileShape.Empty or TileShape.Solid && tile.Needed is not null && tile.Shape != tile.Needed.Value.Shape)
            .Select(tile =>
                $"{tile.Mark.Place}: The mark '{tile.Mark.Name}' is {tile.Needed!.Value.Meaning}, so its tile must have the shape "
                    + $"'{(tile.Needed.Value.Shape == TileShape.Empty ? "empty" : "solid")}'.");
    }

    private (TileShape Shape, string Meaning)? FindNeededShape(string mark, PlacePictures place)
    {
        if (AreaMark.Enemies.ContainsKey(mark))
        {
            return (TileShape.Empty, "where an enemy lives");
        }

        if (pictures.Things.Things.TryGetValue(mark, out ThingEntry? thing))
        {
            return thing.IsFlat ? (TileShape.Empty, "a thing that lies flat") : (TileShape.Solid, "a thing that stands there");
        }

        if (finds.FirstOrDefault(group => group.Items.ContainsKey(mark)) is { Group: not null } find)
        {
            return (find.Shape, find.Meaning);
        }

        return mark switch
        {
            AreaMark.Start => (TileShape.Empty, "where the hero starts"),
            AreaMark.Honeyguide => (TileShape.Empty, "where a bird sits"),
            AreaMark.Badger => (TileShape.Empty, "where the giant honey badger waits"),
            AreaMark.Water => (TileShape.Solid, "water"),
            AreaMark.Covered => (TileShape.Solid, "a part of a thing"),
            _ when place.Marks.ContainsKey(mark) => (TileShape.Empty, "ground to walk on"),
            _ when pictures.Villagers.Contains(mark) => (TileShape.Solid, "a villager"),
            _ when exits.Contains(mark) => (TileShape.Empty, "a way to another area"),
            _ when places.Contains(mark) => (TileShape.Empty, "a place where she arrives"),
            _ => null,
        };
    }

    /// <summary>A house must be solid where it shows, and nothing may be solid where nothing shows.</summary>
    private IEnumerable<string> FindWrongCovers()
    {
        HashSet<(int Column, int Row)> covered = [];

        foreach (TileMark mark in map.Marks)
        {
            if (!pictures.Things.Things.TryGetValue(mark.Name, out ThingEntry? thing))
            {
                continue;
            }

            (int Column, int Row)[] others = [.. ListOtherTiles(mark, thing)];
            covered.UnionWith(others);

            if (others.Any(tile => marks.GetValueOrDefault(tile) != AreaMark.Covered))
            {
                yield return $"{mark.Place}: The thing '{mark.Name}' covers {thing.TilesWide} x {thing.TilesDeep} tiles. Put its mark on the lower left "
                    + $"one, and tiles with the mark '{AreaMark.Covered}' on all others.";
            }
        }

        if (map.Marks.FirstOrDefault(mark => mark.Name == AreaMark.Covered && !covered.Contains((mark.Column, mark.Row))) is TileMark alone)
        {
            yield return $"{alone.Place}: The tile in column {alone.Column + 1} from the left and row {alone.Row + 1} from the bottom has the mark "
                + $"'{AreaMark.Covered}', but no thing covers it. Remove it, or put the thing where it belongs.";
        }
    }

    private static IEnumerable<(int Column, int Row)> ListOtherTiles(TileMark mark, ThingEntry thing)
    {
        return Enumerable.Range(0, thing.TilesWide)
            .SelectMany(right => Enumerable.Range(0, thing.TilesDeep).Select(back => (mark.Column + right, mark.Row + back)))
            .Skip(1);
    }

    private IEnumerable<string> FindWrongStart()
    {
        int starts = map.Marks.Count(mark => mark.Name == AreaMark.Start);

        if (starts != 1)
        {
            yield return $"The map has {starts} tiles with the mark '{AreaMark.Start}', but it needs exactly one.";
        }
    }

    /// <summary>A way out can also be something that lies there, such as a hole.</summary>
    private IEnumerable<string> FindWrongExits(PlacePictures place)
    {
        IEnumerable<string> standingThings = pictures.Things.Things.Where(thing => !thing.Value.IsFlat).Select(thing => thing.Key);
        HashSet<string> taken = [.. ListMarksWithMeaning(place), .. standingThings, .. places];

        foreach (string exit in exits)
        {
            FilePlace line = JsonPlaceFinder.FindName(contents, AreaFile.ExitsPath, exit);

            if (taken.Contains(exit))
            {
                yield return $"{line}: The exit '{exit}' has the name of something else that can be in an area. Give it another name.";
            }
            else if (!marks.ContainsValue(exit))
            {
                yield return $"{line}: No tile of the map has the mark '{exit}', so nobody can use this exit. Add the mark to the legend and "
                    + "put its tile on the map, or remove the exit.";
            }
        }
    }

    private IEnumerable<string> FindWrongPlaces(PlacePictures place)
    {
        HashSet<string> taken = [.. ListMarksWithMeaning(place), .. pictures.Things.Things.Keys];

        foreach (string name in places)
        {
            FilePlace line = JsonPlaceFinder.FindName(contents, AreaFile.PlacesPath, name);
            int tiles = marks.Values.Count(mark => mark == name);

            if (taken.Contains(name))
            {
                yield return $"{line}: The place '{name}' has the name of something else that can be in an area. Give it another name.";
            }
            else if (tiles != 1)
            {
                yield return $"{line}: The map has {tiles} tiles with the mark '{name}', but a place needs exactly one.";
            }
        }
    }

    /// <summary>Each thing to find or to open has a mark of its own, so that the game can tell which one it was.</summary>
    private IEnumerable<string> FindWrongFinds(PlacePictures place)
    {
        HashSet<string> taken = [.. ListMarksWithMeaning(place), .. pictures.Things.Things.Keys, .. exits, .. places];

        foreach ((string group, IReadOnlyDictionary<string, string> items, _, _) in finds)
        {
            foreach ((string mark, string item) in items)
            {
                FilePlace line = JsonPlaceFinder.FindName(contents, group, mark);
                int tiles = map.Marks.Count(found => found.Name == mark);

                if (!taken.Add(mark))
                {
                    yield return $"{line}: The mark '{mark}' in '{group}' has the name of something else that can be in an area. Give it "
                        + "another name.";
                }
                else if (tiles != 1)
                {
                    yield return $"{line}: The map has {tiles} tiles with the mark '{mark}', but '{group}' needs exactly one.";
                }

                if (!pictures.Items.Items.ContainsKey(item))
                {
                    yield return $"{line}: There is no item '{item}' in {ItemsFile.FileName}. The items are {ListNames(pictures.Items.Items.Keys)}.";
                }
            }
        }
    }

    /// <summary>The badger needs open ground, and enough soft ground to get stuck in. Without it nobody could win.</summary>
    private IEnumerable<string> FindWrongDen()
    {
        TileMark[] badgers = [.. map.Marks.Where(mark => mark.Name == AreaMark.Badger)];

        if (badgers.Length == 0)
        {
            yield break;
        }

        if (badgers.Length > 1)
        {
            yield return $"The map has {badgers.Length} tiles with the mark '{AreaMark.Badger}', but there is only one giant honey badger.";
        }

        BadgerDen den = BadgerDen.Find(map, (badgers[0].Column, badgers[0].Row));

        if (den.Columns < BadgerDen.LeastColumns || den.Rows < BadgerDen.LeastRows)
        {
            yield return $"{badgers[0].Place}: The largest rectangle of free tiles around the badger has {den.Columns} x {den.Rows} tiles, but it needs at "
                + $"least {BadgerDen.LeastColumns} x {BadgerDen.LeastRows} to fight there. Make more room.";
        }

        int softTiles = map.Marks.Count(mark => IsSoftGround(mark.Name) && den.Contains(mark.Column, mark.Row));

        if (softTiles < BadgerDen.LeastSoftTiles)
        {
            yield return $"{badgers[0].Place}: The open ground around the badger has {softTiles} tiles of soft ground, but it needs at least "
                + $"{BadgerDen.LeastSoftTiles}. The badger can only be hurt while it is stuck there. Add tiles with the mark '{AreaMark.SoftGround}'.";
        }
    }

    private bool IsSoftGround(string mark)
    {
        return mark == AreaMark.SoftGround || file.Buried?.ContainsKey(mark) == true;
    }

    private static string ListNames(IEnumerable<string> names)
    {
        return string.Join(", ", names.Order(StringComparer.Ordinal));
    }
}

// 261226_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;
using Shvlchck.Travel;

namespace Shvlchck.Games.DeepSett;

/// <summary>Where somebody arrives in an area.</summary>
/// <param name="Feet">Where the feet are, in tiles.</param>
/// <param name="Facing">The side to which they look.</param>
internal readonly record struct AreaPlace(Vector2 Feet, Facing Facing);

/// <summary>A place to walk through: which tiles are walls, and what the other ones are.</summary>
internal sealed class Area
{
    /// <summary>How far apart the places are that are checked between two others, in tiles. Nothing in an area is this thin.</summary>
    private const float SightCheckDistance = 1f / 16f;

    /// <summary>The first number is the column and the second one the row.</summary>
    private readonly string?[,] marks;

    /// <summary>The tiles with a fire.</summary>
    private readonly GroundBox[] campfires;

    /// <summary>The tiles where she has dug, and those with something that she has opened.</summary>
    private readonly HashSet<(int Column, int Row)> dug = [];
    private readonly HashSet<(int Column, int Row)> opened = [];

    /// <param name="name">The name of the area.</param>
    /// <param name="place">What it looks like there, such as <c>forest</c>.</param>
    /// <param name="map">The tiles and their marks. It must be closed on all sides.</param>
    /// <param name="start">Where the hero's feet are at first, in tiles.</param>
    public Area(string name, string place, TileMap map, Vector2 start)
    {
        Name = name;
        Place = place;
        Map = map;
        Start = start;
        marks = new string?[map.Columns, map.Rows];

        foreach (TileMark mark in map.Marks)
        {
            marks[mark.Column, mark.Row] = mark.Name;
        }

        Enemies = [.. map.Marks
            .Where(mark => AreaMark.Enemies.ContainsKey(mark.Name))
            .Select(mark => new EnemyHome(AreaMark.Enemies[mark.Name], (mark.Column, mark.Row)))];
        BadgerHome = map.Marks
            .Where(mark => mark.Name == AreaMark.Badger)
            .Select(mark => ((int Column, int Row)?)(mark.Column, mark.Row))
            .FirstOrDefault();
        campfires = [.. map.Marks
            .Where(mark => mark.Name == AreaMark.Campfire)
            .Select(GetTile)];
        Places = new Dictionary<string, AreaPlace> { [AreaMark.Start] = new(start, Facing.Down) };
    }

    /// <summary>Makes the same area with a map of its own, where nothing is dug or opened.</summary>
    private Area(Area other)
    {
        Name = other.Name;
        Place = other.Place;
        Map = other.Map.Copy();
        Start = other.Start;
        marks = other.marks;
        campfires = other.campfires;
        Enemies = other.Enemies;
        BadgerHome = other.BadgerHome;
        Exits = other.Exits;
        Places = other.Places;
        Villagers = other.Villagers;
        Buried = other.Buried;
        Chests = other.Chests;
        Doors = other.Doors;
    }

    public string Name { get; }

    /// <summary>Gets the name of the place that says which ground and walls show.</summary>
    public string Place { get; }

    public TileMap Map { get; }

    /// <summary>Gets where the hero's feet are at first, in tiles.</summary>
    public Vector2 Start { get; }

    /// <summary>Gets who lives where.</summary>
    public IReadOnlyList<EnemyHome> Enemies { get; }

    /// <summary>Gets the tile where the giant honey badger waits, or null when this is not its den.</summary>
    public (int Column, int Row)? BadgerHome { get; }

    /// <summary>Gets the ways to other areas, by the mark of their tiles.</summary>
    public IReadOnlyDictionary<string, AreaExit> Exits { get; init; } = new Dictionary<string, AreaExit>();

    /// <summary>Gets where somebody can arrive, by name. The start is always one of these places.</summary>
    public IReadOnlyDictionary<string, AreaPlace> Places { get; init; }

    /// <summary>
    /// Gets whom she can talk to here, in the order of the map: the villagers who live here, and the honeyguide when it has something to say.
    /// </summary>
    public IReadOnlyList<VillagerPlace> Villagers { get; init; } = [];

    /// <summary>Gets the items that lie below soft ground, by their tile.</summary>
    public IReadOnlyDictionary<(int Column, int Row), string> Buried { get; init; } = new Dictionary<(int Column, int Row), string>();

    /// <summary>Gets the items that are in chests, by the tile of the chest.</summary>
    public IReadOnlyDictionary<(int Column, int Row), string> Chests { get; init; } = new Dictionary<(int Column, int Row), string>();

    /// <summary>Gets the doors that can be opened, by their tile, with the item that each one needs.</summary>
    public IReadOnlyDictionary<(int Column, int Row), string> Doors { get; init; } = new Dictionary<(int Column, int Row), string>();

    /// <summary>Reads an area and checks what its marks mean.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="fileName">The file, such as <c>areas/test-area.json</c>.</param>
    /// <param name="pictures">Everything that can be in an area.</param>
    /// <exception cref="ShvlchckException">Thrown when the area has mistakes. The message lists them with their places.</exception>
    public static Area Load(GameData data, string fileName, AreaPictures pictures)
    {
        AreaFile file = data.Read(fileName, AreaFile.Format);
        TileMap map = TileMap.Load(data, fileName, file.Map, AreaFile.MapPath);
        map.IsSolidAboveAndBelow = true;

        IReadOnlyList<string> mistakes = new AreaCheck(file, data.ReadBytes(fileName), map, pictures).FindMistakes();

        if (mistakes.Count > 0)
        {
            throw DataMistake.In(fileName, mistakes);
        }

        Dictionary<string, AreaPlace> places = file.ListPlaces().ToDictionary(
            place => place.Name,
            place => new AreaPlace(map.Marks.Single(mark => mark.Name == place.Name).BottomCenter, place.Facing));

        Dictionary<string, (int Column, int Row)> tiles = map.Marks
            .DistinctBy(mark => mark.Name)
            .ToDictionary(mark => mark.Name, mark => (mark.Column, mark.Row));
        Dictionary<(int Column, int Row), string> FindTiles(IReadOnlyDictionary<string, string>? itemsByMark)
        {
            return (itemsByMark ?? new Dictionary<string, string>()).ToDictionary(item => tiles[item.Key], item => item.Value);
        }

        Area area = new(file.Name, file.Place, map, places[AreaMark.Start].Feet)
        {
            Exits = file.Exits ?? new Dictionary<string, AreaExit>(),
            Places = places,
            Villagers = [.. map.Marks
                .Where(mark => pictures.Villagers.Contains(mark.Name) || (mark.Name == AreaMark.Honeyguide && file.HoneyguideSays is not null))
                .Select(mark => new VillagerPlace(mark.Name, GetTile(mark)))],
            Buried = FindTiles(file.Buried),
            Chests = FindTiles(file.Chests),
            Doors = FindTiles(file.Doors),
        };

        // What the file names by marks of its own is from here on known by what it is.
        area.RenameMarks(area.Buried.Keys, AreaMark.SoftGround);
        area.RenameMarks(area.Chests.Keys, AreaMark.Chest);
        area.RenameMarks(area.Doors.Keys, AreaMark.Door);
        return area;
    }

    private void RenameMarks(IEnumerable<(int Column, int Row)> tiles, string mark)
    {
        foreach ((int column, int row) in tiles)
        {
            marks[column, row] = mark;
        }
    }

    /// <summary>Makes the same area with a map of its own, where the given tiles are dug and opened.</summary>
    /// <param name="dugTiles">Tiles where she has dug. Those where nothing can be dug any more are left out.</param>
    /// <param name="openedTiles">Tiles that she has opened, in the same way.</param>
    public Area Copy(IEnumerable<(int Column, int Row)> dugTiles, IEnumerable<(int Column, int Row)> openedTiles)
    {
        Area copy = new(this);

        foreach ((int column, int row) in dugTiles)
        {
            copy.Dig(column, row);
        }

        foreach ((int column, int row) in openedTiles)
        {
            copy.Open(column, row);
        }

        return copy;
    }

    /// <summary>Says whether a shovel can make a hole in a tile now.</summary>
    public bool CanDig(int column, int row)
    {
        return GetMark(column, row) is AreaMark.SoftGround or AreaMark.EarthHeap && !dug.Contains((column, row));
    }

    /// <summary>Digs in a tile. A heap of earth is then gone, and she can walk there. Nothing happens where nothing can be dug.</summary>
    /// <returns>Whether the area has changed around those who look for a way.</returns>
    public bool Dig(int column, int row)
    {
        if (!CanDig(column, row))
        {
            return false;
        }

        dug.Add((column, row));

        if (marks[column, row] != AreaMark.EarthHeap)
        {
            return false;
        }

        Map.SetShape(column, row, TileShape.Empty);
        return true;
    }

    /// <summary>Says whether a tile is soft ground, with a hole in it or without.</summary>
    public bool IsSoftGround(int column, int row)
    {
        return GetMark(column, row) == AreaMark.SoftGround;
    }

    /// <summary>Says whether there is a hole that she has dug in soft ground.</summary>
    public bool IsHole(int column, int row)
    {
        return IsSoftGround(column, row) && dug.Contains((column, row));
    }

    /// <summary>
    /// Fills a hole, so that she can dig there again. A hole in which something lay stays, because nobody may find the same thing twice.
    /// </summary>
    public void FillHole(int column, int row)
    {
        if (IsHole(column, row) && !Buried.ContainsKey((column, row)))
        {
            dug.Remove((column, row));
        }
    }

    /// <summary>Says whether there is a chest or a door in a tile that is still closed.</summary>
    public bool IsClosed(int column, int row)
    {
        return (Chests.ContainsKey((column, row)) || Doors.ContainsKey((column, row))) && !opened.Contains((column, row));
    }

    /// <summary>Opens a chest or a door. Through a door she can then walk. Nothing happens when nothing there is closed.</summary>
    /// <returns>Whether the area has changed around those who look for a way.</returns>
    public bool Open(int column, int row)
    {
        if (!IsClosed(column, row))
        {
            return false;
        }

        opened.Add((column, row));

        if (!Doors.ContainsKey((column, row)))
        {
            return false;
        }

        Map.SetShape(column, row, TileShape.Empty);
        return true;
    }

    /// <summary>Finds the closed chest or door that is nearest to a box, or null when none is near.</summary>
    /// <param name="box">The ground that somebody covers.</param>
    /// <param name="tiles">How far away its tile may be.</param>
    public (int Column, int Row)? FindClosedNear(in GroundBox box, float tiles)
    {
        (int Column, int Row)? nearest = null;
        float shortest = float.PositiveInfinity;

        for (int column = (int)MathF.Floor(box.LowerLeft.X - tiles); column < box.UpperRight.X + tiles; column++)
        {
            for (int row = (int)MathF.Floor(box.LowerLeft.Y - tiles); row < box.UpperRight.Y + tiles; row++)
            {
                GroundBox tile = GroundBox.Around(new Vector2(column + 0.5f, row + 0.5f), size: 1f);
                float distance = Fighting.Ground.GetLength(tile.Middle - box.Middle);

                if (distance < shortest && IsClosed(column, row) && tile.Grow(tiles).Overlaps(box))
                {
                    nearest = (column, row);
                    shortest = distance;
                }
            }
        }

        return nearest;
    }

    public IReadOnlySet<(int Column, int Row)> ListDug()
    {
        return new HashSet<(int Column, int Row)>(dug);
    }

    public IReadOnlySet<(int Column, int Row)> ListOpened()
    {
        return new HashSet<(int Column, int Row)>(opened);
    }

    /// <summary>Gives the name of what shows on a tile, which is another one when she has dug or opened something there.</summary>
    public string? GetShownMark(int column, int row)
    {
        string? mark = GetMark(column, row);

        if (mark is null)
        {
            return null;
        }

        if (dug.Contains((column, row)))
        {
            return AreaMark.Hole;
        }

        if (!opened.Contains((column, row)))
        {
            return mark;
        }

        return Doors.ContainsKey((column, row)) ? AreaMark.OpenDoor : AreaMark.OpenChest;
    }

    private static GroundBox GetTile(TileMark mark)
    {
        return GroundBox.Around(mark.BottomCenter + new Vector2(0f, 0.5f), size: 1f);
    }

    /// <summary>Gives the mark of the tile below a place, or null when it has none or is outside the area.</summary>
    public string? GetMark(Vector2 place)
    {
        return GetMark((int)MathF.Floor(place.X), (int)MathF.Floor(place.Y));
    }

    /// <summary>Gives the mark of a tile, or null when it has none or is outside the area.</summary>
    public string? GetMark(int column, int row)
    {
        return Map.Contains(column, row) ? marks[column, row] : null;
    }

    /// <summary>Says whether a tile is a wall. Something else that is solid, such as a tree or water, has a mark.</summary>
    public bool IsWall(int column, int row)
    {
        return Map.Contains(column, row) && Map.GetShape(column, row) == TileShape.Solid && marks[column, row] is null;
    }

    /// <summary>
    /// Says whether a tile stops what flies, and hides what is behind it. That is everything solid but water, and everything outside.
    /// </summary>
    public bool IsHigh(int column, int row)
    {
        return Map.GetShape(column, row) == TileShape.Solid && GetMark(column, row) != AreaMark.Water;
    }

    /// <summary>Says whether a campfire is near a box.</summary>
    /// <param name="box">The ground that somebody covers.</param>
    /// <param name="tiles">How far away it may be.</param>
    public bool IsCampfireNear(in GroundBox box, float tiles)
    {
        for (int index = 0; index < campfires.Length; index++)
        {
            if (campfires[index].Grow(tiles).Overlaps(box))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Finds the villager who is nearest to a box, or null when none is near.</summary>
    /// <param name="box">The ground that somebody covers.</param>
    /// <param name="tiles">How far away the tile of the villager may be.</param>
    public VillagerPlace? FindVillagerNear(in GroundBox box, float tiles)
    {
        VillagerPlace? nearest = null;
        float shortest = float.PositiveInfinity;

        for (int index = 0; index < Villagers.Count; index++)
        {
            VillagerPlace villager = Villagers[index];
            float distance = Fighting.Ground.GetLength(villager.Tile.Middle - box.Middle);

            if (distance < shortest && villager.Tile.Grow(tiles).Overlaps(box))
            {
                nearest = villager;
                shortest = distance;
            }
        }

        return nearest;
    }

    /// <summary>Says whether any part of a box is in a high tile.</summary>
    public bool IsHighAnywhere(in GroundBox box)
    {
        for (int column = (int)MathF.Floor(box.LowerLeft.X); column < box.UpperRight.X; column++)
        {
            for (int row = (int)MathF.Floor(box.LowerLeft.Y); row < box.UpperRight.Y; row++)
            {
                if (IsHigh(column, row))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Says whether nothing high is on the straight line between two places.</summary>
    public bool IsSightFree(Vector2 from, Vector2 to)
    {
        Vector2 way = to - from;
        int checks = (int)MathF.Ceiling(MathF.Max(MathF.Abs(way.X), MathF.Abs(way.Y)) / SightCheckDistance);

        for (int check = 0; check < checks; check++)
        {
            Vector2 place = from + (way * ((float)check / checks));

            if (IsHigh((int)MathF.Floor(place.X), (int)MathF.Floor(place.Y)))
            {
                return false;
            }
        }

        return true;
    }
}

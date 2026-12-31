// 261231_code
// 261231_documentation
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Inventory;
using Shvlchck.InventoryViews;
using Shvlchck.LevelPlans;
using Shvlchck.Numbers;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;

namespace Shvlchck.Games.CommonGround.Cellar;

/// <summary>
/// The rules of the cellar: rooms that are put together anew each time, things that lie in them, a bag for them and a chest in the last room. What
/// somebody wears changes how fast they are and how far they see.
/// </summary>
internal sealed class CellarField : IInventoryGame
{
    public const string ThingsFileName = "cellar/placeholder_things.json";
    public const string PageFileName = "cellar/placeholder_bag-page.json";

    private const string Speed = "speed";
    private const string Light = "light";
    private const string StartMark = "start";
    private const string WayMark = "way";

    private readonly CellarTexts texts;
    private readonly RandomNumbers random;
    private readonly int stepsPerSecond;
    private readonly Dictionary<string, TileMap> maps;
    private readonly LevelPlanMaker maker;
    private readonly int worn;
    private readonly int bag;
    private readonly int chest;
    private int countedChanges;

    public CellarField(GameData data, CellarTexts texts, RandomNumbers random, int stepsPerSecond)
    {
        this.texts = texts;
        this.random = random;
        this.stepsPerSecond = stepsPerSecond;
        File = data.Read(CellarFile.FileName, CellarFile.Format);
        Things = InventoryFile.Load(data, ThingsFileName);
        Grids = Things.CreateGrids();
        PageLook = InventoryLookFile.Load(data, PageFileName, Grids.Grids);
        worn = Things.GetGridNumber("worn");
        chest = Things.GetGridNumber("chest");
        bag = Things.GetGridNumber("bag");
        maps = File.Rooms.ToDictionary(room => room.Key, room => LoadMap(data, room.Key, room.Value));
        LevelPlanRoom[] rooms = [.. maps.Select(map => new LevelPlanRoom(map.Key, File.Rooms[map.Key].Kind, Levels: null, map.Value.FindMarks(WayMark).Count()))];
        LevelPlanRulesCheck.ThrowIfWrong(data, CellarFile.FileName, "plan", File.Plan, rooms);
        ThrowIfNamesAreWrong();
        maker = new LevelPlanMaker(File.Plan, rooms);
        Begin();
    }

    public CellarFile File { get; }

    public InventoryFile Things { get; }

    public InventoryLookFile PageLook { get; }

    /// <summary>What the player wears and carries, and what is in the chest.</summary>
    public ThingGrids Grids { get; }

    public LevelPlan Plan { get; private set; }

    /// <summary>The room, and the ways that lead out of it.</summary>
    public LevelPlanPlace Place { get; private set; }

    public TileMap Map { get; private set; }

    public Walker Walker { get; private set; }

    /// <summary>What lies in the room.</summary>
    public GroundThings Ground { get; private set; }

    /// <summary>Where the open ways are, from left to right.</summary>
    public IReadOnlyList<Vector2> Ways { get; private set; } = [];

    /// <summary>Where the chest stands, or null when it is not in this room.</summary>
    public Vector2? ChestPlace { get; private set; }

    /// <summary>Counts the rooms, so that the picture notices a new one.</summary>
    public int VisitNumber { get; private set; }

    /// <summary>The page with the bag while it is open, or null.</summary>
    public InventoryPage? Page { get; private set; }

    /// <summary>The names of what the player wears.</summary>
    public List<string> WornThings { get; } = [];

    /// <summary>How many tiles the lamp reaches.</summary>
    public float LightReach { get; private set; }

    /// <summary>How many of the wanted things are in the chest.</summary>
    public int CountInChest => Grids.Count(chest, File.WantedThing);

    public bool IsWon => CountInChest >= File.WantedCount;

    public bool IsNearChest => ChestPlace is Vector2 place && Vector2.Distance(place, Walker.Feet) <= File.OpensWithinTiles;

    /// <summary>Goes on by one step. Everything waits while the page with the bag is open.</summary>
    /// <param name="way">Where the player steers.</param>
    /// <param name="input">What the player does with the bag.</param>
    public void Step(Vector2 way, in InventoryInput input)
    {
        if (Page is not null)
        {
            Page = Page.Step(input) ? null : Page;
        }
        else if (input.Command == InventoryCommand.Close)
        {
            // The key that closes the page also opens it.
            Page = new InventoryPage(Grids, PageLook, this);
        }
        else
        {
            Walker.Step(way);
            Ground.Step(Walker.Feet);
            TakeWay();
        }

        if (countedChanges != Grids.ChangeCount)
        {
            CountNumbers(Walker.Feet, Walker.Facing.GetDirection());
        }
    }

    public bool IsOpen(int grid)
    {
        return grid != chest || IsNearChest;
    }

    public int FindGoal(SquarePlace place)
    {
        return place.Grid == bag ? chest : bag;
    }

    public InventoryReply Use(SquarePlace place)
    {
        return InventoryReply.From(Grids.Send(place, place.Grid == worn ? bag : worn));
    }

    public InventoryReply PutDown(SquarePlace place)
    {
        MoveAnswer answer = Grids.Take(place, out ThingStack taken);

        if (answer == MoveAnswer.Done)
        {
            Ground.Lay(taken, Walker.Feet, isPutDown: true);
        }

        return InventoryReply.From(answer);
    }

    /// <summary>Makes a new cellar. The player keeps everything, and so does the chest.</summary>
    [MemberNotNull(nameof(Plan), nameof(Place), nameof(Map), nameof(Walker), nameof(Ground))]
    private void Begin()
    {
        Plan = maker.Make(random.NextInteger(0, int.MaxValue));
        Enter(Plan.Places[0]);
    }

    [MemberNotNull(nameof(Place), nameof(Map), nameof(Walker), nameof(Ground))]
    private void Enter(LevelPlanPlace place)
    {
        Place = place;
        VisitNumber++;
        Map = place.IsMirrored ? maps[place.Room].Mirror() : maps[place.Room];
        ChestPlace = Map.FindMarks("chest").Select(mark => (Vector2?)mark.Middle).FirstOrDefault();

        // The way out of the last room leads into a new cellar.
        Ways = [.. Map.FindMarks(WayMark).OrderBy(mark => mark.Column).Take(Math.Max(1, place.LeadsTo.Count)).Select(mark => mark.BottomCenter)];
        Ground = new GroundThings(Grids, bag, File.WithinTiles);
        LayThings();
        CountNumbers(Map.FindMarks(StartMark).First().Middle, Vector2.UnitY);
    }

    private void LayThings()
    {
        RandomNumbers chance = new(Plan.GetSeed(Place.Number));
        string[] possible = [.. File.Lying[Place.Kind].Where(thing => thing == File.WantedThing || new[] { worn, bag, chest }.All(grid => Grids.Count(grid, thing) == 0))];

        foreach (TileMark mark in Map.FindMarks("thing").Where(_ => possible.Length > 0))
        {
            Ground.Lay(new ThingStack(chance.Pick(possible)), mark.Middle);
        }
    }

    private void TakeWay()
    {
        int way = 0;

        while (way < Ways.Count && Vector2.Distance(Walker.Feet, Ways[way]) > File.WithinTiles)
        {
            way++;
        }

        if (way < Place.LeadsTo.Count)
        {
            Enter(Plan.Places[Place.LeadsTo[way]]);
        }
        else if (way < Ways.Count)
        {
            Begin();
        }
    }

    /// <summary>What somebody wears counts at once, so there is a new walker with the new speed at the same place.</summary>
    [MemberNotNull(nameof(Walker))]
    private void CountNumbers(Vector2 feet, Vector2 direction)
    {
        countedChanges = Grids.ChangeCount;
        WornThings.Clear();
        WornThings.AddRange(Grids.GetSquares(worn).ToArray().Where(stack => !stack.IsEmpty).Select(stack => stack.Thing));
        NumberSource[] sources = [.. WornThings.Select(thing => new NumberSource(thing, Group: 0, Count: 1, File.Worn.GetValueOrDefault(thing, [])))];
        IReadOnlyDictionary<string, NumberResult> numbers = NumberCounter.Count(File.Numbers, sources);
        LightReach = numbers[Light].Value;
        Walker = new Walker(Map, File.Walk with { TilesPerSecond = numbers[Speed].Value }, feet, stepsPerSecond);
        Walker.TurnTo(direction);
    }

    private TileMap LoadMap(GameData data, string name, CellarRoom room)
    {
        TileMap map = TileMap.Load(data, CellarFile.FileName, new TileMapEntry { Legend = File.Legend, Rows = room.Rows }, $"rooms.{name}");
        map.IsSolidAboveAndBelow = true;
        return map.FindMarks(StartMark).Any() && map.FindMarks(WayMark).Any()
            ? map
            : throw DataMistake.In(CellarFile.FileName, $"The room '{name}' needs a tile with the mark 'start', and one with 'way'.");
    }

    /// <summary>No schema can compare the names of two files.</summary>
    private void ThrowIfNamesAreWrong()
    {
        IEnumerable<string> things = File.Worn.Keys.Concat(File.Lying.Values.SelectMany(lying => lying)).Append(File.WantedThing);
        IEnumerable<string> numbers = File.Worn.Values.SelectMany(changes => changes).Select(change => change.Number).Append(Speed).Append(Light);
        IEnumerable<string> mistakes =
        [
            .. things.Where(name => !Things.Things.ContainsKey(name)).Select(name => $"There is no thing '{name}' in {ThingsFileName}."),
            .. File.Plan.Kinds.Keys.Where(kind => !File.Lying.ContainsKey(kind)).Select(kind => $"'lying' needs an entry for the kind '{kind}'."),
            .. numbers.Where(name => !File.Numbers.ContainsKey(name)).Select(name => $"'numbers' needs an entry for '{name}'."),
            .. numbers.Where(name => !texts.Numbers.ContainsKey(name)).Select(name => $"The texts in {CellarLook.FileName} have none for '{name}'."),
        ];

        if (mistakes.FirstOrDefault() is string mistake)
        {
            throw DataMistake.In(CellarFile.FileName, mistake);
        }
    }
}

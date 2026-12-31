// 261226_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Items;
using Shvlchck.SavedGames;
using Shvlchck.TopDown;

namespace Shvlchck.Games.DeepSett;

/// <summary>One game from its beginning to its end, in one slot. It knows which of the remembered things mean what in this game.</summary>
internal sealed class Playthrough
{
    /// <summary>How many games a player can keep.</summary>
    public const int SlotCount = 3;

    /// <summary>The name of the number of hits that she can still take.</summary>
    public const string HitsLeft = "hitsLeft";

    /// <summary>The tiles where an enemy lived whom she has beaten.</summary>
    public const string Beaten = "beaten";

    /// <summary>The tiles where she has dug.</summary>
    public const string Dug = "dug";

    /// <summary>The tiles with something that she has opened.</summary>
    public const string Opened = "opened";

    /// <summary>The fact that the giant honey badger was driven off.</summary>
    public const string BadgerDrivenOff = "badger-driven-off";

    /// <summary>The fact with which the story ends. A conversation sets it.</summary>
    public const string HeardTheEnd = "heard-the-end";

    /// <summary>A fact begins with this when it says that she has been in an area. The name of the area's file follows.</summary>
    private const string VisitedPrefix = "visited-";

    private readonly SaveSlots slots;
    private SavedGame? saved;

    /// <param name="slots">Where to save.</param>
    /// <param name="choice">The slot, and whether to go on with what is in it.</param>
    public Playthrough(SaveSlots slots, GameChoice choice)
    {
        this.slots = slots;
        Slot = choice.Slot;
        saved = choice.IsNew ? null : slots.GetGame(choice.Slot);
        Memory = CreateMemory();
    }

    /// <summary>Gets the slot, where 0 is the first one.</summary>
    public int Slot { get; }

    /// <summary>Gets the facts and everything else that has to be remembered. After she was beaten it is another one.</summary>
    public GameMemory Memory { get; private set; }

    /// <summary>Gets the file of the area where the game goes on, or null for a new game.</summary>
    public string? SavedArea => saved?.AreaPath;

    /// <summary>Lists the facts that the game itself sets. Conversations set all others.</summary>
    /// <param name="areaFileNames">The files of all areas.</param>
    /// <param name="itemIds">The names of all items that she can get.</param>
    public static IEnumerable<string> ListOwnFacts(IEnumerable<string> areaFileNames, IEnumerable<string> itemIds)
    {
        return areaFileNames.Select(GetVisitedFact).Concat(itemIds.Select(Inventory.GetFoundFact)).Append(BadgerDrivenOff);
    }

    /// <summary>
    /// Remembers that she was in an area, whom she has beaten there, what she has dug and opened, and how many hits she has left.
    /// </summary>
    public void Remember(string areaFileName, AreaRun run)
    {
        Memory.AddFact(GetVisitedFact(areaFileName));
        Memory.SetNumber(HitsLeft, run.Hero.HitsLeft);
        Memory.SetTiles(areaFileName, Beaten, run.ListBeatenHomes());
        // Nothing that was once dug or opened is forgotten.
        Memory.SetTiles(areaFileName, Dug, [.. Memory.GetTiles(areaFileName, Dug).Union(run.Area.ListDug())]);
        Memory.SetTiles(areaFileName, Opened, [.. Memory.GetTiles(areaFileName, Opened).Union(run.Area.ListOpened())]);
    }

    /// <summary>Saves the game as it is now.</summary>
    public void Save(string areaFileName, AreaRun run)
    {
        Remember(areaFileName, run);
        Vector2 feet = run.Hero.Feet;
        saved = slots.Save(Slot, Memory, new SavedPlace(run.Area.Name, areaFileName, feet.X, feet.Y, run.Hero.Walker.Facing.ToString()));
    }

    /// <summary>Forgets everything since the last save, because she was beaten.</summary>
    public void GoBackToLastSave()
    {
        Memory = CreateMemory();
    }

    /// <summary>Finds how she comes to a place of an area.</summary>
    /// <param name="areaFileName">The file of the area.</param>
    /// <param name="place">Where she arrives.</param>
    /// <param name="items">Everything that she can carry, because some of it lets her take more hits.</param>
    public AreaBeginning Arrive(string areaFileName, AreaPlace place, ItemsFile items)
    {
        return new AreaBeginning(place.Feet, place.Facing)
        {
            HitsLeft = Memory.GetNumber(HitsLeft),
            BeatenHomes = Memory.GetTiles(areaFileName, Beaten),
            DugTiles = Memory.GetTiles(areaFileName, Dug),
            OpenedTiles = Memory.GetTiles(areaFileName, Opened),
            ExtraHits = new Inventory(items, Memory).ExtraHits,
        };
    }

    /// <summary>
    /// Finds how the saved game goes on. When another version of the game has changed the area, so that there is no room for her or not
    /// even the area anymore, she is at its start.
    /// </summary>
    /// <param name="areaFileName">The file of the area, which is the first one when the saved one is gone.</param>
    /// <param name="area">The area.</param>
    /// <param name="walk">Her box, which must have room.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <param name="items">Everything that she can carry.</param>
    public AreaBeginning Continue(string areaFileName, Area area, WalkSettings walk, int stepsPerSecond, ItemsFile items)
    {
        // She can stand where a door was opened or a heap dug away.
        Area asSaved = area.Copy(Memory.GetTiles(areaFileName, Dug), Memory.GetTiles(areaFileName, Opened));
        AreaPlace place = FindSavedPlace(areaFileName, asSaved, walk, stepsPerSecond) ?? area.Places[AreaMark.Start];
        return Arrive(areaFileName, place, items);
    }

    private AreaPlace? FindSavedPlace(string areaFileName, Area area, WalkSettings walk, int stepsPerSecond)
    {
        if (saved is null || saved.AreaPath != areaFileName)
        {
            return null;
        }

        Vector2 feet = new(saved.X, saved.Y);
        Facing facing = Enum.TryParse(saved.Direction, out Facing savedFacing) && Enum.IsDefined(savedFacing) ? savedFacing : Facing.Down;
        return new Walker(area.Map, walk, feet, stepsPerSecond).IsFree ? new AreaPlace(feet, facing) : null;
    }

    private static string GetVisitedFact(string areaFileName)
    {
        return VisitedPrefix + Path.GetFileNameWithoutExtension(areaFileName);
    }

    private GameMemory CreateMemory()
    {
        return saved is null ? new GameMemory() : new GameMemory(saved);
    }
}

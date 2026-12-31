// 261226_code
// 261226_documentation
using System.Collections.Frozen;
using Shvlchck.Games.DeepSett.Fighting;

namespace Shvlchck.Games.DeepSett;

/// <summary>
/// The marks of tiles that the code knows. All others only choose a picture, and are named in the files in <c>world/</c> and, for
/// villagers, in <c>look.json</c>.
/// </summary>
internal static class AreaMark
{
    /// <summary>Where the hero stands at first.</summary>
    public const string Start = "start";

    /// <summary>Something flat that nobody can walk on. Whatever flies goes over it, and everybody sees past it.</summary>
    public const string Water = "water";

    /// <summary>Ground that a shovel can dig in.</summary>
    public const string SoftGround = "soft-ground";

    /// <summary>Another tile of a thing that covers several, such as a house. The thing's own mark is on its lower left tile.</summary>
    public const string Covered = "covered";

    /// <summary>Where the honeyguide sits.</summary>
    public const string Honeyguide = "honeyguide";

    /// <summary>Where the giant honey badger waits. It fights on the open ground around this tile.</summary>
    public const string Badger = "badger";

    /// <summary>A thing beside which she can rest.</summary>
    public const string Campfire = "campfire";

    /// <summary>A heap of loose earth that is in the way. A shovel can dig it away.</summary>
    public const string EarthHeap = "earth-heap";

    /// <summary>What shows where she has dug.</summary>
    public const string Hole = "hole";

    /// <summary>A chest that has something in it, and how it shows when it is open.</summary>
    public const string Chest = "chest";
    public const string OpenChest = "chest-open";

    /// <summary>A door that needs an item, and how it shows when it is open.</summary>
    public const string Door = "door";
    public const string OpenDoor = "door-open";

    /// <summary>Gets the marks of the tiles where an enemy lives.</summary>
    public static FrozenDictionary<string, EnemyKind> Enemies { get; } = new Dictionary<string, EnemyKind>
    {
        ["rat"] = EnemyKind.Rat,
        ["boar"] = EnemyKind.Boar,
        ["toad"] = EnemyKind.Toad,
    }.ToFrozenDictionary();
}

// 261226_code
// 261226_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>What an item is good for.</summary>
[JsonConverter(typeof(DataEnumConverter<ItemKind>))]
internal enum ItemKind
{
    /// <summary>Opens the doors that need it. She keeps it.</summary>
    Key,

    /// <summary>Something that a quest asks for.</summary>
    Quest,

    /// <summary>Gives hits back when she eats it, and is then gone. She can have several.</summary>
    Food,

    /// <summary>Lets her take one more hit for as long as she has it. She can have several.</summary>
    Comb,
}

/// <summary>The contents of <c>items.json</c>: everything that she can carry, and what conversations give her.</summary>
internal sealed record ItemsFile
{
    public const string FileName = "items.json";

    /// <summary>The names of the groups, for finding the place of a mistake.</summary>
    public const string ItemsPath = "items";
    public const string GiftsPath = "gifts";
    public const string TakenPath = "taken";

    public static DataFormat<ItemsFile> Format { get; } = new(
        "items", version: 1, "Everything that the hero can carry.", DeepSettJson.Default.ItemsFile);

    [DataValue(
        "The items, by names of your own with lowercase letters, digits and hyphens, such as 'gate-key'. The inventory lists them in this "
            + "order. Saved games keep these names, so do not change one without a reason.")]
    public required IReadOnlyDictionary<string, ItemEntry> Items { get; init; }

    [DataValue(
        "The items that conversations give, by a fact. When a part of a conversation sets the fact and it was not set before, she gets the "
            + "item.")]
    public IReadOnlyDictionary<string, string>? Gifts { get; init; }

    [DataValue("The items that conversations take away, by a fact, in the same way as 'gifts'. All of them go, also when she has several.")]
    public IReadOnlyDictionary<string, string>? Taken { get; init; }
}

/// <summary>One thing that she can carry.</summary>
internal sealed record ItemEntry
{
    [DataValue("What it is good for.")]
    public required ItemKind Kind { get; init; }

    [DataValue("Its name, as the player sees it. It has to fit in one line of the inventory.")]
    public required string Name { get; init; }

    [DataValue("What the inventory says about it when it is selected.")]
    public required string About { get; init; }

    [DataValue("How many hits she gets back when she eats it. Only for the kind 'food', which needs it.", Minimum = 1, Maximum = 100)]
    public int? Heals { get; init; }
}

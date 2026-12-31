// 261226_code
// 261226_documentation
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.SavedGames;

namespace Shvlchck.Games.DeepSett.Items;

/// <summary>One line of the inventory.</summary>
/// <param name="Id">The name of the item in <c>items.json</c>.</param>
/// <param name="Item">What it is.</param>
/// <param name="Count">How many of it she has.</param>
internal readonly record struct HeldItem(string Id, ItemEntry Item, int Count);

/// <summary>
/// What she carries. All of it is in the memory of the game, so it is saved with it, and is forgotten again together with everything
/// else when she is beaten.
/// </summary>
/// <param name="items">Everything that she can carry.</param>
/// <param name="memory">The memory of the game that is played.</param>
internal sealed class Inventory(ItemsFile items, GameMemory memory)
{
    /// <summary>A fact begins with this when it says that she has had an item. The name of the item follows.</summary>
    private const string FoundPrefix = "found-";

    /// <summary>The number of an item in the memory has a name that begins with this.</summary>
    private const string CountPrefix = "item-";

    /// <summary>Gives the fact that is set when she first gets an item. It stays set when the item is gone again.</summary>
    public static string GetFoundFact(string id)
    {
        return FoundPrefix + id;
    }

    /// <summary>Gives how many of an item she has.</summary>
    public int Count(string id)
    {
        return memory.GetNumber(CountPrefix + id) ?? 0;
    }

    public bool Has(string id)
    {
        return Count(id) > 0;
    }

    /// <summary>Gets how many more hits she can take because of the combs that she has.</summary>
    public int ExtraHits => items.Items.Where(item => item.Value.Kind == ItemKind.Comb).Sum(item => Count(item.Key));

    /// <summary>Puts one of an item in. A key or a quest thing that she already has stays one.</summary>
    /// <param name="id">The name of the item, which <c>items.json</c> has.</param>
    /// <returns>Whether she has one more now.</returns>
    public bool Add(string id)
    {
        bool isOnlyOne = items.Items[id].Kind is ItemKind.Key or ItemKind.Quest;

        if (isOnlyOne && Has(id))
        {
            return false;
        }

        memory.SetNumber(CountPrefix + id, Count(id) + 1);
        memory.AddFact(GetFoundFact(id));
        return true;
    }

    /// <summary>Takes one of an item out. Nothing happens when she has none.</summary>
    public void RemoveOne(string id)
    {
        if (Has(id))
        {
            memory.SetNumber(CountPrefix + id, Count(id) - 1);
        }
    }

    /// <summary>Takes all of an item out.</summary>
    public void RemoveAll(string id)
    {
        if (Has(id))
        {
            memory.SetNumber(CountPrefix + id, 0);
        }
    }

    /// <summary>Lists what she has, in the order of <c>items.json</c>.</summary>
    public IReadOnlyList<HeldItem> ListHeld()
    {
        return [.. items.Items.Where(item => Has(item.Key)).Select(item => new HeldItem(item.Key, item.Value, Count(item.Key)))];
    }
}

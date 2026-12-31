// 261226_code
// 261226_documentation
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.DeepSett.Items;

/// <summary>The pages of the inventory screen.</summary>
internal enum InventoryPage
{
    Items,
    Quests,
}

/// <summary>What the player does on the inventory screen during one step.</summary>
/// <param name="IsUp">Whether the line above is wanted.</param>
/// <param name="IsDown">Whether the line below is wanted.</param>
/// <param name="IsOtherPage">Whether the other page is wanted. There are two, so left and right both lead there.</param>
/// <param name="IsSelect">Whether the selected item is to be used.</param>
/// <param name="IsClose">Whether the screen is to be closed.</param>
internal readonly record struct InventoryInput(bool IsUp, bool IsDown, bool IsOtherPage, bool IsSelect, bool IsClose);

/// <summary>
/// The screen with what she carries and what there is to do. While it shows, everything stands still. It knows nothing about keys and
/// pictures.
/// </summary>
internal sealed class InventoryScreen
{
    private readonly Inventory inventory;
    private IReadOnlyList<HeldItem> held;

    /// <param name="inventory">What she carries.</param>
    /// <param name="visibleLines">How many items show at once.</param>
    public InventoryScreen(Inventory inventory, int visibleLines)
    {
        this.inventory = inventory;
        held = inventory.ListHeld();
        List = new ScrollingList(visibleLines, held.Count);
    }

    public InventoryPage Page { get; private set; }

    /// <summary>Gets which items show, and which one is selected.</summary>
    public ScrollingList List { get; }

    /// <summary>Gets what she carries, in the order of the list.</summary>
    public IReadOnlyList<HeldItem> Held => held;

    /// <summary>Gets the selected item, or null when she carries nothing.</summary>
    public HeldItem? Selected => held.Count > 0 ? held[List.Selected] : null;

    /// <summary>Gets whether the player closed the screen.</summary>
    public bool IsOver { get; private set; }

    /// <summary>Gets or sets what to say below the list, such as that something was eaten. It goes away with the next button.</summary>
    public string? Message { get; set; }

    /// <summary>Plays one step.</summary>
    /// <returns>The item that the player wants to use, or null.</returns>
    public HeldItem? Step(in InventoryInput input)
    {
        if (input.IsClose)
        {
            IsOver = true;
            return null;
        }

        if (input.IsUp || input.IsDown || input.IsOtherPage || input.IsSelect)
        {
            Message = null;
        }

        if (input.IsOtherPage)
        {
            Page = Page == InventoryPage.Items ? InventoryPage.Quests : InventoryPage.Items;
            return null;
        }

        if (Page != InventoryPage.Items)
        {
            return null;
        }

        List.MoveBy((input.IsDown ? 1 : 0) - (input.IsUp ? 1 : 0));
        return input.IsSelect ? Selected : null;
    }

    /// <summary>Lists the items again, after one of them was used up.</summary>
    public void Refresh()
    {
        held = inventory.ListHeld();
        List.SetCount(held.Count);
    }

    public void ReportState(GameState state)
    {
        state.Add("page", Page);
        state.Add("selected", Selected?.Id);
        state.Add("firstVisible", List.FirstVisible);
        state.Add("message", Message);
        state.AddList("shown", Enumerable.Range(List.FirstVisible, List.ShownCount), (group, index) =>
        {
            group.Add("item", held[index].Id);
            group.Add("count", held[index].Count);
        });
    }
}

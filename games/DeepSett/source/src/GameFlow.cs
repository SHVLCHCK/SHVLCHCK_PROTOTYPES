// 261226_code
// 261226_documentation
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Menus;
using Shvlchck.SavedGames;

namespace Shvlchck.Games.DeepSett;

/// <summary>What the player sees.</summary>
internal enum GameScreen
{
    Title,

    /// <summary>All saved games.</summary>
    Slots,

    /// <summary>What can be done with one of them.</summary>
    Slot,
    Playing,
    Paused,

    /// <summary>What the player sees once, when the story has ended.</summary>
    Ending,
}

/// <summary>Which game the player wants to play.</summary>
/// <param name="Slot">Its slot, where 0 is the first one.</param>
/// <param name="IsNew">Whether it begins from the start. Otherwise the saved game goes on.</param>
internal readonly record struct GameChoice(int Slot, bool IsNew);

/// <summary>Leads from the title screen into the game and back. It knows nothing about keys, pictures or the area.</summary>
internal sealed class GameFlow
{
    private const string SlotWord = "{slot}";
    private const string TitleWord = "{title}";

    private readonly SaveSlots slots;
    private MenusFile menus;

    /// <summary>The slot whose screen shows.</summary>
    private int shownSlot;

    /// <summary>For how many more steps the menu only shows, so that a press that was meant for the game does not choose.</summary>
    private int stepsBeforeChoosing;

    /// <exception cref="ShvlchckException">Thrown when a menu has a mistake, such as no lines.</exception>
    public GameFlow(MenusFile menus, SettingsKeeper settings, SaveSlots slots)
    {
        Settings = settings;
        this.slots = slots;
        UseMenus(menus);
    }

    public SettingsKeeper Settings { get; }

    public GameScreen Screen { get; private set; } = GameScreen.Title;

    /// <summary>Gets the menu on the screen, or null while playing.</summary>
    public Menu<MenuAction>? Menu { get; private set; }

    /// <summary>Gets the game that the player chose in the last step, or null.</summary>
    public GameChoice? Chosen { get; private set; }

    /// <summary>Gets whether the player left the game for the title screen in the last step.</summary>
    public bool HasLeftGame { get; private set; }

    /// <summary>Gets whether the player asked for the licenses in the last step.</summary>
    public bool AreLicensesRequested { get; private set; }

    public bool IsQuitRequested { get; private set; }

    /// <summary>Gets whether another line of a menu was selected, or a setting changed, in the last step.</summary>
    public bool HasMovedInMenu { get; private set; }

    /// <summary>Gets whether something of a menu was chosen, opened or closed by the player in the last step.</summary>
    public bool HasChosenInMenu { get; private set; }

    /// <summary>Uses other menus from now on, and stays on the same screen.</summary>
    /// <exception cref="ShvlchckException">Thrown when a menu has a mistake, such as no lines. Then nothing changes.</exception>
    [MemberNotNull(nameof(menus))]
    public void UseMenus(MenusFile newMenus)
    {
        // A mistake in a menu is found now, and not when the player gets there.
        foreach (MenuScreen<MenuAction> screen in new[] { newMenus.Title, newMenus.Slots, newMenus.Slot, newMenus.Paused, newMenus.Ending })
        {
            _ = new Menu<MenuAction>(screen, newMenus.Style, Settings);
        }

        menus = newMenus;
        Menu = CreateMenu(Screen);
    }

    /// <summary>Plays one step of the menus.</summary>
    /// <param name="input">What the player does in the menus.</param>
    /// <returns>Whether the game goes on in this step. One press of a button never does something in both.</returns>
    public bool Step(in MenuInput input)
    {
        Chosen = null;
        HasLeftGame = false;
        AreLicensesRequested = false;
        HasMovedInMenu = false;
        HasChosenInMenu = false;

        if (stepsBeforeChoosing > 0)
        {
            stepsBeforeChoosing--;
            return false;
        }

        if (Menu is not null)
        {
            StepMenu(Menu, input);
            return false;
        }

        if (input.IsPausePressed || input.WasFocusLost)
        {
            HasChosenInMenu = input.IsPausePressed;
            Open(GameScreen.Paused);
            return false;
        }

        return true;
    }

    /// <summary>Goes back to the title screen, because the chosen game could not begin.</summary>
    public void ShowTitle()
    {
        Open(GameScreen.Title);
    }

    /// <summary>Shows that the story has ended. The player can go on playing afterward.</summary>
    /// <param name="stepsBeforeAChoice">For how many steps nothing can be chosen.</param>
    public void ShowEnding(int stepsBeforeAChoice)
    {
        Open(GameScreen.Ending);
        stepsBeforeChoosing = stepsBeforeAChoice;
    }

    private void StepMenu(Menu<MenuAction> menu, in MenuInput input)
    {
        if (input.IsBackPressed || (input.IsPausePressed && Screen == GameScreen.Paused))
        {
            HasChosenInMenu = Screen != GameScreen.Title;
            GoBack();
            return;
        }

        MenuResponse<MenuAction> response = menu.Step(input);
        HasMovedInMenu = response.HasMoved;
        HasChosenInMenu = response.HasChosen;

        if (response.Chosen is MenuAction action)
        {
            Do(action, menu.SelectedIndex);
        }
    }

    private void GoBack()
    {
        switch (Screen)
        {
            case GameScreen.Paused or GameScreen.Ending:
                Open(GameScreen.Playing);
                break;

            case GameScreen.Slots:
                Open(GameScreen.Title);
                break;

            case GameScreen.Slot:
                Open(GameScreen.Slots);
                break;
        }
    }

    /// <param name="action">What the chosen line does.</param>
    /// <param name="line">The number of the line. The lines of the slots come first on their screen.</param>
    private void Do(MenuAction action, int line)
    {
        switch (action)
        {
            case MenuAction.Play when slots.FirstEmpty is int slot:
                Choose(new GameChoice(slot, IsNew: true));
                break;

            case MenuAction.ContinueNewest when slots.Newest is int slot:
                Choose(new GameChoice(slot, IsNew: false));
                break;

            case MenuAction.ContinueSlot:
                Choose(new GameChoice(shownSlot, IsNew: false));
                break;

            case MenuAction.StartOver:
                Choose(new GameChoice(shownSlot, IsNew: true));
                break;

            case MenuAction.ChooseSlot when slots.GetState(line) == SlotState.Empty:
                Choose(new GameChoice(line, IsNew: true));
                break;

            case MenuAction.ChooseSlot:
                shownSlot = line;
                Open(GameScreen.Slot);
                break;

            case MenuAction.Slots:
                Open(GameScreen.Slots);
                break;

            case MenuAction.Continue:
                Open(GameScreen.Playing);
                break;

            case MenuAction.Title:
                HasLeftGame = Screen is GameScreen.Paused or GameScreen.Ending;
                Open(GameScreen.Title);
                break;

            case MenuAction.Licenses:
                AreLicensesRequested = true;
                break;

            case MenuAction.Quit:
                IsQuitRequested = true;
                break;
        }
    }

    private void Choose(GameChoice choice)
    {
        Chosen = choice;
        Open(GameScreen.Playing);
    }

    private void Open(GameScreen screen)
    {
        // A menu saves while nothing is held down, so a change can still be waiting when the player leaves it.
        Settings.Save();
        Screen = screen;
        Menu = CreateMenu(screen);
    }

    private Menu<MenuAction>? CreateMenu(GameScreen screen)
    {
        MenuScreen<MenuAction>? menuScreen = screen switch
        {
            GameScreen.Title => menus.Title with { Items = [.. menus.Title.Items.Where(IsUsefulOnTitle)] },
            GameScreen.Slots => CreateSlotsScreen(),
            GameScreen.Slot => CreateSlotScreen(),
            GameScreen.Paused => menus.Paused,
            GameScreen.Ending => menus.Ending,
            _ => null,
        };
        return menuScreen is null ? null : new Menu<MenuAction>(menuScreen, menus.Style, Settings);
    }

    private bool IsUsefulOnTitle(MenuItem<MenuAction> item)
    {
        return item.Action switch
        {
            MenuAction.Play => slots.Newest is null && slots.FirstEmpty is not null,
            MenuAction.ContinueNewest => slots.Newest is not null,
            MenuAction.Slots => Enumerable.Range(0, slots.Count).Any(slot => slots.GetState(slot) != SlotState.Empty),
            _ => true,
        };
    }

    private MenuScreen<MenuAction> CreateSlotsScreen()
    {
        IEnumerable<MenuItem<MenuAction>> lines = Enumerable.Range(0, slots.Count).Select(slot => new MenuItem<MenuAction>
        {
            Text = PutNumber(menus.Slots.Line, slot),
            Value = DescribeSlot(slot),
            Action = MenuAction.ChooseSlot,
        });
        return menus.Slots with { Items = [.. lines, .. menus.Slots.Items] };
    }

    private MenuScreen<MenuAction> CreateSlotScreen()
    {
        bool canContinue = slots.GetState(shownSlot) == SlotState.Used;
        return menus.Slot with
        {
            Heading = PutNumber(menus.Slot.Heading, shownSlot),
            Note = menus.Slot.Note?.Replace(TitleWord, DescribeSlot(shownSlot), StringComparison.Ordinal),
            Items = [.. menus.Slot.Items.Where(item => canContinue || item.Action != MenuAction.ContinueSlot)],
        };
    }

    private string DescribeSlot(int slot)
    {
        return slots.GetState(slot) switch
        {
            SlotState.Empty => menus.Slots.Empty,
            SlotState.Unreadable => menus.Slots.Unreadable,
            _ => slots.GetGame(slot)!.Title,
        };
    }

    private static string PutNumber(string text, int slot)
    {
        return text.Replace(SlotWord, (slot + 1).ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }
}

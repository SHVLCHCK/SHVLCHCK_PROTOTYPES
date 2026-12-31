// 261230_code
// 261230_documentation
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>What the player sees.</summary>
internal enum GameScreen
{
    Title,

    /// <summary>One of the corners.</summary>
    Playing,

    Paused,

    /// <summary>The page on which players change their settings, with the one for keys and buttons.</summary>
    Settings,

    /// <summary>The page on which players read the manual.</summary>
    Manual,

    // Only with the green or the hillside.
    /// <summary>The page with the best results, from the title screen or after a round in a corner.</summary>
    Results,

    // Only with the lane.
    /// <summary>The page with what is open and done in the lane.</summary>
    Quests,
}

/// <summary>Leads from the title screen into a corner and back. It knows nothing about pictures, sounds or what happens in a corner.</summary>
internal sealed partial class GameFlow
{
    private readonly MenusFile menus;
    private readonly Func<SettingsMenu> createSettingsPage;

    /// <summary>The screen that opened a page, and the selected line of its menu. Both show again after it.</summary>
    private (GameScreen Screen, int SelectedIndex) beforePage;

    /// <param name="menus">The texts and places of the menus.</param>
    /// <param name="settings">What keeps the settings.</param>
    /// <param name="createSettingsPage">Creates the page for settings.</param>
    /// <param name="firstCorner">The corner to begin in, or null for the title screen.</param>
    /// <exception cref="ShvlchckException">Thrown when a menu has a mistake, such as no lines.</exception>
    public GameFlow(MenusFile menus, SettingsKeeper settings, Func<SettingsMenu> createSettingsPage, CornerEntry? firstCorner)
    {
        this.menus = menus;
        this.createSettingsPage = createSettingsPage;
        Settings = settings;

        // A mistake in a menu stops the game at the start, and not when the player gets there.
        _ = CreateMenu(GameScreen.Paused);
        _ = createSettingsPage();
        Open(GameScreen.Title);

        if (firstCorner is not null)
        {
            Enter(firstCorner);
        }
    }

    public SettingsKeeper Settings { get; }

    public GameScreen Screen { get; private set; }

    /// <summary>The menu on the screen, or null while playing and on a page.</summary>
    public Menu<MenuAction>? Menu { get; private set; }

    /// <summary>The page for settings while it is open, or null.</summary>
    public SettingsMenu? SettingsPage { get; private set; }

    /// <summary>The corner where the player is, or null on the title screen.</summary>
    public CornerEntry? Corner { get; private set; }

    /// <summary>Whether the corner shows, alone or behind a menu.</summary>
    public bool IsCornerVisible => Corner is not null && Screen is not (GameScreen.Settings or GameScreen.Manual);

    /// <summary>How often a corner began. With a new number, the corner has to be made anew.</summary>
    public int VisitNumber { get; private set; }

    /// <summary>What the menu did in the last step, for its sounds.</summary>
    public (bool HasMoved, bool HasChosen) MenuSounds { get; private set; }

    /// <summary>True when the player asked for the licenses in the last step.</summary>
    public bool AreLicensesRequested { get; private set; }

    /// <summary>The folder with the player's files when the player asked to see it in the last step, or null.</summary>
    public string? RequestedFolder { get; private set; }

    public bool IsQuitRequested { get; private set; }

    /// <summary>Goes on by one step.</summary>
    /// <returns>Whether the corner goes on too. A button press never does something in a menu and in the corner.</returns>
    public bool Step(StepTime time, InputState input)
    {
        AreLicensesRequested = false;
        RequestedFolder = null;
        MenuSounds = default;

        // Only with the lane.
        IsStoryRestartRequested = false;

        if (SettingsPage is not null)
        {
            StepSettingsPage(SettingsPage, time, input);
            return false;
        }

        // Only with the green or the hillside.
        if (ResultsPage is not null)
        {
            StepResultsPage(ResultsPage, input);
            return false;
        }

        // Only with the lane.
        if (QuestsPage is not null)
        {
            StepQuestsPage(QuestsPage, input);
            return false;
        }

        MenuInput menuInput = MenuInput.Read(input);

        if (Menu is not null)
        {
            StepMenu(Menu, menuInput);
            return false;
        }

        if (Screen == GameScreen.Playing && (menuInput.IsPausePressed || menuInput.WasFocusLost))
        {
            Open(GameScreen.Paused);
            return false;
        }

        return Screen == GameScreen.Playing;
    }

    /// <summary>Shows the menu again that opened the manual.</summary>
    public void CloseManual()
    {
        if (Screen == GameScreen.Manual)
        {
            GoBackToMenu();
        }
    }

    private void StepSettingsPage(SettingsMenu page, StepTime time, InputState input)
    {
        SettingsMenuResponse response = page.Step(time, input);
        RequestedFolder = response.FolderToShow;

        if (response.IsLeaving)
        {
            SettingsPage = null;
            GoBackToMenu();
        }
    }

    private void StepMenu(Menu<MenuAction> menu, in MenuInput input)
    {
        if (Screen == GameScreen.Paused && (input.IsPausePressed || input.IsBackPressed))
        {
            Open(GameScreen.Playing);
            return;
        }

        int before = menu.SelectedIndex;
        MenuAction? chosen = menu.Step(input).Chosen;
        MenuSounds = (menu.SelectedIndex != before, chosen is not null);

        if (chosen is MenuAction action)
        {
            Do(action);
        }
    }

    private void Do(MenuAction action)
    {
        switch (action)
        {
            case MenuAction.Continue:
                Open(GameScreen.Playing);
                break;

            case MenuAction.Again:
                Enter(Corner!);
                break;

            case MenuAction.Title:
                Corner = null;
                Open(GameScreen.Title);
                break;

            case MenuAction.Manual:
                OpenPage(GameScreen.Manual);
                break;

            // Only with the green or the hillside.
            case MenuAction.Results:
                OpenResultsPage();
                break;

            // Only with the lane.
            case MenuAction.Quests:
            case MenuAction.StartStory:
            case MenuAction.BackToLane:
                DoInStory(action);
                break;

            case MenuAction.Settings:
                OpenPage(GameScreen.Settings);
                SettingsPage = createSettingsPage();
                break;

            case MenuAction.Licenses:
                AreLicensesRequested = true;
                break;

            case MenuAction.Quit:
                IsQuitRequested = true;
                break;

            default:
                Enter(CornerList.Find(action) ?? throw new InvalidOperationException($"No corner belongs to {action}."));
                break;
        }
    }

    private void Enter(CornerEntry corner)
    {
        Corner = corner;
        VisitNumber++;

        // Only with the lane.
        IsFromLane = false;

        Open(GameScreen.Playing);
    }

    private void Open(GameScreen screen)
    {
        // A menu saves while nothing is held down, so a change can still be waiting when the player leaves it.
        Settings.Save();
        Screen = screen;
        Menu = CreateMenu(screen);
    }

    /// <summary>Remembers the selected line, so that it is selected when the player comes back.</summary>
    private void OpenPage(GameScreen page)
    {
        beforePage = (Screen, Menu!.SelectedIndex);
        Open(page);
    }

    private void GoBackToMenu()
    {
        Open(beforePage.Screen);
        Menu?.Select(beforePage.SelectedIndex);
    }

    private Menu<MenuAction>? CreateMenu(GameScreen screen)
    {
        // Only with the lane.
        if (screen == GameScreen.Paused && FindPauseMenuOfStory() is MenuScreen<MenuAction> pausedInStory)
        {
            return CreateMenu(pausedInStory);
        }

        MenuScreen<MenuAction>? menuScreen = screen switch
        {
            GameScreen.Title => menus.Title,
            GameScreen.Paused => menus.Paused,
            _ => null,
        };
        return menuScreen is null ? null : CreateMenu(menuScreen);
    }

    private Menu<MenuAction> CreateMenu(MenuScreen<MenuAction> screen)
    {
        // A menu keeps the text size that it was made with, and the player can only change it on the page for settings.
        return new Menu<MenuAction>(screen, menus.Style.WithTextSize(Settings.Current.TextSize), Settings);
    }
}

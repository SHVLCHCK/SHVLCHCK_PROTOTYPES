// 261227_code
// 261227_documentation
using System.Globalization;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Menus;

namespace Shvlchck.Games.TurnedEarth;

/// <summary>What the player sees.</summary>
internal enum GameScreen
{
    Title,

    /// <summary>How well the computer plays, before a new game.</summary>
    Difficulty,

    /// <summary>The battles that are won and can be played again.</summary>
    Battles,
    Settings,

    /// <summary>People speak before or after a battle.</summary>
    Talking,
    Playing,
    Paused,
    BattleOver,

    /// <summary>The story has ended.</summary>
    Ending,
}

/// <summary>Leads from the title into the battles and back. It knows nothing about keys, pictures or the rules.</summary>
internal sealed class GameFlow
{
    private MenusFile menus;
    private Side winner;
    private int rounds;
    private string reason = "";

    /// <summary>Where the settings and the list of battles lead back to: the title or the pause.</summary>
    private GameScreen returnTo = GameScreen.Title;

    /// <summary>Begins in a battle. <see cref="ShowTitle"/> goes to the title.</summary>
    /// <exception cref="Core.ShvlchckException">Thrown when a menu has a mistake, such as no lines.</exception>
    public GameFlow(MenusFile menus, SettingsKeeper settings, ComputerLevel level)
    {
        Level = level;
        Settings = settings;

        // A mistake in a menu stops the game at the start, and not when the player gets there.
        this.menus = menus;
        ThrowIfWrong(menus);
    }

    public SettingsKeeper Settings { get; }

    public GameScreen Screen { get; private set; } = GameScreen.Playing;

    /// <summary>How well the computer plays. A change counts from its next turn on.</summary>
    public ComputerLevel Level { get; set; }

    /// <summary>True when nothing flickers, flashes or shakes.</summary>
    public bool IsCalm { get; set; }

    /// <summary>True when a battle waits to be continued.</summary>
    public bool CanContinue { get; set; }

    /// <summary>The names of the battles that can be chosen, because they have been won.</summary>
    public IReadOnlyList<string> WonBattles { get; set; } = [];

    /// <summary>The menu on the screen, or null while playing or talking.</summary>
    public Menu<MenuAction>? Menu { get; private set; }

    /// <summary>The name of the battle, for the menus.</summary>
    public string BattleTitle { get; set; } = "";

    /// <summary>True when the player asked in the last step for a new game on <see cref="Level"/>.</summary>
    public bool IsNewGameRequested { get; private set; }

    /// <summary>True when the player asked in the last step to go on with the battle that waits.</summary>
    public bool IsContinueRequested { get; private set; }

    /// <summary>The number in <see cref="WonBattles"/> of the battle that the player chose in the last step, or null.</summary>
    public int? ChosenBattle { get; private set; }

    /// <summary>True when the player asked in the last step for the battle to begin again.</summary>
    public bool IsNewBattleRequested { get; private set; }

    /// <summary>True when the player asked in the last step for the next battle.</summary>
    public bool IsNextBattleRequested { get; private set; }

    /// <summary>True when the player asked for the licenses in the last step.</summary>
    public bool AreLicensesRequested { get; private set; }

    public bool IsQuitRequested { get; private set; }

    /// <summary>Whether another line of a menu was selected, or a setting changed, in the last step.</summary>
    public bool HasMovedInMenu { get; private set; }

    /// <summary>Whether something of a menu was chosen, opened or closed by the player in the last step.</summary>
    public bool HasChosenInMenu { get; private set; }

    /// <summary>Uses menus that were read again. An open menu begins at its first line.</summary>
    /// <exception cref="Core.ShvlchckException">Thrown when a menu has a mistake. Nothing has changed then.</exception>
    public void UseMenus(MenusFile newMenus)
    {
        ThrowIfWrong(newMenus);
        menus = newMenus;
        Menu = CreateMenu();
    }

    /// <summary>Plays one step of the menu, or opens the pause menu.</summary>
    /// <returns>True when the battle goes on in this step. A button that closes the menu does nothing else.</returns>
    public bool Step(in MenuInput input)
    {
        IsNewGameRequested = false;
        IsContinueRequested = false;
        ChosenBattle = null;
        IsNewBattleRequested = false;
        IsNextBattleRequested = false;
        AreLicensesRequested = false;
        HasMovedInMenu = false;
        HasChosenInMenu = false;

        if (Menu is not null)
        {
            StepMenu(Menu, input);
            return false;
        }

        if (Screen == GameScreen.Talking)
        {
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

    /// <summary>Shows who has won.</summary>
    /// <param name="side">The winner.</param>
    /// <param name="roundCount">How many rounds it took.</param>
    /// <param name="why">Why the battle is over, or <see cref="BattleEnd.None"/> when nothing is to be said.</param>
    /// <param name="protectedName">The name of whoever had to stay, for the text.</param>
    /// <param name="lastRound">The last round of the battle, for the text.</param>
    /// <param name="more">A sentence more, or null.</param>
    /// <param name="isLast">True when the villagers have won the last battle of the story.</param>
    public void ShowWinner(
        Side side, int roundCount, BattleEnd why = BattleEnd.None, string protectedName = "", int lastRound = 0, string? more = null,
        bool isLast = false)
    {
        reason = menus.Endings.GetText(why)
            .Replace("{who}", protectedName, StringComparison.Ordinal)
            .Replace("{last}", lastRound.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        reason = more is null ? reason : $"{reason} {more}";
        winner = side;
        rounds = roundCount;
        Open(isLast && side == Side.Villagers ? GameScreen.Ending : GameScreen.BattleOver);
    }

    /// <summary>Goes back to a battle, such as to one that began anew.</summary>
    public void ShowBattle()
    {
        Open(GameScreen.Playing);
    }

    /// <summary>Lets the people of the story speak. The game shows the words and says when they are over.</summary>
    public void ShowTalk()
    {
        Open(GameScreen.Talking);
    }

    public void ShowTitle()
    {
        returnTo = GameScreen.Title;
        Open(GameScreen.Title);
    }

    /// <summary>The text below the heading of the menu, with the number of rounds and the level in it.</summary>
    public string? GetNote()
    {
        return Menu?.Screen.Note?
            .Replace("{rounds}", rounds.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{level}", menus.Levels.GetName(Level), StringComparison.Ordinal)
            .Replace("{battle}", BattleTitle, StringComparison.Ordinal)
            .Replace("{reason}", reason, StringComparison.Ordinal)
            .Trim('\n');
    }

    private void StepMenu(Menu<MenuAction> menu, in MenuInput input)
    {
        if (input.IsBackPressed || (input.IsPausePressed && Screen == GameScreen.Paused))
        {
            HasChosenInMenu = Screen is not (GameScreen.Title or GameScreen.BattleOver or GameScreen.Ending);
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
            case GameScreen.Paused:
                Open(GameScreen.Playing);
                break;

            case GameScreen.Difficulty:
                Open(GameScreen.Title);
                break;

            case GameScreen.Battles or GameScreen.Settings:
                Open(returnTo);
                break;
        }
    }

    private void Do(MenuAction action, int line)
    {
        switch (action)
        {
            case MenuAction.Continue:
                ShowBattle();
                break;

            case MenuAction.ContinueSaved:
                IsContinueRequested = true;
                Open(GameScreen.Playing);
                break;

            case MenuAction.NewGame:
                Open(GameScreen.Difficulty);
                break;

            case MenuAction.Easy or MenuAction.Normal or MenuAction.Hard:
                Level = action switch
                {
                    MenuAction.Easy => ComputerLevel.Easy,
                    MenuAction.Hard => ComputerLevel.Hard,
                    _ => ComputerLevel.Normal,
                };
                IsNewGameRequested = true;
                Open(GameScreen.Playing);
                break;

            case MenuAction.Battles:
                returnTo = Screen;
                Open(GameScreen.Battles);
                break;

            case MenuAction.PickBattle:
                ChosenBattle = line;
                Open(GameScreen.Playing);
                break;

            case MenuAction.Settings:
                returnTo = Screen;
                Open(GameScreen.Settings);
                break;

            case MenuAction.ToggleCalm:
                IsCalm = !IsCalm;
                int selected = Menu!.SelectedIndex;
                Menu = CreateMenu();
                Menu!.Select(selected);
                break;

            case MenuAction.Back:
                GoBack();
                break;

            case MenuAction.Title:
                ShowTitle();
                break;

            case MenuAction.BeginAgain:
                IsNewBattleRequested = true;
                ShowBattle();
                break;

            case MenuAction.NextBattle:
                IsNextBattleRequested = true;
                ShowBattle();
                break;

            case MenuAction.ChangeLevel:
                Level = Level == ComputerLevel.Hard ? ComputerLevel.Easy : Level + 1;
                break;

            case MenuAction.Licenses:
                AreLicensesRequested = true;
                break;

            case MenuAction.Quit:
                IsQuitRequested = true;
                break;
        }
    }

    private void Open(GameScreen screen)
    {
        // A menu saves while nothing is held down, so a change can still be waiting when the player leaves it.
        Settings.Save();
        Screen = screen;
        Menu = CreateMenu();
    }

    private Menu<MenuAction>? CreateMenu()
    {
        MenuScreen<MenuAction>? screen = Screen switch
        {
            GameScreen.Title => menus.Title with { Items = [.. menus.Title.Items.Where(IsUseful)] },
            GameScreen.Difficulty => menus.Difficulty,
            GameScreen.Battles => CreateBattlesScreen(),
            GameScreen.Settings => CreateSettingsScreen(),
            GameScreen.Paused => menus.Paused with { Items = [.. menus.Paused.Items.Where(IsUseful)] },
            GameScreen.BattleOver => winner == Side.Villagers ? menus.VillagersWon : menus.RaidersWon,
            GameScreen.Ending => menus.Ending,
            _ => null,
        };

        if (screen is null)
        {
            return null;
        }

        Menu<MenuAction> menu = new(screen, menus.Style, Settings);

        if (Screen == GameScreen.Difficulty)
        {
            menu.Select((int)Level);
        }

        return menu;
    }

    private bool IsUseful(MenuItem<MenuAction> item)
    {
        return item.Action switch
        {
            MenuAction.ContinueSaved => CanContinue,
            MenuAction.Battles => WonBattles.Count > 0,
            _ => true,
        };
    }

    private MenuScreen<MenuAction> CreateBattlesScreen()
    {
        IEnumerable<MenuItem<MenuAction>> lines = WonBattles.Select(name => new MenuItem<MenuAction> { Text = name, Action = MenuAction.PickBattle });
        return menus.Battles with { Items = [.. lines, .. menus.Battles.Items] };
    }

    private MenuScreen<MenuAction> CreateSettingsScreen()
    {
        return menus.Settings with
        {
            Items =
            [
                .. menus.Settings.Items.Select(item => item.Action == MenuAction.ToggleCalm
                    ? item with { Value = IsCalm ? menus.Style.On : menus.Style.Off }
                    : item),
            ],
        };
    }

    private void ThrowIfWrong(MenusFile file)
    {
        foreach (MenuScreen<MenuAction> screen in new[]
        {
            file.Title, file.Difficulty, file.Settings, file.Paused, file.VillagersWon, file.RaidersWon, file.Ending,
        })
        {
            _ = new Menu<MenuAction>(screen, file.Style, Settings);
        }

        // Without this line the player could not leave the list when it is empty.
        _ = new Menu<MenuAction>(file.Battles, file.Style, Settings);
    }
}

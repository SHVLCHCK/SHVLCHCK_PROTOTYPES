// 261228_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Games.CallASpade.Saving;
using Shvlchck.Games.CallASpade.Texts;
using Shvlchck.Menus;

namespace Shvlchck.Games.CallASpade;

/// <summary>What the player sees.</summary>
internal enum GameScreen
{
    Title,
    Playing,
    Paused,
    ChoosingNeighbor,
    ChoosingOpponent,
    ChoosingCards,
    DuelOver,
    LookingAtCards,
    ChangingSettings,
    ReadingRules,
    ReadingMoreRules,

    /// <summary>Somebody speaks. No menu is open and the game waits.</summary>
    Talking,
}

/// <summary>How a game has ended, for the screen that says so.</summary>
/// <param name="Winner">Who has won.</param>
/// <param name="NearHoney">The honey of the player in front.</param>
/// <param name="FarHoney">The honey of the other one.</param>
/// <param name="IsAgainstComputer">True when the computer played, and not one person for both sides.</param>
/// <param name="HiddenCards">The list of everything that stayed hidden, for looking at it.</param>
internal sealed record DuelResult(Side Winner, int NearHoney, int FarHoney, bool IsAgainstComputer, string HiddenCards);

/// <summary>Leads from the first menu through the evening, into a duel and back. It knows nothing about keys, pictures or the rules.</summary>
internal sealed class GameFlow
{
    private readonly EveningBook book;
    private MenusFile menus;
    private IReadOnlyList<Guest> guests;
    private DuelResult? result;

    /// <summary>The screen from which the player went to the cards.</summary>
    private GameScreen screenBeforeCards;

    /// <summary>The screen from which the player went to the settings or the rules.</summary>
    private GameScreen screenBeforePage;

    /// <summary>The text of the page with cards.</summary>
    private string cardsText = string.Empty;

    /// <summary>The guest of a free game who was chosen first.</summary>
    private int chosenOpponent;

    /// <summary>The places of the guests in the lines of the menu that chooses a neighbor.</summary>
    private int[] neighbors = [];

    /// <summary>The game of the evening that waits for its neighbor.</summary>
    private int waitingGuest;

    /// <exception cref="Core.ShvlchckException">Thrown when a menu has a mistake, such as no lines.</exception>
    public GameFlow(MenusFile menus, IReadOnlyList<Guest> guests, SettingsKeeper settings, ComputerLevel level, EveningBook book)
    {
        Level = level;
        Settings = settings;
        this.book = book;

        // A mistake in a menu stops the game at the start, and not when the player gets there.
        ThrowIfWrong(menus);
        this.menus = menus;
        this.guests = guests;
        Open(GameScreen.Title);
    }

    public SettingsKeeper Settings { get; }

    /// <summary>How well the computer plays. The player changes it in the pause menu.</summary>
    public ComputerLevel Level { get; set; }

    /// <summary>True when the player wants short and calm movements, without shaking and flashes.</summary>
    public bool IsCalm => book.IsCalm;

    /// <summary>True when the guest says nothing during a game.</summary>
    public bool IsQuiet => book.IsQuiet;

    /// <summary>True when the player asked in the last step to hear the story.</summary>
    public bool IsStoryRequested { get; private set; }

    /// <summary>True when the player gave up the game on the table in the last step.</summary>
    public bool IsGiveUpRequested { get; private set; }

    /// <summary>True when another line of a menu was selected in the last step.</summary>
    public bool HasMenuMoved { get; private set; }

    /// <summary>True when a line of a menu was chosen in the last step.</summary>
    public bool HasChosen { get; private set; }

    /// <summary>The game that is on the table. The pause menu and the result are about it.</summary>
    public MatchSetup Match { get; set; }

    public GameScreen Screen { get; private set; }

    /// <summary>The menu on the screen, or null while playing.</summary>
    public Menu<MenuAction>? Menu { get; private set; }

    /// <summary>A game that the player asked to begin in the last step, or null.</summary>
    public MatchSetup? MatchToBegin { get; private set; }

    /// <summary>True when the game to begin is the same as before, so that the other one begins it.</summary>
    public bool IsAnotherTry { get; private set; }

    /// <summary>True when the player asked in the last step to go on with the interrupted game.</summary>
    public bool IsContinueRequested { get; private set; }

    /// <summary>True when the player asked for the licenses in the last step.</summary>
    public bool AreLicensesRequested { get; private set; }

    /// <summary>True when the player asked in the last step for the cards that are still out, which only the game can list.</summary>
    public bool AreCardsRequested { get; private set; }

    public bool IsQuitRequested { get; private set; }

    /// <summary>Uses menus that were read again. An open menu begins at its first line.</summary>
    /// <exception cref="Core.ShvlchckException">Thrown when a menu has a mistake. Nothing has changed then.</exception>
    public void UseMenus(MenusFile newMenus, IReadOnlyList<Guest> newGuests)
    {
        ThrowIfWrong(newMenus);
        menus = newMenus;
        guests = newGuests;
        Menu = CreateMenu();
    }

    /// <summary>Plays one step of the menu, or opens the pause menu.</summary>
    /// <returns>True when the duel goes on in this step. A button that closes the menu does nothing else.</returns>
    public bool Step(in MenuInput input)
    {
        MatchToBegin = null;
        IsAnotherTry = false;
        IsContinueRequested = false;
        AreLicensesRequested = false;
        AreCardsRequested = false;
        IsStoryRequested = false;
        IsGiveUpRequested = false;
        HasMenuMoved = false;
        HasChosen = false;

        if (Screen == GameScreen.Talking)
        {
            return false;
        }

        if (Menu is not null)
        {
            StepMenu(Menu, input);
            return false;
        }

        if (input.IsPausePressed || input.WasFocusLost)
        {
            Open(GameScreen.Paused);
            return false;
        }

        return true;
    }

    /// <summary>Opens the pause menu, such as for a button on the screen.</summary>
    public void Pause()
    {
        Open(GameScreen.Paused);
    }

    /// <summary>Lets somebody speak, with no menu open.</summary>
    public void ShowTalk()
    {
        Open(GameScreen.Talking);
    }

    /// <summary>Goes to the first menu.</summary>
    public void ShowTitle()
    {
        Open(GameScreen.Title);
    }

    /// <summary>Shows the page with cards. Going back leads to where the player was.</summary>
    public void ShowCards(string text)
    {
        cardsText = text;
        screenBeforeCards = Screen;
        Open(GameScreen.LookingAtCards);
    }

    /// <summary>Shows who has won.</summary>
    public void ShowResult(DuelResult duelResult)
    {
        result = duelResult;
        Open(GameScreen.DuelOver);
    }

    /// <summary>Goes to the duel, such as to one that began anew.</summary>
    public void ShowDuel()
    {
        Open(GameScreen.Playing);
    }

    /// <summary>The text below the heading of the menu, with the names and numbers in it.</summary>
    public string? GetNote()
    {
        if (Screen == GameScreen.LookingAtCards)
        {
            return cardsText;
        }

        return Menu?.Screen.Note is string note
            ? DuelTexts.Fill(
                note,
                ("near", result?.NearHoney ?? 0),
                ("far", result?.FarHoney ?? 0),
                ("level", menus.Levels.GetName(Level)),
                ("opponent", guests[Match.Opponent].Name),
                ("beaten", book.CountBeaten(guests)),
                ("guests", guests.Count),
                ("won", book.Won),
                ("lost", book.Lost))
            : null;
    }

    private static MenuItem<MenuAction> Line(string text, MenuAction action)
    {
        return new MenuItem<MenuAction> { Text = text, Action = action };
    }

    private static MenuScreen<MenuAction> Before(IEnumerable<MenuItem<MenuAction>> lines, MenuScreen<MenuAction> screen)
    {
        return screen with { Items = [.. lines, .. screen.Items] };
    }

    private void StepMenu(Menu<MenuAction> menu, in MenuInput input)
    {
        if ((input.IsPausePressed || input.IsBackPressed) && GoBack())
        {
            return;
        }

        MenuResponse<MenuAction> response = menu.Step(input);
        HasMenuMoved = response.HasMoved;
        HasChosen = response.HasChosen;
        Do(response.Chosen, menu.SelectedIndex);
    }

    /// <returns>True when there is a way back from this screen.</returns>
    private bool GoBack()
    {
        switch (Screen)
        {
            case GameScreen.Paused:
                ShowDuel();
                return true;

            case GameScreen.ChoosingNeighbor or GameScreen.ChoosingOpponent:
                Open(GameScreen.Title);
                return true;

            case GameScreen.ChoosingCards:
                Open(GameScreen.ChoosingOpponent);
                return true;

            case GameScreen.LookingAtCards:
                Open(screenBeforeCards);
                return true;

            case GameScreen.ChangingSettings or GameScreen.ReadingRules:
                Open(screenBeforePage);
                return true;

            case GameScreen.ReadingMoreRules:
                Open(GameScreen.ReadingRules);
                return true;

            default:
                return false;
        }
    }

    private void Do(MenuAction? action, int line)
    {
        switch (action)
        {
            case MenuAction.Continue:
                ShowDuel();
                break;

            case MenuAction.ContinueSaved:
                IsContinueRequested = true;
                ShowDuel();
                break;

            case MenuAction.Evening:
                PlayEvening();
                break;

            case MenuAction.NewEvening:
                book.BeginEveningAgain();
                Open(GameScreen.Title);
                break;

            case MenuAction.FreeGame:
                Open(GameScreen.ChoosingOpponent);
                break;

            case MenuAction.Guest:
                ChooseGuest(line);
                break;

            case MenuAction.PlayAgain:
                IsAnotherTry = true;
                Begin(Match with { IsLesson = Match.IsLesson && !book.IsLessonDone });
                break;

            case MenuAction.LookAtCards:
                LookAtCards();
                break;

            case MenuAction.ChangeLevel:
                Level = Level == ComputerLevel.Hard ? ComputerLevel.Easy : Level + 1;
                break;

            case MenuAction.ToggleCalm:
                book.ChooseCalm(!book.IsCalm);
                Menu = CreateMenu();
                Menu!.Select(line);
                break;

            case MenuAction.ToggleLines:
                book.ChooseQuiet(!book.IsQuiet);
                Menu = CreateMenu();
                Menu!.Select(line);
                break;

            case MenuAction.Settings:
                screenBeforePage = Screen;
                Open(GameScreen.ChangingSettings);
                break;

            case MenuAction.Rules:
                screenBeforePage = Screen;
                Open(GameScreen.ReadingRules);
                break;

            case MenuAction.MoreRules:
                Open(GameScreen.ReadingMoreRules);
                break;

            case MenuAction.Story:
                IsStoryRequested = true;
                break;

            case MenuAction.GiveUp:
                IsGiveUpRequested = true;
                break;

            case MenuAction.Back:
                _ = GoBack();
                break;

            case MenuAction.MainMenu:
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

    /// <summary>The page after a game is known already. The one in a game needs the duel.</summary>
    private void LookAtCards()
    {
        if (Screen == GameScreen.DuelOver)
        {
            ShowCards(result!.HiddenCards);
        }
        else
        {
            AreCardsRequested = true;
        }
    }


    private void PlayEvening()
    {
        if (book.FindNextGuest(guests) is not int next)
        {
            Open(GameScreen.Title);
            return;
        }

        if (guests[next].NeedsNeighbor)
        {
            waitingGuest = next;
            neighbors = [.. Enumerable.Range(0, guests.Count).Where(guest => guest != next)];
            Open(GameScreen.ChoosingNeighbor);
            return;
        }

        Begin(new MatchSetup(next, next, Lender: null, IsEvening: true, IsLesson: next == 0 && !book.IsLessonDone));
    }

    private void ChooseGuest(int line)
    {
        switch (Screen)
        {
            case GameScreen.ChoosingNeighbor:
                Begin(new MatchSetup(waitingGuest, waitingGuest, neighbors[line], IsEvening: true, IsLesson: false));
                break;

            case GameScreen.ChoosingOpponent:
                chosenOpponent = line;
                Open(GameScreen.ChoosingCards);
                break;

            default:
                Begin(new MatchSetup(chosenOpponent, line, Lender: null, IsEvening: false, IsLesson: false));
                break;
        }
    }

    private void Begin(MatchSetup match)
    {
        MatchToBegin = match;
        Match = match;
        ShowDuel();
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
            GameScreen.Title => Before(ListTitleLines(), menus.Title),
            GameScreen.Paused => menus.Paused,
            GameScreen.ChoosingNeighbor => Before(neighbors.Select(guest => Line(guests[guest].MenuText, MenuAction.Guest)), menus.Neighbor),
            GameScreen.ChoosingOpponent => Before(guests.Select(guest => Line(guest.Name, MenuAction.Guest)), menus.ChooseOpponent),
            GameScreen.ChoosingCards => Before(guests.Select(guest => Line(guest.MenuText, MenuAction.Guest)), menus.ChooseCards),
            GameScreen.DuelOver => GetResultScreen(),
            GameScreen.LookingAtCards => menus.Cards,
            GameScreen.ChangingSettings => menus.Settings,
            GameScreen.ReadingRules => menus.Rules,
            GameScreen.ReadingMoreRules => menus.MoreRules,
            _ => null,
        };

        return screen is null ? null : CreateMenu(ShowWhatIsOn(screen), menus);
    }

    /// <summary>Writes behind the lines that switch something whether it is on.</summary>
    private MenuScreen<MenuAction> ShowWhatIsOn(MenuScreen<MenuAction> screen)
    {
        return screen with { Items = [.. screen.Items.Select(ShowWhetherOn)] };
    }

    private MenuItem<MenuAction> ShowWhetherOn(MenuItem<MenuAction> item)
    {
        bool? isOn = item.Action switch
        {
            MenuAction.ToggleCalm => IsCalm,
            MenuAction.ToggleLines => !IsQuiet,
            _ => null,
        };
        return isOn is bool value ? item with { Value = value ? menus.Style.On : menus.Style.Off } : item;
    }

    private List<MenuItem<MenuAction>> ListTitleLines()
    {
        TitleLines texts = menus.TitleLines;
        List<MenuItem<MenuAction>> lines = [];

        if (book.Running is SavedDuel running && running.Match.IsPossible(guests.Count))
        {
            lines.Add(Line(DuelTexts.Fill(texts.ContinueGame, ("opponent", guests[running.Match.Opponent].Name)), MenuAction.ContinueSaved));
        }

        if (book.FindNextGuest(guests) is int next)
        {
            lines.Add(Line(DuelTexts.Fill(texts.Evening, ("opponent", guests[next].Name)), MenuAction.Evening));
        }
        else
        {
            lines.Add(Line(texts.FreeGame, MenuAction.FreeGame));
            lines.Add(Line(texts.NewEvening, MenuAction.NewEvening));
        }

        return lines;
    }

    private MenuScreen<MenuAction> GetResultScreen()
    {
        bool isWon = result!.Winner == Side.Near;

        if (!result.IsAgainstComputer)
        {
            return isWon ? menus.NearWon : menus.FarWon;
        }

        if (!isWon)
        {
            return menus.Lost with { Heading = DuelTexts.Fill(menus.Lost.Heading, ("opponent", guests[Match.Opponent].Name)) };
        }

        if (!Match.IsEvening)
        {
            return menus.Won;
        }

        return book.FindNextGuest(guests) is int next
            ? Before([Line(DuelTexts.Fill(menus.TitleLines.NextGuest, ("opponent", guests[next].Name)), MenuAction.Evening)], menus.Won)
            : menus.EveningWon;
    }

    private Menu<MenuAction> CreateMenu(MenuScreen<MenuAction> screen, MenusFile file)
    {
        return new Menu<MenuAction>(screen, file.Style, Settings);
    }

    private void ThrowIfWrong(MenusFile file)
    {
        foreach (MenuScreen<MenuAction> screen in (MenuScreen<MenuAction>[])[
            file.Title, file.Paused, file.Neighbor, file.ChooseOpponent, file.ChooseCards, file.Won, file.EveningWon, file.Lost,
            file.NearWon, file.FarWon, file.Cards,
            file.Settings, file.Rules, file.MoreRules])
        {
            // The game adds lines to some menus, so these need none of their own.
            _ = CreateMenu(screen with { Items = [.. screen.Items, Line("check", MenuAction.Back)] }, file);
        }
    }
}

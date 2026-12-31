// 261228_code
// 261228_documentation
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Games.WellSpoken.Saving;
using Shvlchck.Menus;
using Shvlchck.Scenes;
using Shvlchck.Voices;

namespace Shvlchck.Games.WellSpoken;

/// <summary>What the player sees.</summary>
internal enum GameScreen
{
    /// <summary>The choices at the very first start.</summary>
    FirstStart,
    Title,
    Reading,

    /// <summary>The page with everything that was said so far.</summary>
    Said,
    Paused,
    Settings,

    /// <summary>The list of saved stories.</summary>
    Stories,

    /// <summary>The list of saved stories when one has to make room for a new one.</summary>
    GiveUp,
    Chapters,
    Endings,

    /// <summary>The story is over.</summary>
    Ended,
}

/// <summary>What the game has to do with a story.</summary>
internal enum StoryRequestKind
{
    /// <summary>Begins anew, in a place.</summary>
    Begin,

    /// <summary>Goes on with the story of a place.</summary>
    Continue,

    /// <summary>Begins a chapter again, in a place.</summary>
    BeginChapter,

    /// <summary>Goes back to the last choice of the story that just ended.</summary>
    GoBack,
}

/// <summary>What the player chose in a menu that the story has to do.</summary>
/// <param name="Kind">What to do.</param>
/// <param name="Slot">In which of the saved places.</param>
/// <param name="Chapter">The file of the chapter's first scene, for <see cref="StoryRequestKind.BeginChapter"/>.</param>
internal sealed record StoryRequest(StoryRequestKind Kind, int Slot = 0, string? Chapter = null);

/// <summary>Leads from the menus into the story and back. It knows nothing about pictures or sounds.</summary>
internal sealed class GameFlow
{
    private readonly MenusFile menus;
    private readonly StoryBook book;
    private readonly Chapters chapters;
    private readonly FoundEndings endings;

    /// <summary>The name of the last ending, or null before the first one.</summary>
    private string? ending;

    /// <summary>The screen from which the settings were opened.</summary>
    private GameScreen screenBeforeSettings;

    /// <summary>The chapter that waits for a place, or null for a new story.</summary>
    private string? waitingChapter;

    /// <param name="menus">The menus.</param>
    /// <param name="settings">What every game lets the player change.</param>
    /// <param name="preferences">What this game lets the player change besides.</param>
    /// <param name="book">The saved stories.</param>
    /// <param name="chapters">The chapters that were reached.</param>
    /// <param name="endings">The endings that were found.</param>
    /// <exception cref="Core.ShvlchckException">Thrown when a menu has a mistake, such as no lines.</exception>
    public GameFlow(
        MenusFile menus, SettingsKeeper settings, Preferences preferences, StoryBook book, Chapters chapters, FoundEndings endings)
    {
        this.menus = menus;
        this.book = book;
        this.chapters = chapters;
        this.endings = endings;
        Settings = settings;
        Preferences = preferences;

        // A mistake in a menu stops the game at the start, and not when the player gets there.
        ThrowIfWrong();
        Open(preferences.IsFirstStart ? GameScreen.FirstStart : GameScreen.Title);
    }

    public SettingsKeeper Settings { get; }

    public Preferences Preferences { get; }

    public GameScreen Screen { get; private set; }

    /// <summary>The menu on the screen, or null while there is none.</summary>
    public Menu<MenuAction>? Menu { get; private set; }

    /// <summary>What the story has to do because of the last step, or null.</summary>
    public StoryRequest? StoryRequest { get; private set; }

    /// <summary>True when the player asked for the licenses in the last step.</summary>
    public bool AreLicensesRequested { get; private set; }

    /// <summary>True when the player asked to hear the example in the last step.</summary>
    public bool IsExampleRequested { get; private set; }

    public bool IsQuitRequested { get; private set; }

    /// <summary>Whether another line of a menu was selected in the last step.</summary>
    public bool HasMenuMoved { get; private set; }

    /// <summary>Whether a line of a menu was chosen in the last step.</summary>
    public bool HasChosen { get; private set; }

    /// <summary>Steps the menu, or opens the pause when the player wants it.</summary>
    /// <returns>True when the story or the page goes on in this step, so that one button press never does two things.</returns>
    public bool Step(in MenuInput input)
    {
        StoryRequest = null;
        AreLicensesRequested = false;
        IsExampleRequested = false;
        HasMenuMoved = false;
        HasChosen = false;

        if (Menu is not null)
        {
            StepMenu(Menu, input);
            return false;
        }

        if (Screen == GameScreen.Said && (input.IsBackPressed || input.IsPausePressed))
        {
            Open(GameScreen.Reading);
            return false;
        }

        if (Screen == GameScreen.Reading && (input.IsPausePressed || input.WasFocusLost))
        {
            Open(GameScreen.Paused);
            return false;
        }

        return true;
    }

    /// <summary>Opens the page with everything that was said, or leaves it.</summary>
    public void ShowSaid(bool isShown)
    {
        Open(isShown ? GameScreen.Said : GameScreen.Reading);
    }

    /// <summary>Opens the screen after the story.</summary>
    /// <param name="name">The name of the ending, which has a screen of its own.</param>
    public void End(string name)
    {
        ending = name;
        Open(GameScreen.Ended);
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

        if (response.Chosen is MenuAction action)
        {
            Do(action, menu.SelectedIndex);
        }
    }

    /// <returns>True when there is a way back from this screen.</returns>
    private bool GoBack()
    {
        switch (Screen)
        {
            case GameScreen.Paused:
                Open(GameScreen.Reading);
                return true;

            case GameScreen.Settings:
                Open(screenBeforeSettings);
                return true;

            case GameScreen.Stories or GameScreen.GiveUp or GameScreen.Chapters or GameScreen.Endings:
                Open(GameScreen.Title);
                return true;

            default:
                return false;
        }
    }

    private void Do(MenuAction action, int line)
    {
        switch (action)
        {
            case MenuAction.NewStory:
                BeginStory(chapter: null);
                break;

            case MenuAction.ContinueStory when book.Newest is int newest:
                Start(new StoryRequest(StoryRequestKind.Continue, newest));
                break;

            case MenuAction.GoBack:
                Start(new StoryRequest(StoryRequestKind.GoBack));
                break;

            case MenuAction.GoOn:
                Open(GameScreen.Reading);
                break;

            case MenuAction.Title:
                Open(GameScreen.Title);
                break;

            case MenuAction.SavedStories:
                Open(GameScreen.Stories);
                break;

            case MenuAction.Chapters:
                Open(GameScreen.Chapters);
                break;

            case MenuAction.Endings:
                Open(GameScreen.Endings);
                break;

            case MenuAction.Settings:
                screenBeforeSettings = Screen;
                Open(GameScreen.Settings);
                break;

            case MenuAction.Back:
                _ = GoBack();
                break;

            case MenuAction.Slot:
                ChooseSlot(line);
                break;

            case MenuAction.Chapter:
                BeginStory(ListReachedChapters()[line].Scene);
                break;

            case MenuAction.ChangeVoices:
                Change(preferences => preferences with { Voices = Next(preferences.Voices) }, line);
                break;

            case MenuAction.ChangeSpeed:
                Change(preferences => preferences with { Speed = Next(preferences.Speed) }, line);
                break;

            case MenuAction.ChangeSize:
                Change(preferences => preferences with { Size = Next(preferences.Size) }, line);
                break;

            case MenuAction.ChangeCalm:
                Change(preferences => preferences with { IsCalm = !preferences.IsCalm }, line);
                break;

            case MenuAction.HearExample:
                IsExampleRequested = true;
                break;

            case MenuAction.Done:
                Preferences.Keep();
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

    private void BeginStory(string? chapter)
    {
        waitingChapter = chapter;

        if (book.FirstEmpty is int empty)
        {
            StartIn(empty);
        }
        else
        {
            Open(GameScreen.GiveUp);
        }
    }

    private void ChooseSlot(int slot)
    {
        if (Screen == GameScreen.GiveUp)
        {
            StartIn(slot);
        }
        else if (book.Load(slot) is not null)
        {
            Start(new StoryRequest(StoryRequestKind.Continue, slot));
        }
    }

    private void StartIn(int slot)
    {
        StoryRequestKind kind = waitingChapter is null ? StoryRequestKind.Begin : StoryRequestKind.BeginChapter;
        Start(new StoryRequest(kind, slot, waitingChapter));
    }

    private void Start(StoryRequest request)
    {
        StoryRequest = request;
        Open(GameScreen.Reading);
    }

    private void Change(Func<PreferencesFile, PreferencesFile> change, int line)
    {
        // The first screen writes the file only when the player leaves it, so that it comes again after a crash.
        if (Screen == GameScreen.FirstStart)
        {
            Preferences.Try(change(Preferences.Current));
        }
        else
        {
            Preferences.Choose(change(Preferences.Current));
        }

        Menu = CreateMenu(Screen);
        Menu!.Select(line);
    }

    private static TValue Next<TValue>(TValue value)
        where TValue : struct, Enum
    {
        TValue[] values = Enum.GetValues<TValue>();
        return values[(Array.IndexOf(values, value) + 1) % values.Length];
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
            GameScreen.FirstStart => ShowChoices(menus.FirstStart),
            GameScreen.Title => ShowTitleLines(menus.Title),
            GameScreen.Paused => menus.Paused,
            GameScreen.Settings => ShowChoices(menus.Settings),
            GameScreen.Stories => Before(ListSlots(), menus.Stories),
            GameScreen.GiveUp => Before(ListSlots(), menus.GiveUp),
            GameScreen.Chapters => Before(
                ListReachedChapters().Select(chapter => Line(chapter.Name, MenuAction.Chapter)), menus.ChapterList),
            GameScreen.Endings => Before(ListEndings(), menus.EndingList),
            GameScreen.Ended => menus.Ended[ending!],
            _ => null,
        };
        return menuScreen is null ? null : CreateMenu(menuScreen);
    }

    private Menu<MenuAction> CreateMenu(MenuScreen<MenuAction> screen)
    {
        return new Menu<MenuAction>(screen, menus.Style, Settings);
    }

    private static MenuItem<MenuAction> Line(string text, MenuAction action)
    {
        return new MenuItem<MenuAction> { Text = text, Action = action };
    }

    private static MenuScreen<MenuAction> Before(IEnumerable<MenuItem<MenuAction>> lines, MenuScreen<MenuAction> screen)
    {
        return screen with { Items = [.. lines, .. screen.Items] };
    }

    private MenuScreen<MenuAction> ShowTitleLines(MenuScreen<MenuAction> screen)
    {
        bool hasStory = book.HasStory;
        bool hasChapter = ListReachedChapters().Count > 0;
        return screen with
        {
            Items =
            [
                .. screen.Items.Where(item => item.Action switch
                {
                    MenuAction.ContinueStory or MenuAction.SavedStories => hasStory,
                    MenuAction.Chapters => hasChapter,
                    _ => true,
                }),
            ],
        };
    }

    /// <summary>Writes behind the lines that change something what is chosen.</summary>
    private MenuScreen<MenuAction> ShowChoices(MenuScreen<MenuAction> screen)
    {
        PreferencesFile current = Preferences.Current;
        ChoiceNames names = menus.Names;
        return screen with
        {
            Items =
            [
                .. screen.Items.Select(item => item.Action switch
                {
                    MenuAction.ChangeVoices => item with
                    {
                        Value = current.Voices switch
                        {
                            VoiceMode.OnlyMurmurs => names.OnlyMurmurs,
                            VoiceMode.Silent => names.Silent,
                            _ => names.WordsAndMurmurs,
                        },
                    },
                    MenuAction.ChangeSpeed => item with
                    {
                        Value = current.Speed switch
                        {
                            TextSpeed.Slow => names.Slow,
                            TextSpeed.Fast => names.Fast,
                            TextSpeed.AtOnce => names.AtOnce,
                            _ => names.Normal,
                        },
                    },
                    MenuAction.ChangeSize => item with { Value = current.Size == TextSize.Large ? names.Large : names.Small },
                    MenuAction.ChangeCalm => item with { Value = current.IsCalm ? menus.Style.On : menus.Style.Off },
                    _ => item,
                }),
            ],
        };
    }

    private IEnumerable<MenuItem<MenuAction>> ListSlots()
    {
        return Enumerable.Range(0, book.Count)
            .Select(slot => Line($"{slot + 1}.  {book.GetTitle(slot) ?? menus.Chapters.Empty}", MenuAction.Slot));
    }

    private IReadOnlyList<ChapterName> ListReachedChapters()
    {
        return [.. menus.Chapters.Items.Where(chapter => chapters.HasReached(chapter.Scene))];
    }

    private IEnumerable<MenuItem<MenuAction>> ListEndings()
    {
        // What was not found yet gives nothing away.
        return menus.Ended.Select(
            ended => Line(endings.Has(ended.Key) ? ended.Value.Heading : menus.Chapters.NotFound, MenuAction.Nothing));
    }

    private void ThrowIfWrong()
    {
        foreach (MenuScreen<MenuAction> screen in (MenuScreen<MenuAction>[])[
            menus.FirstStart, menus.Title, menus.Paused, menus.Settings, menus.Stories, menus.GiveUp, menus.ChapterList, menus.EndingList,
            .. menus.Ended.Values])
        {
            // The game adds lines to some menus, so these need none of their own.
            _ = CreateMenu(screen with { Items = [.. screen.Items, Line("check", MenuAction.Back)] });
        }
    }
}

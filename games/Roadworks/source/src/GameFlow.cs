// 261227_code
// 261227_documentation
using System.Globalization;
using Shvlchck.Games.Roadworks.Colors;
using Shvlchck.Games.Roadworks.Drawing;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Tracks;
using Shvlchck.Menus;

namespace Shvlchck.Games.Roadworks;

/// <summary>What the player sees.</summary>
internal enum GameScreen
{
    Title,
    Driving,
    Paused,

    /// <summary>The choice of a track for a race.</summary>
    RaceTracks,

    /// <summary>The choice of a track for driving alone against the clock.</summary>
    TimeTrialTracks,

    /// <summary>The choice of a color for the player's car.</summary>
    Colors,
    Settings,

    /// <summary>The places and times after a race.</summary>
    Results,
}

/// <summary>Leads from the title through the choices to a drive and back. It knows nothing about cars, keys or pictures.</summary>
internal sealed class GameFlow
{
    private MenusFile menus;
    private IReadOnlyList<TrackEntry> tracks;

    /// <summary>How many laps the best races in the menus have.</summary>
    private int lapsOfRace;

    /// <summary>Where the settings or a choice were opened from, and which line was selected there.</summary>
    private (GameScreen Screen, int Line) opener;

    private float secondsOnScreen;

    /// <param name="files">The menus, the tracks and the rules of a race.</param>
    /// <param name="settings">The player's settings.</param>
    /// <param name="bestTimes">The player's best times.</param>
    /// <param name="color">The color of the player's car.</param>
    /// <exception cref="Core.ShvlchckException">Thrown when a menu has a mistake, such as no lines.</exception>
    public GameFlow(GameFiles files, SettingsKeeper settings, BestTimes bestTimes, PlayerColor color)
    {
        menus = files.Menus;
        tracks = files.Tracks;
        lapsOfRace = files.Race.Laps;
        Settings = settings;
        BestTimes = bestTimes;
        Color = color;

        // A mistake in a menu stops the game at the start, and not when the player gets there.
        Check(menus);
        Open(GameScreen.Title);
    }

    public SettingsKeeper Settings { get; }

    public BestTimes BestTimes { get; }

    public PlayerColor Color { get; }

    /// <summary>
    /// The number of the track that is driven, counted from 0. The test area is the one after the last track.
    /// </summary>
    public int PlaceIndex { get; private set; }

    /// <summary>Whether a race or a time trial is going on. If not, the title shows the car alone at the start.</summary>
    public bool HasDrive { get; private set; }

    /// <summary>Whether the player races against others, and does not drive alone.</summary>
    public bool IsRace { get; private set; }

    /// <summary>The menu on the screen, or null while driving.</summary>
    public Menu<MenuAction>? Menu { get; private set; }

    public GameScreen Screen { get; private set; }

    /// <summary>
    /// True when the last step began or ended a race or a time trial, so that the game needs new cars. <see cref="PlaceIndex"/>,
    /// <see cref="HasDrive"/> and <see cref="IsRace"/> say which.
    /// </summary>
    public bool IsNewDriveRequested { get; private set; }

    /// <summary>True when the player asked in the menu for the car to be put back.</summary>
    public bool IsPutBackRequested { get; private set; }

    /// <summary>True when the player asked in the menu to begin again at the start.</summary>
    public bool IsStartAgainRequested { get; private set; }

    /// <summary>True when the player asked for the licenses in the last step.</summary>
    public bool AreLicensesRequested { get; private set; }

    public bool IsQuitRequested { get; private set; }

    /// <summary>Whether another line was selected or a setting changed in the last step.</summary>
    public bool HasMovedInMenu { get; private set; }

    /// <summary>Whether the player chose a line, went back or paused in the last step.</summary>
    public bool HasChosenInMenu { get; private set; }

    /// <summary>The player's place in the race that is over, and whether it was the best one on the track.</summary>
    public (int Place, bool IsNewBest) Result { get; private set; }

    /// <summary>The number of the color that the car shows. In the menu of the colors, it is the selected one.</summary>
    public int ShownColorIndex =>
        Screen == GameScreen.Colors && Menu?.SelectedItem.Action == MenuAction.ChooseColor ? Menu.SelectedIndex : Color.Index;

    /// <summary>
    /// Uses files that were read again. An open menu begins at its first line. The player stays on the same track, or goes to the
    /// first one if it is gone.
    /// </summary>
    /// <exception cref="Core.ShvlchckException">Thrown when a menu has a mistake.</exception>
    public void UseFiles(GameFiles files)
    {
        Check(files.Menus);
        PlaceIndex = FindPlace(files.Tracks);
        menus = files.Menus;
        tracks = files.Tracks;
        lapsOfRace = files.Race.Laps;
        Color.Colors = files.Colors.Colors;
        opener.Line = 0;
        Open(Screen);
    }

    /// <summary>Finds where the player's track is in a new list of tracks.</summary>
    public int FindPlace(IReadOnlyList<TrackEntry> newTracks)
    {
        if (PlaceIndex == tracks.Count)
        {
            return newTracks.Count;
        }

        string fileName = tracks[PlaceIndex].FileName;
        return newTracks.Index().FirstOrDefault(track => track.Item.FileName == fileName).Index;
    }

    /// <summary>Shows the results. Call it when the player is at the finish of a race.</summary>
    /// <param name="place">The player's place, from 1 for the winner.</param>
    /// <param name="isNewBest">Whether it was the player's best race on the track.</param>
    public void ShowResults(int place, bool isNewBest)
    {
        Result = (place, isNewBest);
        Open(GameScreen.Results);
    }

    /// <summary>Leaves the results of a race that is gone, because its files were read again and it has started over.</summary>
    public void LeaveResults()
    {
        if (opener.Screen == GameScreen.Results)
        {
            opener = (GameScreen.Driving, 0);
        }

        if (Screen == GameScreen.Results)
        {
            Open(GameScreen.Driving);
        }
    }

    /// <summary>Plays one step of the menu, or opens it.</summary>
    /// <param name="input">What the player does.</param>
    /// <param name="seconds">How long the step is.</param>
    /// <returns>
    /// True when the cars drive in this step. They also do behind the results. A button that closes a menu does nothing else.
    /// </returns>
    public bool Step(in MenuInput input, float seconds)
    {
        IsNewDriveRequested = false;
        IsPutBackRequested = false;
        IsStartAgainRequested = false;
        AreLicensesRequested = false;
        HasMovedInMenu = false;
        HasChosenInMenu = false;
        secondsOnScreen += seconds;

        if (Menu is null)
        {
            if (input.IsPausePressed || input.WasFocusLost)
            {
                // Only the player's own press makes a sound.
                HasChosenInMenu = input.IsPausePressed;
                Open(GameScreen.Paused);
                return false;
            }

            return true;
        }

        if (Screen == GameScreen.Results && secondsOnScreen < menus.ResultList.SecondsBeforeMenu)
        {
            return true;
        }

        StepMenu(Menu, input);
        return Screen == GameScreen.Results;
    }

    private void StepMenu(Menu<MenuAction> menu, in MenuInput input)
    {
        // The Start button of a gamepad pauses and also chooses. It closes the pause menu, and chooses everywhere else.
        if (input.IsBackPressed || (input.IsPausePressed && (Screen == GameScreen.Paused || !input.IsSelectPressed)))
        {
            // The title is the first screen, so there is nothing to go back to.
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

    private void Do(MenuAction action, int line)
    {
        switch (action)
        {
            case MenuAction.Continue:
                Open(GameScreen.Driving);
                break;

            case MenuAction.PutBack:
                IsPutBackRequested = true;
                Open(GameScreen.Driving);
                break;

            case MenuAction.StartAgain:
                IsStartAgainRequested = true;
                Open(GameScreen.Driving);
                break;

            case MenuAction.Race:
                OpenFromHere(GameScreen.RaceTracks, line);
                break;

            case MenuAction.TimeTrial:
                OpenFromHere(GameScreen.TimeTrialTracks, line);
                break;

            case MenuAction.OtherTrack:
                OpenFromHere(IsRace ? GameScreen.RaceTracks : GameScreen.TimeTrialTracks, line);
                break;

            case MenuAction.StartTrack:
                IsRace = Screen == GameScreen.RaceTracks;
                PlaceIndex = line;
                HasDrive = true;
                IsNewDriveRequested = true;
                Open(GameScreen.Driving);
                break;

            case MenuAction.Colors:
                OpenFromHere(GameScreen.Colors, line);
                break;

            case MenuAction.ChooseColor:
                Color.Choose(line);
                GoBack();
                break;

            case MenuAction.Settings:
                OpenFromHere(GameScreen.Settings, line);
                break;

            case MenuAction.Title:
                GoToTitle();
                break;

            case MenuAction.Back:
                GoBack();
                break;

            case MenuAction.Licenses:
                AreLicensesRequested = true;
                break;

            case MenuAction.Quit:
                IsQuitRequested = true;
                break;
        }
    }

    private void GoBack()
    {
        switch (Screen)
        {
            case GameScreen.Paused:
                Open(GameScreen.Driving);
                break;

            case GameScreen.Results:
                GoToTitle();
                break;

            case GameScreen.RaceTracks or GameScreen.TimeTrialTracks or GameScreen.Colors or GameScreen.Settings:
                Open(opener.Screen);
                Menu?.Select(opener.Line);
                break;
        }
    }

    /// <summary>Ends the race or the time trial. The car stands alone at the start of the same track, or of the first one.</summary>
    private void GoToTitle()
    {
        HasDrive = false;
        IsNewDriveRequested = true;

        if (PlaceIndex == tracks.Count)
        {
            // The gray test area is no place for a title.
            PlaceIndex = 0;
        }

        Open(GameScreen.Title);
    }

    private void OpenFromHere(GameScreen screen, int line)
    {
        opener = (Screen, line);
        Open(screen);
    }

    private void Open(GameScreen screen)
    {
        if (Screen == GameScreen.Settings)
        {
            // A menu saves while nothing is held down, so a change can still be waiting when the player leaves it.
            Settings.Save();
        }

        Screen = screen;
        secondsOnScreen = 0f;
        Menu = screen switch
        {
            GameScreen.Title => CreateMenu(menus, menus.Title, isNarrow: true),
            GameScreen.Paused => CreateMenu(menus, menus.Paused),
            GameScreen.RaceTracks => CreateMenu(menus, AddTracks(menus.RaceTracks)),
            GameScreen.TimeTrialTracks => CreateMenu(menus, AddTracks(menus.TimeTrialTracks, CreateTestAreaLine())),
            GameScreen.Colors => CreateMenu(menus, AddColors(menus.Colors), isNarrow: true),
            GameScreen.Settings => CreateMenu(menus, menus.Settings),
            GameScreen.Results => CreateMenu(menus, menus.Results with { Heading = GetResultHeading() }),
            _ => null,
        };

        if (screen == GameScreen.TimeTrialTracks || (screen == GameScreen.RaceTracks && PlaceIndex < tracks.Count))
        {
            Menu?.Select(PlaceIndex);
        }
        else if (screen == GameScreen.Colors)
        {
            Menu?.Select(Color.Index);
        }
    }

    /// <summary>Gives the best race on the track in a line of the choice of a track, or null when the line has no track.</summary>
    /// <param name="line">The number of the line, counted from 0.</param>
    public string? GetBestRaceText(int line)
    {
        return line < tracks.Count ? FormatBestTime(BestTimes.GetRace(tracks[line].FileName, lapsOfRace)) : null;
    }

    /// <summary>Gives the text below the heading of the menu, with the best time in it.</summary>
    public string? GetNote()
    {
        string? note = Screen == GameScreen.Results && Result.IsNewBest ? menus.ResultList.NewBest : Menu?.Screen.Note;
        return note?.Replace("{best}", GetBestRaceText(PlaceIndex), StringComparison.Ordinal);
    }

    private string GetResultHeading()
    {
        return Result.Place == 1
            ? menus.ResultList.Won
            : menus.Results.Heading.Replace("{place}", Result.Place.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }

    private string FormatBestTime(double? seconds)
    {
        return seconds is double time ? ClockText.Format(time) : menus.BestTimes.None;
    }

    /// <summary>Puts a line for each track, with its best lap, above the lines from the file.</summary>
    /// <param name="screen">The choice of a track from the file.</param>
    /// <param name="linesBelow">More lines to put below the tracks.</param>
    private MenuScreen<MenuAction> AddTracks(MenuScreen<MenuAction> screen, params IEnumerable<MenuItem<MenuAction>> linesBelow)
    {
        IEnumerable<MenuItem<MenuAction>> lines = tracks.Select(track => new MenuItem<MenuAction>
        {
            Text = track.File.Name,
            Action = MenuAction.StartTrack,
            Value = FormatBestTime(BestTimes.GetLap(track.FileName)),
        });
        return screen with { Items = [.. lines, .. linesBelow, .. screen.Items] };
    }

    private MenuItem<MenuAction> CreateTestAreaLine()
    {
        // The empty value puts the line below the others, and not into the middle.
        return new MenuItem<MenuAction> { Text = menus.TestArea, Action = MenuAction.StartTrack, Value = string.Empty };
    }

    /// <summary>Puts a line for each color above the lines from the file. The empty value leaves room for the color itself.</summary>
    private MenuScreen<MenuAction> AddColors(MenuScreen<MenuAction> screen)
    {
        IEnumerable<MenuItem<MenuAction>> lines = Color.Colors.Select(
            color => new MenuItem<MenuAction> { Text = color.Name, Action = MenuAction.ChooseColor, Value = string.Empty });
        return screen with { Items = [.. lines, .. screen.Items] };
    }

    private void Check(MenusFile file)
    {
        foreach (MenuScreen<MenuAction> screen in file.GetScreens())
        {
            _ = CreateMenu(file, screen);

            if (screen.Items.Any(item => item.Action is MenuAction.StartTrack or MenuAction.ChooseColor))
            {
                throw DataMistake.In(
                    MenusFile.FileName,
                    $"The screen \"{screen.Heading}\" uses 'startTrack' or 'chooseColor', but the game adds those lines by itself. Use "
                        + "'race', 'timeTrial' or 'colors' to open the choice.");
            }
        }
    }

    private Menu<MenuAction> CreateMenu(MenusFile file, MenuScreen<MenuAction> screen, bool isNarrow = false)
    {
        return new Menu<MenuAction>(screen, isNarrow ? file.Style with { RowWidth = file.NarrowRowWidth } : file.Style, Settings);
    }
}

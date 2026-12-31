// 261230_code
// 261230_documentation
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Figures;
using Shvlchck.Games.WellSpoken.Development;
using Shvlchck.Games.WellSpoken.Drawing;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Games.WellSpoken.Playback;
using Shvlchck.Games.WellSpoken.Reading;
using Shvlchck.Games.WellSpoken.Saving;
using Shvlchck.Games.WellSpoken.Showing;
using Shvlchck.Graphics;
using Shvlchck.Menus;
using Shvlchck.Music;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken;

/// <summary>
/// A visual novel about a well with voices in jars. This class connects the story and the menus to the player, the picture and the sound.
/// </summary>
internal sealed class WellSpokenGame : Game
{
    /// <summary>The actions in <c>input.json</c> for what the player can do besides reading and choosing.</summary>
    private static readonly IReadOnlyList<(string Action, SceneCommand Command)> CommandActions =
    [
        ("go-back", SceneCommand.GoBack),
        ("show-said", SceneCommand.ShowSaid),
        ("skip", SceneCommand.Skip),
        ("read-by-self", SceneCommand.ReadBySelf),
    ];

    private readonly GameData data;
    private readonly bool isExported;
    private readonly int stepsPerSecond;
    private readonly SafePlayerFiles playerFiles;
    private readonly Preferences preferences;
    private readonly Chapters chapters;
    private readonly FoundEndings endings;
    private readonly StoryBook book;
    private readonly ReadLines readLines;
    private readonly LastJar lastJar;

    // Whoever develops the game can read these again while it runs.
    private GameFiles loadedFiles;

    /// <summary>The files with words of the size and speed that the player chose.</summary>
    private GameFiles files;
    private ReadingButtonRow buttons;
    private StageShow show;

    /// <summary>This font only measures. So the story can be told without a graphics card.</summary>
    private Font measuringFont;

    /// <summary>What went wrong when the data was read again, or null.</summary>
    private string[]? dataMistake;
    private Devices? devices;
    private SceneCommand? pointedButton;

    /// <summary>Where the story is saved.</summary>
    private int slot;

    /// <summary>Whether the player last did something with a gamepad.</summary>
    private bool usesGamepad;

    public WellSpokenGame(GameStart start)
    {
        data = start.Data;
        isExported = start.IsExported;
        loadedFiles = GameFiles.Read(data);
        stepsPerSecond = data.ReadGameFile().StepsPerSecond;

        // A damaged file or a full disk must not keep the player from playing.
        playerFiles = new SafePlayerFiles(start.PlayerFiles);
        book = new StoryBook(start.PlayerFiles);
        readLines = new ReadLines(playerFiles);
        lastJar = new LastJar(playerFiles);
        preferences = new Preferences(playerFiles);
        chapters = new Chapters(playerFiles);
        endings = new FoundEndings(playerFiles);
        files = Restyle(loadedFiles);
        measuringFont = Font.Load(data, files.Reading.Box.Font, graphics: null);
        SettingsKeeper settings = new(playerFiles, data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        Flow = new GameFlow(files.Menus, settings, preferences, book, chapters, endings);
        buttons = new ReadingButtonRow(files.Reading);
        show = new StageShow(files, stepsPerSecond) { IsCalm = preferences.Current.IsCalm };
        ShowTitlePlace();
    }

    /// <summary>What goes on in the background, once the game is loaded.</summary>
    public MusicDirector? Director => devices?.Music;

    /// <summary>What draws the words, once the game is loaded.</summary>
    public ReadingPainter? ReadingPainter => devices?.ReadingPainter;

    /// <summary>What was wrong when the data was read again, or null.</summary>
    public IReadOnlyList<string>? DataMistake => dataMistake;

    /// <summary>Whether the last thing the player did was with a gamepad.</summary>
    public bool UsesGamepad => usesGamepad;

    /// <summary>The page with all people and feelings, while it is open. Only the one who develops the game can open it.</summary>
    public PeoplePage? People { get; private set; }

    /// <summary>How the stage of the story is shown.</summary>
    public StageShow Show => show;

    /// <summary>The screens that lead through the game.</summary>
    public GameFlow Flow { get; }

    /// <summary>What is read now, or null before a story was begun or continued.</summary>
    public SceneReader? Reader { get; private set; }

    /// <summary>The page with everything that was said so far, while it is open.</summary>
    public SaidPage? Said { get; private set; }

    private PlayerSettings Settings => Flow.Settings.Current;

    private PlayerFileProblem Problem => playerFiles.Problem != PlayerFileProblem.None ? playerFiles.Problem : book.Problem;

    protected override void Load(GameDevices gameDevices)
    {
        GraphicsDevice graphics = gameDevices.Graphics;
        MenuPainter menuPainter = new(files.Menus.Style, Font.Load(data, files.Menus.Style.Font, graphics), graphics);
        MusicDirector music = new(data, files, gameDevices.Mixer, stepsPerSecond);
        devices = CreateDevices(gameDevices, files, buttons, menuPainter, new PlainShapes(graphics), music);
        ApplyVolumes(devices);
        gameDevices.Window.IsFullScreen = Settings.IsFullScreen;
    }

    protected override void Update(StepTime time, InputState input)
    {
        if (!isExported && UseDevelopmentKeys(input))
        {
            return;
        }

        Devices loaded = GetDevices();
        bool wasFullScreen = Settings.IsFullScreen;
        MenuInput menuInput = MenuInput.Read(input);
        pointedButton = buttons.Find(menuInput.Pointer, menuInput.ScreenSize);
        FollowDevice(input);
        GameScreen screenBefore = Flow.Screen;
        PreferencesFile preferencesBefore = preferences.Current;
        bool goesOn = Flow.Step(menuInput);
        ApplyVolumes(loaded);

        if (preferences.Current != preferencesBefore)
        {
            loaded = ApplyPreferences(loaded);
        }

        HearMenu(loaded);

        if (goesOn)
        {
            StepStory(loaded, input, menuInput);
        }
        else if (screenBefore != Flow.Screen || Flow.StoryRequest is not null)
        {
            FollowFlow(loaded, screenBefore);
        }

        ApplyRequests(loaded, wasFullScreen);
        loaded.Music.Step(
            Reader?.Stage ?? TitleStage(),
            Flow.Screen is not (GameScreen.Reading or GameScreen.Said),
            loaded.Speaker.IsSpeaking,
            Reader is null ? null : loaded.Directions.Tunes);
    }

    protected override void Draw(Frame frame)
    {
        Devices loaded = GetDevices();
        frame.Clear(Color.Black);

        if (People is not null)
        {
            loaded.StagePainter.Draw(frame, People.Show, frame.Blend);
            loaded.DevelopmentPainter.Draw(frame, dataMistake ?? People.Lines);
            return;
        }

        // Behind a menu nothing moves, and drawing between the last two steps would make everybody tremble.
        loaded.StagePainter.Draw(frame, show, Flow.Screen == GameScreen.Reading ? frame.Blend : 1f);

        if (Flow.Menu is Menu<MenuAction> menu)
        {
            loaded.MenuPainter.Draw(frame, menu);
            loaded.MenuPainter.DrawProblem(frame, Problem, files.Menus.PlayerFiles);
        }
        else if (Said is not null)
        {
            loaded.ReadingPainter.DrawSaid(frame, Said);
        }
        else if (Reader is not null)
        {
            loaded.ReadingPainter.DrawWords(frame, Reader, pointedButton, usesGamepad);
        }

        if (Flow.Screen == GameScreen.FirstStart)
        {
            VoiceExample example = files.Menus.Example;
            loaded.ReadingPainter.DrawExample(frame, example.Says, example.Top);
        }

        if (dataMistake is not null)
        {
            loaded.DevelopmentPainter.Draw(frame, dataMistake);
        }
    }

    protected override void ReportState(GameState state)
    {
        state.Add("screen", Flow.Screen);
        Flow.Menu?.ReportState(state);

        if (Reader is SceneReader reader)
        {
            ReportStory(state.AddGroup("story"), reader);
        }

        if (Said is SaidPage page)
        {
            GameState said = state.AddGroup("said");
            said.Add("count", page.List.Count);
            said.Add("selected", page.Said.Count == 0 ? null : page.Said[page.List.Selected].Text);
            said.Add("saidAgain", page.SaidAgain?.Text);
        }

        state.Add("playerFileProblem", Problem);
        Settings.ReportState(state.AddGroup("settings"));
        PreferencesFile chosen = preferences.Current;
        state.Add("voices", chosen.Voices);
        state.Add("textSpeed", chosen.Speed);
        state.Add("textSize", chosen.Size);
        state.Add("isCalm", chosen.IsCalm);
        Director?.Music.ReportState(state.AddGroup("music"));
        state.Add("ambient", Director?.Ambient);
    }

    private void ReportStory(GameState state, SceneReader reader)
    {
        state.Add("scene", reader.Progress.Scene.Name);
        state.Add("part", reader.Progress.Conversation.Place?.Part);
        state.Add("line", reader.Progress.Position.Line);
        state.Add("ending", reader.Progress.Ending);
        state.Add("place", reader.Stage.Place);
        state.AddList("people", reader.Stage.People, (group, person) =>
        {
            group.Add("name", person.Name);
            group.Add("spot", person.Spot!.Value);
        });
        state.Add("placeShown", show.Scenery.Name);
        state.Add("jarToOpen", GetOpening(reader)?.Jar);
        state.Add("isBoxVisible", reader.IsBoxVisible);
        reader.Box.ReportState(state.AddGroup("box"));
        state.Add("wasLineRead", reader.WasLineRead);
        state.Add("isSkipping", reader.IsSkipping);
        state.Add("isReadingBySelf", reader.IsReadingBySelf);
        state.Add("canGoBack", reader.Progress.CanGoBack);
    }

    /// <summary>Does what helps whoever develops the game.</summary>
    /// <returns>True when the page with all people is open, so the story stands still.</returns>
    private bool UseDevelopmentKeys(InputState input)
    {
        Devices loaded = GetDevices();

        if (input.WasPressed("read-data-again"))
        {
            ReadDataAgain(loaded);
            loaded = GetDevices();
        }

        if (input.WasPressed("show-people"))
        {
            loaded.Speaker.Stop();
            Reader?.FinishLine();
            People = People is null ? new PeoplePage(files, loaded.Speaker, stepsPerSecond) : null;
            return true;
        }

        People?.Step(input);
        return People is not null;
    }

    /// <summary>Reads everything again except the menus, the settings and the notes of the song. The story goes on at the same line.</summary>
    private void ReadDataAgain(Devices loaded)
    {
        try
        {
            GameFiles newLoadedFiles = GameFiles.Read(data);
            GameFiles newFiles = Restyle(newLoadedFiles);
            (GameMusic Music, byte[] Contents) newMusic = loaded.Music.ReadMusic(newFiles);
            ReadingButtonRow newButtons = new(newFiles.Reading);
            StoryProgress? progress = Reader is null ? null : StoryProgress.Continue(newFiles.Story, Reader.Progress.Position);
            Devices newDevices = CreateDevices(loaded.Engine, newFiles, newButtons, loaded.MenuPainter, loaded.Shapes, loaded.Music);
            newDevices.Music.Use(newFiles, newMusic);
            newDevices.Speaker.TakeOverEchoes(loaded.Speaker);
            loaded.Speaker.Stop();
            loaded.StagePainter.Dispose();
            loaded.ReadingPainter.Dispose();
            loadedFiles = newLoadedFiles;
            files = newFiles;
            buttons = newButtons;
            devices = newDevices;
            measuringFont = Font.Load(data, files.Reading.Box.Font, graphics: null);
            show = new StageShow(files, stepsPerSecond) { IsCalm = preferences.Current.IsCalm };
            People = People is null ? null : new PeoplePage(files, newDevices.Speaker, stepsPerSecond);
            dataMistake = null;
            ContinueAfterReading(newDevices, progress);
        }
        catch (Exception exception) when (exception is ShvlchckException or IOException or UnauthorizedAccessException)
        {
            // An editor that is still saving a file can make it impossible to read for a moment.
            dataMistake = exception.Message.Split('\n', StringSplitOptions.TrimEntries);
        }
    }

    private void ContinueAfterReading(Devices loaded, StoryProgress? progress)
    {
        if (progress is null)
        {
            ShowTitlePlace();
            return;
        }

        Reader = new SceneReader(progress, CreateReaderSettings(loaded), isNew: false);
        show.Jump(Reader.Stage, FindSpeech(loaded, Reader), Reader.Progress.Facts);
    }

    private Devices CreateDevices(
        GameDevices engine, GameFiles from, ReadingButtonRow buttonRow, MenuPainter menuPainter, PlainShapes shapes, MusicDirector music)
    {
        Font font = Font.Load(data, from.Reading.Box.Font, engine.Graphics);
        LineSpeaker speaker = new(data, from, engine.Mixer) { Mode = preferences.Current.Voices };
        return new Devices(
            engine,
            speaker,
            new SceneDirections(from, speaker, stepsPerSecond),
            music,
            font,
            menuPainter,
            shapes,
            new StagePainter(data, from, shapes, engine.Graphics),
            new ReadingPainter(from, font, shapes, buttonRow, engine.Graphics),
            new DevelopmentPainter(from.Stage, font, shapes));
    }

    /// <summary>Does what opening or leaving a menu means for the story.</summary>
    private void FollowFlow(Devices loaded, GameScreen screenBefore)
    {
        // Whatever was said again on the page, or as an example, ends with it.
        if (Said is not null || screenBefore == GameScreen.FirstStart)
        {
            Said = null;
            loaded.Speaker.Stop();
        }

        switch (Flow.StoryRequest)
        {
            case { Kind: StoryRequestKind.Begin } request:
                slot = request.Slot;
                Open(loaded, StoryProgress.Begin(files.Story, lastJar.Facts), isNew: true);
                break;

            case { Kind: StoryRequestKind.Continue } request when book.Load(request.Slot) is StoryPosition position:
                slot = request.Slot;
                Open(loaded, StoryProgress.Continue(files.Story, position), isNew: false);
                break;

            case { Kind: StoryRequestKind.BeginChapter } request when chapters.Find(request.Chapter!) is StoryPosition way:
                slot = request.Slot;
                Open(loaded, StoryProgress.Continue(files.Story, way), isNew: true);
                break;

            case { Kind: StoryRequestKind.GoBack }:
                StepReader(loaded, new SceneInput(default, SceneCommand.GoBack));
                break;

            default:
                Reader?.FinishLine();
                break;
        }

        if (Flow.Screen == GameScreen.Title)
        {
            Reader = null;
            ShowTitlePlace();
        }
    }

    private Stage TitleStage()
    {
        return Stage.Empty.After(new StageDirection { ChangePlace = files.Stage.TitlePlace }, files.Cast.ForScenes);
    }

    private void ShowTitlePlace()
    {
        show.Jump(TitleStage(), default);
    }

    private void Open(Devices loaded, StoryProgress progress, bool isNew)
    {
        // The reader hears the first line at once, and nothing that an earlier story asked for should be heard then.
        loaded.Directions.Tunes.Clear();
        loaded.Directions.BeginStep();
        Reader = new SceneReader(progress, CreateReaderSettings(loaded), isNew);
        show.Jump(Reader.Stage, FindSpeech(loaded, Reader), Reader.Progress.Facts);
        Save(Reader);
    }

    private SceneReaderSettings CreateReaderSettings(Devices loaded)
    {
        return new SceneReaderSettings
        {
            Box = files.Reading.Box,
            Font = measuringFont,
            SelfReading = files.Reading.SelfReading,
            StepsPerSecond = stepsPerSecond,
            SecondsPerSkippedLine = files.Reading.SecondsPerSkippedLine,
            ReadLines = readLines,
            Speaker = loaded.Speaker,
            Directions = loaded.Directions,
        };
    }

    /// <summary>Finds the jar that the player opens now, or null.</summary>
    private static JarOpening? GetOpening(SceneReader reader)
    {
        return (reader.Task as HeardJarOpening)?.Opening;
    }

    /// <summary>Uses the size and speed of the words that the player chose.</summary>
    private GameFiles Restyle(GameFiles source)
    {
        PreferencesFile chosen = preferences.Current;
        return source with { Reading = source.Reading.For(chosen.Size, chosen.Speed) };
    }

    private Devices ApplyPreferences(Devices loaded)
    {
        files = Restyle(loadedFiles);
        show.IsCalm = preferences.Current.IsCalm;
        loaded.Speaker.Mode = preferences.Current.Voices;
        Reader?.Restyle(CreateReaderSettings(loaded));
        loaded.ReadingPainter.Dispose();
        ReadingPainter painter = new(files, loaded.Font, loaded.Shapes, buttons, loaded.Engine.Graphics);
        devices = loaded with { ReadingPainter = painter };
        return devices;
    }

    /// <summary>A soft sound when the player moves in a menu or chooses something.</summary>
    private void HearMenu(Devices loaded)
    {
        if (Flow.HasChosen)
        {
            loaded.Speaker.PlaySound(files.Sounds.Cues.MenuSelect, place: null);
        }
        else if (Flow.HasMenuMoved)
        {
            loaded.Speaker.PlaySound(files.Sounds.Cues.MenuMove, place: null);
        }
    }

    /// <summary>Remembers whether the player uses a gamepad, so that the words on the screen name its buttons.</summary>
    private void FollowDevice(InputState input)
    {
        if (input.WasPressed("used-gamepad"))
        {
            usesGamepad = true;
        }
        else if (input.WasPressed("used-keyboard") || input.HasMouseMoved)
        {
            usesGamepad = false;
        }
    }

    private void StepStory(Devices loaded, InputState input, in MenuInput menuInput)
    {
        SceneCommand? command = ReadCommand(input, menuInput);

        if (command == SceneCommand.ShowSaid)
        {
            SwitchSaidPage(loaded);
        }
        else if (Said is not null)
        {
            // The buttons are behind the page.
            Said.Step(menuInput);
        }
        else
        {
            StepReader(loaded, new SceneInput(ReadWords(input, menuInput), command)
            {
                IsGoOnDown = input.IsDown("go-on"),
                IsClickDown = menuInput.IsClickDown,
            });
        }
    }

    private void SwitchSaidPage(Devices loaded)
    {
        if (Said is null)
        {
            Reader!.FinishLine();
            Said = new SaidPage(Reader.Progress.ListSaid(), files.Reading.SaidPage, files.Reading.Box, loaded.Speaker);
        }
        else
        {
            Said = null;
            loaded.Speaker.Stop();
        }

        Flow.ShowSaid(Said is not null);
    }

    private void StepReader(Devices loaded, in SceneInput input)
    {
        SceneReader reader = Reader!;
        loaded.Directions.BeginStep();
        reader.Step(input);

        if (reader.HasJumped)
        {
            show.Jump(reader.Stage, FindSpeech(loaded, reader), reader.Progress.Facts);
        }

        show.Step(reader.Stage, FindSpeech(loaded, reader), GetOpening(reader)?.Movement ?? default, reader.Progress.Facts);

        if (reader.IsTimeToSave)
        {
            Save(reader);
        }

        if (reader.Progress.Ending is string ending)
        {
            lastJar.Keep(files.Story.FindFactsForNextStory(reader.Progress.Facts));
            endings.Add(ending);
            Flow.End(ending);
        }
    }

    private static FigureSpeech FindSpeech(Devices loaded, SceneReader reader)
    {
        string? feeling = reader.Speaker is null ? null : reader.Progress.Line?.Feeling;
        return new FigureSpeech(reader.Speaker, feeling, loaded.Speaker.MouthOpenness);
    }

    private void Save(SceneReader reader)
    {
        book.Save(slot, reader.Progress.Position, reader.Progress.Scene.Title);
        chapters.Remember(reader.Progress.Position, [.. files.Menus.Chapters.Items.Select(chapter => chapter.Scene)]);
        readLines.Save();
    }

    private SceneCommand? ReadCommand(InputState input, in MenuInput menuInput)
    {
        foreach ((string action, SceneCommand command) in CommandActions)
        {
            if (input.WasPressed(action))
            {
                return command;
            }
        }

        return menuInput.IsClickPressed && Said is null ? pointedButton : null;
    }

    private ConversationInput ReadWords(InputState input, in MenuInput menuInput)
    {
        return new ConversationInput(input.WasPressed("go-on"), input.WasPressed("choice-up"), input.WasPressed("choice-down"))
        {
            IsClickPressed = menuInput.IsClickPressed && pointedButton is null,
            HasMouseMoved = menuInput.HasMouseMoved,
            Pointer = menuInput.Pointer,
            ScreenSize = menuInput.ScreenSize,
        };
    }

    private void ApplyVolumes(Devices loaded)
    {
        loaded.Engine.Mixer.MusicVolume = Settings.MusicLoudness;
        loaded.Engine.Mixer.EffectsVolume = Settings.EffectsLoudness;
        loaded.Engine.Mixer.VoicesVolume = Settings.VoicesLoudness;
    }

    private void ApplyRequests(Devices loaded, bool wasFullScreen)
    {
        GameWindow window = loaded.Engine.Window;

        if (Flow.IsExampleRequested)
        {
            VoiceExample example = files.Menus.Example;
            loaded.Speaker.SayExample(example.Voice, example.Says, example.Echo);
        }

        // The window changes only when the player switches it, because it may refuse.
        if (Settings.IsFullScreen != wasFullScreen)
        {
            window.IsFullScreen = Settings.IsFullScreen;
        }

        // Every exported game must let the player read these.
        if (Flow.AreLicensesRequested)
        {
            window.ShowLicenses();
        }

        if (Flow.IsQuitRequested)
        {
            window.Close();
        }
    }

    private Devices GetDevices()
    {
        return devices ?? throw new InvalidOperationException("The engine plays and draws only after loading.");
    }

    /// <summary>What exists only after loading.</summary>
    private sealed record Devices(
        GameDevices Engine,
        LineSpeaker Speaker,
        SceneDirections Directions,
        MusicDirector Music,
        Font Font,
        MenuPainter MenuPainter,
        PlainShapes Shapes,
        StagePainter StagePainter,
        ReadingPainter ReadingPainter,
        DevelopmentPainter DevelopmentPainter);
}

// 261230_code
// 261228_documentation
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.CallASpade.Drawing;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Playback;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Games.CallASpade.Saving;
using Shvlchck.Games.CallASpade.Showing;
using Shvlchck.Games.CallASpade.Texts;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.CallASpade;

/// <summary>
/// A duel with cards about digging for treasures, against the computer. This class connects the duel and the menus to the player and the
/// picture.
/// </summary>
internal sealed partial class CallASpadeGame : Game
{
    /// <summary>The highest number from which cards are shuffled. It is short enough to write down.</summary>
    private const int HighestSeed = 999_999;

    private readonly GameData data;
    private readonly RandomNumbers random;
    private readonly bool isExported;
    private readonly int stepsPerSecond;
    private readonly SafePlayerFiles playerFiles;
    private readonly EveningBook book;
    private bool isPlayingBothSides;
    private GameFiles files;
    private GameDevices? devices;
    private Painters? painters;

    public CallASpadeGame(GameStart start)
    {
        data = start.Data;
        random = start.Random;
        isExported = start.IsExported;
        stepsPerSecond = data.ReadGameFile().StepsPerSecond;
        files = GameFiles.Read(data);

        // A damaged file or a full disk must not keep the player from playing.
        playerFiles = new SafePlayerFiles(start.PlayerFiles);
        SettingsKeeper settings = new(playerFiles, data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        book = new EveningBook(start.PlayerFiles);
        Flow = new GameFlow(files.Menus, files.Guests, settings, files.Planning.Level, book);
        Desk = LayTableBehindTheMenu();
        Movement = CreateMovement(isDealt: false);
        Chatter = CreateChatter();
    }

    /// <summary>The menus and the way into them.</summary>
    public GameFlow Flow { get; }

    /// <summary>The duel and what the player needs to play it.</summary>
    public DuelDesk Desk { get; private set; }

    /// <summary>Where everything on the table is on its way. It only follows the duel.</summary>
    public TableMovement Movement { get; private set; }

    /// <summary>What the development key has to say, or null.</summary>
    public Notice? Notice { get; private set; }

    private PlayerSettings Settings => Flow.Settings.Current;

    protected override void Load(GameDevices gameDevices)
    {
        devices = gameDevices;
        painters = CreatePainters(files);
        UseAudio(LoadMusic());
        gameDevices.Window.IsFullScreen = Settings.IsFullScreen;
    }

    protected override void Update(StepTime time, InputState input)
    {
        bool wasFullScreen = Settings.IsFullScreen;

        if (!isExported)
        {
            UseDevelopmentKeys(input);
        }

        bool wasTalking = Flow.Screen == GameScreen.Talking;
        BeginAudioStep(time.StepSeconds);
        bool goesOn = Flow.Step(ReadMenuInput(input));
        PlayMenuSounds();
        Desk.Level = Flow.Level;

        if (goesOn)
        {
            FinishMovementForPlayer(input);
            StepDuel(input, time.StepSeconds);
        }
        else
        {
            Desk.Interrupt();
        }

        if (wasTalking)
        {
            Talk(input);
        }

        if (Flow.AreCardsRequested)
        {
            ShowUnseenCards();
        }

        if (Flow.MatchToBegin is MatchSetup match)
        {
            // Beginning is a small disadvantage, so another try of the same game is begun by the other one.
            BeginMatch(match, Flow.IsAnotherTry ? Desk.Duel.Beginner.GetOther() : Side.Near);

            if (!Flow.IsAnotherTry)
            {
                BeginEveningTalk(match);
            }
        }
        else if (Flow.IsContinueRequested && book.Running is SavedDuel saved)
        {
            Continue(saved);
        }

        ApplyStoryRequests();
        ApplyRequests(GetDevices().Window, wasFullScreen);
        Movement.IsCalm = Flow.IsCalm;
        Movement.Room.JarsLeft = book.CountJars(files.Room.Jars.Count);
        Movement.Step(Desk, time.StepSeconds);
        FollowTable(input, goesOn, time.StepSeconds);
        Notice = Notice?.Step(time.StepSeconds);
    }

    protected override void Draw(Frame frame)
    {
        Painters loaded = GetPainters();
        frame.Clear(files.Look.Background);
        loaded.Table.Draw(frame, Desk, Movement, frame.Blend, SpeakerAtTable);

        if (talk is not null)
        {
            DrawTalk(frame, loaded);
        }
        else if (Flow.Menu is Menu<MenuAction> menu)
        {
            loaded.Menu.Draw(frame, menu, Flow.GetNote());
            loaded.Menu.DrawProblem(frame, Problem, files.Menus.PlayerFiles);
        }
        else
        {
            loaded.Hud.Draw(frame, Desk);
            DrawLine(frame, loaded);
        }

        if (Notice is Notice notice)
        {
            loaded.Hud.DrawNotice(frame, notice.Text);
        }
    }

    protected override void ReportState(GameState state)
    {
        state.Add("screen", Flow.Screen);
        Flow.Menu?.ReportState(state);
        state.Add("note", Flow.GetNote());
        DuelReport.Add(state.AddGroup("duel"), Desk, files.Guests[Desk.Match.Cards]);
        AddEvening(state.AddGroup("evening"));
        state.Add("isMoving", Movement.IsMoving);
        state.Add("guestMood", Movement.Guest.Mood);
        state.Add("isCalm", Flow.IsCalm);
        state.Add("notice", Notice?.Text);
        state.Add("playerFileProblem", Problem);
        ReportStory(state);
        Settings.ReportState(state.AddGroup("settings"));
    }

    /// <summary>What went wrong with the player's files, if anything.</summary>
    private PlayerFileProblem Problem => playerFiles.Problem != PlayerFileProblem.None ? playerFiles.Problem : book.Problem;

    /// <summary>Deals a new game and puts it on the table.</summary>
    internal void BeginMatch(MatchSetup match, Side beginner = Side.Near)
    {
        int seed = random.NextInteger(1, HighestSeed);

        // The guesses of the computer follow from a number that no deck can have, so they say nothing about the real cards.
        int computerSeed = random.NextInteger(HighestSeed + 1, 2 * HighestSeed);
        Duel duel = DuelDesk.Deal(files, match, seed, match.IsLesson ? Side.Near : beginner);
        string first = match.IsLesson ? files.Lesson.Prepared : files.Hud.Texts.Begin;
        OpponentChoice opponent = new(!isPlayingBothSides, Flow.Level, computerSeed);
        PutOnTable(new DuelDesk(files, match, duel, opponent, [first]), isDealt: true);
        Keep();
    }

    private void PutOnTable(DuelDesk desk, bool isDealt)
    {
        desk.ArePlansShown = Desk?.ArePlansShown ?? false;
        Desk = desk;
        Movement = CreateMovement(isDealt);
        Chatter = CreateChatter();
        Flow.Match = desk.Match;
        Flow.ShowDuel();
    }

    private TableMovement CreateMovement(bool isDealt)
    {
        return new TableMovement(files, stepsPerSecond, Desk, isDealt) { IsCalm = Flow.IsCalm };
    }

    /// <summary>A duel lies behind the first menu: the interrupted one, or one that waits to be dealt anew.</summary>
    private DuelDesk LayTableBehindTheMenu()
    {
        if (book.Running is SavedDuel saved && Restore(saved) is DuelDesk restored)
        {
            Flow.Match = restored.Match;
            return restored;
        }

        int guest = book.FindNextGuest(files.Guests) ?? 0;
        MatchSetup match = new(guest, guest, Lender: null, IsEvening: false, IsLesson: false);
        Flow.Match = match;
        return new DuelDesk(files, match, DuelDesk.Deal(files, match, seed: 1, Side.Near), new OpponentChoice(true, Flow.Level, HighestSeed + 1), []);
    }

    /// <summary>Plays the cards of a saved game again.</summary>
    /// <returns>The game as it was, or null when it is damaged or the data files have changed, so that it cannot go on.</returns>
    private DuelDesk? Restore(SavedDuel saved)
    {
        MatchSetup match = saved.Match;

        if (!match.IsPossible(files.Guests.Count))
        {
            return null;
        }

        Duel duel = DuelDesk.Deal(files, match, saved.Seed, saved.Beginner);

        if (EveningBook.Fingerprint(duel) != saved.Fingerprint)
        {
            return null;
        }

        foreach (DuelCommand command in saved.Commands)
        {
            if (DuelRules.Check(duel, command) != Refusal.None)
            {
                return null;
            }

            DuelRules.Play(duel, command);
        }

        Flow.Level = saved.Level;
        OpponentChoice opponent = new(true, saved.Level, saved.ComputerSeed);
        return duel.IsOver
            ? null
            : new DuelDesk(files, match, duel, opponent, [files.Hud.Texts.GoesOn], saved.Commands, saved.SeenLessons);
    }

    /// <summary>Goes on with a saved game. The menu offers only one that is possible, so any other trouble means dealing it anew.</summary>
    private void Continue(SavedDuel saved)
    {
        if (Restore(saved) is DuelDesk restored)
        {
            isPlayingBothSides = false;
            PutOnTable(restored, isDealt: false);
        }
        else
        {
            book.Forget();
            BeginMatch(saved.Match with { IsLesson = saved.Match.IsLesson && !book.IsLessonDone });
            Notice = new Notice(files.Hud.Texts.DuelBeganAgain, IsMistake: false, files.Hud.Texts.NoticeSeconds);
        }
    }

    /// <summary>Saves the game that is on the table. A game that one person plays alone is for development and is not kept.</summary>
    private void Keep()
    {
        _ = Desk.TakeSaveDue();

        if (!Desk.IsComputerPlaying)
        {
            return;
        }

        // Seed, beginner and cards give the same duel again. A sentence that is on the screen is read once more.
        Duel first = DuelDesk.Deal(files, Desk.Match, Desk.Seed, Desk.Duel.Beginner);
        List<Lesson> seen = [.. (Desk.Lessons?.Seen ?? []).Where(lesson => lesson != Desk.Lessons?.Current)];
        book.Keep(new SavedDuel(
            Desk.Match, Desk.Seed, Desk.Computer.Seed, Desk.Duel.Beginner, Desk.Level, EveningBook.Fingerprint(first), [.. Desk.History], seen));
    }

    private void ShowUnseenCards()
    {
        Side side = Desk.IsComputerPlaying ? Side.Near : Desk.Duel.Turn;
        Flow.ShowCards(CardListTexts.DescribeUnseen(Desk.Texts, files.Menus.CardList, Desk.GetView(side)));
    }

    private void EndDuel(Side winner)
    {
        if (Desk.IsComputerPlaying)
        {
            book.Finish(Desk.Match, Desk.Opponent, winner == Side.Near);
        }

        DuelResult result = new(
            winner,
            Desk.Duel.GetHoney(Side.Near),
            Desk.Duel.GetHoney(Side.Far),
            Desk.IsComputerPlaying,
            CardListTexts.DescribeAfter(Desk.Texts, files.Menus.CardList, Desk.Duel));
        EndWithTalk(winner == Side.Near, () => Flow.ShowResult(result));
    }

    private void AddEvening(GameState group)
    {
        group.Add("beaten", book.CountBeaten(files.Guests));
        group.Add("won", book.Won);
        group.Add("lost", book.Lost);
        group.Add("jars", book.CountJars(files.Room.Jars.Count));
        group.Add("canContinue", book.Running is SavedDuel running && running.Match.IsPossible(files.Guests.Count));
    }

    /// <summary>Does what helps whoever develops the game.</summary>
    private void UseDevelopmentKeys(InputState input)
    {
        if (input.WasPressed("read-data-again"))
        {
            ReadDataAgain();
        }

        if (input.WasPressed("play-both-sides"))
        {
            Desk.IsComputerPlaying = !Desk.IsComputerPlaying;
            isPlayingBothSides = !Desk.IsComputerPlaying;
        }

        if (input.WasPressed("show-plans"))
        {
            Desk.ArePlansShown = !Desk.ArePlansShown;
        }
    }

    /// <summary>Nobody waits for a movement: whoever does something new finds everything in its place.</summary>
    private void FinishMovementForPlayer(InputState input)
    {
        if (input.WasPressed("grab") || input.WasPressed("choose") || input.WasPressed("next") || input.WasPressed("previous"))
        {
            Movement.Finish(Desk);
        }
    }

    private void StepDuel(InputState input, float seconds)
    {
        Desk.Step(input, seconds);

        if (Desk.Duel.Winner is Side winner)
        {
            _ = Desk.TakeSaveDue();
            EndDuel(winner);
            return;
        }

        if (Desk.TakeSaveDue())
        {
            Keep();
        }

        if (Desk.IsMenuRequested)
        {
            Desk.Interrupt();
            Flow.Pause();
        }
        else if (Desk.IsCardsRequested)
        {
            Desk.Interrupt();
            ShowUnseenCards();
        }
    }

    /// <summary>Escape puts a card back first, and pauses only when none is carried.</summary>
    private MenuInput ReadMenuInput(InputState input)
    {
        MenuInput menuInput = MenuInput.Read(input);
        bool putsCardBack = Flow.Screen == GameScreen.Playing && input.WasPressed("back") && Desk.CanGoBack;
        return putsCardBack ? menuInput with { IsPausePressed = false } : menuInput;
    }

    private void ApplyRequests(GameWindow window, bool wasFullScreen)
    {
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

    /// <summary>
    /// Uses the numbers that are in the files now. The duel goes on, unless its cards or treasures have changed, and a mistake in a file
    /// leaves everything as it was.
    /// </summary>
    private void ReadDataAgain()
    {
        try
        {
            GameFiles newFiles = GameFiles.Read(data);
            Painters newPainters = CreatePainters(newFiles);
            MusicFollower newMusic = LoadMusic();
            Flow.UseMenus(newFiles.Menus, newFiles.Guests);
            GetPainters().Dispose();
            painters = newPainters;
            files = newFiles;
            UseAudio(newMusic);
            Duel before = Desk.Duel;
            Desk = Desk.ContinueWith(files);
            Movement = CreateMovement(isDealt: false);
            Flow.Match = Desk.Match;
            Chatter = CreateChatter();
            talk = null;
            bool goesOn = Desk.Duel.IsSameAs(before);
            Notice = new Notice(
                goesOn ? files.Hud.Texts.DataWasReadAgain : files.Hud.Texts.DuelBeganAgain,
                IsMistake: false,
                files.Hud.Texts.NoticeSeconds);
        }
        catch (Exception exception) when (exception is ShvlchckException or IOException or UnauthorizedAccessException)
        {
            // An editor that is still saving a file can make it impossible to read for a moment.
            Notice = new Notice(exception.Message, IsMistake: true, SecondsLeft: 0f);
        }
    }

    private Painters CreatePainters(GameFiles newFiles)
    {
        GraphicsDevice graphics = GetDevices().Graphics;
        Image whitePixel = new(1, 1);
        whitePixel.SetPixel(0, 0, Color.White);
        SpriteSheet white = new(graphics.CreateTexture(whitePixel), pixelsPerUnit: 1f);

        return new Painters(
            white,
            new TablePicture(newFiles, graphics, GamePictures.Load(data, newFiles)),
            new HudPainter(newFiles.Hud, white, Font.Load(data, newFiles.Hud.Font, graphics)),
            new MenuPainter(newFiles.Menus.Style, Font.Load(data, newFiles.Menus.Style.Font, graphics), graphics),
            new ConversationPainter(newFiles.Story.Box, TalkFont = Font.Load(data, newFiles.Story.Box.Font, graphics), graphics));
    }

    private GameDevices GetDevices()
    {
        return devices ?? throw new InvalidOperationException("The engine plays only after loading.");
    }

    private Painters GetPainters()
    {
        return painters ?? throw new InvalidOperationException("The engine draws only after loading.");
    }

    /// <summary>What draws the game. It exists only after loading.</summary>
    private sealed record Painters(SpriteSheet White, TablePicture Table, HudPainter Hud, MenuPainter Menu, ConversationPainter Talk) : IDisposable
    {
        public void Dispose()
        {
            White.Texture.Dispose();
            Table.Dispose();
            Menu.Dispose();
            Talk.Dispose();
        }
    }
}

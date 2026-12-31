// 261230_code
// 261227_documentation
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.TurnedEarth.Drawing;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Playback;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.TurnedEarth;

/// <summary>
/// Lead the villagers through a small battle on a grid, against raiders that the computer leads. This class connects the battle and the menus to the player and the picture.
/// </summary>
internal sealed partial class TurnedEarthGame : Game
{
    private readonly GameData data;
    private readonly RecordedBattle? recorded;
    private readonly bool isExported;
    private readonly SafePlayerFiles playerFiles;
    private readonly RandomNumbers random;
    private GameFiles files;

    /// <summary>The file of the battle that goes on.</summary>
    private string battleName;

    /// <summary>The level that decided who is in the battle of <see cref="files"/>.</summary>
    private ComputerLevel builtLevel;

    /// <summary>The battle from before the development key began the one against the badger, or null.</summary>
    private string? battleBeforeBadger;

    /// <summary>For how long the mound has been moving away. It is 0 until a battle with one is won.</summary>
    private float moundSeconds;
    private GameDevices? devices;
    private Painters? painters;
    private MusicFollower? music;

    /// <summary>Begins at the title, with the story and everything that is saved.</summary>
    /// <param name="start">What the engine gives every game.</param>
    public TurnedEarthGame(GameStart start)
        : this(start, battleName: null, recorded: null, hasStory: true)
    {
    }

    /// <summary>Begins in a battle, without title, talk or saving. Tests and tools use it.</summary>
    /// <param name="start">What the engine gives every game.</param>
    /// <param name="battleName">The file of the battle to play, or null for the first one.</param>
    /// <param name="recorded">A battle that was played before and is only shown, or null.</param>
    internal TurnedEarthGame(GameStart start, string? battleName, RecordedBattle? recorded = null)
        : this(start, battleName, recorded, hasStory: false)
    {
    }

    private TurnedEarthGame(GameStart start, string? battleName, RecordedBattle? recorded, bool hasStory)
    {
        this.recorded = recorded;
        stepsPerSecond = start.Data.ReadGameFile().StepsPerSecond;
        data = start.Data;
        isExported = start.IsExported;
        random = start.Random;
        files = ReadFiles(recorded?.BattleFile ?? battleName, level: null);
        this.battleName = files.BattleName;
        builtLevel = files.Planning.Level;

        // A damaged file or a full disk must not keep the player from playing.
        playerFiles = new SafePlayerFiles(start.PlayerFiles);
        SettingsKeeper settings = new(playerFiles, data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        Flow = new GameFlow(files.Menus, settings, files.Planning.Level) { BattleTitle = files.Title };
        Desk = BeginBattle(isComputerPlaying: true, arePlansShown: false);

        if (hasStory)
        {
            BeginStory();
        }
    }

    /// <summary>The menus and the way into them.</summary>
    public GameFlow Flow { get; }

    /// <summary>The battle and what the player needs to lead it.</summary>
    public BattleDesk Desk { get; private set; }

    /// <summary>Where the mound is that is moving away, in tiles, or null while none moves.</summary>
    public Vector2? MoundPlace
    {
        get
        {
            if (files.Mound is not MoundEntry mound || moundSeconds <= 0f || moundSeconds >= mound.Seconds)
            {
                return null;
            }

            return Vector2.Lerp(
                GetMoundPlace(mound.FromLine, mound.FromCharacter),
                GetMoundPlace(mound.ToLine, mound.ToCharacter),
                moundSeconds / mound.Seconds);
        }
    }

    /// <summary>How the light changes. Setting <see cref="LightClock.IsCalm"/> stops everything that flickers, flashes or shakes.</summary>
    public LightClock Light { get; } = new();

    /// <summary>What flies, drifts and shakes. It never changes the battle.</summary>
    public BattleEffects Effects { get; private set; }

    /// <summary>What the development key has to say, or null.</summary>
    public Notice? Notice { get; private set; }

    /// <summary>What plays the song. It exists only after loading.</summary>
    internal MusicFollower Music => music ?? throw new InvalidOperationException("The engine plays only after loading.");

    private PlayerSettings Settings => Flow.Settings.Current;

    protected override void Load(GameDevices gameDevices)
    {
        devices = gameDevices;
        painters = CreatePainters(files);
        music = CreateMusic();
        gameDevices.Window.IsFullScreen = Settings.IsFullScreen;
    }

    protected override void Update(StepTime time, InputState input)
    {
        mousePosition = input.MousePosition;
        bool wasFullScreen = Settings.IsFullScreen;

        if (!isExported)
        {
            StepDevelopmentKeys(input);
        }

        bool wasCalm = Flow.IsCalm;
        bool wasTalking = talk is not null;
        bool isPlayed = Flow.Step(ReadMenuInput(input));
        ApplyCalm(wasCalm);
        GetPainters().Sounds.Step(time.StepSeconds);
        GetPainters().Sounds.PlayMenu(Flow.HasMovedInMenu, Flow.HasChosenInMenu);

        if (isPlayed)
        {
            StepBattle(input, time.StepSeconds);
        }
        else if (wasTalking)
        {
            Talk(input);
        }

        StepLight(isPlayed, time.StepSeconds);
        ApplyStoryRequests();
        ApplyBattleRequests();
        Desk.Level = Flow.Level;
        SaveStory();
        Music.Step(Flow.Screen, Desk, isPlayed);
        StepRuleSentences(time.StepSeconds);
        ApplyVolumes(GetDevices());

        ApplyRequests(GetDevices().Window, wasFullScreen);
        Notice = Notice?.Step(time.StepSeconds);
    }

    protected override void Draw(Frame frame)
    {
        Painters loaded = GetPainters();

        // Behind a menu nothing moves, and drawing between the last two steps would make the picture tremble.
        float blend = Flow.Screen == GameScreen.Playing ? frame.Blend : 1f;
        frame.Clear(files.Look.Background);
        frame.UseCamera(Desk.View.GetCamera(blend, frame.ScreenSize));
        frame.ShakeView(Effects.GetShake(blend));
        loaded.Battle.Draw(frame, Desk, Light, Effects, blend, MoundPlace);

        if (talk is ConversationBox box)
        {
            loaded.Talk.Draw(frame, box);
            loaded.Hud.DrawExtraButton(frame, files.Story.Skip, mousePosition);
        }
        else if (Flow.Menu is Menu<MenuAction> menu)
        {
            loaded.Menu.Draw(frame, menu, Flow.GetNote());
            loaded.Menu.DrawProblem(frame, playerFiles.Problem, files.Menus.PlayerFiles);
        }
        else
        {
            loaded.Hud.Draw(frame, Desk);
        }

        if (Notice is Notice notice)
        {
            loaded.Hud.DrawNotice(frame, notice.Text);
        }
        else if (RuleSentence is string sentence && Flow.Menu is null && talk is null)
        {
            loaded.Hud.DrawNotice(frame, sentence);
        }
    }

    protected override void ReportState(GameState state)
    {
        state.Add("screen", Flow.Screen);
        Flow.Menu?.ReportState(state);
        state.Add("note", Flow.GetNote());
        state.Add("level", Flow.Level);
        BattleReport.Add(state.AddGroup("battle"), Desk, files.Hud.Texts);
        state.Add("notice", Notice?.Text);
        state.Add("battleFile", battleName);
        state.Add("mound", MoundPlace is Vector2 place ? $"{place.X:0.0} {place.Y:0.0}" : null);
        state.Add("wonLight", Light.WonShare);
        state.Add("particles", Effects.Cloud.Count);
        state.Add("isShaking", Effects.IsShaking);
        state.Add("playerFileProblem", playerFiles.Problem);
        ReportStory(state);
        music?.Music.ReportState(state.AddGroup("music"));
        Settings.ReportState(state.AddGroup("settings"));
    }

    private GameFiles ReadFiles(string? name, ComputerLevel? level, GameFiles? before = null)
    {
        GameFiles read = GameFiles.Read(data, name, level, before);
        return recorded is null ? read : read with { Battle = recorded.Setup };
    }

    [MemberNotNull(nameof(Effects))]
    private BattleDesk BeginBattle(bool isComputerPlaying, bool arePlansShown)
    {
        moundSeconds = 0f;
        Light.BeginBattle();
        Effects = new BattleEffects(files);

        if (recorded is not null)
        {
            return new BattleDesk(files, random, recorded);
        }

        return new BattleDesk(files, random, isComputerPlaying) { Level = Flow.Level, ArePlansShown = arePlansShown };
    }

    /// <summary>
    /// Begins a battle again or goes on to the next one, when the menu asked for it. A change of the level changes who comes, so a
    /// battle in which nobody has done anything yet begins with whoever comes on that level.
    /// </summary>
    private void ApplyBattleRequests()
    {
        if (recorded is not null)
        {
            if (Flow.IsNewBattleRequested || Flow.IsNextBattleRequested)
            {
                Desk = BeginBattle(Desk.Computer is not null, Desk.ArePlansShown);
            }
        }
        else if (Flow.IsNextBattleRequested)
        {
            if (saves is null)
            {
                ChangeBattle(FindNextBattle());
            }
            else
            {
                BeginStoryBattle(FindNextBattle());
            }
        }
        else if (Flow.IsNewBattleRequested)
        {
            if (Flow.Level == builtLevel)
            {
                Desk = BeginBattle(Desk.Computer is not null, Desk.ArePlansShown);
            }
            else
            {
                ChangeBattle(battleName);
            }
        }
        else if (Desk.Level != Flow.Level && Flow.Level != builtLevel)
        {
            BuildForNewLevel();
        }
    }

    private void BuildForNewLevel()
    {
        Battle battle = Desk.Commander.Battle;

        if (battle.IsSameAs(new Battle(battle.Setup)))
        {
            ChangeBattle(battleName);
            return;
        }

        // The battle gets the new people when it begins again.
        Notice = new Notice(files.Menus.LevelAfterBeginning, IsMistake: false, files.Hud.Texts.NoticeSeconds);
    }

    private string FindNextBattle()
    {
        IReadOnlyList<string> battles = files.Battles.Battles;
        int current = battles.ToList().IndexOf(battleName);
        return battles[(current + 1) % battles.Count];
    }

    /// <summary>Begins a battle anew from its file. A mistake in a file leaves everything as it was.</summary>
    /// <param name="name">The file of the battle.</param>
    /// <param name="level">The level that decides who comes, or null for the one the player has chosen.</param>
    /// <returns>True when the battle has begun.</returns>
    private bool ChangeBattle(string name, ComputerLevel? level = null)
    {
        try
        {
            ComputerLevel whoComes = level ?? Flow.Level;
            GameFiles newFiles = ReadFiles(name, whoComes, before: files);
            files = newFiles;
            painters?.Battle.GoTo(files);
            battleName = name;
            builtLevel = whoComes;
            savedRound = 0;
            roundSeed = null;
            Flow.BattleTitle = files.Title;
            Desk = BeginBattle(Desk.Computer is not null, Desk.ArePlansShown);
            return true;
        }
        catch (Exception exception) when (exception is ShvlchckException or IOException or UnauthorizedAccessException)
        {
            Notice = new Notice(exception.Message, IsMistake: true, SecondsLeft: 0f);
            return false;
        }
    }

    private Vector2 GetMoundPlace(int line, int character)
    {
        return new Vector2(character - 0.5f, files.Battle.Map.Rows - line + 0.5f);
    }

    /// <summary>Plays the keys that only whoever makes the game has. An exported game has none of them.</summary>
    private void StepDevelopmentKeys(InputState input)
    {
        if (input.WasPressed("read-data-again"))
        {
            ReadDataAgain();
        }

        if (input.WasPressed("lead-both-sides"))
        {
            Desk.SwitchWhoLeads();
        }

        if (input.WasPressed("fight-the-badger") && recorded is null)
        {
            SwitchToBadger();
        }

        if (input.WasPressed("show-plans"))
        {
            Desk.ArePlansShown = !Desk.ArePlansShown;
        }
    }

    /// <summary>Begins the battle against the badger, or goes back to the one from before when it is that already.</summary>
    private void SwitchToBadger()
    {
        try
        {
            string badger = data.Read(BattlesFile.FileName, BattlesFile.Format).Badger;

            if (battleName == badger)
            {
                ChangeBattle(battleBeforeBadger ?? files.Battles.Battles[0]);
                return;
            }

            battleBeforeBadger = battleName;
            ChangeBattle(badger);
        }
        catch (Exception exception) when (exception is ShvlchckException or IOException or UnauthorizedAccessException)
        {
            Notice = new Notice(exception.Message, IsMistake: true, SecondsLeft: 0f);
        }
    }

    private void StepBattle(InputState input, float seconds)
    {
        Desk.Step(input, seconds);
        GetPainters().Sounds.FollowBattle(Desk);
        Battle battle = Desk.Commander.Battle;

        if (battle.Winner is Side winner && !Desk.IsWatching)
        {
            // The player sees the last command to its end first, and a press ends it at once like every other one.
            if (Desk.IsAnybodyMoving && (input.WasPressed("choose") || input.WasPressed("click")) && Desk.Commander.Done.Count == 0)
            {
                Desk.FinishMovements();
            }

            if (!Desk.IsAnybodyMoving)
            {
                ShowEnd(winner, battle, seconds);
            }
        }
        else if (Desk.IsRecordingOver && recorded is not null)
        {
            Notice = new Notice(recorded.EndText, IsMistake: false, files.Hud.Texts.NoticeSeconds);
        }
    }

    /// <summary>
    /// Behind the menu of a pause nothing moves. After the battle the light goes on changing, also behind the menu that says who has won,
    /// and so does what drifts.
    /// </summary>
    private void StepLight(bool isPlayed, float seconds)
    {
        if (Flow.Screen != GameScreen.Paused)
        {
            bool hasWon = Desk.Commander.Battle.Winner == Side.Villagers && !Desk.IsWatching && !Desk.IsAnybodyMoving;
            Light.Step(files.Lighting, hasWon, Flow.Screen == GameScreen.Playing ? Desk.Commander.Done : [], seconds);
            Effects.Step(Desk, Light, isPlayed, seconds);
        }
    }

    /// <summary>Says who has won and why, after the mound of a battle with one has moved away.</summary>
    private void ShowEnd(Side winner, Battle battle, float seconds)
    {
        if (winner == Side.Villagers && files.Mound is MoundEntry mound && moundSeconds < mound.Seconds)
        {
            moundSeconds += seconds;
            return;
        }

        BattleGoal? goal = battle.Setup.Goal;
        string protectedName = battle.Setup.Pieces.FirstOrDefault(piece => piece.Kind.Key == goal?.Protects)?.Name ?? "";
        int rounds = Math.Min(battle.Round, goal?.LastRound ?? battle.Round);
        string? more = winner == Side.Villagers ? files.Goal?.WonText : null;
        BattleEnd end = battle.End;
        int lastRound = goal?.LastRound ?? 0;
        EndBattle(winner, isLast => Flow.ShowWinner(winner, rounds, end, protectedName, lastRound, more, isLast));
    }

    /// <summary>Escape goes back in the battle first, and pauses only when there is nothing to go back from.</summary>
    private MenuInput ReadMenuInput(InputState input)
    {
        MenuInput menuInput = MenuInput.Read(input);
        bool goesBackInBattle = Flow.Screen == GameScreen.Playing && input.WasPressed("back") && Desk.Commander.CanGoBack;
        return goesBackInBattle ? menuInput with { IsPausePressed = false } : menuInput;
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
    /// Uses the numbers that are in the files now. The battle goes on, unless its map or its people have changed, and a mistake in a
    /// file leaves everything as it was.
    /// </summary>
    private void ReadDataAgain()
    {
        try
        {
            GameFiles newFiles = ReadFiles(battleName, builtLevel);
            Painters newPainters = CreatePainters(newFiles);
            MusicFollower newMusic = CreateMusic();
            Flow.UseMenus(newFiles.Menus);
            bool goesOn = newFiles.Battle.CanTakeOver(files.Battle);
            GetPainters().Dispose();
            painters = newPainters;
            music = newMusic;
            files = newFiles;
            savedRound = 0;
            Flow.BattleTitle = files.Title;
            Effects = new BattleEffects(files);
            Desk = recorded is null ? Desk.ContinueWith(files) : BeginBattle(isComputerPlaying: false, arePlansShown: false);
            Notice = new Notice(
                goesOn ? files.Hud.Texts.DataWasReadAgain : files.Hud.Texts.BattleBeganAgain,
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
        Font hudFont = Font.Load(data, newFiles.Hud.Font, graphics);
        Font talkFont = Font.Load(data, newFiles.Story.Box.Font, graphics);

        return new Painters(
            white,
            new BattlePicture(data, newFiles, graphics),
            new HudPainter(newFiles.Hud, new HudLayout(newFiles.Hud), white, hudFont),
            new MenuPainter(newFiles.Menus.Style, Font.Load(data, newFiles.Menus.Style.Font, graphics), graphics),
            talkFont,
            new ConversationPainter(newFiles.Story.Box, talkFont, graphics),
            new SoundPlayer(data, newFiles.Sounds, GetDevices().Mixer));
    }

    private MusicFollower CreateMusic()
    {
        return new MusicFollower(data, GetDevices().Mixer, stepsPerSecond);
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
    private sealed record Painters(
        SpriteSheet White, BattlePicture Battle, HudPainter Hud, MenuPainter Menu, Font TalkFont, ConversationPainter Talk, SoundPlayer Sounds)
        : IDisposable
    {
        public void Dispose()
        {
            White.Texture.Dispose();
            Battle.Dispose();
            Menu.Dispose();
            Talk.Dispose();
        }
    }
}

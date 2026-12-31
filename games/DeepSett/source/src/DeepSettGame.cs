// 261230_code
// 261230_documentation
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Shvlchck.Audio;
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Drawing;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Items;
using Shvlchck.Games.DeepSett.Playback;
using Shvlchck.Graphics;
using Shvlchck.Menus;
using Shvlchck.Music;
using Shvlchck.Particles;
using Shvlchck.SavedGames;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;
using Shvlchck.Travel;

namespace Shvlchck.Games.DeepSett;

/// <summary>The hero walks and fights in an area that is seen from above. This class connects it to the player and the picture.</summary>
internal sealed class DeepSettGame : Game
{
    private readonly GameData data;
    private readonly bool isExported;
    private readonly int stepsPerSecond;
    private readonly int pixelsPerTile;
    private readonly SafePlayerFiles playerFiles;
    private readonly SaveSlots slots;
    private readonly RandomNumbers random;
    private GameFiles files;
    private LevelCamera camera;
    private Devices? devices;
    private Painters? painters;
    private bool areBoxesShown;
    private ExitWatcher exits;
    private readonly QuestWatcher questWatcher = new();

    /// <summary>What plays the songs. They go on from area to area, so it is made again only when the data files are read again.</summary>
    private GameMusic? music;

    /// <summary>The way to another area, while the picture is covered and comes back.</summary>
    private AreaJourney? journey;

    /// <summary>The conversation, while she talks to somebody.</summary>
    private ConversationBox? talk;

    /// <summary>The mark of whom she talks to, which decides the voice.</summary>
    private string talkingTo = string.Empty;

    /// <summary>The inventory, while it is open.</summary>
    private InventoryScreen? inventoryScreen;

    /// <summary>Where dust, earth and sparks fly.</summary>
    private EffectMaker effects;

    /// <summary>Whether the story has just ended, and the screen for it follows the conversation.</summary>
    private bool isEndingDue;

    /// <summary>Whether anything could move in the last step. Behind a menu everything stands still, and for a moment after a blow.</summary>
    private bool isMoving;

    public DeepSettGame(GameStart start)
    {
        data = start.Data;
        isExported = start.IsExported;
        random = start.Random;
        GameFile gameFile = data.ReadGameFile();
        stepsPerSecond = gameFile.StepsPerSecond;
        pixelsPerTile = gameFile.PixelArt?.PixelsPerUnit
            ?? throw DataMistake.In("game.json", "The game needs 'pixelArt', which says how many pixels a tile has.");
        files = GameFiles.Read(data, stepsPerSecond);

        // A damaged file or a full disk must not keep the player from playing.
        playerFiles = new SafePlayerFiles(start.PlayerFiles);
        SettingsKeeper settings = new(playerFiles, data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        slots = new SaveSlots(start.PlayerFiles, Playthrough.SlotCount);
        Flow = new GameFlow(files.Menus, settings, slots);
        StartRun();
    }

    /// <summary>Gets the screens that lead through the game.</summary>
    public GameFlow Flow { get; }

    /// <summary>Gets the game that is played, or null on the title screen.</summary>
    public Playthrough? Playthrough { get; private set; }

    public Area Area => files.Area;

    /// <summary>Gets the dust, earth and sparks that fly.</summary>
    public ParticleCloud Effects => effects.Cloud;

    /// <summary>Gets how loud the effects are, from 0 to 1.</summary>
    public float EffectsVolume => GetDevices().Mixer.EffectsVolume;

    /// <summary>Gets how loud the music is, from 0 to 1.</summary>
    public float MusicVolume => GetDevices().Mixer.MusicVolume;

    /// <summary>Gets what plays the songs.</summary>
    public GameMusic Music => music ?? throw CreateNotLoadedError();

    /// <summary>Gets what she carries, or null on the title screen.</summary>
    public Inventory? Inventory => Playthrough is null ? null : new Inventory(files.Pictures.Items, Playthrough.Memory);

    /// <summary>Gets the hero and the enemies in the area.</summary>
    public AreaRun Run { get; private set; }

    public Hero Hero => Run.Hero;

    /// <summary>Gets what decides which picture of the hero shows.</summary>
    public HeroAnimator Animator { get; private set; }

    /// <summary>Gets what moves the pictures of everything else.</summary>
    public AreaAnimator AreaAnimator { get; private set; }

    /// <summary>Gets the screen that shows every movement of the hero, or null while the game is played.</summary>
    public AnimationScreen? AnimationScreen { get; private set; }

    /// <summary>Gets what happened when the data files were read again, for a short time.</summary>
    public Notice? Notice { get; private set; }

    protected override void Load(GameDevices gameDevices)
    {
        Image whitePixel = new(1, 1);
        whitePixel.SetPixel(0, 0, Color.White);
        SpriteSheet plainSquare = new(gameDevices.Graphics.CreateTexture(whitePixel), pixelsPerUnit: 1f);

        devices = new Devices(gameDevices.Window, gameDevices.Graphics, gameDevices.Mixer, plainSquare);
        painters = CreatePainters(devices, files);
        music = LoadMusic(files, devices.Mixer);
        SetVolumes(devices.Mixer);
        devices.Window.IsFullScreen = Flow.Settings.Current.IsFullScreen;
    }

    protected override void Update(StepTime time, InputState input)
    {
        Notice = Notice?.Step();
        GetPainters().Sounds.Step();

        if (!isExported)
        {
            UseDevelopmentKeys(input);
        }

        if (AnimationScreen is null)
        {
            Play(input);
        }
        else
        {
            isMoving = false;
            UseAnimationScreen(AnimationScreen, input);
        }

        StepMusic();
    }

    /// <summary>Lets the music follow what just happened. Nothing in the game follows the music.</summary>
    private void StepMusic()
    {
        if (isMoving)
        {
            MusicCues.SetMoods(Music, Run);
        }

        if (questWatcher.Step(files.Quests, Playthrough))
        {
            Music.Play(MusicCues.QuestFinished);
        }

        bool isInMenu = Flow.Menu is not null || inventoryScreen is not null;
        Music.Step(Area.Place, isInMenu ? MusicScreen.Menu : MusicScreen.Playing, isGoingOn: isMoving);
    }

    private GameMusic LoadMusic(GameFiles from, SoundMixer mixer)
    {
        return MusicCues.Load(data, from.Pictures.Grounds.Places.Keys, mixer, stepsPerSecond);
    }

    protected override void Draw(Frame frame)
    {
        Painters loaded = GetPainters();

        if (AnimationScreen is null)
        {
            DrawGame(frame, loaded);
        }
        else
        {
            loaded.AnimationScreen.Draw(frame, AnimationScreen);
        }

        if (Notice is not null)
        {
            loaded.Texts.DrawNotice(frame, Notice);
        }
        else if (AnimationScreen is not null)
        {
            loaded.Texts.DrawLines(frame, loaded.AnimationScreen.GetTitle(AnimationScreen), files.Look.AnimationScreen.Help);
        }
        else if (Flow.Menu is null && talk is null && inventoryScreen is null)
        {
            DrawWordsOfGame(frame, loaded.Texts);
        }
    }

    private void DrawWordsOfGame(Frame frame, TextPainter texts)
    {
        if (Hero.Action == HeroAction.Beaten)
        {
            texts.DrawLines(frame, files.Look.Texts.Beaten);
        }
        else if (Run.CanTalkTo is VillagerPlace near)
        {
            texts.DrawLines(frame, near.Mark == AreaMark.Honeyguide ? files.Look.Texts.CanListen : files.Look.Texts.CanTalk);
        }
        else if (Run.CanOpen is not null)
        {
            texts.DrawLines(frame, files.Look.Texts.CanOpen);
        }
        else if (Run.CanRest)
        {
            texts.DrawLines(frame, files.Look.Texts.CanRest);
        }
        else if (Run.Badger?.IsFighting == true)
        {
            // A panel would hide the badger when it comes from above. Its notices say what to do.
            return;
        }
        else if (Run.CanDig is not null)
        {
            texts.DrawLines(frame, files.Look.Texts.CanDig);
        }
        else if (Run.Badger?.IsDrivenOff == true)
        {
            texts.DrawLines(frame, files.Look.Texts.BadgerDrivenOff);
        }
        else if (Run.AreAllBeaten)
        {
            texts.DrawLines(frame, files.Look.Texts.AllEnemiesBeaten);
        }
        else if (!Run.Enemies.IsAnyoneAfterHero)
        {
            // In a fight the panel would hide who comes from above.
            texts.DrawHelp(frame, isExported);
        }
    }

    private void DrawGame(Frame frame, Painters loaded)
    {
        // Behind a menu everything would tremble between the last two steps.
        float blend = isMoving ? frame.Blend : 1f;
        Camera view = camera.GetCamera(blend, frame.ScreenSize);
        frame.UseCamera(view);
        frame.Clear(files.Look.Outside);
        loaded.Area.Draw(frame, view, Run, Animator, AreaAnimator, effects.Cloud, blend);

        if (areBoxesShown)
        {
            loaded.Boxes.Draw(frame, AreaPainter.FindVisibleTiles(frame, view), Run, blend);
        }

        DrawCoverOfJourney(frame, loaded.Rectangles);

        if (Flow.Menu is Menu<MenuAction> menu)
        {
            loaded.Menus.Draw(frame, menu);
            DrawProblemWithFiles(frame, loaded.Menus);
        }
        else if (talk is not null)
        {
            // Behind a menu, the words of both would be on top of each other.
            loaded.Talk.Draw(frame, talk);
        }
        else
        {
            if (inventoryScreen is null)
            {
                DrawBeatenShade(frame, loaded.Rectangles);
            }
            else
            {
                loaded.Inventory.Draw(frame, inventoryScreen, HasFact);
            }

            loaded.Hits.Draw(frame, Hero);

            if (Run.Badger is { IsFighting: true } badger)
            {
                loaded.BadgerBar.Draw(frame, badger);
            }
        }
    }

    private void DrawCoverOfJourney(Frame frame, PlainRectangles rectangles)
    {
        if (journey is not null)
        {
            Color color = files.Travel.Fade.Color;
            rectangles.CoverScreen(frame, color with { Alpha = color.Alpha * journey.Cover }, DrawLayer.BehindMenu);
        }
    }

    /// <summary>There is room for one text, and a lost game is worse than lost settings.</summary>
    private void DrawProblemWithFiles(Frame frame, MenuPainter menuPainter)
    {
        if (slots.Problem != PlayerFileProblem.None)
        {
            menuPainter.DrawProblem(frame, slots.Problem, files.Menus.SaveFiles);
        }
        else
        {
            menuPainter.DrawProblem(frame, playerFiles.Problem, files.Menus.PlayerFiles);
        }
    }

    /// <summary>Covers the picture more and more until the area starts again.</summary>
    private void DrawBeatenShade(Frame frame, PlainRectangles rectangles)
    {
        const float ProgressAtStart = 0.6f;
        float progress = Hero.Action == HeroAction.Beaten ? Hero.Moment.Progress : 0f;

        if (progress > ProgressAtStart)
        {
            Color shade = files.Look.Fight.BeatenShade;
            float opacity = (progress - ProgressAtStart) / (1f - ProgressAtStart);
            rectangles.CoverScreen(frame, shade with { Alpha = shade.Alpha * opacity }, DrawLayer.Shade);
        }
    }

    protected override void ReportState(GameState state)
    {
        state.Add("screen", Flow.Screen);
        Flow.Menu?.ReportState(state);

        if (Playthrough is not null)
        {
            state.Add("slot", Playthrough.Slot + 1);
        }

        state.Add("area", Area.Name);
        state.Add("cover", journey?.Cover ?? 0f);
        state.Add("feet", Hero.Feet);
        state.Add("velocity", Hero.Walker.Velocity);
        state.Add("facing", Hero.Walker.Facing);
        state.Add("animation", Animator.Player.Animation.Name);
        state.Add("picture", Animator.Player.Frame);
        state.Add("ground", Area.GetMark(Hero.Feet));
        state.Add("camera", camera.Center);
        state.Add("areBoxesShown", areBoxesShown);
        state.Add("animationScreen", AnimationScreen?.Viewer.Name);
        state.Add("notice", Notice?.Text);
        FightReport.Add(state, Run);
        state.Add("isTalking", talk is not null);
        talk?.ReportState(state.AddGroup("talk"));
        state.Add("isInventoryOpen", inventoryScreen is not null);
        inventoryScreen?.ReportState(state.AddGroup("inventory"));
        state.AddList("items", Inventory?.ListHeld() ?? [], (group, held) =>
        {
            group.Add("item", held.Id);
            group.Add("count", held.Count);
        });
        state.AddList("facts", Playthrough?.Memory.Facts ?? [], (group, fact) => group.Add("name", fact));
        state.Add("playerFileProblem", playerFiles.Problem);
        state.Add("saveProblem", slots.Problem);
        Flow.Settings.Current.ReportState(state.AddGroup("settings"));
        Music.ReportState(state.AddGroup("music"));
    }

    private void Play(InputState input)
    {
        if (inventoryScreen is not null)
        {
            isMoving = false;
            UseInventory(inventoryScreen, input);
            return;
        }

        bool wasFullScreen = Flow.Settings.Current.IsFullScreen;
        isMoving = Flow.Step(MenuInput.Read(input));
        FollowMenus(GetDevices().Window, wasFullScreen);
        GetPainters().Sounds.PlayMenu(Flow.HasMovedInMenu, Flow.HasChosenInMenu);

        if (isMoving && journey is not null)
        {
            // Nothing can hurt her while nobody sees it.
            isMoving = false;
            GoOnWithJourney(journey);
        }

        if (isMoving && talk is not null)
        {
            isMoving = false;
            GoOnTalking(talk, input);
        }

        if (isMoving && input.WasPressed("inventory") && CanOpenInventory())
        {
            isMoving = false;
            inventoryScreen = new InventoryScreen(Inventory!, files.Inventory.List.VisibleLines);
            GetPainters().Sounds.PlayMenu(hasMoved: false, hasChosen: true);
        }

        if (isMoving)
        {
            Run.Step(ReadHeroInput(input));
            isMoving = !Run.StoodStill;
            GetPainters().Sounds.PlayEvents(Run.Events);
            MusicCues.PlayTunes(Music, Run.Events);
        }

        if (isMoving)
        {
            FollowRun(input.ScreenSize);
        }
    }

    private void FollowRun(ScreenSize screen)
    {
        if (Run.HasStartedAgain)
        {
            Playthrough?.GoBackToLastSave();
            Music.CalmDown();
            CreateAnimators();
            effects = new EffectMaker(files.Effects, stepsPerSecond, pixelsPerTile);
            exits = CreateExitWatcher();
            camera.JumpTo(Hero.Feet);
        }

        if (Run.HasRested)
        {
            ShowNotice(files.Look.Texts.Rested);
            Save();
        }

        // What flies moves before the pictures, so that what a picture adds starts at its place.
        effects.Step(Run);

        if (Run.HasOpened)
        {
            GetPainters().Sounds.PlayOpen();
        }

        if (Run.Found is string found)
        {
            Give(found);
        }

        if (Run.FoundItLocked)
        {
            ShowNotice(files.Look.Texts.Locked);
            GetPainters().Sounds.PlayLocked();
        }

        FollowBadger();

        if (Run.TalksTo is VillagerPlace villager)
        {
            talk = BeginTalk(villager);
        }
        else
        {
            FindWayOut();
        }

        Animator.Step(Hero.Walker, Hero.Moment);
        FollowPictures();
        AreaAnimator.Step(Run);
        camera.Follow(Hero.Feet, screen);
    }

    /// <summary>Gives a sound and dust to what the pictures of the hero just reached.</summary>
    private void FollowPictures()
    {
        SoundPlayer sounds = GetPainters().Sounds;
        IReadOnlyList<string> reached = Animator.Moments;

        for (int index = 0; index < reached.Count; index++)
        {
            switch (reached[index])
            {
                case HeroMotion.FootDownMoment:
                    sounds.PlayFootstep();
                    effects.AddFootstep(Hero);
                    break;

                case HeroMotion.DigMoment:
                    sounds.PlayDig();
                    effects.AddDig(FindWhereSheDigs());
                    break;

                case HeroMotion.ThrowMoment:
                    sounds.PlayThrow();
                    effects.AddThrow(FindWhereSheDigs());
                    break;
            }
        }
    }

    private Vector2 FindWhereSheDigs()
    {
        return Hero.Feet + (Hero.Walker.Facing.GetDirection() * files.Rules.Finding.TilesAheadToDig);
    }

    /// <summary>Tells the player how to hurt the badger, and remembers when it is driven off.</summary>
    private void FollowBadger()
    {
        IReadOnlyList<FightEvent> events = Run.Events.Current;

        for (int index = 0; index < events.Count; index++)
        {
            switch (events[index].Kind)
            {
                case FightEventKind.BadgerNoticed:
                    ShowNotice(files.Look.Texts.BadgerNotices, files.Look.Texts.BadgerNoticeSeconds);
                    break;

                // While the first notice shows, it says the same and more. Whoever has hurt it knows how.
                case FightEventKind.BlowBouncedOff when Notice is null && Run.Badger?.StepsSinceHit is null:
                    ShowNotice(files.Look.Texts.BlowBouncesOff, files.Look.Texts.BadgerNoticeSeconds);
                    break;

                // It has lost, and only has to get away. She must not have to fight it again when she leaves before it is gone.
                case FightEventKind.BadgerDefeated:
                    Playthrough?.Memory.AddFact(Playthrough.BadgerDrivenOff);
                    Run.KeepProgress();
                    Save();
                    break;
            }
        }
    }

    private ConversationBox BeginTalk(VillagerPlace villager)
    {
        talkingTo = villager.Mark;
        Conversation conversation = new(
            files.Conversations[villager.Mark],
            HasFact,
            SetFact);
        return new ConversationBox(conversation, files.Talk.Box, GetPainters().TalkFont, stepsPerSecond);
    }

    private bool HasFact(string fact)
    {
        return Playthrough?.Memory.HasFact(fact) ?? false;
    }

    /// <summary>Sets a fact that a conversation sets. When it is new, items can change hands.</summary>
    private void SetFact(string fact)
    {
        if (Playthrough is null || Playthrough.Memory.HasFact(fact))
        {
            return;
        }

        Playthrough.Memory.AddFact(fact);
        isEndingDue |= fact == Playthrough.HeardTheEnd;

        if (files.Pictures.Items.Taken?.GetValueOrDefault(fact) is string taken)
        {
            Inventory!.RemoveAll(taken);
        }

        if (files.Pictures.Items.Gifts?.GetValueOrDefault(fact) is string gift)
        {
            Give(gift);
        }
    }

    private void Give(string id)
    {
        if (Inventory?.Add(id) != true)
        {
            return;
        }

        ItemEntry item = files.Pictures.Items.Items[id];

        if (item.Kind == ItemKind.Comb)
        {
            Hero.AddExtraHit();
        }

        ShowNotice(files.Look.Texts.Found.Replace("{item}", item.Name, StringComparison.Ordinal));
        GetPainters().Sounds.PlayItem();
        Music.Play(MusicCues.Item);
        effects.AddSparkle(Hero.Feet);
    }

    /// <summary>It opens only while she is up and about, and not while the picture changes.</summary>
    private bool CanOpenInventory()
    {
        return Playthrough is not null && journey is null && talk is null && Hero.Action != HeroAction.Beaten;
    }

    /// <summary>Everything stands still while the inventory is open.</summary>
    private void UseInventory(InventoryScreen screen, InputState input)
    {
        (InventoryPage Page, int Line) before = (screen.Page, screen.List.Selected);
        HeldItem? used = screen.Step(new InventoryInput(
            input.WasPressed("menu-up"),
            input.WasPressed("menu-down"),
            input.WasPressed("menu-left") || input.WasPressed("menu-right"),
            input.WasPressed("menu-select") || input.WasPressed("use"),
            input.WasPressed("inventory") || input.WasPressed("menu-back") || input.WasPressed("pause")));
        GetPainters().Sounds.PlayMenu(before != (screen.Page, screen.List.Selected), screen.IsOver);

        if (used is HeldItem { Item.Heals: int hits } food)
        {
            Eat(screen, food.Id, hits);
        }

        if (screen.IsOver)
        {
            inventoryScreen = null;
        }
    }

    private void Eat(InventoryScreen screen, string id, int hits)
    {
        if (!Hero.Heal(hits))
        {
            screen.Message = files.Inventory.Texts.NotHungry;
            return;
        }

        Inventory!.RemoveOne(id);
        GetPainters().Sounds.PlayEat();
        screen.Refresh();
        screen.Message = files.Inventory.Texts.Ate;
    }

    /// <summary>Goes on with the conversation. The enemies stand still meanwhile, so that nobody has to hurry with reading.</summary>
    private void GoOnTalking(ConversationBox current, InputState input)
    {
        int selectedBefore = current.SelectedChoice;
        bool hadChoices = current.Choices.Count > 0;
        ConversationInput talkInput = new(
            input.WasPressed("use") || input.WasPressed("menu-select"), input.WasPressed("menu-up"), input.WasPressed("menu-down"));
        current.Step(talkInput);
        PlayConversation(current, selectedBefore, hadChoices && talkInput.IsGoOnPressed);
        effects.Move();
        Animator.Step(Hero.Walker, Hero.Moment);
        AreaAnimator.StepBystanders(Hero.Feet);
        camera.Follow(Hero.Feet, input.ScreenSize);

        if (current.IsOver)
        {
            talk = null;

            if (isEndingDue)
            {
                ShowEnding();
            }
        }
    }

    private void PlayConversation(ConversationBox current, int selectedBefore, bool mayHaveChosen)
    {
        SoundPlayer sounds = GetPainters().Sounds;

        // After a choice the next words have no choices, until they are all there.
        bool hasChosen = mayHaveChosen && current.Choices.Count == 0;
        sounds.PlayMenu(!hasChosen && current.SelectedChoice != selectedBefore, hasChosen);

        if (current.HasNewWords)
        {
            sounds.PlayVoice(talkingTo);
        }
    }

    /// <summary>The story has ended. It is saved at once, so that quitting from here does not lose the end.</summary>
    private void ShowEnding()
    {
        isEndingDue = false;
        Save();
        Flow.ShowEnding((int)MathF.Ceiling(files.Menus.Ending.SecondsBeforeChoosing * stepsPerSecond));
    }

    /// <summary>Somebody who is thrown into an exit leaves only when she can walk again.</summary>
    private void FindWayOut()
    {
        if (Hero.Action is not (HeroAction.Hurt or HeroAction.Beaten) && exits.Step(Area.GetMark(Hero.Feet)) is AreaExit exit)
        {
            journey = new AreaJourney(exit, files.Travel.Fade, stepsPerSecond);
        }
    }

    private void GoOnWithJourney(AreaJourney current)
    {
        current.Step();

        if (current.IsTimeToChangeArea)
        {
            Playthrough?.Remember(files.AreaFileName, Run);
            GoToArea(current.Exit.LeadsTo, () =>
            {
                AreaPlace place = Area.Places[current.Exit.Place];
                StartRun(Playthrough?.Arrive(files.AreaFileName, place, files.Pictures.Items) ?? new AreaBeginning(place.Feet, place.Facing));
                ShowNotice(Area.Name);
                Save();
            });
        }

        if (current.IsOver)
        {
            journey = null;
        }
    }

    /// <summary>Saves the game, and tells the player at once when that is not possible.</summary>
    private void Save()
    {
        Playthrough?.Save(files.AreaFileName, Run);

        if (slots.Problem == PlayerFileProblem.NotSaved)
        {
            ShowNotice(files.Menus.SaveFiles.NotSaved);
        }
    }

    private static HeroInput ReadHeroInput(InputState input)
    {
        Vector2 steering = new(
            input.GetStrength("move-right") - input.GetStrength("move-left"),
            input.GetStrength("move-up") - input.GetStrength("move-down"));
        return new HeroInput(
            steering, input.IsDown("walk-slowly"), input.WasPressed("swing"), input.WasPressed("roll"), input.WasPressed("use"));
    }

    private static void UseAnimationScreen(AnimationScreen screen, InputState input)
    {
        ChooseWithKeys(input, "move-left", "move-right", screen.ChooseMotion);
        ChooseWithKeys(input, "move-down", "move-up", screen.Turn);
        ChooseWithKeys(input, "previous-frame", "next-frame", screen.Viewer.MoveByFrame);

        if (input.WasPressed("pause-animation"))
        {
            screen.Viewer.TogglePause();
        }

        if (input.WasPressed("change-speed"))
        {
            screen.Viewer.ChangeSpeed();
        }

        screen.Viewer.Step();
    }

    private static void ChooseWithKeys(InputState input, string before, string next, Action<int> choose)
    {
        if (input.WasPressed(before))
        {
            choose(-1);
        }

        if (input.WasPressed(next))
        {
            choose(1);
        }
    }

    /// <summary>These are only for tuning. The data of an exported game never changes.</summary>
    private void UseDevelopmentKeys(InputState input)
    {
        if (input.WasPressed("read-data-again"))
        {
            ReadDataAgain();
        }

        if (input.WasPressed("show-boxes"))
        {
            areBoxesShown = !areBoxesShown;
        }

        if (input.WasPressed("show-animations"))
        {
            AnimationScreen = AnimationScreen is null ? CreateAnimationScreen(Animator.Shown) : null;
        }

        if (input.WasPressed("start-again"))
        {
            journey = null;
            StartRun(KeepWhatSheHasDone(AreaBeginning.AtStartOf(Area)));
        }

        if (input.WasPressed("next-area"))
        {
            GoToStartOf(files.NextAreaFileName);
        }

        if (input.WasPressed("fight-badger") && files.BadgerAreaFileName is string den)
        {
            GoToStartOf(den);
        }
    }

    private void FollowMenus(GameWindow window, bool wasFullScreen)
    {
        if (Flow.HasLeftGame)
        {
            Playthrough = null;
            journey = null;
            inventoryScreen = null;
            music?.CalmDown();
            StartRun();
        }

        if (Flow.Chosen is GameChoice choice)
        {
            Begin(choice);
        }

        SetVolumes(GetDevices().Mixer);

        // The window may refuse, so this is asked for only when the player switches it.
        if (Flow.Settings.Current.IsFullScreen != wasFullScreen)
        {
            window.IsFullScreen = Flow.Settings.Current.IsFullScreen;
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

    private void SetVolumes(SoundMixer mixer)
    {
        mixer.EffectsVolume = Flow.Settings.Current.EffectsLoudness;
        mixer.MusicVolume = Flow.Settings.Current.MusicLoudness;
    }

    /// <summary>Begins a new game, or goes on with a saved one. When its area cannot be read, the title screen comes back.</summary>
    private void Begin(GameChoice choice)
    {
        Playthrough chosen = new(slots, choice);

        bool hasBegun = GoToArea(chosen.SavedArea ?? files.FirstAreaFileName, () =>
        {
            Playthrough = chosen;

            if (!choice.IsNew)
            {
                StartRun(chosen.Continue(files.AreaFileName, Area, files.Rules.Walk, stepsPerSecond, files.Pictures.Items));
                return;
            }

            // Behind the title screen, the area is already as it is at first. Making it again would only use up random numbers.
            if (Run.Source != Area || Run.Events.StepCount > 0)
            {
                StartRun();
            }

            Save();
        });

        if (!hasBegun)
        {
            Flow.ShowTitle();
        }
    }

    /// <summary>Uses the data files as they are now. With a mistake in them, the game goes on with what it had.</summary>
    private void ReadDataAgain()
    {
        UseFiles(files.AreaFileName, () =>
        {
            journey = null;
            StartRun(KeepWhatSheHasDone(new AreaBeginning(Hero.Feet, Hero.Walker.Facing)));
            Run.ReturnsTo = AreaBeginning.AtStartOf(Area);

            if (!Hero.Walker.IsFree)
            {
                // Her box has grown, or the area has changed around her.
                StartRun();
            }

            ShowNotice(files.Look.Texts.DataWasReadAgain);
        }, readsMusic: true);
    }

    /// <summary>Makes a new start of the same area keep what she has dug, opened and found, for the keys of whoever makes the game.</summary>
    private AreaBeginning KeepWhatSheHasDone(AreaBeginning beginning)
    {
        return beginning with { DugTiles = Run.Area.ListDug(), OpenedTiles = Run.Area.ListOpened(), ExtraHits = Hero.ExtraHits };
    }

    /// <summary>Goes to the start of an area, where everything is as it is at first, for whoever makes the game.</summary>
    private void GoToStartOf(string areaFileName)
    {
        UseFiles(areaFileName, () =>
        {
            journey = null;
            StartRun();
            ShowNotice(Area.Name);
        });
    }

    /// <summary>Goes to an area. Its files are read only when she is not already there.</summary>
    /// <param name="areaFileName">The file of the area.</param>
    /// <param name="start">Starts there.</param>
    /// <returns>Whether she is there now.</returns>
    private bool GoToArea(string areaFileName, Action start)
    {
        if (areaFileName != files.AreaFileName)
        {
            return UseFiles(areaFileName, start);
        }

        start();
        return true;
    }

    /// <summary>Reads the data files and goes on with them, or shows what is wrong with them.</summary>
    /// <param name="areaFileName">The area to be in.</param>
    /// <param name="start">Starts there.</param>
    /// <param name="readsMusic">Whether to read the songs again too, which starts them anew.</param>
    /// <returns>Whether there was no mistake.</returns>
    private bool UseFiles(string areaFileName, Action start, bool readsMusic = false)
    {
        try
        {
            GameFiles newFiles = GameFiles.Read(data, stepsPerSecond, areaFileName);
            GameMusic newMusic = readsMusic ? LoadMusic(newFiles, GetDevices().Mixer) : Music;
            Painters newPainters = CreatePainters(GetDevices(), newFiles);
            Flow.UseMenus(newFiles.Menus);

            music = newMusic;

            GetPainters().DisposePictures();
            painters = newPainters;
            files = newFiles;
            Notice = null;
            start();
            AnimationScreen = AnimationScreen is null ? null : CreateAnimationScreen(new SeenMotion(AnimationScreen.Motion, AnimationScreen.Side));
            return true;
        }
        catch (Exception exception) when (exception is ShvlchckException or IOException or UnauthorizedAccessException)
        {
            // An editor that is still saving a file can make it impossible to read for a moment.
            Notice = new Notice(exception.Message, IsMistake: true, StepsLeft: 0);
            return false;
        }
    }

    private void ShowNotice(string text)
    {
        ShowNotice(text, files.Look.Texts.NoticeSeconds);
    }

    private void ShowNotice(string text, float seconds)
    {
        Notice = new Notice(text, IsMistake: false, (int)MathF.Ceiling(seconds * stepsPerSecond));
    }

    /// <summary>Puts the hero into the area.</summary>
    /// <param name="beginning">How she begins, or null for the start of the area with all hits and all enemies.</param>
    [MemberNotNull(nameof(Run), nameof(Animator), nameof(AreaAnimator), nameof(camera), nameof(exits), nameof(effects))]
    private void StartRun(AreaBeginning? beginning = null)
    {
        Run = new AreaRun(Area, files.Rules, random, stepsPerSecond, beginning) { HasItem = id => Inventory?.Has(id) ?? false };
        talk = null;
        inventoryScreen = null;
        isEndingDue = false;
        effects = new EffectMaker(files.Effects, stepsPerSecond, pixelsPerTile);
        CreateAnimators();
        exits = CreateExitWatcher();
        Camera view = new() { ViewHeight = files.Look.View.TilesHigh, MinimumViewWidth = files.Look.View.TilesWide };
        camera = new LevelCamera(files.Camera, view, new Vector2(Area.Map.Columns, Area.Map.Rows), Hero.Feet, stepsPerSecond);
    }

    [MemberNotNull(nameof(Animator), nameof(AreaAnimator))]
    private void CreateAnimators()
    {
        Animator = new HeroAnimator(files.HeroAnimations, files.Hero, Hero.Walker.Facing, stepsPerSecond);
        AreaAnimator = new AreaAnimator(Run, files.Figures, files.Look, stepsPerSecond);
    }

    private ExitWatcher CreateExitWatcher()
    {
        return new ExitWatcher(Area.Exits, Area.GetMark(Hero.Feet));
    }

    private AnimationScreen CreateAnimationScreen(SeenMotion shown)
    {
        return new AnimationScreen(files.HeroAnimations, files.Look.AnimationScreen, shown, stepsPerSecond);
    }

    private Painters CreatePainters(Devices loaded, GameFiles from)
    {
        // The fonts come first, because they can fail. A font stays when it is still the same one.
        Font textFont = LoadFont(from.Look.Texts.Font, files.Look.Texts.Font, painters?.TextFont, loaded.Graphics);
        Font menuFont = LoadFont(from.Menus.Style.Font, files.Menus.Style.Font, painters?.MenuFont, loaded.Graphics);
        Font talkFont = LoadFont(from.Talk.Box.Font, files.Talk.Box.Font, painters?.TalkFont, loaded.Graphics);
        Font inventoryFont = LoadFont(from.Inventory.Font, files.Inventory.Font, painters?.InventoryFont, loaded.Graphics);

        HeroPicture hero = new(from.HeroAnimations, from.Look.HeroShadow, pixelsPerTile, loaded.Graphics);
        FighterPainter fighters = new(
            from.Look, from.Figures, hero, from.Rules.Walk.Box, new StepTimes(stepsPerSecond), pixelsPerTile, loaded.Graphics);
        PlainRectangles rectangles = new(loaded.PlainSquare);

        return new Painters(
            new AreaPainter(
                data, from, fighters, new StepTimes(stepsPerSecond), pixelsPerTile, loaded.Graphics, loaded.PlainSquare),
            hero,
            fighters,
            new HitsPainter(from.Look.Fight.Hits, from.Look.View, pixelsPerTile, loaded.Graphics),
            new BadgerBarPainter(from.Look.Badger.Bar, from.Look.View, rectangles),
            rectangles,
            new BoxPainter(from.Look.Boxes, from.Rules, pixelsPerTile, rectangles),
            new AnimationScreenPainter(from.Look.AnimationScreen, from.Look.View, hero, loaded.PlainSquare),
            new TextPainter(from.Look.Texts, from.Look.View, textFont, loaded.PlainSquare),
            new MenuPainter(from.Menus.Style, menuFont, loaded.Graphics),
            new ConversationPainter(from.Talk.Box, talkFont, loaded.Graphics),
            new InventoryPainter(from.Inventory, from.Quests, inventoryFont, loaded.PlainSquare, loaded.Graphics),
            new SoundPlayer(data, from.Sounds, loaded.Mixer, stepsPerSecond),
            textFont,
            menuFont,
            talkFont,
            inventoryFont);
    }

    private Font LoadFont(string name, string loadedName, Font? loadedFont, GraphicsDevice graphics)
    {
        return loadedFont is not null && name == loadedName ? loadedFont : Font.Load(data, name, graphics);
    }

    private Devices GetDevices()
    {
        return devices ?? throw CreateNotLoadedError();
    }

    private Painters GetPainters()
    {
        return painters ?? throw CreateNotLoadedError();
    }

    private static InvalidOperationException CreateNotLoadedError()
    {
        return new InvalidOperationException("The engine plays and draws only after loading.");
    }

    /// <summary>What exists only after loading, and stays until the end.</summary>
    private sealed record Devices(GameWindow Window, GraphicsDevice Graphics, SoundMixer Mixer, SpriteSheet PlainSquare);

    /// <summary>What draws and sounds, which depends on the data files, so it is made again when they are read again.</summary>
    private sealed record Painters(
        AreaPainter Area,
        HeroPicture Hero,
        FighterPainter Fighters,
        HitsPainter Hits,
        BadgerBarPainter BadgerBar,
        PlainRectangles Rectangles,
        BoxPainter Boxes,
        AnimationScreenPainter AnimationScreen,
        TextPainter Texts,
        MenuPainter Menus,
        ConversationPainter Talk,
        InventoryPainter Inventory,
        SoundPlayer Sounds,
        Font TextFont,
        Font MenuFont,
        Font TalkFont,
        Font InventoryFont)
    {
        /// <summary>Frees the pictures. The fonts stay, because the next painters can use them too.</summary>
        public void DisposePictures()
        {
            Area.Dispose();
            Hero.Dispose();
            Fighters.Dispose();
            Hits.Dispose();
            Menus.Dispose();
            Talk.Dispose();
            Inventory.Dispose();
        }
    }
}

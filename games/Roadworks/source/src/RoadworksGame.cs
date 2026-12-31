// 261230_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Cars;
using Shvlchck.ChaseCameras;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Roadworks.Area;
using Shvlchck.Games.Roadworks.Cameras;
using Shvlchck.Games.Roadworks.Colors;
using Shvlchck.Games.Roadworks.Drawing;
using Shvlchck.Games.Roadworks.Drawing.Instruments;
using Shvlchck.Games.Roadworks.Driving;
using Shvlchck.Games.Roadworks.Effects;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Playback;
using Shvlchck.Games.Roadworks.Racing;
using Shvlchck.Games.Roadworks.Tracks;
using Shvlchck.Graphics;
using Shvlchck.Menus;
using Shvlchck.Music;

namespace Shvlchck.Games.Roadworks;

/// <summary>
/// Race against three computer drivers, or drive alone against the clock or in a gray test area. This class connects the cars, the
/// laps, the cameras and the menus to the player, the picture and the sounds.
/// </summary>
internal sealed class RoadworksGame : Game
{
    private readonly GameData data;
    private readonly bool isExported;
    private readonly SafePlayerFiles playerFiles;
    private readonly RandomNumbers random;
    private GameFiles files;
    private Texture? white;
    private GameDevices? devices;
    private Painters? painters;
    private SoundPlayer? sounds;
    private GameMusic? music;

    /// <summary>What moves only for the eye. A new drive needs new ones.</summary>
    private DriveEffects effects;
    private int viewIndex;
    private float hintSecondsLeft;

    /// <summary>What the screen says about the last lap, and how long it still does.</summary>
    private Notice? lapDone;

    public RoadworksGame(GameStart start)
    {
        data = start.Data;
        isExported = start.IsExported;
        random = start.Random;
        files = GameFiles.Read(data);

        // A damaged file or a full disk must not keep the player from playing.
        playerFiles = new SafePlayerFiles(start.PlayerFiles);
        SettingsKeeper settings = new(playerFiles, data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        Flow = new GameFlow(files, settings, new BestTimes(data, playerFiles), new PlayerColor(playerFiles, files.Colors.Colors));
        Drive = CreateDrive(files, CreatePlace(files, Flow.PlaceIndex));
        effects = new DriveEffects(Drive, files);
        Camera = new ChaseCamera(files.Cameras.Views[0], Drive.Car.Body.Position, Drive.Car.Forward);
        hintSecondsLeft = files.Hud.HintSeconds;
    }

    /// <summary>The song. It exists only after loading.</summary>
    internal GameMusic Music => music ?? throw new InvalidOperationException("The game is heard only after loading.");

    /// <summary>The menus and the way into them.</summary>
    public GameFlow Flow { get; }

    /// <summary>The cars, and the track or the area that they drive in.</summary>
    public Drive Drive { get; private set; }

    /// <summary>The camera while driving.</summary>
    public ChaseCamera Camera { get; }

    /// <summary>The camera while the title shows the car.</summary>
    public TitleCamera TitleCamera { get; } = new();

    /// <summary>What the development key has to say, or null.</summary>
    public Notice? Notice { get; private set; }

    private PlayerSettings Settings => Flow.Settings.Current;

    protected override void Load(GameDevices gameDevices)
    {
        devices = gameDevices;
        Image whitePixel = new(1, 1);
        whitePixel.SetPixel(0, 0, Color.White);
        white = gameDevices.Graphics.CreateTexture(whitePixel);
        painters = CreatePainters(files, Drive.Place);
        sounds = new SoundPlayer(data, files, gameDevices.Mixer, Drive);
        music = MusicCues.Load(data, gameDevices.Mixer);
        gameDevices.Mixer.MusicVolume = Settings.MusicLoudness;
        gameDevices.Mixer.EffectsVolume = Settings.EffectsLoudness;
        gameDevices.Window.IsFullScreen = Settings.IsFullScreen;
    }

    protected override void Update(StepTime time, InputState input)
    {
        GameWindow window = GetDevices().Window;
        bool wasFullScreen = Settings.IsFullScreen;

        if (!isExported && input.WasPressed("read-data-again"))
        {
            ReadDataAgain();
        }

        bool isDriving = Flow.Step(MenuInput.Read(input), time.StepSeconds);

        if (isDriving)
        {
            StepDriving(input, time.StepSeconds);
        }

        DoWhatTheMenuAsksFor();
        TitleCamera.Step(time.StepSeconds);

        // A setting counts at once, so that the player hears it.
        GetDevices().Mixer.EffectsVolume = Settings.EffectsLoudness;
        GetSounds().Step(Flow, isDriving, Camera.RightOnScreen, time.StepSeconds);
        GetDevices().Mixer.MusicVolume = Settings.MusicLoudness;
        MusicCues.Step(Music, Flow.Screen, Flow.HasDrive, Drive.Race);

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

        Notice = Notice?.Step(time.StepSeconds);
    }

    protected override void Draw(Frame frame)
    {
        Painters loaded = GetPainters();

        // Behind the menu nothing moves, and drawing between the last two steps would make the car tremble.
        float blend = Flow.Screen is GameScreen.Driving or GameScreen.Results ? frame.Blend : 1f;
        Color playerColor = files.Colors.Colors[Flow.ShownColorIndex].Color;
        Vector3 car = Drive.Car.Body.Position;
        frame.UseCamera(Flow.HasDrive
            ? Camera.GetCamera(blend)
            : TitleCamera.GetCamera(files.Cameras.Title, car, Drive.Car.Forward, frame.Blend));
        loaded.World.Draw(frame, Drive, effects, playerColor, blend);

        if (Flow.Menu is null)
        {
            DrawHud(frame, loaded, playerColor);
        }
        else
        {
            loaded.Menu.Draw(frame, Flow, Drive.Race, playerFiles.Problem);
        }

        if (Notice is Notice notice)
        {
            loaded.Hud.DrawNotice(frame, notice.Text, notice.IsMistake);
        }
    }

    protected override void ReportState(GameState state)
    {
        Car car = Drive.Car;
        state.Add("screen", Flow.Screen);
        Flow.Menu?.ReportState(state);
        GameState carState = state.AddGroup("car");
        carState.Add("position", car.Body.Position);
        carState.Add("velocity", car.Body.Velocity);
        carState.Add("forward", car.Forward);
        carState.Add("up", car.Body.GetDirection(Vector3.UnitY));
        carState.Add("forwardSpeed", car.ForwardSpeed);
        carState.Add("gear", car.Gear);
        carState.Add("steering", car.Steering);
        carState.Add("wheelsOnGround", car.WheelsOnGround);
        carState.Add("touchesWithBody", car.Body.Contacts.Count > 0);
        state.Add("putBackCount", Drive.PutBackCount);
        state.Add("carColor", Flow.Color.Current.Id);
        ReportLaps(state);
        ReportRace(state);
        GameState camera = state.AddGroup("camera");
        camera.Add("view", viewIndex + 1);
        camera.Add("eye", Camera.Position);
        camera.Add("target", Camera.Target);
        ReportSounds(state);
        music?.ReportState(state.AddGroup("music"));
        state.Add("notice", Notice?.Text);
        state.Add("playerFileProblem", playerFiles.Problem);
        Settings.ReportState(state.AddGroup("settings"));
    }

    private static CarControls ReadControls(InputState input)
    {
        return new CarControls(
            input.GetStrength("throttle"), input.GetStrength("brake"), input.GetStrength("steer-right") - input.GetStrength("steer-left"));
    }

    private static IDrivingPlace CreatePlace(GameFiles files, int placeIndex)
    {
        return placeIndex < files.Tracks.Count
            ? new Track(files.Tracks[placeIndex], files.Roads, files.Rules, files.Scenery, files.Look.Backdrop)
            : new TestArea(files.Area);
    }

    /// <summary>The title shows the car alone, and in the test area there is nothing to race for.</summary>
    private Drive CreateDrive(GameFiles newFiles, IDrivingPlace place)
    {
        bool isRace = Flow.HasDrive && Flow.IsRace && place is Track;
        return new Drive(newFiles.Car, newFiles.World, newFiles.Rules, place, isRace ? CreateRaceSetup(newFiles) : null);
    }

    private RaceSetup CreateRaceSetup(GameFiles newFiles)
    {
        IReadOnlyList<CarColor> colors = newFiles.Colors.Colors;

        // After the files were read again, there can be fewer colors than before.
        CarColor playersColor = colors.FirstOrDefault(color => color.Id == Flow.Color.Current.Id) ?? colors[0];
        return new RaceSetup(
            newFiles.Race, newFiles.Drivers, CarColors.Share(colors, playersColor, newFiles.Drivers.Drivers), random);
    }

    /// <summary>The countdown is on top of everything else.</summary>
    private void DrawHud(Frame frame, Painters loaded, Color playerColor)
    {
        float scale = DesignFit.Create(HudFile.DesignWidth, HudFile.DesignHeight, frame.ScreenSize).Scale;
        loaded.Dial.Draw(frame, scale, Drive.Car.ForwardSpeed, Drive.Car.Gear);

        // A message about the data files is at the same place as the map.
        if (Notice is null)
        {
            loaded.Map?.Draw(frame, scale, Drive, playerColor);
        }

        if (hintSecondsLeft > 0f)
        {
            loaded.Hud.DrawHints(frame);
        }

        if (Drive.Laps is LapRun laps)
        {
            loaded.Hud.DrawLaps(frame, laps, Drive.Race, GetBestLapSeconds(), lapDone?.Text);
        }

        if (Drive.Race is Race race)
        {
            loaded.RaceHud.Draw(frame, race);
        }
    }

    private void ReportRace(GameState state)
    {
        if (Drive.Race is Race race)
        {
            GameState group = state.AddGroup("race");
            group.Add("secondsUntilStart", MathF.Max(race.SecondsUntilStart, 0f));
            group.Add("place", race.GetPlaceOf(race.Player));
            group.Add("laps", race.LapCount);
            AddTime(group, "bestSeconds", Drive.Place is Track track ? Flow.BestTimes.GetRace(track.FileName, race.LapCount) : null);
            group.AddList("order", race.Order, (item, racer) =>
            {
                item.Add("name", racer.Name);
                item.Add("lap", racer.Laps.LapNumber);
                item.Add("progress", racer.Laps.Progress);
                item.Add("position", racer.Car.Body.Position);
                item.Add("speed", racer.Car.ForwardSpeed);
                item.Add("putBackCount", racer.PutBackCount);
                AddTime(item, "finishSeconds", racer.FinishSeconds);
            });
        }
    }

    private void ReportLaps(GameState state)
    {
        state.Add("track", (Drive.Place as Track)?.FileName);

        if (Drive.Laps is LapRun laps)
        {
            GameState group = state.AddGroup("laps");
            group.Add("lap", laps.LapNumber);
            group.Add("seconds", laps.LapSeconds);
            AddTime(group, "lastSeconds", laps.LastLapSeconds);
            AddTime(group, "bestSeconds", GetBestLapSeconds());
            group.Add("nextCheckpoint", laps.NextGate);
            group.Add("hasMissedCheckpoint", laps.HasMissedGate);
            group.Add("isWrongWay", laps.IsWrongWay);
        }
    }

    private void ReportSounds(GameState state)
    {
        if (sounds is SoundPlayer player)
        {
            GameState group = state.AddGroup("sounds");
            group.Add("engineIsPlaying", player.Cars.Running.IsPlaying);
            group.Add("engineRevs", player.Cars.PlayerRevs.Revs);
            group.Add("enginePitch", player.Cars.PlayerRevs.Pitch);
            group.Add("engineVolume", player.Cars.Running.Volume);
            group.Add("pullingVolume", player.Cars.Pulling.Volume);
            group.Add("slidingVolume", player.Tires.Sliding.Volume);
            group.Add("looseVolume", player.Tires.Loose.Volume);
        }
    }

    private static void AddTime(GameState group, string name, double? seconds)
    {
        if (seconds is double time)
        {
            group.Add(name, time);
        }
        else
        {
            group.Add(name, (string?)null);
        }
    }

    private double? GetBestLapSeconds()
    {
        return Drive.Place is Track track ? Flow.BestTimes.GetLap(track.FileName) : null;
    }

    private void DoWhatTheMenuAsksFor()
    {
        if (Flow.IsNewDriveRequested)
        {
            BeginDrive();
        }

        if (Flow.IsPutBackRequested)
        {
            PutCarBack();
        }

        if (Flow.IsStartAgainRequested)
        {
            StartAgain();
        }
    }

    /// <summary>Goes back to the start on the same track. A race begins with its countdown again.</summary>
    private void StartAgain()
    {
        if (Drive.Race is null)
        {
            Drive.StartAgain();
            UseDrive(Drive);
        }
        else
        {
            UseDrive(CreateDrive(files, Drive.Place));
        }
    }

    /// <summary>Starts what the player chose, or goes back to the title.</summary>
    private void BeginDrive()
    {
        if (IsAtChosenPlace())
        {
            // Building a track and its picture takes a moment, and they never change.
            UseDrive(CreateDrive(files, Drive.Place));
            return;
        }

        UseDrive(CreateDrive(files, CreatePlace(files, Flow.PlaceIndex)));
        GetPainters().Dispose();
        painters = CreatePainters(files, Drive.Place);
    }

    private bool IsAtChosenPlace()
    {
        string? chosenFile = Flow.PlaceIndex < files.Tracks.Count ? files.Tracks[Flow.PlaceIndex].FileName : null;
        return (Drive.Place as Track)?.FileName == chosenFile;
    }

    private void UseDrive(Drive newDrive)
    {
        Drive = newDrive;
        effects = new DriveEffects(Drive, files);
        GetSounds().Follow(Drive);
        Music.BeginAgain();
        lapDone = null;
        ShowCarAtOnce();
    }

    private void StepDriving(InputState input, float seconds)
    {
        hintSecondsLeft = MathF.Max(hintSecondsLeft - seconds, 0f);

        if (input.WasPressed("change-view"))
        {
            viewIndex = (viewIndex + 1) % files.Cameras.Views.Count;
            Camera.ChangeView(files.Cameras.Views[viewIndex], Drive.Car.Body.Position);
        }

        if (input.WasPressed("put-back"))
        {
            PutCarBack();
            return;
        }

        int putBackCount = Drive.PutBackCount;
        bool hadFinished = Drive.Race is { Player.HasFinished: true };
        Drive.Step(ReadControls(input), seconds);
        effects.Step(seconds);
        StepLapMessage(seconds);

        // From then on, the computer drives the player's car behind the results.
        if (!hadFinished && Drive.Race is { Player.HasFinished: true } race)
        {
            FinishRace(race);
        }

        if (Drive.PutBackCount != putBackCount)
        {
            ShowCarAtOnce();
            return;
        }

        Camera.Follow(Drive.Car.Body.Position, Drive.Car.Forward, Drive.Car.Body.Velocity, Drive.World, seconds);
    }

    private void StepLapMessage(float seconds)
    {
        lapDone = lapDone?.Step(seconds);

        if (Drive.Place is Track track && Drive.Laps is { HasFinishedLap: true, LastLapSeconds: double lapSeconds } && IsLapOfPlayer())
        {
            bool isBest = Flow.BestTimes.OfferLap(track.FileName, lapSeconds);
            string text = Hud.PutTimeInto(isBest ? files.Hud.NewBestLapText : files.Hud.LapDoneText, lapSeconds);
            lapDone = new Notice(text, IsMistake: false, files.Hud.LapDoneSeconds);

            // The end of a race has a sound of its own.
            if (Drive.Race is not { Player.HasFinished: true })
            {
                // The tune of the song says it in place of the sound.
                if (!isBest || !Music.Play(MusicCues.BestLap))
                {
                    GetSounds().PlayLap(isBest);
                }
            }
        }
    }

    private void FinishRace(Race race)
    {
        int place = race.GetPlaceOf(race.Player);
        bool isNewBest = Drive.Place is Track track
            && race.Player.FinishSeconds is double raceSeconds
            && Flow.BestTimes.OfferRace(track.FileName, race.LapCount, raceSeconds);
        Flow.ShowResults(place, isNewBest);

        if (!Music.Play(place == 1 ? MusicCues.Win : MusicCues.Finish))
        {
            GetSounds().PlayFinish(hasWon: place == 1);
        }

        Music.End();
    }

    /// <summary>The laps that the computer drives after the finish are not the player's.</summary>
    private bool IsLapOfPlayer()
    {
        return Drive.Race is not Race race || race.Player.Laps.LapNumber <= race.LapCount + 1;
    }

    /// <summary>Before the start and after the finish of a race, the car stays where it is.</summary>
    private void PutCarBack()
    {
        if (Drive.Race is null or { HasStarted: true, Player.HasFinished: false })
        {
            Drive.PutBack();
            ShowCarAtOnce();
        }
    }

    private void ShowCarAtOnce()
    {
        Camera.JumpTo(Drive.Car.Body.Position, Drive.Car.Forward);
    }

    /// <summary>
    /// Uses the numbers that are in the files now. The cars stay where they are. If the track has changed, the car goes to the closest
    /// place on the new road, and a race starts over. A mistake in a file leaves everything as it was.
    /// </summary>
    private void ReadDataAgain()
    {
        try
        {
            GameFiles newFiles = GameFiles.Read(data);
            Drive newDrive = CreateDrive(newFiles, CreatePlace(newFiles, Flow.FindPlace(newFiles.Tracks)));
            Painters newPainters = CreatePainters(newFiles, newDrive.Place);
            newDrive.TakeOver(Drive);
            SoundPlayer newSounds = new(data, newFiles, GetDevices().Mixer, newDrive);
            GameMusic newMusic = MusicCues.Load(data, GetDevices().Mixer);
            Flow.UseFiles(newFiles);
            GetPainters().Dispose();
            GetSounds().Stop();
            painters = newPainters;
            sounds = newSounds;
            music = newMusic;
            files = newFiles;
            Drive = newDrive;

            if (Drive.Race is not { Player.HasFinished: true })
            {
                Flow.LeaveResults();
            }

            effects = new DriveEffects(Drive, files);
            viewIndex = Math.Min(viewIndex, files.Cameras.Views.Count - 1);
            Camera.ChangeView(files.Cameras.Views[viewIndex], Drive.Car.Body.Position);
            Notice = new Notice(files.Hud.DataWasReadAgain, IsMistake: false, files.Hud.NoticeSeconds);
        }
        catch (Exception exception) when (exception is ShvlchckException or IOException or UnauthorizedAccessException)
        {
            // An editor that is still saving a file can make it impossible to read for a moment.
            Notice = new Notice(exception.Message, IsMistake: true, SecondsLeft: 0f);
        }
    }

    private Painters CreatePainters(GameFiles newFiles, IDrivingPlace place)
    {
        GraphicsDevice graphics = GetDevices().Graphics;
        HudText writer = new(Font.Load(data, newFiles.Hud.Font, graphics), newFiles.Hud.ShadowColor);
        Font menuFont = Font.Load(data, newFiles.Menus.Style.Font, graphics);
        return new Painters(
            new WorldPicture(graphics, white!, place, newFiles),
            new Hud(newFiles.Hud, writer),
            new RaceHud(newFiles.Hud, writer),
            new SpeedDial(graphics, newFiles.Hud, writer),
            place is Track track ? new TrackMap(graphics, track, newFiles.Hud.Map) : null,
            new MenuPicture(graphics, newFiles.Menus, menuFont, new SpriteSheet(white!, pixelsPerUnit: 1f)));
    }

    private GameDevices GetDevices()
    {
        return devices ?? throw new InvalidOperationException("The engine plays only after loading.");
    }

    private Painters GetPainters()
    {
        return painters ?? throw new InvalidOperationException("The engine draws only after loading.");
    }

    private SoundPlayer GetSounds()
    {
        return sounds ?? throw new InvalidOperationException("The game is heard only after loading.");
    }

    /// <summary>What draws the game. It exists only after loading. The test area has no map.</summary>
    private sealed record Painters(WorldPicture World, Hud Hud, RaceHud RaceHud, SpeedDial Dial, TrackMap? Map, MenuPicture Menu)
        : IDisposable
    {
        public void Dispose()
        {
            World.Dispose();
            Dial.Dispose();
            Map?.Dispose();
            Menu.Dispose();
        }
    }
}

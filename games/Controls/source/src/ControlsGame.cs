// 261229_code
// 261229_documentation
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.Controls;

/// <summary>A test program: a line for each kind of vibration, and a page to choose keys and buttons.</summary>
internal sealed class ControlsGame : Game
{
    private readonly GameData data;
    private readonly MenusFile menus;
    private readonly VibrationsFile vibrations;
    private readonly SettingsKeeper settings;
    private readonly Menu<ControlsAction> main;
    private readonly Menu<ControlsAction> paused;
    private readonly ControlsKeeper controls;
    private readonly TryScreen tryScreen;

    /// <summary>The page for keys and buttons, while it is open.</summary>
    private ControlsMenu? controlsMenu;
    private Devices? devices;

    public ControlsGame(GameStart start)
    {
        data = start.Data;
        menus = data.Read(MenusFile.FileName, MenusFile.Format);
        vibrations = data.Read(VibrationsFile.FileName, VibrationsFile.Format);
        SafePlayerFiles playerFiles = new(start.PlayerFiles);
        settings = new SettingsKeeper(playerFiles, data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        controls = new ControlsKeeper(playerFiles, start.Controls, menus.Keys);
        tryScreen = new TryScreen(menus.Try, menus.Keys, menus.Style, start.Controls);
        main = new Menu<ControlsAction>(menus.Main, menus.Style, settings);
        paused = new Menu<ControlsAction>(menus.Paused, menus.Style, settings);
    }

    public bool IsPaused { get; private set; }

    public bool IsTrying { get; private set; }

    private Menu<ControlsAction> Shown => IsPaused ? paused : main;

    protected override void Load(GameDevices gameDevices)
    {
        Font font = Font.Load(data, menus.Style.Font, gameDevices.Graphics);
        devices = new Devices(
            gameDevices.Window, gameDevices.Vibration, new MenuPainter(menus.Style, font, gameDevices.Graphics), font);
        devices.Window.IsFullScreen = settings.Current.IsFullScreen;
        devices.Vibration.PlayerStrength = settings.Current.VibrationShare;
    }

    protected override void Update(StepTime time, InputState input)
    {
        if (controlsMenu is not null)
        {
            controlsMenu = controlsMenu.Step(time, input).IsLeaving ? null : controlsMenu;
            return;
        }

        Devices loaded = GetDevices();
        MenuInput menuInput = MenuInput.Read(input);
        bool wasFullScreen = settings.Current.IsFullScreen;

        if (menuInput.IsPausePressed || (IsPaused && menuInput.IsBackPressed))
        {
            SetPaused(loaded, !IsPaused);
        }
        else if (menuInput.WasFocusLost && !IsPaused)
        {
            SetPaused(loaded, true);
        }
        else if (IsTrying && !IsPaused)
        {
            tryScreen.Step(input);
        }
        else if (Shown.Step(menuInput).Chosen is ControlsAction action)
        {
            Do(loaded, action);
        }

        loaded.Vibration.PlayerStrength = settings.Current.VibrationShare;

        if (settings.Current.IsFullScreen != wasFullScreen)
        {
            loaded.Window.IsFullScreen = settings.Current.IsFullScreen;
        }
    }

    protected override void Draw(Frame frame)
    {
        frame.Clear(menus.Background);
        Devices loaded = GetDevices();

        if (controlsMenu is not null)
        {
            loaded.MenuPainter.Draw(frame, controlsMenu);
        }
        else if (IsTrying && !IsPaused)
        {
            tryScreen.Draw(frame, loaded.MenuPainter, loaded.Font);
        }
        else
        {
            loaded.MenuPainter.Draw(frame, Shown);
        }
    }

    protected override void ReportState(GameState state)
    {
        state.Add("isPaused", IsPaused);

        if (controlsMenu is not null)
        {
            controlsMenu.ReportState(state);
        }
        else if (IsTrying && !IsPaused)
        {
            tryScreen.ReportState(state.AddGroup("held"));
        }
        else
        {
            Shown.ReportState(state);
        }

        settings.Current.ReportState(state.AddGroup("settings"));
    }

    private void Do(Devices loaded, ControlsAction action)
    {
        if (vibrations.Find(action) is IReadOnlyList<Buzz> buzzes)
        {
            // Each press starts anew, so that one line can be felt after another.
            loaded.Vibration.Stop();

            foreach (Buzz buzz in buzzes)
            {
                loaded.Vibration.Vibrate(buzz.Slow, buzz.Quick, buzz.Seconds);
            }
        }
        else
        {
            DoWithoutVibration(loaded, action);
        }
    }

    private void DoWithoutVibration(Devices loaded, ControlsAction action)
    {
        if (action == ControlsAction.ChooseKeys)
        {
            controlsMenu = new ControlsMenu(controls, menus.Style);
        }
        else if (action == ControlsAction.TryKeys)
        {
            IsTrying = true;
        }
        else if (action is ControlsAction.Continue or ControlsAction.LeaveKeys)
        {
            IsTrying = IsTrying && action == ControlsAction.Continue;
            SetPaused(loaded, false);
        }
        else if (action == ControlsAction.Licenses)
        {
            loaded.Window.ShowLicenses();
        }
        else
        {
            loaded.Window.Close();
        }
    }

    /// <summary>The engine cannot know that a program pauses, so this ends the vibration.</summary>
    private void SetPaused(Devices loaded, bool shouldPause)
    {
        settings.Save();
        IsPaused = shouldPause;
        paused.Select(0);
        loaded.Vibration.Stop();
    }

    private Devices GetDevices()
    {
        return devices ?? throw new InvalidOperationException("The engine plays and draws only after loading.");
    }

    /// <summary>What exists only after loading.</summary>
    private sealed record Devices(GameWindow Window, GamepadVibration Vibration, MenuPainter MenuPainter, Font Font);
}

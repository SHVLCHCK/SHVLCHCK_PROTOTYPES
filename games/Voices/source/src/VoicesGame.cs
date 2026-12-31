// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Music;

namespace Shvlchck.Games.Voices;

/// <summary>
/// Lets everybody of the visual novel "Well, Spoken" speak, to find out whether the voices are nice to listen to. The files can be
/// changed and read again while it runs.
/// </summary>
internal sealed class VoicesGame : Game
{
    /// <summary>How long the music takes to begin, in seconds.</summary>
    private const float MusicFadeSeconds = 0.5f;

    private readonly GameData data;
    private readonly Camera camera;
    private ProgramFiles files;
    private Loaded? loaded;

    public VoicesGame(GameStart start)
    {
        data = start.Data;
        files = ProgramFiles.Read(data);
        camera = new Camera { MinimumViewWidth = files.Look.Width };
    }

    /// <summary>What is chosen, and who speaks.</summary>
    public ListeningDesk Desk => GetLoaded().Desk;

    /// <summary>The buttons, with the chosen one.</summary>
    public ButtonChooser Buttons => GetLoaded().Buttons;

    public bool IsMusicOn { get; private set; }

    /// <summary>What was wrong when the files were read again, or null.</summary>
    public string? Mistake { get; private set; }

    protected override void Load(GameDevices devices)
    {
        Image image = new(1, 1);
        image.SetPixel(0, 0, Color.White);
        SpriteSheet plainSquare = new(devices.Graphics.CreateTexture(image), pixelsPerUnit: 1f);
        DeskPainter painter = new(plainSquare, Font.Load(data, files.Look.Font, devices.Graphics));
        ListeningDesk desk = new(devices.Mixer, files);
        DeskLayout layout = CreateLayout(desk);
        loaded = new Loaded(devices, painter, desk, new ButtonChooser(camera, layout.Buttons)) { Layout = layout, Speaker = desk.Speaker };
    }

    protected override void Update(StepTime time, InputState input)
    {
        Loaded current = GetLoaded();
        current.Buttons.Step(input);

        if (input.WasPressed("say-again"))
        {
            current.Desk.SayAgain();
        }

        if (input.WasPressed("stop"))
        {
            current.Desk.Stop();
        }

        if (input.WasPressed("read-data-again"))
        {
            ReadDataAgain();
        }

        if (input.WasPressed("show-licenses"))
        {
            current.Devices.Window.ShowLicenses();
        }

        current.Desk.Step(time.StepSeconds);
        ShowLinesOfSpeaker();
    }

    protected override void Draw(Frame frame)
    {
        Loaded current = GetLoaded();
        frame.Clear(files.Look.Background);
        frame.UseCamera(camera);
        current.Painter.DrawButtons(frame, files.Look, current.Layout, current.Buttons.Chosen);
        current.Painter.DrawSpeaker(frame, files.Look, current.Desk);

        if (Mistake is not null)
        {
            current.Painter.DrawMistake(frame, files.Look, Mistake);
        }
    }

    protected override void ReportState(GameState state)
    {
        ListeningDesk desk = Desk;
        state.Add("speaker", desk.Speaker.Name);
        state.Add("line", desk.Line);
        state.Add("text", desk.Text);
        state.Add("charactersShown", desk.Speech.CharactersBegun);
        state.Add("isSpeaking", desk.Speech.IsSpeaking);
        state.Add("mouth", desk.Speech.MouthOpenness);
        state.Add("feeling", desk.FeelingName);
        state.Add("pitch", desk.Pitch);
        state.Add("speed", desk.Speed);
        state.Add("echo", desk.Echo);
        state.Add("voices", desk.Speech.Mode.ToString());
        state.Add("isMusicOn", IsMusicOn);
        state.Add("mistake", Mistake);
        state.Add("chosenButton", Buttons.Chosen.Text);
    }

    /// <summary>Reads the files and goes on with them, or shows what is wrong and goes on with the old ones.</summary>
    private void ReadDataAgain()
    {
        Loaded current = GetLoaded();

        try
        {
            files = ProgramFiles.Read(data);
            current.Desk.Use(files);
            UseLayout(current);
            Mistake = null;
        }
        catch (Exception exception) when (exception is ShvlchckException or IOException or UnauthorizedAccessException)
        {
            // An editor that is still saving a file can make it impossible to read for a moment.
            Mistake = exception.Message;
        }
    }

    private void ShowLinesOfSpeaker()
    {
        Loaded current = GetLoaded();

        if (current.Speaker != current.Desk.Speaker)
        {
            UseLayout(current);
        }
    }

    private void UseLayout(Loaded current)
    {
        current.Layout = CreateLayout(current.Desk);
        current.Speaker = current.Desk.Speaker;
        current.Buttons.Use(current.Layout.Buttons);
    }

    private DeskLayout CreateLayout(ListeningDesk desk)
    {
        return new DeskLayout(files, desk, SwitchMusic, () => IsMusicOn);
    }

    private void SwitchMusic()
    {
        IsMusicOn = !IsMusicOn;

        if (IsMusicOn)
        {
            SongPlayer song = new(Song.Load(data, files.Listening.Song), files.Listening.SongState);
            GetLoaded().Devices.Mixer.PlayMusic(song, fadeSeconds: MusicFadeSeconds);
        }
        else
        {
            GetLoaded().Devices.Mixer.StopMusic();
        }
    }

    private Loaded GetLoaded()
    {
        return loaded ?? throw new InvalidOperationException("The voices can only be heard after loading.");
    }

    /// <summary>What exists only after loading.</summary>
    private sealed record Loaded(GameDevices Devices, DeskPainter Painter, ListeningDesk Desk, ButtonChooser Buttons)
    {
        public required DeskLayout Layout { get; set; }

        /// <summary>Whose lines the buttons show.</summary>
        public required Speaker Speaker { get; set; }
    }
}

// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Effects;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Racing;

namespace Shvlchck.Games.Roadworks.Playback;

/// <summary>Plays everything that is heard. It never changes the game.</summary>
internal sealed class SoundPlayer
{
    private readonly GameFiles files;
    private readonly SoundMixer mixer;
    private readonly Dictionary<string, Sound> sounds = new(StringComparer.Ordinal);
    private readonly HitSounds hits;
    private Drive drive;

    /// <summary>The number of the countdown that was heard last, or 0 after the start.</summary>
    private int countdownNumber;

    /// <summary>Reads all the sounds.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="files">What is heard, and how loud.</param>
    /// <param name="mixer">What plays it.</param>
    /// <param name="drive">The cars.</param>
    /// <exception cref="ShvlchckException">Thrown when a sound is missing or damaged.</exception>
    public SoundPlayer(GameData data, GameFiles files, SoundMixer mixer, Drive drive)
    {
        this.files = files;
        this.mixer = mixer;
        this.drive = drive;

        // A missing sound stops the game at the start, and not when it is needed for the first time.
        foreach (SoundEntry entry in GetEntries(files.Sounds))
        {
            sounds.TryAdd(entry.File, Sound.Load(data, entry.File));
        }

        hits = new HitSounds(files.Sounds.Hits, mixer, Get);
        Tires = new SlidingSounds(files.Sounds.Tires, new SurfaceFinder(files.Roads), mixer, Get);
        Cars = CreateCars();
        BeginCountdown();
    }

    public CarSounds Cars { get; private set; }

    public SlidingSounds Tires { get; }

    /// <summary>Follows other cars from now on, such as those of a new race.</summary>
    public void Follow(Drive newDrive)
    {
        Stop();
        drive = newDrive;
        Cars = CreateCars();
        BeginCountdown();
    }

    /// <summary>Stops everything that goes on.</summary>
    public void Stop()
    {
        Cars.Stop();
        Tires.Stop();
    }

    /// <summary>Plays what the last step needs.</summary>
    /// <param name="flow">The menus.</param>
    /// <param name="isDriving">Whether the cars drove in this step.</param>
    /// <param name="right">The direction that is right on the screen.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(GameFlow flow, bool isDriving, Vector3 right, float seconds)
    {
        PlayMenu(flow);

        if (!isDriving)
        {
            Stop();
            return;
        }

        float loudness = flow.Screen == GameScreen.Results ? files.Sounds.ResultsShare : 1f;
        Cars.Step(drive, right, loudness, seconds);
        Tires.Step(drive.Car, loudness, seconds);

        if (flow.Screen == GameScreen.Driving)
        {
            hits.Step(drive.Hits, right, seconds);
        }

        PlayCountdown();
    }

    /// <summary>Plays the end of a lap.</summary>
    /// <param name="isBest">Whether it was the player's best one on this track.</param>
    public void PlayLap(bool isBest)
    {
        Play(isBest ? files.Sounds.Events.BestLap : files.Sounds.Events.Lap);
    }

    /// <summary>Plays the end of a race.</summary>
    public void PlayFinish(bool hasWon)
    {
        Play(hasWon ? files.Sounds.Events.Win : files.Sounds.Events.Finish);
    }

    private static SoundEntry[] GetEntries(SoundsFile file)
    {
        EventSounds events = file.Events;
        return
        [
            file.Engine.Running, file.Engine.Pulling, file.OtherCars.Sound, file.Tires.Sliding, file.Tires.Loose,
            file.Hits.Car, file.Hits.Wall, file.Hits.Ground, events.Countdown, events.Go, events.Lap, events.BestLap,
            events.Finish, events.Win, events.MenuMove, events.MenuSelect,
        ];
    }

    private CarSounds CreateCars()
    {
        return new CarSounds(files.Sounds, files.Car.Engine, drive.Race?.Racers.Count ?? 1, mixer, Get);
    }

    private void BeginCountdown()
    {
        // The first number is new too, so it is one more than there can be. A race that is already on has none.
        countdownNumber = drive.Race is { HasStarted: false } ? int.MaxValue : 0;
    }

    private void PlayCountdown()
    {
        int number = drive.Race is Race race ? Math.Max((int)MathF.Ceiling(race.SecondsUntilStart), 0) : 0;

        if (number != countdownNumber)
        {
            countdownNumber = number;
            Play(number == 0 ? files.Sounds.Events.Go : files.Sounds.Events.Countdown);
        }
    }

    private void PlayMenu(GameFlow flow)
    {
        if (flow.HasChosenInMenu)
        {
            Play(files.Sounds.Events.MenuSelect);
        }
        else if (flow.HasMovedInMenu)
        {
            Play(files.Sounds.Events.MenuMove);
        }
    }

    private void Play(SoundEntry entry)
    {
        mixer.PlayEffect(Get(entry), entry.Volume);
    }

    private Sound Get(SoundEntry entry)
    {
        return sounds[entry.File];
    }
}

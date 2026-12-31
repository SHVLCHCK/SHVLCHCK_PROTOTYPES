// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Audio;
using Shvlchck.Cars;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Racing;

namespace Shvlchck.Games.Roadworks.Playback;

/// <summary>The engines of all cars. The player's is in the middle, and the others are around it.</summary>
internal sealed class CarSounds
{
    /// <summary>Two sounds that start or stop within this time do not click.</summary>
    private const float FadeSeconds = 0.1f;

    /// <summary>Closer than this, in meters, a car has no clear side.</summary>
    private const float ClosestDistance = 2f;

    private readonly SoundsFile file;
    private readonly EngineRevs[] revs;
    private readonly ChangingSound running;
    private readonly ChangingSound pulling;
    private readonly ChangingSound[] others;

    /// <param name="file">How the engines sound.</param>
    /// <param name="gears">The gears of the cars.</param>
    /// <param name="cars">How many cars there are, with the player's.</param>
    /// <param name="mixer">What plays the sounds.</param>
    /// <param name="load">Gives the sound of an entry.</param>
    public CarSounds(SoundsFile file, CarEngineSettings gears, int cars, SoundMixer mixer, Func<SoundEntry, Sound> load)
    {
        this.file = file;
        revs = [.. Enumerable.Range(0, cars).Select(_ => new EngineRevs(file.Engine, gears))];
        running = new ChangingSound(load(file.Engine.Running), mixer, FadeSeconds);
        pulling = new ChangingSound(load(file.Engine.Pulling), mixer, FadeSeconds);
        Sound other = load(file.OtherCars.Sound);
        others = [.. Enumerable.Range(1, cars - 1).Select(_ => new ChangingSound(other, mixer, FadeSeconds))];
    }

    /// <summary>The engine of the player's car.</summary>
    public EngineRevs PlayerRevs => revs[0];

    public ChangingSound Running => running;

    public ChangingSound Pulling => pulling;

    /// <summary>The engines of the other cars, in the order of the racers.</summary>
    public IReadOnlyList<ChangingSound> Others => others;

    /// <summary>Follows all cars for one step.</summary>
    /// <param name="drive">The cars.</param>
    /// <param name="right">The direction that is right on the screen.</param>
    /// <param name="loudness">How loud all of them are, from 0 to 1.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(Drive drive, Vector3 right, float loudness, float seconds)
    {
        bool isWaiting = drive.Race is { HasStarted: false };
        EngineRevs player = revs[0];

        // In the countdown the car gets no throttle, but the player can already hear it.
        player.Step(drive.Car, isWaiting ? drive.PlayerControls : drive.GetControls(0), isWaiting, seconds);
        running.Step(file.Engine.Running.Volume * player.Loudness * loudness, player.Pitch, pan: 0f, seconds);
        pulling.Step(file.Engine.Pulling.Volume * player.Loudness * player.Load * loudness, player.Pitch, pan: 0f, seconds);

        for (int index = 1; drive.Race is Race race && index < revs.Length; index++)
        {
            Car car = race.Racers[index].Car;
            revs[index].Step(car, drive.GetControls(index), isWaiting, seconds);
            StepOther(index, car, drive.Car, right, loudness, seconds);
        }
    }

    public void Stop()
    {
        running.Stop();
        pulling.Stop();

        foreach (ChangingSound other in others)
        {
            other.Stop();
        }
    }

    private void StepOther(int index, Car car, Car player, Vector3 right, float loudness, float seconds)
    {
        OtherEngineSounds settings = file.OtherCars;
        Vector3 way = car.Body.Position - player.Body.Position;
        float distance = MathF.Max(way.Length(), ClosestDistance);
        Vector3 direction = way / distance;

        float nearness = MathF.Max(1f - (distance / settings.FarthestDistance), 0f);
        float volume = settings.Sound.Volume * nearness * nearness * revs[index].Loudness * loudness;
        float pan = Math.Clamp(Vector3.Dot(direction, right) * settings.SideWidth, -1f, 1f);

        // A car that comes closer sounds higher, and one that drives away sounds lower.
        float leavingSpeed = Vector3.Dot(car.Body.Velocity - player.Body.Velocity, direction);
        float passing = settings.SoundSpeed / MathF.Max(settings.SoundSpeed + leavingSpeed, settings.SoundSpeed / 2f);
        float ownPitch = 1f + ((index - 1) * settings.PitchStep);
        others[index - 1].Step(volume, revs[index].Pitch * ownPitch * passing, pan, seconds);
    }
}

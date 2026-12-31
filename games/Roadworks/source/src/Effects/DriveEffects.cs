// 261227_code
// 261227_documentation
using Shvlchck.Cars;
using Shvlchck.Games.Roadworks.Files;

namespace Shvlchck.Games.Roadworks.Effects;

/// <summary>Everything that moves only for the eye: the drivers and the dust. It never changes the cars.</summary>
internal sealed class DriveEffects
{
    private readonly Drive drive;
    private readonly DriverMoves moves;
    private readonly DriverMotion[] drivers;

    public DriveEffects(Drive drive, GameFiles files)
    {
        this.drive = drive;
        moves = files.Buggy.Moves;
        Dust = new DustCloud(files.Look.Dust, files.Roads);
        drivers = [.. Enumerable.Range(0, drive.Race?.Racers.Count ?? 1).Select(_ => new DriverMotion())];
    }

    public DustCloud Dust { get; }

    /// <summary>The driver of a car. In a race, they have the order of its racers.</summary>
    public DriverMotion GetDriver(int index)
    {
        return drivers[index];
    }

    /// <summary>Follows all cars. Call it after each step of the drive.</summary>
    public void Step(float seconds)
    {
        Dust.Puffs.Step(seconds);

        for (int index = 0; index < drivers.Length; index++)
        {
            Car car = drive.Race?.Racers[index].Car ?? drive.Car;
            drivers[index].Step(car, moves, seconds);
            Dust.Raise(car, seconds);
        }
    }
}

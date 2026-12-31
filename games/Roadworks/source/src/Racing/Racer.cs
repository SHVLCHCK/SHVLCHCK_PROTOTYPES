// 261227_code
// 261227_documentation
using Shvlchck.Cars;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Tracks;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Racing;

/// <summary>A car in a race with whoever drives it.</summary>
/// <param name="name">The name in the result list.</param>
/// <param name="color">The color of the car.</param>
/// <param name="isPlayer">Whether the player drives it.</param>
/// <param name="car">The car.</param>
/// <param name="driver">The computer driver. For the player's car, it drives only after the finish.</param>
/// <param name="track">The track.</param>
/// <param name="rules">The rules for laps.</param>
internal sealed class Racer(string name, Color color, bool isPlayer, Car car, ComputerDriver driver, Track track, RulesFile rules)
{
    public string Name { get; } = name;

    public Color Color { get; } = color;

    public bool IsPlayer { get; } = isPlayer;

    public Car Car { get; } = car;

    public ComputerDriver Driver { get; } = driver;

    public LapRun Laps { get; } = new(track, rules);

    /// <summary>Where the car is, compared with the road.</summary>
    public RoadPosition Road { get; private set; }

    /// <summary>How long this car took for the whole race, or null until it is at the finish.</summary>
    public double? FinishSeconds { get; private set; }

    public bool HasFinished => FinishSeconds is not null;

    /// <summary>How often the car was put back.</summary>
    public int PutBackCount { get; private set; }

    /// <summary>Whether the computer drives this car now, and not the player.</summary>
    public bool IsDrivenByComputer => !IsPlayer || HasFinished;

    /// <summary>Puts the car somewhere at once. There it stands still.</summary>
    public void PutAt(StandingPlace place)
    {
        Car.StandAt(place);
        FindRoad();
        Driver.BeginAgain(Road.ToRight);
    }

    /// <summary>Remembers that the car was put back.</summary>
    public void CountPutBack()
    {
        PutBackCount++;
    }

    /// <summary>Looks at where the car went in this step.</summary>
    /// <param name="lapsOfRace">How many laps the race has.</param>
    /// <param name="seconds">How long the step was.</param>
    public void Look(int lapsOfRace, float seconds)
    {
        FindRoad();
        Laps.Step(Car.PreviousPosition, Car.Body.Position, Car.Forward, seconds);

        if (!HasFinished && Laps.LapNumber > lapsOfRace)
        {
            FinishSeconds = Laps.LineSeconds;
        }
    }

    /// <summary>Goes on where the same racer of another race is now.</summary>
    public void TakeOver(Racer other)
    {
        Car.ContinueFrom(other.Car);
        Laps.TakeOver(other.Laps);
        FinishSeconds = other.FinishSeconds;
        PutBackCount = other.PutBackCount;
        FindRoad();
        Driver.TakeOver(other.Driver, Road.ToRight);
    }

    private void FindRoad()
    {
        Road = track.Line.FindNearest(Car.Body.Position);
    }
}

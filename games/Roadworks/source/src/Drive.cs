// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Cars;
using Shvlchck.Games.Roadworks.Driving;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Racing;
using Shvlchck.Games.Roadworks.Tracks;
using Shvlchck.Physics;

namespace Shvlchck.Games.Roadworks;

/// <summary>
/// The player's car in the test area or on a track, alone or in a race. It needs no window, and knows nothing about keys or pictures.
/// </summary>
internal sealed class Drive
{
    private readonly WorldFile world;
    private readonly Car[] cars;
    private readonly CarControls[] controlsOfCars;
    private int putBackCount;

    /// <param name="car">The car.</param>
    /// <param name="world">The rules of the world.</param>
    /// <param name="rules">The rules for laps. They count only on a track.</param>
    /// <param name="place">Where to drive.</param>
    /// <param name="raceSetup">What a race needs, or null to drive alone. A race needs a track.</param>
    public Drive(CarSettings car, WorldFile world, RulesFile rules, IDrivingPlace place, RaceSetup? raceSetup = null)
    {
        this.world = world;
        Place = place;
        World = new PhysicsWorld
        {
            Gravity = new Vector3(0f, -world.Gravity, 0f),
            SlowestBounce = world.SlowestBounce,
            BodyFriction = world.CarFriction,
            BodyBounciness = world.CarBounciness,
        };

        foreach (Surface surface in place.Surfaces)
        {
            World.Add(surface);
        }

        if (raceSetup is null)
        {
            Laps = place is Track track ? new LapRun(track, rules) : null;
            cars = [new Car(car, World)];
            Car.StandAt(place.Start);
        }
        else
        {
            Track track = place as Track ?? throw new ArgumentException("A race needs a track.", nameof(place));
            Race = new Race(raceSetup, car, track, rules, World);
            Laps = Race.Player.Laps;
            cars = [.. Race.Racers.Select(racer => racer.Car)];
        }

        controlsOfCars = new CarControls[cars.Length];
    }

    public IDrivingPlace Place { get; }

    /// <summary>The laps of the player and their times, or null in the test area.</summary>
    public LapRun? Laps { get; }

    /// <summary>The race, or null when the player drives alone.</summary>
    public Race? Race { get; }

    public PhysicsWorld World { get; }

    /// <summary>The player's car.</summary>
    public Car Car => cars[0];

    /// <summary>What the player did in the last step, also when the car did not listen, such as in the countdown.</summary>
    public CarControls PlayerControls { get; private set; }

    /// <summary>What the player's car hit in the last step.</summary>
    public HardestHits Hits { get; } = new();

    /// <summary>How often the player's car was put back, whether by the player or because it fell out of the world.</summary>
    public int PutBackCount => Race?.Player.PutBackCount ?? putBackCount;

    /// <summary>What the driver of a car did in the last step. The player's car is the first one, and the others have the order of the racers.</summary>
    public CarControls GetControls(int index)
    {
        return controlsOfCars[index];
    }

    /// <summary>Plays one step of the game.</summary>
    /// <param name="controls">What the player does.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(in CarControls controls, float seconds)
    {
        PlayerControls = controls;
        controlsOfCars[0] = controls;
        Race?.Decide(controls, controlsOfCars, seconds);
        Move(seconds);

        if (Race is null)
        {
            Laps?.Step(Car.PreviousPosition, Car.Body.Position, Car.Forward, seconds);

            if (HasFallenOut(Car))
            {
                PutBack();
            }
        }
        else
        {
            Race.Look(seconds);
            HelpRacers(Race);
        }
    }

    /// <summary>
    /// Puts the player's car back to where it left the road, or to the start when it has not begun a lap. The clock goes on.
    /// </summary>
    public void PutBack()
    {
        if (Race is not null)
        {
            Race.PutBack(Race.Player);
            return;
        }

        Car.StandAt(Place is Track track && Laps?.ReturnDistance is float distance ? track.GetStandingPlace(distance) : Place.Start);
        putBackCount++;
    }

    /// <summary>Puts the car back to the start and forgets the lap. A race cannot start again: make a new one.</summary>
    /// <exception cref="InvalidOperationException">Thrown in a race.</exception>
    public void StartAgain()
    {
        if (Race is not null)
        {
            throw new InvalidOperationException("Create a new drive to start a race again.");
        }

        Car.StandAt(Place.Start);
        Laps?.StartAgain();
    }

    /// <summary>
    /// Goes on where another drive is now, with the values of this one. When the shape of a track has changed, the car goes on at
    /// the closest place on the new road, and the lap begins again. A race then starts over, also when it has other drivers.
    /// </summary>
    public void TakeOver(Drive other)
    {
        bool hasSameShape = Place.HasSameShapeAs(other.Place);

        if (Race is not null)
        {
            if (hasSameShape && other.Race is not null && Race.HasSameRacersAs(other.Race))
            {
                Race.TakeOver(other.Race);
            }
        }
        else if (hasSameShape)
        {
            Car.ContinueFrom(other.Car);
            putBackCount = other.PutBackCount;

            if (Laps is not null && other.Laps is not null)
            {
                Laps.TakeOver(other.Laps);
            }
        }
        else if (Place is Track track && other.Place is Track)
        {
            Car.StandAt(track.GetStandingPlace(track.Line.FindNearest(other.Car.Body.Position).Place.Distance));
        }
    }

    private void Move(float seconds)
    {
        float smallStep = seconds / world.SmallSteps;

        foreach (Car car in cars)
        {
            car.BeginStep();
        }

        Hits.Clear();

        for (int step = 0; step < world.SmallSteps; step++)
        {
            for (int index = 0; index < cars.Length; index++)
            {
                cars[index].Drive(controlsOfCars[index], smallStep);
            }

            World.Step(smallStep);
            Hits.Add(Car.Body.Contacts);
        }
    }

    /// <summary>Puts back every car that fell out of the world, and those whose computer driver cannot get on.</summary>
    private void HelpRacers(Race race)
    {
        for (int index = 0; index < race.Racers.Count; index++)
        {
            Racer racer = race.Racers[index];

            if (HasFallenOut(racer.Car) || (racer.IsDrivenByComputer && racer.Driver.HasGivenUp))
            {
                race.PutBack(racer);
            }
        }
    }

    private bool HasFallenOut(Car car)
    {
        return car.Body.Position.Y < Place.LowestHeight - world.FallDepth;
    }
}

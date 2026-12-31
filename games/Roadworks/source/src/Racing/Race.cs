// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Cars;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Driving;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Tracks;
using Shvlchck.Physics;

namespace Shvlchck.Games.Roadworks.Racing;

/// <summary>What makes a drive a race.</summary>
/// <param name="Rules">The rules of the race.</param>
/// <param name="Drivers">The computer drivers.</param>
/// <param name="Colors">The color of the player's car and then of each driver's.</param>
/// <param name="Random">Where the small differences between two races come from. The same seed gives the same race.</param>
internal sealed record RaceSetup(RaceFile Rules, DriversFile Drivers, IReadOnlyList<Color> Colors, RandomNumbers Random);

/// <summary>A race of the player against the computer drivers: the countdown, the places and the finish.</summary>
internal sealed class Race
{
    private readonly RaceFile rules;
    private readonly Track track;
    private readonly Racer[] racers;

    /// <summary>The racers from the first place to the last.</summary>
    private readonly Racer[] order;

    /// <param name="setup">The rules and the drivers.</param>
    /// <param name="car">The car. All racers have the same one.</param>
    /// <param name="track">The track.</param>
    /// <param name="lapRules">The rules for laps.</param>
    /// <param name="world">The physics world that the cars are put into.</param>
    public Race(RaceSetup setup, CarSettings car, Track track, RulesFile lapRules, PhysicsWorld world)
    {
        rules = setup.Rules;
        this.track = track;
        DriversFile file = setup.Drivers;
        int count = file.Drivers.Count + 1;

        // After the finish, the player's car goes on with the abilities of the first driver.
        DriverSettings chauffeur = file.Drivers[0] with { StartDelay = 0f };
        racers =
        [
            new Racer(rules.PlayerName, setup.Colors[0], isPlayer: true, new Car(car, world), CreateDriver(chauffeur), track, lapRules),
            .. file.Drivers.Select((driver, index) => new Racer(
                driver.Name, setup.Colors[index + 1], isPlayer: false, new Car(car, world), CreateDriver(driver), track, lapRules)),
        ];
        order = [.. racers.Skip(1)];
        order = [.. order[..(rules.PlayerStartPlace - 1)], racers[0], .. order[(rules.PlayerStartPlace - 1)..]];
        SecondsUntilStart = rules.CountdownSeconds;

        for (int index = 0; index < order.Length; index++)
        {
            order[index].PutAt(GetStartPlace(index));
        }

        ComputerDriver CreateDriver(DriverSettings driver)
        {
            return new ComputerDriver(driver, file, track, count, setup.Random);
        }
    }

    /// <summary>All racers. The first one is the player.</summary>
    public IReadOnlyList<Racer> Racers => racers;

    public Racer Player => racers[0];

    /// <summary>The racers from the first place to the last.</summary>
    public IReadOnlyList<Racer> Order => order;

    public int LapCount => rules.Laps;

    /// <summary>How long the countdown still takes. Below 0, it says how long ago the start was.</summary>
    public float SecondsUntilStart { get; private set; }

    public bool HasStarted => SecondsUntilStart <= 0f;

    /// <summary>Gives the place of a racer, from 1 for the first.</summary>
    public int GetPlaceOf(Racer racer)
    {
        return Array.IndexOf(order, racer) + 1;
    }

    /// <summary>Asks all drivers what they do in the next step, before any car moves.</summary>
    /// <param name="playerControls">What the player does.</param>
    /// <param name="controls">Gets what each racer does, in the order of <see cref="Racers"/>.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Decide(in CarControls playerControls, Span<CarControls> controls, float seconds)
    {
        for (int index = 0; index < racers.Length; index++)
        {
            Racer racer = racers[index];

            if (!HasStarted)
            {
                // The front wheels already turn, so that the player notices that the keys work.
                controls[index] = racer.IsPlayer ? new CarControls(0f, 0f, playerControls.Steering) : default;
            }
            else
            {
                controls[index] = racer.IsDrivenByComputer ? racer.Driver.Decide(racer, this, seconds) : playerControls;
            }
        }
    }

    /// <summary>Looks at where the cars went in this step, and finds the places and who is at the finish.</summary>
    public void Look(float seconds)
    {
        if (HasStarted)
        {
            foreach (Racer racer in racers)
            {
                racer.Look(rules.Laps, seconds);
            }

            SortByPlace();
        }

        SecondsUntilStart -= seconds;
    }

    /// <summary>
    /// Puts a car back on the road where it left it, or at its place at the start when it has not begun a lap. When another car is
    /// there, it goes farther back.
    /// </summary>
    public void PutBack(Racer racer)
    {
        float distance = racer.Laps.ReturnDistance ?? track.StartDistance;

        for (int tries = 0; tries < racers.Length * 2 && !IsFree(distance, racer); tries++)
        {
            distance -= rules.PutBackGap;
        }

        racer.PutAt(track.GetStandingPlace(distance));
        racer.CountPutBack();
    }

    /// <summary>Whether another race has the same racers, so that this one can go on where the other one is.</summary>
    public bool HasSameRacersAs(Race other)
    {
        return racers.Select(racer => racer.Name).SequenceEqual(other.racers.Select(racer => racer.Name));
    }

    /// <summary>Goes on where another race with the same racers is now.</summary>
    public void TakeOver(Race other)
    {
        SecondsUntilStart = other.SecondsUntilStart;

        for (int index = 0; index < racers.Length; index++)
        {
            racers[index].TakeOver(other.racers[index]);
            order[index] = racers[Array.IndexOf(other.racers, other.order[index])];
        }
    }

    private StandingPlace GetStartPlace(int index)
    {
        float side = index % 2 == 0 ? -rules.StartSide : rules.StartSide;
        return track.GetStandingPlace(track.StartDistance - (index * rules.StartGap), side);
    }

    private bool IsFree(float distance, Racer racer)
    {
        Vector3 place = track.Line.GetPlace(distance).Middle;
        return racers.All(other => other == racer || Directions.GetLength(other.Car.Body.Position - place) >= rules.PutBackGap);
    }

    /// <summary>
    /// Moves each racer forward past those that are behind it. In most steps nothing changes, and cars that are exactly beside each
    /// other keep their places.
    /// </summary>
    private void SortByPlace()
    {
        for (int index = 1; index < order.Length; index++)
        {
            for (int place = index; place > 0 && IsAhead(order[place], order[place - 1]); place--)
            {
                (order[place], order[place - 1]) = (order[place - 1], order[place]);
            }
        }
    }

    private static bool IsAhead(Racer first, Racer second)
    {
        if (first.HasFinished || second.HasFinished)
        {
            return (first.FinishSeconds ?? double.PositiveInfinity) < (second.FinishSeconds ?? double.PositiveInfinity);
        }

        return first.Laps.Progress > second.Laps.Progress;
    }
}

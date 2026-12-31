// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Cars;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Driving;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Tracks;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Racing;

/// <summary>
/// Drives a car around a track with the pedals and the steering wheel, and with nothing else. It sees where the road goes and where
/// the other cars are.
/// </summary>
internal sealed class ComputerDriver
{
    /// <summary>How much farther a car must get, in meters, so that it counts as getting ahead.</summary>
    private const float LeastProgress = 2f;

    /// <summary>A car that is slower than this, in meters per second, stands at an obstacle.</summary>
    private const float StandingSpeed = 1f;

    /// <summary>How fast it drives while it points away from the road, or waits behind a car that stands still.</summary>
    private const float TurningSpeed = 9f;
    private const float CreepingSpeed = 2.5f;

    /// <summary>The place to steer toward is clearly ahead when this share of the way to it is forward.</summary>
    private const float ClearlyAhead = 0.5f;

    /// <summary>How the pedals follow the wanted speed. The driver takes the foot off before it brakes.</summary>
    private const float CoastingRange = 0.7f;
    private const float FullThrottleRange = 1.5f;
    private const float FullBrakeRange = 4f;

    private readonly DriverSettings settings;
    private readonly DriverHabits habits;
    private readonly CatchUpSettings catchUp;
    private readonly Track track;
    private readonly RandomNumbers random;
    private readonly SpeedPlan plan;
    private readonly SeenCar[] seenCars;
    private int lapOfForm = -1;
    private float form = 1f;
    private float chosenSide;
    private float secondsUntilStart;
    private float secondsStanding;
    private float secondsBackward;
    private float secondsWithoutProgress;
    private float bestProgress;

    /// <param name="settings">How good it is.</param>
    /// <param name="file">What all drivers have in common.</param>
    /// <param name="track">The track.</param>
    /// <param name="racers">How many cars there are.</param>
    /// <param name="random">Where the small differences between two races come from.</param>
    public ComputerDriver(DriverSettings settings, DriversFile file, Track track, int racers, RandomNumbers random)
    {
        this.settings = settings;
        habits = file.Habits;
        catchUp = file.CatchUp;
        this.track = track;
        this.random = random;
        plan = new SpeedPlan(track, settings);
        seenCars = new SeenCar[racers];
        secondsUntilStart = settings.StartDelay;
        BeginAgain(0f);
    }

    /// <summary>Whether it cannot get on by itself, and the car has to be put back.</summary>
    public bool HasGivenUp => secondsWithoutProgress > habits.GiveUpSeconds;

    /// <summary>Forgets what happened, because the car was put somewhere else.</summary>
    /// <param name="side">How far the car is to the right of the middle of the road.</param>
    public void BeginAgain(float side)
    {
        chosenSide = side;
        secondsStanding = 0f;
        secondsBackward = 0f;
        secondsWithoutProgress = 0f;
        bestProgress = float.NegativeInfinity;
    }

    /// <summary>Goes on in the middle of a race for another driver, without waiting for the start again.</summary>
    /// <param name="other">Who drove the car until now.</param>
    /// <param name="side">How far the car is to the right of the middle of the road.</param>
    public void TakeOver(ComputerDriver other, float side)
    {
        BeginAgain(side);
        secondsUntilStart = MathF.Min(secondsUntilStart, other.secondsUntilStart);
    }

    /// <summary>Looks around and says what to do in the next step. Call it once in each step of the race.</summary>
    /// <param name="own">The car that it drives.</param>
    /// <param name="race">The race with all cars.</param>
    /// <param name="seconds">How long the step is.</param>
    public CarControls Decide(Racer own, Race race, float seconds)
    {
        if (secondsUntilStart > 0f)
        {
            secondsUntilStart -= seconds;
            return default;
        }

        ChangeFormInEachLap(own);
        WatchProgress(own, seconds);
        float speed = own.Car.ForwardSpeed;
        float roadSpeed = plan.GetSpeedAt(own.Road.Place.Distance) * form * GetHurry(own, race);
        ReadOnlySpan<SeenCar> others = LookAround(own, race.Racers);
        ChooseSide(own.Road, roadSpeed, others, seconds);
        float steering = GetSteering(own, speed, out bool isAhead);

        if (secondsBackward > 0f)
        {
            secondsBackward -= seconds;
            return new CarControls(0f, 1f, -steering);
        }

        float wantedSpeed = MathF.Min(isAhead ? roadSpeed : TurningSpeed, GetFollowingSpeed(own.Road, others));
        WatchStanding(speed, seconds);
        return UsePedals(wantedSpeed - speed) with { Steering = steering };
    }

    /// <summary>A driver is a little better or worse in each lap.</summary>
    private void ChangeFormInEachLap(Racer own)
    {
        if (own.Laps.LapNumber != lapOfForm)
        {
            lapOfForm = own.Laps.LapNumber;
            form = random.NextFloat(1f - settings.Variation, 1f + settings.Variation);
        }
    }

    /// <summary>
    /// Progress counts only on the road and without a missed checkpoint. So this notices every kind of trouble: a car on its roof,
    /// one behind a wall, and one that took a wrong way.
    /// </summary>
    private void WatchProgress(Racer own, float seconds)
    {
        float progress = own.Laps.Progress;
        secondsWithoutProgress += seconds;

        if (progress > bestProgress + LeastProgress)
        {
            bestProgress = progress;
            secondsWithoutProgress = 0f;
        }
    }

    private void WatchStanding(float speed, float seconds)
    {
        secondsStanding = MathF.Abs(speed) < StandingSpeed ? secondsStanding + seconds : 0f;

        if (secondsStanding > habits.StuckSeconds)
        {
            secondsStanding = 0f;
            secondsBackward = habits.BackSeconds;
        }
    }

    /// <summary>How much faster or slower than its plan it drives because of the finish or the player.</summary>
    private float GetHurry(Racer own, Race race)
    {
        if (own.HasFinished)
        {
            return habits.SpeedAfterFinish;
        }

        if (!catchUp.IsOn || own.IsPlayer)
        {
            return 1f;
        }

        float ahead = own.Laps.Progress - race.Player.Laps.Progress;
        float share = Math.Clamp(ahead / catchUp.FullDistance, -1f, 1f);
        return share > 0f ? 1f - (share * catchUp.Slower) : 1f - (share * catchUp.Faster);
    }

    private ReadOnlySpan<SeenCar> LookAround(Racer own, IReadOnlyList<Racer> racers)
    {
        int count = 0;
        float half = track.Line.Length / 2f;

        for (int index = 0; index < racers.Count; index++)
        {
            Racer other = racers[index];

            if (other != own)
            {
                RoadPosition road = other.Road;
                float ahead = track.Line.GetWayAhead(own.Road.Place.Distance, road.Place.Distance);
                float speed = Directions.GetShare(other.Car.Body.Velocity, road.Place.Forward);
                seenCars[count] = new SeenCar(ahead > half ? ahead - track.Line.Length : ahead, road.ToRight, speed);
                count++;
            }
        }

        return seenCars.AsSpan(0, count);
    }

    private void ChooseSide(in RoadPosition road, float roadSpeed, ReadOnlySpan<SeenCar> others, float seconds)
    {
        float most = MathF.Max(road.Place.HalfWidth - habits.RoadMargin, 0f);
        float ownSide = Math.Clamp(settings.Side, -most, most);
        DrivingSituation situation = new(road.ToRight, chosenSide, ownSide, roadSpeed, most);
        float wanted = SideChoice.Choose(situation, others, habits);
        float mostChange = habits.SideSpeed * seconds;
        chosenSide += Math.Clamp(wanted - chosenSide, -mostChange, mostChange);
    }

    /// <summary>Behind a car that it cannot pass, it drives as fast as that one, and a little faster while there is room.</summary>
    private float GetFollowingSpeed(in RoadPosition road, ReadOnlySpan<SeenCar> others)
    {
        float lowest = float.PositiveInfinity;

        foreach (SeenCar other in others)
        {
            if (other.Ahead > 0f && MathF.Abs(other.Side - road.ToRight) < habits.SideGap)
            {
                lowest = MathF.Min(lowest, MathF.Max(other.Speed, 0f) + other.Ahead - habits.FollowGap);
            }
        }

        return MathF.Max(lowest, CreepingSpeed);
    }

    /// <summary>Steers toward a place on the road ahead, on the side that it chose.</summary>
    private float GetSteering(Racer own, float speed, out bool isAhead)
    {
        float distance = habits.LookAhead + (habits.LookAheadSeconds * MathF.Max(speed, 0f));
        RoadPlace place = track.Line.GetPlace(own.Road.Place.Distance + distance);
        Vector3 way = place.Middle + (place.ToRight * chosenSide) - own.Car.Body.Position;
        Vector3 direction = Directions.Normalize(way with { Y = 0f }) ?? place.Forward;
        Vector3 forward = Directions.Normalize(own.Car.Forward with { Y = 0f }) ?? place.Forward;
        float toRight = Directions.GetShare(direction, new Vector3(-forward.Z, 0f, forward.X));
        float ahead = Directions.GetShare(direction, forward);
        isAhead = ahead > ClearlyAhead;

        // A place behind the car needs a whole turn, even when it is hardly to the side.
        return ahead > 0f ? Math.Clamp(toRight * habits.SteeringStrength, -1f, 1f) : MathF.CopySign(1f, toRight);
    }

    private static CarControls UsePedals(float missingSpeed)
    {
        return missingSpeed > 0f
            ? new CarControls(MathF.Min(missingSpeed / FullThrottleRange, 1f), 0f, 0f)
            : new CarControls(0f, Math.Clamp((-missingSpeed - CoastingRange) / FullBrakeRange, 0f, 1f), 0f);
    }
}

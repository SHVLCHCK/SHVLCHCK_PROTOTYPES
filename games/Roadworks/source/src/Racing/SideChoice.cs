// 261227_code
// 261227_documentation
namespace Shvlchck.Games.Roadworks.Racing;

/// <summary>Another car, as a driver sees it.</summary>
/// <param name="Ahead">How far it is ahead along the road, from middle to middle. Below 0, it is behind.</param>
/// <param name="Side">How far it is to the right of the middle of the road.</param>
/// <param name="Speed">How fast it goes along the road.</param>
internal readonly record struct SeenCar(float Ahead, float Side, float Speed);

/// <summary>Where on the road a driver is and wants to go.</summary>
/// <param name="Side">How far the car is to the right of the middle of the road.</param>
/// <param name="ChosenSide">Where the driver wanted to be until now.</param>
/// <param name="OwnSide">Where the driver likes to be when nobody is in the way.</param>
/// <param name="WantedSpeed">How fast the driver would go on a free road.</param>
/// <param name="MostSide">How far to each side the driver may go.</param>
internal readonly record struct DrivingSituation(float Side, float ChosenSide, float OwnSide, float WantedSpeed, float MostSide);

/// <summary>
/// Chooses where on the road to drive, so that a driver goes around slower cars. It compares a few places from the left to the right
/// and takes the one with the fewest disadvantages.
/// </summary>
internal static class SideChoice
{
    /// <summary>How many places from the left to the right it compares.</summary>
    private const int Places = 13;

    /// <summary>Two cars whose middles are closer than this along the road are beside each other, in meters.</summary>
    private const float BesideLength = 4.5f;

    /// <summary>A car that is slower by less than this, in meters per second, is no obstacle.</summary>
    private const float LeastSpeedDifference = 0.5f;

    /// <summary>What a disadvantage counts, compared with one meter away from the driver's own side.</summary>
    private const float ChangeCost = 0.6f;
    private const float BesideCost = 40f;
    private const float InTheWayCost = 5f;
    private const float CloseCost = 15f;

    /// <summary>Gives the best place as meters to the right of the middle of the road.</summary>
    public static float Choose(in DrivingSituation situation, ReadOnlySpan<SeenCar> others, DriverHabits habits)
    {
        float best = situation.ChosenSide;
        float lowestCost = float.PositiveInfinity;

        for (int number = 0; number < Places; number++)
        {
            float side = situation.MostSide * (((2f * number) / (Places - 1)) - 1f);
            float cost = MathF.Abs(side - situation.OwnSide) + (MathF.Abs(side - situation.ChosenSide) * ChangeCost);

            foreach (SeenCar other in others)
            {
                cost += GetCostOf(other, side, situation, habits);
            }

            if (cost < lowestCost)
            {
                (best, lowestCost) = (side, cost);
            }
        }

        return best;
    }

    private static float GetCostOf(in SeenCar other, float side, in DrivingSituation situation, DriverHabits habits)
    {
        float room = MathF.Abs(side - other.Side);

        if (MathF.Abs(other.Ahead) < BesideLength)
        {
            // Nobody may drive through a car to get to the other side of it.
            bool isBehindIt = (side - other.Side) * (situation.Side - other.Side) < 0f;
            return isBehindIt ? 2f * BesideCost : BesideCost * MathF.Max(1f - (room / habits.SideGap), 0f);
        }

        float faster = situation.WantedSpeed - other.Speed;

        if (other.Ahead < 0f || room >= habits.SideGap || faster < LeastSpeedDifference)
        {
            return 0f;
        }

        float secondsUntilThere = (other.Ahead - BesideLength) / faster;
        return secondsUntilThere < habits.AvoidSeconds
            ? InTheWayCost + (CloseCost * (1f - (secondsUntilThere / habits.AvoidSeconds)))
            : 0f;
    }
}

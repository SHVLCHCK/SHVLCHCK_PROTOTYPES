// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>
/// How many steps it is from every tile to a tile, around walls and water, as if nobody stood in the way. It works out each answer
/// once and remembers it, because the computer asks for the same ones thousands of times.
/// </summary>
/// <param name="ground">The battle whose ground counts.</param>
internal sealed class WayTable(Battle ground)
{
    /// <summary>The number of steps to a tile that no way leads to.</summary>
    public const int NoWay = 9999;

    private readonly GridWays ways = new(ground.Setup.Map.Columns, ground.Setup.Map.Rows);
    private readonly Dictionary<(GridPlace Goal, int Size), int[]> stepsByGoal = [];

    /// <summary>Counts the steps for somebody of a size.</summary>
    public int GetSteps(GridPlace from, GridPlace goal, int size)
    {
        BattleMap map = ground.Setup.Map;

        // Somebody large does not fit everywhere at the edge of the map.
        GridPlace place = new(Math.Min(goal.Column, map.Columns - size), Math.Min(goal.Row, map.Rows - size));

        if (!stepsByGoal.TryGetValue((place, size), out int[]? steps))
        {
            steps = FindSteps(place, size);
            stepsByGoal.Add((place, size), steps);
        }

        return steps[map.GetIndex(from)];
    }

    private int[] FindSteps(GridPlace goal, int size)
    {
        BattleMap map = ground.Setup.Map;
        int[] steps = new int[map.Columns * map.Rows];
        Array.Fill(steps, NoWay);
        ways.Find(new EmptyGround(ground), new GridArea(goal, size), NoWay);

        foreach (GridPlace place in ways.Reached)
        {
            steps[map.GetIndex(place)] = ways.GetSteps(place);
        }

        return steps;
    }
}

/// <summary>The ground of a battle with nobody on it.</summary>
internal readonly struct EmptyGround(Battle battle) : IGridGround
{
    public int GetSteps(GridPlace tile)
    {
        int steps = battle.Setup.Map.GetGround(tile).Steps;

        // A ditch ends a way, so going through it takes about as long as climbing over a heap.
        return steps >= 0 && battle.GetEarth(tile) != Earth.Level ? Math.Max(steps, battle.Setup.Numbers.HeapSteps) : steps;
    }

    public bool EndsWay(GridPlace tile)
    {
        return false;
    }
}

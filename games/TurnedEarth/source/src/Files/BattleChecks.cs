// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>
/// Finds what makes a battle with a goal impossible to win: somebody whom no way leads to, a hole that cannot be filled, and a badger
/// that has no ground to announce anything on.
/// </summary>
internal static class BattleChecks
{
    /// <summary>Lists the mistakes of a battle. A battle without a goal is a test map and has none of them.</summary>
    /// <param name="setup">The battle, which has no other mistakes.</param>
    /// <param name="file">What it was read from, for the lines of its mound.</param>
    /// <param name="level">The level of the computer.</param>
    public static IEnumerable<string> FindMistakes(BattleSetup setup, BattleFile file, ComputerLevel level)
    {
        if (setup.Goal is not BattleGoal goal)
        {
            return [];
        }

        return
        [
            .. FindMistakesInWays(setup, goal, level),
            .. FindMistakesInHoles(setup, goal),
            .. FindMistakesOfBadger(setup),
            .. FindMistakesOfMound(setup, file),
        ];
    }

    /// <summary>A way goes around walls, water and grain, and can climb a heap, so only closed ground counts.</summary>
    private static IEnumerable<string> FindMistakesInWays(BattleSetup setup, BattleGoal goal, ComputerLevel level)
    {
        int first = Enumerable.Range(0, setup.Pieces.Count).FirstOrDefault(piece => setup.Pieces[piece].Side == Side.Villagers, Battle.Nobody);
        Battle ground = new(setup);
        GridWays ways = new(setup.Map.Columns, setup.Map.Rows);
        ways.Find(new EmptyGround(ground), setup.Pieces[first].Start, WayTable.NoWay);

        foreach (BattlePiece piece in setup.Pieces.Where(piece => !ways.IsReached(piece.Start)))
        {
            yield return $"On {level.ToString().ToLowerInvariant()}, no way leads from {setup.Pieces[first].Name} to {piece.Name}.";
        }

        foreach (GridPlace grain in goal.Grain.Where(grain => !IsBesideAnyReached(setup.Map, ways, grain)))
        {
            yield return $"No way leads to the grain on {DescribeTile(setup.Map, grain)}.";
        }
    }

    private static bool IsBesideAnyReached(BattleMap map, GridWays ways, GridPlace tile)
    {
        GridArea area = new(tile, Size: 1);
        return Enumerable.Range(0, area.BesideCount).Select(area.GetBeside).Any(beside => map.Contains(beside) && ways.IsReached(beside));
    }

    /// <summary>A hole is filled from a tile beside it, with earth from another tile beside that one.</summary>
    private static IEnumerable<string> FindMistakesInHoles(BattleSetup setup, BattleGoal goal)
    {
        if (goal.Kind != GoalKind.KeepTheGrain)
        {
            yield break;
        }

        foreach (GridPlace hole in setup.Holes.Where(hole => !CanBeFilled(setup.Map, setup.Holes, hole)))
        {
            yield return $"The hole on {DescribeTile(setup.Map, hole)} cannot be filled: nobody can stand beside it and dig up another tile.";
        }
    }

    private static bool CanBeFilled(BattleMap map, IReadOnlyList<GridPlace> holes, GridPlace hole)
    {
        GridArea area = new(hole, Size: 1);

        for (int index = 0; index < area.BesideCount; index++)
        {
            GridPlace standing = area.GetBeside(index);

            if (map.IsClosed(standing) || holes.Contains(standing))
            {
                continue;
            }

            GridArea around = new(standing, Size: 1);

            for (int other = 0; other < around.BesideCount; other++)
            {
                GridPlace dug = around.GetBeside(other);

                if (dug != hole && !map.IsClosed(dug) && map.GetGround(dug).IsSoft && !holes.Contains(dug))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>The badger announces only what a ditch can stop, so it needs ground where it can burst up, and may charge.</summary>
    private static IEnumerable<string> FindMistakesOfBadger(BattleSetup setup)
    {
        if (setup.Badger == Battle.Nobody)
        {
            yield break;
        }

        Battle battle = new(setup with { HasHiddenAreas = false });
        List<BattleCommand> commands = [];
        Badgers.AddAnnouncements(battle, commands);

        if (commands.Count == 0)
        {
            yield return "The badger has no ground that can be dug on which it could charge or burst up, so it would stand still.";
        }
    }

    private static IEnumerable<string> FindMistakesOfMound(BattleSetup setup, BattleFile file)
    {
        if (file.MoundLeaves is MoundEntry mound
            && (Math.Max(mound.FromLine, mound.ToLine) > setup.Map.Rows || Math.Max(mound.FromCharacter, mound.ToCharacter) > setup.Map.Columns))
        {
            yield return "'moundLeaves' is outside the map.";
        }
    }

    private static string DescribeTile(BattleMap map, GridPlace tile)
    {
        return $"line {map.Rows - tile.Row}, character {tile.Column + 1} of 'rows'";
    }
}

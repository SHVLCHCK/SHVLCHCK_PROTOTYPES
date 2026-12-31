// 261226_code
// 261226_documentation
using System.Numerics;
using System.Text;
using Shvlchck.Core;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>Describes a fight in words and numbers, for tests and for an assistant that cannot see the picture.</summary>
internal static class FightReport
{
    /// <summary>How far the drawing of the surroundings goes from her tile. It is about as much as the picture shows.</summary>
    private const int ColumnsToEachSide = 10;
    private const int RowsUpAndDown = 6;

    /// <summary>Adds everything about a fight but where the hero is and how she moves.</summary>
    public static void Add(GameState state, AreaRun run)
    {
        Hero hero = run.Hero;
        state.Add("action", hero.Action);
        state.Add("hitsLeft", hero.HitsLeft);
        state.Add("mostHits", hero.MostHits);
        state.Add("canBeHurt", hero.CanBeHurt);
        state.Add("safeStepsLeft", hero.SafeStepsLeft);
        state.Add("isDodging", hero.IsDodging);
        state.Add("isBladeHitting", hero.IsBladeHitting);
        state.Add("canRest", run.CanRest);
        state.Add("canTalkTo", run.CanTalkTo?.Mark);
        state.Add("canOpen", run.CanOpen is not null);
        state.Add("canDig", run.CanDig is not null);
        state.Add("beatenCount", run.BeatenCount);
        state.Add("stoodStill", run.StoodStill);
        state.AddList("enemies", run.Enemies.All, (group, enemy) => AddEnemy(group, enemy, run));
        state.AddList("spits", run.Spits.All, (group, spit) =>
        {
            group.Add("place", spit.Place);
            group.Add("direction", spit.Direction);
            group.Add("fromEnemy", spit.Toad);
        });
        AddBadger(state, run);
        state.AddList("clouds", run.Clouds.All, (group, cloud) =>
        {
            group.Add("place", cloud.Place);
            group.Add("canHurt", run.Clouds.GetGrowth(cloud) >= 1f);
            group.Add("timeLeft", run.Clouds.GetTimeLeft(cloud));
        });
        state.AddList("events", run.Events.Current, AddEvent);
        state.AddList("recentEvents", run.Events.Recent, AddEvent);
        state.Add("step", run.Events.StepCount);
        AddSurroundings(state, run);
    }

    /// <summary>Draws the tiles around her with a character for each, from the top to the bottom.</summary>
    public static IReadOnlyList<string> DrawSurroundings(AreaRun run)
    {
        (int middleColumn, int middleRow) = FindTile(run.Hero.Box.Middle);
        List<string> rows = [];

        for (int row = middleRow + RowsUpAndDown; row >= middleRow - RowsUpAndDown; row--)
        {
            StringBuilder drawing = new();

            for (int column = middleColumn - ColumnsToEachSide; column <= middleColumn + ColumnsToEachSide; column++)
            {
                drawing.Append(column == middleColumn && row == middleRow ? '@' : GetSymbol(run, column, row));
            }

            rows.Add(drawing.ToString());
        }

        return rows;
    }

    private static void AddEnemy(GameState state, Enemy enemy, AreaRun run)
    {
        SwingArea swing = run.Hero.SwingArea;
        state.Add("number", enemy.Number);
        state.Add("kind", enemy.Kind);
        state.Add("feet", enemy.Walker.Feet);
        state.Add("distance", Ground.GetLength(enemy.Box.Middle - run.Hero.Box.Middle));
        state.Add("state", enemy.State);
        state.Add("hitsLeft", enemy.HitsLeft);
        state.Add("aim", enemy.Aim);
        state.Add("isInReachOfSwing", swing.FindHit(enemy.Box) is Vector2 place && run.Area.IsSightFree(swing.Middle, place));

        if (enemy.StepsUntilAttack is int steps)
        {
            state.Add("stepsUntilAttack", steps);
        }
    }

    private static void AddBadger(GameState state, AreaRun run)
    {
        if (run.Badger is not Badger badger)
        {
            return;
        }

        GameState group = state.AddGroup("badger");
        group.Add("feet", badger.Feet);
        group.Add("distance", Ground.GetLength(badger.Box.Middle - run.Hero.Box.Middle));
        group.Add("state", badger.State);
        group.Add("stage", badger.StageIndex + 1);
        group.Add("hitsLeftInStage", badger.HitsLeft);
        group.Add("aim", badger.Aim);
        group.Add("canBeHurt", badger.CanBeHurt);
        group.Add("isInReachOfSwing", run.Hero.SwingArea.FindHit(badger.Box) is not null);

        if (badger.StepsUntilAttack is int steps)
        {
            group.Add("stepsUntilAttack", steps);
        }
    }

    private static void AddEvent(GameState state, FightEvent fightEvent)
    {
        state.Add("kind", fightEvent.Kind);
        state.Add("place", fightEvent.Place);

        if (fightEvent.Enemy is int enemy)
        {
            state.Add("enemy", enemy);
        }

        state.Add("step", fightEvent.Step);
    }

    private static void AddSurroundings(GameState state, AreaRun run)
    {
        GameState surroundings = state.AddGroup("surroundings");
        surroundings.Add("legend", "@ her box, r rat, b boar, t toad, B the giant honey badger, m its mound, % stink cloud, * spit, # wall or another high thing, ~ water, o hole, , soft ground, . free, blank outside the area");
        surroundings.AddList("rows", DrawSurroundings(run), (group, row) => group.Add("tiles", row));
    }

    private static char GetSymbol(AreaRun run, int column, int row)
    {
        if (!run.Area.Map.Contains(column, row))
        {
            return ' ';
        }

        if (run.Enemies.All.FirstOrDefault(enemy => enemy.CanBeHit && FindTile(enemy.Box.Middle) == (column, row)) is Enemy found)
        {
            return found.Kind switch
            {
                EnemyKind.Rat => 'r',
                EnemyKind.Boar => 'b',
                _ => 't',
            };
        }

        if (run.Badger is { IsDrivenOff: false } badger && FindTile(badger.Box.Middle) == (column, row))
        {
            return badger.IsUnderground ? 'm' : 'B';
        }

        Vector2 middle = new(column + 0.5f, row + 0.5f);
        return run.Spits.All.Any(spit => FindTile(spit.Place) == (column, row)) ? '*'
            : run.Clouds.All.Any(cloud => Ground.GetLength(cloud.Place - middle) < run.Clouds.Tiles) ? '%'
            : run.Area.IsHigh(column, row) ? '#'
            : run.Area.Map.GetShape(column, row) == TileShape.Solid ? '~'
            : run.Area.IsHole(column, row) ? 'o'
            : run.Area.IsSoftGround(column, row) ? ','
            : '.';
    }

    private static (int Column, int Row) FindTile(Vector2 place)
    {
        return ((int)MathF.Floor(place.X), (int)MathF.Floor(place.Y));
    }
}

// 261226_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>
/// Moves the pictures of everything in an area but the hero. The villagers, the bird and the water are only to look at, so they are here
/// and not in the rules.
/// </summary>
internal sealed class AreaAnimator
{
    /// <summary>The animators by the number of their enemy.</summary>
    private readonly Dictionary<int, EnemyAnimator> enemies;
    private readonly float waterPicturesPerStep;
    private int steps;

    /// <param name="run">The area with its enemies.</param>
    /// <param name="figures">The animations.</param>
    /// <param name="look">When they show which movement.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public AreaAnimator(AreaRun run, FigureFiles figures, LookFile look, int stepsPerSecond)
    {
        enemies = run.Enemies.All.ToDictionary(
            enemy => enemy.Number,
            enemy => new EnemyAnimator(figures.Enemies[enemy.Kind], enemy, look.Enemies.Get(enemy.Kind).SecondsToTurnAround, stepsPerSecond));
        Villagers = [.. run.Area.Map.Marks
            .Where(mark => figures.Villagers.ContainsKey(mark.Name))
            .Select(mark => new VillagerAnimator(
                mark.Name, FindGround(mark, look.Villagers.FeetUp), figures.Villagers[mark.Name], look.Villagers, stepsPerSecond))];
        Honeyguides = [.. run.Area.Map.Marks
            .Where(mark => mark.Name == AreaMark.Honeyguide)
            .Select(mark => new HoneyguideAnimator(FindGround(mark, tilesUp: 0.5f), figures.Honeyguide!, look.Honeyguide, stepsPerSecond))];
        Badger = run.Badger is Badger badger
            ? new BadgerAnimator(figures.Badger!, badger, look.Badger.SecondsToTurnAround, stepsPerSecond)
            : null;
        waterPicturesPerStep = look.WaterPicturesPerSecond / stepsPerSecond;
    }

    public IReadOnlyList<VillagerAnimator> Villagers { get; }

    public IReadOnlyList<HoneyguideAnimator> Honeyguides { get; }

    /// <summary>Gets what moves the giant honey badger, or null when it is not there.</summary>
    public BadgerAnimator? Badger { get; }

    /// <summary>Gets which picture of moving water shows. It counts on, so take what is left after dividing by the number of pictures.</summary>
    public int WaterPicture => (int)(steps * waterPicturesPerStep);

    public EnemyAnimator Get(Enemy enemy)
    {
        return enemies[enemy.Number];
    }

    /// <summary>Follows a step of the run.</summary>
    public void Step(AreaRun run)
    {
        for (int index = 0; index < run.Enemies.All.Count; index++)
        {
            Get(run.Enemies.All[index]).Step(run.Enemies.All[index]);
        }

        if (run.Badger is Badger badger)
        {
            Badger?.Step(badger);
        }

        StepBystanders(run.Hero.Feet);
    }

    /// <summary>Goes on by one step while the enemies stand still. Those who are only to look at go on.</summary>
    /// <param name="hero">Where the hero stands.</param>
    public void StepBystanders(Vector2 hero)
    {
        steps++;

        for (int index = 0; index < Villagers.Count; index++)
        {
            Villagers[index].Step(hero);
        }

        for (int index = 0; index < Honeyguides.Count; index++)
        {
            Honeyguides[index].Step(hero);
        }
    }

    private static Vector2 FindGround(TileMark mark, float tilesUp)
    {
        return mark.BottomCenter + new Vector2(0f, tilesUp);
    }
}

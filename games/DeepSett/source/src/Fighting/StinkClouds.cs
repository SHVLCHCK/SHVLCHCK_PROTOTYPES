// 261226_code
// 261226_documentation
using System.Numerics;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>A cloud that the badger left.</summary>
/// <param name="Place">Its middle on the ground, in tiles.</param>
/// <param name="Steps">How many steps ago it came.</param>
internal readonly record struct StinkCloud(Vector2 Place, int Steps);

/// <summary>All stink clouds. Each one grows, stays for a while and is gone, so no ground is lost for good.</summary>
/// <param name="rules">How large they are, and how long they stay.</param>
/// <param name="times">How many steps make one second.</param>
/// <param name="events">Where to note what happens.</param>
internal sealed class StinkClouds(StinkCloudRules rules, StepTimes times, FightEvents events)
{
    private readonly List<StinkCloud> clouds = new(rules.MostAtOnce);
    private readonly int stepsToGrow = times.CountAtLeastOne(rules.SecondsToGrow);
    private readonly int stepsToStay = times.Count(rules.Seconds);

    /// <summary>Gets all of them, from the oldest to the newest.</summary>
    public IReadOnlyList<StinkCloud> All => clouds;

    /// <summary>Gets how far each of them goes from its middle, in tiles.</summary>
    public float Tiles => rules.Tiles;

    /// <summary>Says how much of a cloud has grown, from 0 to 1. It hurts only at 1.</summary>
    public float GetGrowth(in StinkCloud cloud)
    {
        return MathF.Min(1f, (float)cloud.Steps / stepsToGrow);
    }

    /// <summary>Says how much of its time is left, from 1 to 0.</summary>
    public float GetTimeLeft(in StinkCloud cloud)
    {
        return Math.Clamp(1f - ((float)cloud.Steps / (stepsToGrow + stepsToStay)), 0f, 1f);
    }

    public void Add(Vector2 place)
    {
        if (clouds.Count == rules.MostAtOnce)
        {
            clouds.RemoveAt(0);
        }

        clouds.Add(new StinkCloud(place, Steps: 0));
        events.Add(FightEventKind.CloudLeft, place);
    }

    /// <summary>Lets time go on, and removes those whose time is over.</summary>
    public void Step()
    {
        for (int index = clouds.Count - 1; index >= 0; index--)
        {
            StinkCloud older = clouds[index] with { Steps = clouds[index].Steps + 1 };
            clouds[index] = older;

            if (older.Steps > stepsToGrow + stepsToStay)
            {
                clouds.RemoveAt(index);
            }
        }
    }

    /// <summary>Hurts the hero when she stands in a cloud that has grown.</summary>
    /// <returns>Whether one hurt her.</returns>
    public bool TouchHero(Hero hero)
    {
        for (int index = 0; index < clouds.Count; index++)
        {
            Vector2 way = hero.Box.Middle - clouds[index].Place;

            // Rolling through a cloud is no attack that she dodged, so nothing is noted then.
            if (GetGrowth(clouds[index]) >= 1f && hero.CanBeHurt && Ground.GetLength(way) < rules.Tiles)
            {
                return hero.TakeAttack(Ground.GetDirection(way, otherwise: new Vector2(0f, -1f)), rules.KnockBack) == AttackResult.Hurt;
            }
        }

        return false;
    }
}

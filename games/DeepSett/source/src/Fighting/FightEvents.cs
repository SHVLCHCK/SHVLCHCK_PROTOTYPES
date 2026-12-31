// 261226_code
// 261226_documentation
using System.Numerics;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>What can happen in a fight. Pictures, sounds and tests follow these.</summary>
internal enum FightEventKind
{
    /// <summary>The hero began to swing the shovel.</summary>
    SwingStarted,

    /// <summary>The hero began to roll.</summary>
    RollStarted,

    /// <summary>An attack touched the hero while she rolled, and did nothing.</summary>
    AttackDodged,

    /// <summary>An attack hurt the hero, and she goes on.</summary>
    HeroHurt,

    /// <summary>That was the last hit. The hero is beaten.</summary>
    HeroBeaten,

    /// <summary>The area started again after the hero was beaten.</summary>
    StartedAgain,

    /// <summary>The hero rested at a campfire.</summary>
    Rested,

    /// <summary>An enemy noticed the hero.</summary>
    EnemyNoticed,

    /// <summary>An enemy lost the hero and goes home.</summary>
    EnemyGaveUp,

    /// <summary>An enemy warns, and will attack soon.</summary>
    EnemyWarned,

    /// <summary>An enemy attacks now.</summary>
    EnemyAttacked,

    /// <summary>The shovel hit an enemy, which goes on.</summary>
    EnemyHit,

    /// <summary>The shovel beat an enemy.</summary>
    EnemyBeaten,

    /// <summary>An enemy ran into a wall and is dazed.</summary>
    EnemyRanIntoWall,

    /// <summary>The spit of a toad burst on a wall, on the hero or at the end of its way.</summary>
    SpitBurst,

    /// <summary>The shovel swept the spit of a toad away.</summary>
    SpitSweptAway,

    /// <summary>The badger noticed the hero, and the fight begins.</summary>
    BadgerNoticed,

    /// <summary>The badger warns that it will charge, burst up or burst out of a hole.</summary>
    BadgerWarned,

    /// <summary>The badger charges now.</summary>
    BadgerCharged,

    /// <summary>The badger begins to dig in.</summary>
    BadgerDugIn,

    /// <summary>The badger bursts up now.</summary>
    BadgerBurstUp,

    /// <summary>The charge of the badger ended in a hole or in soft ground.</summary>
    BadgerGotStuck,

    /// <summary>A blow did nothing, because the badger was not stuck.</summary>
    BlowBouncedOff,

    /// <summary>The shovel hurt the badger.</summary>
    BadgerHit,

    /// <summary>The next stage of the fight began.</summary>
    BadgerStageBegan,

    /// <summary>That was the last blow. The badger gives up.</summary>
    BadgerDefeated,

    /// <summary>The badger has fled and is gone for good.</summary>
    BadgerDrivenOff,

    /// <summary>The badger left a stink cloud.</summary>
    CloudLeft,
}

/// <summary>Something that happened.</summary>
/// <param name="Kind">What it was.</param>
/// <param name="Place">Where it was, in tiles.</param>
/// <param name="Enemy">The number of the enemy that it is about, or null when it is about none.</param>
/// <param name="Step">In which step of the run, counted from 1.</param>
internal readonly record struct FightEvent(FightEventKind Kind, Vector2 Place, int? Enemy, int Step);

/// <summary>What happened in the last step, and the last few things before it.</summary>
internal sealed class FightEvents
{
    /// <summary>Enough for a report to show how something came about.</summary>
    private const int MostRemembered = 16;

    private readonly List<FightEvent> current = new(MostRemembered);
    private readonly Queue<FightEvent> recent = new(MostRemembered);

    /// <summary>Gets what happened in the last step, in its order.</summary>
    public IReadOnlyList<FightEvent> Current => current;

    /// <summary>Gets the last few things that happened, from the oldest to the newest.</summary>
    public IReadOnlyCollection<FightEvent> Recent => recent;

    /// <summary>Gets how many steps there were.</summary>
    public int StepCount { get; private set; }

    public void BeginStep()
    {
        StepCount++;
        current.Clear();
    }

    public void Add(FightEventKind kind, Vector2 place, int? enemy = null)
    {
        FightEvent fightEvent = new(kind, place, enemy, StepCount);
        current.Add(fightEvent);

        if (recent.Count == MostRemembered)
        {
            recent.Dequeue();
        }

        recent.Enqueue(fightEvent);
    }
}

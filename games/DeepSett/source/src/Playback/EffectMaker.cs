// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Games.DeepSett.Drawing;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Particles;

namespace Shvlchck.Games.DeepSett.Playback;

/// <summary>Decides where dust, earth and sparks fly. It never changes the game.</summary>
/// <param name="file">What flies when.</param>
/// <param name="stepsPerSecond">How many steps make one second.</param>
/// <param name="pixelsPerTile">How many pixels of the art are one tile.</param>
internal sealed class EffectMaker(EffectsFile file, int stepsPerSecond, int pixelsPerTile)
{
    /// <summary>A little farther back than the hero's feet, so that the dust is behind her.</summary>
    private const float Behind = 0.1f;

    private readonly int stepsBetweenTrail = Math.Max(1, (int)MathF.Round(file.SecondsBetweenTrail * stepsPerSecond));
    private readonly float stepSeconds = 1f / stepsPerSecond;
    private readonly BurstMaker bursts = new(file.MostAtOnce, pixelsPerTile);
    private int stepsSinceTrail;

    /// <summary>Gets the squares that fly.</summary>
    public ParticleCloud Cloud => bursts.Cloud;

    /// <summary>Follows a step of the run: moves what flies, and adds what the step needs.</summary>
    public void Step(AreaRun run)
    {
        Move();

        for (int index = 0; index < run.Events.Current.Count; index++)
        {
            FightEvent happened = run.Events.Current[index];

            if (Find(happened.Kind) is Burst burst)
            {
                bursts.Add(burst, InFront(happened.Place));
            }
        }

        stepsSinceTrail++;

        if (run.Badger is { State: BadgerState.Charging } badger && stepsSinceTrail >= stepsBetweenTrail)
        {
            stepsSinceTrail = 0;
            bursts.Add(file.Trail, badger.Feet + new Vector2(0f, Behind));
        }
    }

    /// <summary>Only moves what flies already, while nothing happens in the run.</summary>
    public void Move()
    {
        Cloud.Step(stepSeconds);
    }

    /// <summary>A foot of the hero touches the ground. Only a run raises dust.</summary>
    public void AddFootstep(Hero hero)
    {
        if (hero.Walker.Velocity.Length() >= file.DustFromTilesPerSecond)
        {
            bursts.Add(file.Step, hero.Feet + new Vector2(0f, Behind));
        }
    }

    public void AddDig(Vector2 ground)
    {
        bursts.Add(file.Dig, InFront(ground));
    }

    public void AddThrow(Vector2 ground)
    {
        bursts.Add(file.Throw, InFront(ground));
    }

    public void AddSparkle(Vector2 ground)
    {
        bursts.Add(file.Sparkle, InFront(ground));
    }

    private static Vector2 InFront(Vector2 ground)
    {
        return ground - new Vector2(0f, Behind);
    }

    private Burst? Find(FightEventKind kind)
    {
        return kind switch
        {
            FightEventKind.RollStarted => file.Roll,
            FightEventKind.HeroHurt or FightEventKind.HeroBeaten => file.Hurt,
            FightEventKind.Rested => file.Sparkle,
            FightEventKind.EnemyHit or FightEventKind.BadgerHit or FightEventKind.SpitSweptAway or FightEventKind.BlowBouncedOff => file.Hit,
            FightEventKind.EnemyBeaten => file.EnemyBeaten,
            FightEventKind.EnemyRanIntoWall or FightEventKind.BadgerGotStuck or FightEventKind.BadgerDefeated => file.Crash,
            FightEventKind.BadgerDugIn or FightEventKind.BadgerBurstUp => file.Upheaval,
            _ => null,
        };
    }
}

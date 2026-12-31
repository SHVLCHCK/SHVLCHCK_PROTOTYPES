// 261226_code
// 261226_documentation
using System.Numerics;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>
/// The giant honey badger. Its thick skin stops every blow while it is on its feet. She has to lure its charge into a hole or into soft
/// ground, where it gets stuck and can be hurt. When its last stage is over, it is driven off.
/// </summary>
/// <remarks>
/// The fight can always be won, because nothing that it needs is ever used up: every state but waiting ends by itself, every stage has a
/// charge, a hole is soft ground again after the badger came out of it, and every cloud goes away.<br/>
/// It uses no random numbers, so a player can learn what it does.
/// </remarks>
internal sealed class Badger
{
    /// <summary>How much closer than it wants to wait she may come before it steps back, in tiles. Without it, it would tremble.</summary>
    private const float SlackOfWaiting = 0.75f;

    /// <summary>It ran into the edge of its den when it got less than this part of its way. Along the edge it runs on.</summary>
    private const float LeastShareOfWay = 0.5f;

    private readonly BadgerRules rules;
    private readonly BadgerSurroundings surroundings;

    private int stepOfState;

    /// <summary>How many steps the state takes, or null when something else ends it.</summary>
    private int? stepsOfState;

    private int nextAttack;
    private bool isFleeing;

    /// <summary>Whether the last blow of a stage has landed, and it has to roar before the next one.</summary>
    private bool isNewStage;

    /// <summary>Whether the attack has touched the hero. It does so only once, whether it hurt her or not.</summary>
    private bool hasTouchedHero;

    private float tilesOfCharge;
    private int lastSwingNumber;

    /// <summary>The tile that holds it while it is stuck.</summary>
    private (int Column, int Row)? trap;

    /// <param name="home">The tile where it waits.</param>
    /// <param name="rules">How it fights.</param>
    /// <param name="surroundings">Where it is.</param>
    public Badger((int Column, int Row) home, BadgerRules rules, BadgerSurroundings surroundings)
    {
        this.rules = rules;
        this.surroundings = surroundings;
        Den = BadgerDen.Find(surroundings.Area.Map, home);
        Feet = Den.KeepInside(new Vector2(home.Column + 0.5f, home.Row), rules.Box);
        PreviousFeet = Feet;
        HitsLeft = Stage.Hits;
    }

    /// <summary>Gets the ground on which it fights. It never leaves it.</summary>
    public BadgerDen Den { get; }

    /// <summary>Gets the middle of the lower side of its box, in tiles.</summary>
    public Vector2 Feet { get; private set; }

    /// <summary>Gets where they were before the last step, for smooth drawing.</summary>
    public Vector2 PreviousFeet { get; private set; }

    /// <summary>Gets the ground that it covers.</summary>
    public GroundBox Box => GroundBox.At(Feet, rules.Box);

    public BadgerState State { get; private set; } = BadgerState.Waiting;

    /// <summary>Gets where it looks. During a warning and a charge this is where the charge goes. It is one tile long.</summary>
    public Vector2 Aim { get; private set; } = new(0f, -1f);

    /// <summary>Gets which stage it is, where 0 is the first one.</summary>
    public int StageIndex { get; private set; }

    public int StageCount => rules.Stages.Count;

    /// <summary>Gets how many more blows end the stage.</summary>
    public int HitsLeft { get; private set; }

    /// <summary>Gets how many blows the stage takes in all.</summary>
    public int HitsOfStage => Stage.Hits;

    /// <summary>Gets how much of the state is over, from 0 to 1. It is 0 when nobody can know when it ends.</summary>
    public float Progress => stepsOfState is int steps ? Math.Clamp((float)stepOfState / steps, 0f, 1f) : 0f;

    /// <summary>Gets how many steps are left until it charges or bursts up, or null when it does not warn.</summary>
    public int? StepsUntilAttack =>
        State is BadgerState.ChargeWarning or BadgerState.BurstWarning or BadgerState.BreakingFree ? stepsOfState - stepOfState : null;

    /// <summary>Gets how many steps ago the shovel hurt it, or null when it never did.</summary>
    public int? StepsSinceHit { get; private set; }

    /// <summary>Gets whether only a mound shows.</summary>
    public bool IsUnderground => State is BadgerState.Tunneling or BadgerState.BurstWarning;

    /// <summary>Gets whether the shovel can hurt it.</summary>
    public bool CanBeHurt => State == BadgerState.Stuck;

    /// <summary>Gets whether the fight goes on.</summary>
    public bool IsFighting => State is not (BadgerState.Waiting or BadgerState.DrivenOff) && !isFleeing;

    public bool IsDrivenOff => State == BadgerState.DrivenOff;

    /// <summary>Gets whether it has lost. It is then on its way out, or gone.</summary>
    public bool HasGivenUp => isFleeing;

    /// <summary>Gets how far from its middle it hurts her when it bursts up.</summary>
    public float TilesOfBurst => rules.Burst.Tiles;

    /// <summary>Gets how far beyond its box a charge hurts her.</summary>
    public float TilesOfReach => rules.Charge.TilesOfReach;

    private BadgerStage Stage => rules.Stages[StageIndex];

    private StepTimes Times => surroundings.Times;

    private Hero Hero => surroundings.Hero;

    /// <summary>Lives for one step.</summary>
    public void Step()
    {
        PreviousFeet = Feet;
        stepOfState++;
        StepsSinceHit++;

        switch (State)
        {
            case BadgerState.Waiting:
                NoticeHero();
                break;

            case BadgerState.Roaring:
                LookAtHero();
                ProwlWhenOver();
                break;

            case BadgerState.Prowling:
                Prowl();
                break;

            case BadgerState.ChargeWarning:
                WarnOfCharge();
                break;

            case BadgerState.Charging:
                Charge();
                break;

            case BadgerState.DiggingIn:
                DigIn();
                break;

            case BadgerState.Tunneling:
                Tunnel();
                break;

            case BadgerState.BurstWarning:
            case BadgerState.BreakingFree:
                BurstWhenOver();
                break;

            case BadgerState.Bursting:
                RestAfterBurst();
                break;

            case BadgerState.Resting:
                ProwlWhenOver();
                break;

            case BadgerState.Stuck:
                StayStuck();
                break;

            case BadgerState.Defeated:
                FleeWhenOver();
                break;
        }
    }

    /// <summary>Takes a blow of the shovel. One swing touches it only once, and hurts it only while it is stuck.</summary>
    /// <returns>Whether the blow hurt it.</returns>
    public bool TakeBlow(Hero hero)
    {
        if (!IsFighting || IsUnderground || hero.SwingNumber == lastSwingNumber || hero.SwingArea.FindHit(Box) is not Vector2 place)
        {
            return false;
        }

        lastSwingNumber = hero.SwingNumber;

        if (!CanBeHurt)
        {
            Note(FightEventKind.BlowBouncedOff, place);
            return false;
        }

        HitsLeft--;
        StepsSinceHit = 0;
        Note(FightEventKind.BadgerHit, place);

        if (HitsLeft <= 0)
        {
            EndStage();
        }

        return true;
    }

    /// <summary>Hurts the hero when its attack touches her.</summary>
    /// <returns>Whether it hurt her.</returns>
    public bool TouchHero()
    {
        if (hasTouchedHero || !IsTouchingHero())
        {
            return false;
        }

        hasTouchedHero = true;
        Vector2 away = Ground.GetDirection(GetWayToHero(), otherwise: Aim);
        return State == BadgerState.Charging
            ? Hero.TakeAttack(Ground.GetDirection(Aim + away, otherwise: Aim), rules.Charge.KnockBack) == AttackResult.Hurt
            : Hero.TakeAttack(away, rules.Burst.KnockBack) == AttackResult.Hurt;
    }

    private bool IsTouchingHero()
    {
        return State switch
        {
            BadgerState.Charging => Box.Grow(rules.Charge.TilesOfReach).Overlaps(Hero.Box),
            BadgerState.Bursting => Ground.GetLength(Hero.Box.FindNearest(Box.Middle) - Box.Middle) < rules.Burst.Tiles,
            _ => false,
        };
    }

    private void Change(BadgerState state, int? steps = null)
    {
        State = state;
        stepOfState = 0;
        stepsOfState = steps;
    }

    private bool IsOver()
    {
        return stepOfState >= stepsOfState;
    }

    private void Note(FightEventKind kind, Vector2? place = null)
    {
        surroundings.Events.Add(kind, place ?? Box.Middle);
    }

    private Vector2 GetWayToHero()
    {
        return Hero.Box.Middle - Box.Middle;
    }

    private void LookAtHero()
    {
        Aim = Ground.GetDirection(GetWayToHero(), otherwise: Aim);
    }

    /// <summary>Goes in a straight line, but not out of the den.</summary>
    /// <returns>How far it got in the direction, in tiles.</returns>
    private float Go(Vector2 direction, float tiles)
    {
        Vector2 before = Feet;
        Feet = Den.KeepInside(Feet + (direction * tiles), rules.Box);
        return Ground.GetPart(Feet - before, direction);
    }

    private void NoticeHero()
    {
        if (Hero.Action != HeroAction.Beaten && Ground.GetLength(GetWayToHero()) <= rules.NoticesWithinTiles)
        {
            LookAtHero();
            Note(FightEventKind.BadgerNoticed);
            Roar();
        }
    }

    private void Roar()
    {
        Change(BadgerState.Roaring, Times.CountAtLeastOne(rules.SecondsOfRoar));
    }

    private void ProwlWhenOver()
    {
        if (IsOver())
        {
            Change(BadgerState.Prowling, Times.CountAtLeastOne(Stage.SecondsBetweenAttacks));
        }
    }

    /// <summary>Walks to the distance from which it likes to attack. When the time is over it attacks from wherever it is.</summary>
    private void Prowl()
    {
        float tilesInOneStep = Stage.TilesPerSecondOfWalk / Times.StepsPerSecond;
        float distance = Ground.GetLength(GetWayToHero());
        LookAtHero();

        if (distance > rules.WaitsAtTiles)
        {
            Go(Aim, tilesInOneStep);
        }
        else if (distance < rules.WaitsAtTiles - SlackOfWaiting)
        {
            Go(-Aim, tilesInOneStep);
        }

        if (IsOver() && Hero.Action != HeroAction.Beaten)
        {
            BeginAttack(Stage.Attacks[nextAttack]);
            nextAttack = (nextAttack + 1) % Stage.Attacks.Count;
        }
    }

    private void BeginAttack(BadgerAttack attack)
    {
        hasTouchedHero = false;

        if (attack == BadgerAttack.Charge)
        {
            Change(BadgerState.ChargeWarning, Times.CountAtLeastOne(Stage.SecondsOfChargeWarning));
            Note(FightEventKind.BadgerWarned);
        }
        else
        {
            BeginToDigIn();
        }
    }

    private void WarnOfCharge()
    {
        if (StepsUntilAttack >= Times.Count(rules.Charge.SecondsWithoutAiming))
        {
            LookAtHero();
        }

        if (IsOver())
        {
            tilesOfCharge = 0f;
            Change(BadgerState.Charging);
            Note(FightEventKind.BadgerCharged);
        }
    }

    private void Charge()
    {
        float tilesInOneStep = Stage.TilesPerSecondOfCharge / Times.StepsPerSecond;
        float gone = Go(Aim, tilesInOneStep);
        tilesOfCharge += gone;

        if (tilesOfCharge >= rules.Stuck.TilesBefore && FindTrap() is { } found)
        {
            trap = found;
            bool isHole = surroundings.Area.IsHole(found.Column, found.Row);
            Change(BadgerState.Stuck, Times.CountAtLeastOne(isHole ? Stage.SecondsStuckInHole : rules.Stuck.SecondsInSoftGround));
            Note(FightEventKind.BadgerGotStuck);
        }
        else if (tilesOfCharge >= rules.Charge.Tiles || gone < tilesInOneStep * LeastShareOfWay)
        {
            Change(BadgerState.Resting, Times.CountAtLeastOne(rules.Charge.SecondsAfter));
        }
    }

    /// <summary>
    /// Finds what stops the charge here: the nearest hole, or the soft ground below its middle. Soft ground beside a hole has come loose,
    /// so it slides from there into the hole.
    /// </summary>
    private (int Column, int Row)? FindTrap()
    {
        Vector2 middle = Box.Middle;
        (int column, int row) = ((int)MathF.Floor(middle.X), (int)MathF.Floor(middle.Y));
        bool isOnSoftGround = surroundings.Area.IsSoftGround(column, row);
        int tilesAround = isOnSoftGround ? 1 : (int)MathF.Ceiling(rules.Stuck.HoleCatchesWithinTiles);
        float shortest = isOnSoftGround ? float.PositiveInfinity : rules.Stuck.HoleCatchesWithinTiles;
        (int Column, int Row)? nearest = null;

        for (int holeColumn = column - tilesAround; holeColumn <= column + tilesAround; holeColumn++)
        {
            for (int holeRow = row - tilesAround; holeRow <= row + tilesAround; holeRow++)
            {
                float distance = Ground.GetLength(GetMiddle(holeColumn, holeRow) - middle);

                if (distance < shortest && surroundings.Area.IsHole(holeColumn, holeRow))
                {
                    nearest = (holeColumn, holeRow);
                    shortest = distance;
                }
            }
        }

        return nearest ?? (isOnSoftGround ? (column, row) : null);
    }

    private static Vector2 GetMiddle(int column, int row)
    {
        return new Vector2(column + 0.5f, row + 0.5f);
    }

    private void StayStuck()
    {
        SlideIntoTrap();

        if (IsOver())
        {
            BreakFree();
        }
    }

    /// <summary>Its middle comes to rest on the middle of what holds it.</summary>
    private void SlideIntoTrap()
    {
        if (trap is not { } tile)
        {
            return;
        }

        Vector2 way = GetMiddle(tile.Column, tile.Row) - Box.Middle;
        float tilesInOneStep = Stage.TilesPerSecondOfCharge / Times.StepsPerSecond;
        Go(Ground.GetDirection(way, otherwise: Aim), MathF.Min(Ground.GetLength(way), tilesInOneStep));
    }

    private void BreakFree()
    {
        hasTouchedHero = false;
        Change(BadgerState.BreakingFree, Times.CountAtLeastOne(rules.Stuck.SecondsToBreakFree));
        Note(FightEventKind.BadgerWarned);
    }

    private void EndStage()
    {
        if (StageIndex == rules.Stages.Count - 1)
        {
            isFleeing = true;
            Change(BadgerState.Defeated, Times.CountAtLeastOne(rules.SecondsOfDefeat));
            Note(FightEventKind.BadgerDefeated);
            return;
        }

        StageIndex++;
        HitsLeft = Stage.Hits;
        nextAttack = 0;
        isNewStage = true;
        BreakFree();
    }

    private void BurstWhenOver()
    {
        if (IsOver())
        {
            FillTrap();
            Change(BadgerState.Bursting, Times.CountAtLeastOne(rules.Burst.Seconds));
            Note(FightEventKind.BadgerBurstUp);
        }
    }

    /// <summary>The earth falls back into the hole, so she can dig there again.</summary>
    private void FillTrap()
    {
        if (trap is { } tile)
        {
            surroundings.Area.FillHole(tile.Column, tile.Row);
            trap = null;
        }
    }

    private void RestAfterBurst()
    {
        if (!IsOver())
        {
            return;
        }

        if (isNewStage)
        {
            isNewStage = false;
            Note(FightEventKind.BadgerStageBegan);
            Roar();
        }
        else
        {
            Change(BadgerState.Resting, Times.CountAtLeastOne(rules.Burst.SecondsAfter));
        }
    }

    private void BeginToDigIn()
    {
        Change(BadgerState.DiggingIn, Times.CountAtLeastOne(rules.Tunnel.SecondsToDigIn));
        Note(FightEventKind.BadgerDugIn);
    }

    private void DigIn()
    {
        if (!IsOver())
        {
            return;
        }

        if (Stage.LeavesClouds && !isFleeing)
        {
            surroundings.Clouds.Add(Box.Middle);
        }

        Change(BadgerState.Tunneling);
    }

    private void Tunnel()
    {
        if (isFleeing)
        {
            Flee();
            return;
        }

        Vector2 way = GetWayToHero();
        float distance = Ground.GetLength(way);
        LookAtHero();
        Go(Aim, MathF.Min(distance, Stage.TilesPerSecondOfTunnel / Times.StepsPerSecond));

        bool isNear = distance <= rules.Tunnel.StopsWithinTiles && stepOfState >= Times.Count(rules.Tunnel.LeastSeconds);

        if (isNear || stepOfState >= Times.CountAtLeastOne(rules.Tunnel.MostSeconds))
        {
            Change(BadgerState.BurstWarning, Times.CountAtLeastOne(Stage.SecondsOfBurstWarning));
            Note(FightEventKind.BadgerWarned);
        }
    }

    private void FleeWhenOver()
    {
        if (IsOver())
        {
            FillTrap();
            Aim = new Vector2(0f, 1f);
            BeginToDigIn();
        }
    }

    /// <summary>Goes up to the edge of the den, and is gone.</summary>
    private void Flee()
    {
        if (Go(Aim, rules.TilesPerSecondOfFlight / Times.StepsPerSecond) <= 0f)
        {
            Change(BadgerState.DrivenOff);
            Note(FightEventKind.BadgerDrivenOff);
        }
    }
}

// 261230_code
// 261230_documentation
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Enemies;
using Shvlchck.Fights;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Platforming;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.CommonGround.Hillside;

/// <summary>What the player wants in one step.</summary>
/// <param name="Movement">How the hero runs and jumps.</param>
/// <param name="IsThrowing">Whether she shall throw a clod of earth.</param>
internal readonly record struct HillsideWish(PlatformerInput Movement, bool IsThrowing = false);

/// <summary>
/// The rules of the hillside: a hero who runs, jumps and throws clods of earth, enemies that are seen from the side, and a boar that guards the
/// flag. It draws nothing.
/// </summary>
internal sealed class HillsideField
{
    public const string Throw = "throw";
    private const string HeroMark = "hero";
    private const string GoalMark = "goal";
    private const string RestingPlaceMark = "resting-place";

    /// <summary>Whoever reached the goal may still be throwing, and shall see it before everything begins again.</summary>
    private const float SecondsAtGoal = 1f;

    private readonly HillsideFile file;
    private readonly PlatformerFeel feel;

    private readonly EnemiesFile enemies;
    private readonly RandomNumbers random;
    private readonly int stepsPerSecond;
    private readonly Vector2 start;
    private int stepsAtGoal;
    private int stepsOfClimb;

    /// <param name="data">The game's data.</param>
    /// <param name="random">Decides when somebody attacks.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public HillsideField(GameData data, RandomNumbers random, int stepsPerSecond)
    {
        this.random = random;
        this.stepsPerSecond = stepsPerSecond;
        file = data.Read(HillsideFile.FileName, HillsideFile.Format);
        feel = PlatformerFeel.Load(data, HillsideFile.FeelFileName, stepsPerSecond);
        Moves = MovesFile.Load(data, HillsideFile.MovesFileName);
        enemies = EnemiesFile.Load(data, HillsideFile.EnemiesFileName, Moves);
        Map = TileMap.Load(data, HillsideFile.FileName, file.Map, "map");
        start = FindMark(HeroMark);
        Goal = FindMark(GoalMark);
        RestingPlace = FindMark(RestingPlaceMark);
        SecondsOfThrow = Moves.GetMove(Throw).Sum(part => part.Seconds);
        BeginRun();
    }

    public TileMap Map { get; }

    public MovesFile Moves { get; }

    /// <summary>The place that the hero has to reach.</summary>
    public Vector2 Goal { get; }

    /// <summary>Whoever was here gets all health back, and begins here again after being driven off.</summary>
    public Vector2 RestingPlace { get; }

    /// <summary>How long a throw is.</summary>
    public float SecondsOfThrow { get; }

    public Fight Fight { get; private set; }

    /// <summary>What the rules of the fight know about the hero.</summary>
    public Fighter Hero { get; private set; }

    /// <summary>The body of the hero, which runs, jumps and falls.</summary>
    public PlatformerCharacter Character { get; private set; }

    public EnemyGroup Enemies { get; private set; }

    /// <summary>Which run this is. It is one higher each time the player begins again.</summary>
    public int RunNumber { get; private set; }

    /// <summary>Whether the hero was driven off. Everything stands still then, until the player throws to begin again.</summary>
    public bool IsOver => Hero.IsGone;

    public bool HasReachedGoal => stepsAtGoal > 0;

    /// <summary>
    /// How long the way from the bottom of the hillside took so far. It goes on after the hero was driven off and begins again at the resting
    /// place, and stands still at the goal.
    /// </summary>
    public double SecondsOfClimb => (double)stepsOfClimb / stepsPerSecond;

    /// <summary>Whether the hero was at the resting place since she last began at the bottom of the hillside.</summary>
    public bool HasRested { get; private set; }

    /// <summary>Whether somebody with several stages is still there. The flag does not count before they are driven off.</summary>
    public bool IsGoalGuarded
    {
        get
        {
            foreach (Enemy enemy in Enemies.All)
            {
                if (enemy.Fighter is { StageCount: > 1, IsBeaten: false })
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Goes on by one step.</summary>
    /// <returns>Whether everybody moved.</returns>
    public bool Step(in HillsideWish wish)
    {
        if (wish.IsThrowing && (IsOver || stepsAtGoal > SecondsAtGoal * stepsPerSecond))
        {
            BeginRun();
            return true;
        }

        Listen(wish);
        stepsOfClimb += IsOver || HasReachedGoal ? 0 : 1;

        if (IsOver || !Fight.BeginStep())
        {
            return false;
        }

        MoveHero(wish.Movement);
        Enemies.Step(Hero);
        Fight.EndStep();
        Bounce(wish.Movement.IsJumpHeld);
        Rest();
        stepsAtGoal += HasReachedGoal || (Hero.Feet.X >= Goal.X && !IsGoalGuarded) ? 1 : 0;
        return true;
    }

    private void Rest()
    {
        if (!HasRested && !Hero.IsBeaten && Hero.Feet.X >= RestingPlace.X)
        {
            HasRested = true;
            Hero.Heal(Hero.MostHealth);
        }
    }

    /// <summary>Puts everybody at their beginning. A new fight is simpler than one that is cleared, because nothing old can be left in it.</summary>
    [MemberNotNull(nameof(Fight), nameof(Enemies), nameof(Hero), nameof(Character))]
    private void BeginRun()
    {
        HasRested &= !HasReachedGoal;
        Vector2 beginning = HasRested ? RestingPlace : start;
        stepsOfClimb = HasRested ? stepsOfClimb : 0;
        Fight = new Fight(stepsPerSecond, Map.IsLineFree, isSeenFromTheSide: true);
        Enemies = new EnemyGroup(Fight, enemies, Map, random, stepsPerSecond);
        Character = new PlatformerCharacter(Map, feel, beginning, stepsPerSecond);
        Vector2 body = new(feel.Size.TilesWide, feel.Size.TilesHigh);
        Hero = Fight.Add(FightSide.Players, file.Hero, Moves, body, beginning, HeroMark);
        Hero.TurnTo(Vector2.UnitX);
        stepsAtGoal = 0;
        RunNumber++;

        foreach (TileMark mark in Map.Marks.Where(mark => enemies.Enemies.ContainsKey(mark.Name)))
        {
            Enemies.Add(mark.Name, mark.BottomCenter);
        }
    }

    private void Listen(in HillsideWish wish)
    {
        if (wish.Movement.Direction != 0f)
        {
            Hero.TurnTo(new Vector2(MathF.Sign(wish.Movement.Direction), 0f));
        }

        if (wish.IsThrowing && !IsOver)
        {
            Hero.Wish(Throw);
        }
    }

    /// <summary>The player moves the hero, except while a hit carries or dazes her. Then she still falls.</summary>
    private void MoveHero(in PlatformerInput movement)
    {
        if (Hero.IsCarried)
        {
            Character.Glide(Hero.Velocity);
        }
        else
        {
            Character.Step(Hero.IsDazed || Hero.IsBeaten ? default : movement, Hero.SpeedShare);
        }

        Hero.MoveTo(Character.Feet, Character.IsOnGround);
    }

    /// <summary>Whoever jumped on somebody goes up again, and higher when the player still holds the jump.</summary>
    private void Bounce(bool isJumpHeld)
    {
        if (Hero.BounceTilesHigh > 0f)
        {
            float tilesHigh = isJumpHeld ? file.BounceTilesHighWithJump : Hero.BounceTilesHigh;
            Character.Throw(tilesHigh, Character.Speed.X, canBeCutShort: isJumpHeld);
        }
    }

    private Vector2 FindMark(string name)
    {
        return Map.Marks.FirstOrDefault(mark => mark.Name == name)?.BottomCenter
            ?? throw DataMistake.In(HillsideFile.FileName, $"The map needs the mark '{name}'.");
    }
}

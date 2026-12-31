// 261230_code
// 261230_documentation
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Enemies;
using Shvlchck.Fights;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;

namespace Shvlchck.Games.CommonGround.Green;

/// <summary>What the player wants in one step.</summary>
/// <param name="Way">Where the heroine goes. It is at most one long, and Y points up.</param>
/// <param name="IsSwinging">Whether she shall swing her shovel. Between two fights it begins the next one.</param>
/// <param name="IsRolling">Whether she shall roll.</param>
/// <param name="Change">1 for the next choice or the next larger crowd, -1 for the one before, or 0.</param>
internal readonly record struct GreenWish(Vector2 Way, bool IsSwinging = false, bool IsRolling = false, int Change = 0);

/// <summary>What a fight on the green can be: a round of waves with a difficulty, or a crowd of rats.</summary>
/// <param name="Difficulty">How hard the round is, or null for a crowd.</param>
/// <param name="Rats">How many rats are in the crowd. In a round it is 0.</param>
internal readonly record struct GreenChoice(string? Difficulty, int Rats);

/// <summary>
/// The rules of the green: a heroine with a shovel, and either a round of waves with a badger at its end, or as many rats as the player wants.
/// It draws nothing.
/// </summary>
internal sealed class GreenField
{
    public const string Swing = "swing";
    public const string Roll = "roll";
    private const string HeroineMark = "heroine";
    private const string HoleMark = "hole";

    /// <summary>Whoever drove off the last one may still be swinging, and shall see it before the next fight begins.</summary>
    private const float SecondsAfterRound = 1.5f;

    private readonly GreenFile file;
    private readonly EnemiesFile enemies;
    private readonly WavesFile waves;
    private readonly RandomNumbers random;
    private readonly int stepsPerSecond;
    private readonly Vector2 start;
    private readonly Vector2[] holes;
    private readonly GreenChoice[] choices;
    private readonly EnemyHomes homes;
    private readonly EnemyCrowd crowd;
    private Walker walker;
    private int choiceIndex;
    private int stepsSinceWon;
    private int stepsOfRound;

    /// <param name="data">The game's data.</param>
    /// <param name="random">Decides where enemies appear, and when somebody attacks.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public GreenField(GameData data, RandomNumbers random, int stepsPerSecond)
    {
        this.random = random;
        this.stepsPerSecond = stepsPerSecond;
        file = data.Read(GreenFile.FileName, GreenFile.Format);
        Map = TileMap.Load(data, GreenFile.FileName, file.Map, "map");
        Map.IsSolidAboveAndBelow = true;
        holes = [.. FindMarks(HoleMark).Select(place => place + new Vector2(0f, 0.5f))];
        homes = new EnemyHomes(file.Residents, Map, stepsPerSecond);
        crowd = new EnemyCrowd(file.Crowd, Map, random, stepsPerSecond);
        Moves = MovesFile.Load(data, GreenFile.MovesFileName);
        enemies = EnemiesFile.Load(data, GreenFile.EnemiesFileName, Moves);
        waves = WavesFile.Load(data, GreenFile.WavesFileName, enemies, Map);
        choices =
        [
            .. (waves.Difficulties?.Keys ?? []).Select(difficulty => new GreenChoice(difficulty, 0)),
            .. file.Crowd.Sizes.Select(size => new GreenChoice(null, size)),
        ];
        choiceIndex = Array.FindIndex(choices, choice => choice.Difficulty == file.StartsWith);

        if (choiceIndex < 0 || !crowd.CanArrive || FindMarks(HeroineMark) is not [Vector2 first, ..] || !homes.AreComplete)
        {
            throw DataMistake.In(
                GreenFile.FileName, "'startsWith' has to be one of the 'difficulties' in waves.json, and the map needs the marks "
                    + $"'{HeroineMark}', '{file.Crowd.ArrivesAt}' and one for each of the residents.");
        }

        start = first;
        ClearGreen();
    }

    public TileMap Map { get; }

    public MovesFile Moves { get; }

    public Fight Fight { get; private set; }

    public Fighter Heroine { get; private set; }

    public EnemyGroup Enemies { get; private set; }

    /// <summary>The waves of a round, or null with a crowd and before the first fight.</summary>
    public EnemyWaves? Waves { get; private set; }

    /// <summary>What the player chose. It is what goes on now, or what comes next.</summary>
    public GreenChoice Choice => choices[choiceIndex];

    /// <summary>Which fight this is. It is one higher each time the player begins again, and 0 before the first one.</summary>
    public int FightNumber { get; private set; }

    /// <summary>Whether the heroine was driven off. Everything stands still then, until the player begins the next fight.</summary>
    public bool IsOver => Heroine.IsGone;

    /// <summary>Whether all waves are over.</summary>
    public bool IsWon => Waves is { AreOver: true };

    /// <summary>How long the fight took so far. It stands still once the round is won.</summary>
    public double SecondsOfRound => (double)stepsOfRound / stepsPerSecond;

    /// <summary>Whether the player can choose now what comes next.</summary>
    public bool IsChoosing => FightNumber == 0 || IsOver || IsWon;

    /// <summary>How many rats there should be in a crowd.</summary>
    public int WantedCount => Choice.Rats;

    /// <summary>How many rats there are in a crowd.</summary>
    public int RatCount => crowd.Count(Enemies);

    /// <summary>How many enemies were driven off in this fight.</summary>
    public int BeatenCount { get; private set; }

    /// <summary>Goes on by one step.</summary>
    /// <returns>Whether everybody moved. After a heavy hit, all stand still for a moment.</returns>
    public bool Step(in GreenWish wish)
    {
        Choose(wish.Change);

        if (wish.IsSwinging && IsChoosing && (!IsWon || stepsSinceWon > SecondsAfterRound * stepsPerSecond))
        {
            BeginFight();
            return true;
        }

        Listen(wish);
        stepsOfRound += IsChoosing ? 0 : 1;

        if (IsOver || !Fight.BeginStep())
        {
            return false;
        }

        HeroineWalk.Step(walker, Heroine, wish.Way);
        CatchInHoles();

        if (Waves is not null)
        {
            Waves.Step(Heroine);
        }
        else if (FightNumber > 0)
        {
            homes.Step(Enemies, Heroine.Feet);
            crowd.Step(Fight, Enemies, Heroine.Feet, WantedCount);
        }

        Enemies.Step(Heroine);
        Heroine.Heal(Enemies.PickedUp.Length);
        Fight.EndStep();
        CountBeaten();
        stepsSinceWon = IsWon ? stepsSinceWon + 1 : 0;
        return true;
    }

    private void BeginFight()
    {
        ClearGreen();
        FightNumber++;

        if (Choice.Difficulty is string difficulty)
        {
            Waves = new EnemyWaves(Enemies, waves, random, stepsPerSecond, difficulty);
        }
        else
        {
            homes.FillAll(Enemies);
            crowd.FillAtOnce(Enemies, start, WantedCount);
        }
    }

    /// <summary>
    /// Puts the heroine at her beginning, and nobody else is there. A new fight is simpler than one that is cleared, because nothing old can be
    /// left in it.
    /// </summary>
    [MemberNotNull(nameof(Fight), nameof(Enemies), nameof(Heroine), nameof(walker))]
    private void ClearGreen()
    {
        Fight = new Fight(stepsPerSecond, Map.IsLineFree);
        Enemies = new EnemyGroup(Fight, enemies, Map, random, stepsPerSecond);
        Waves = null;
        walker = new Walker(Map, file.Walk, start, stepsPerSecond);
        Vector2 body = new(file.Walk.Box.TilesWide, file.Walk.Box.TilesHigh);
        Heroine = Fight.Add(FightSide.Players, file.Heroine, Moves, body, start, HeroineMark);
        BeatenCount = 0;
        stepsOfRound = 0;
    }

    /// <summary>Between two fights everything can be chosen. During a crowd only its size changes, and a round stays as it is.</summary>
    private void Choose(int change)
    {
        if (IsChoosing || Waves is null)
        {
            int first = IsChoosing ? 0 : choices.Length - file.Crowd.Sizes.Count;
            choiceIndex = Math.Clamp(choiceIndex + change, first, choices.Length - 1);
        }
    }

    /// <summary>The fight remembers what the player wishes, also while everybody stands still.</summary>
    private void Listen(in GreenWish wish)
    {
        if (wish.Way != Vector2.Zero)
        {
            Heroine.TurnTo(wish.Way);
        }

        if (wish.IsSwinging)
        {
            Heroine.Wish(Swing);
        }

        if (wish.IsRolling)
        {
            Heroine.Wish(Roll);
        }
    }

    /// <summary>Whoever dashes into a hole is stuck in it, when it knows how to be stuck. Only the badger does.</summary>
    private void CatchInHoles()
    {
        foreach (Enemy enemy in Enemies.All)
        {
            Fighter fighter = enemy.Fighter;

            if (fighter.Part is not DashPart || enemy.Settings.GameBegins?.Contains(file.Holes.Begins) != true)
            {
                continue;
            }

            Vector2 paws = fighter.Middle + (fighter.Aim * file.Holes.TilesInFront);

            foreach (Vector2 hole in holes)
            {
                if (Vector2.Distance(paws, hole) <= file.Holes.WithinTiles)
                {
                    fighter.Interrupt(file.Holes.Begins);
                }
            }
        }
    }

    private void CountBeaten()
    {
        foreach (FightEvent happened in Fight.Events)
        {
            BeatenCount += happened.Kind == FightEventKind.Beaten && happened.Fighter != Heroine ? 1 : 0;
        }
    }

    private Vector2[] FindMarks(string name)
    {
        return [.. Map.Marks.Where(mark => mark.Name == name).Select(mark => mark.BottomCenter)];
    }
}

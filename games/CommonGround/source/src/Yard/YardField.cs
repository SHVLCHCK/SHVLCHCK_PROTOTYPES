// 261230_code
// 261230_documentation
using Shvlchck.Battles;
using Shvlchck.Core;
using Shvlchck.Grids;

namespace Shvlchck.Games.CommonGround.Yard;

/// <summary>What the player wants in one step.</summary>
/// <param name="Choice">What they do in the battle.</param>
/// <param name="StepsToLevel">1 for a harder battle, -1 for an easier one, and 0 for neither.</param>
internal readonly record struct YardWish(BattleChooserInput Choice, int StepsToLevel);

/// <summary>
/// The rules of the yard: a battle of three villagers, whose turns the player chooses and whose enemies the computer plays. All rules of the
/// battle itself are in the engine and in the files.
/// </summary>
internal sealed class YardField
{
    public const string FightersFileName = "yard/fighters.json";
    public const string BattleFileName = "yard/battle.json";

    private readonly RandomNumbers random;
    private readonly GridPointerSettings pointing;

    public YardField(GameData data, GridPointerSettings pointing, RandomNumbers random)
    {
        this.random = random;
        this.pointing = pointing;
        Fighters = FightersFile.Load(data, FightersFileName);
        File = BattleFile.Load(data, BattleFileName, Fighters);
        Turns = Create(BattleLevel.Normal);
    }

    public FightersFile Fighters { get; }

    public BattleFile File { get; }

    public Battle Battle => Turns.Battle;

    /// <summary>Lets the player and the computer take turns.</summary>
    public BattleTurns Turns { get; private set; }

    /// <summary>Whether the other side is about to do something.</summary>
    public bool IsRaidersTurn => !IsChoosingLevel && Battle.End == BattleEnd.None && Battle.Turn != BattleSide.Heroes;

    /// <summary>Whether the player chooses a level, before the first battle and after each one.</summary>
    public bool IsChoosingLevel { get; private set; } = true;

    /// <summary>Counts the battles, so that the picture notices a new one.</summary>
    public int BattleNumber { get; private set; } = 1;

    /// <param name="wish">What the player wants.</param>
    /// <param name="seconds">How long the step is.</param>
    /// <param name="isShowing">Whether the picture still shows what happened before. Then nothing new happens.</param>
    public void Step(in YardWish wish, float seconds, bool isShowing)
    {
        if (isShowing || !(IsChoosingLevel || Turns.AreOver))
        {
            Turns.Step(wish.Choice, seconds, isShowing);
            return;
        }

        Turns.Point(wish.Choice, seconds);
        ChooseLevel(wish);
    }

    private void ChooseLevel(in YardWish wish)
    {
        bool isBegun = IsChoosingLevel && wish.Choice.IsConfirmed;
        int level = Math.Clamp((int)Battle.Level + (IsChoosingLevel ? wish.StepsToLevel : 0), 0, (int)BattleLevel.Hard);

        // The battle that is over stays in the picture until the next one begins.
        if (level != (int)Battle.Level || (isBegun && Battle.End != BattleEnd.None))
        {
            Turns = Create((BattleLevel)level);
            BattleNumber++;
        }

        IsChoosingLevel = !isBegun;
    }

    private BattleTurns Create(BattleLevel level)
    {
        return new BattleTurns(new Battle(Fighters, File, level), pointing, random);
    }
}

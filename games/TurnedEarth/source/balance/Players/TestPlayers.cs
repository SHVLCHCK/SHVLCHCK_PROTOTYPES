// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Balance.Files;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.TurnedEarth.Balance.Players;

/// <summary>Makes the test players from the data files. One of it serves all threads.</summary>
internal sealed class TestPlayers(PlanningFile planning, TricksEntry tricks)
{
    private const string Heroine = "heroine";

    /// <summary>Makes a player for one battle.</summary>
    /// <param name="role">Which player.</param>
    /// <param name="setup">The battle.</param>
    /// <param name="side">The side that it leads.</param>
    /// <param name="random">Its random numbers.</param>
    public ITestPlayer Create(PlayerRole role, BattleSetup setup, Side side, RandomNumbers random)
    {
        TurnPlannerSettings level = planning.GetPlannerSettings(role.Level);
        JudgeSettings judgeSettings = planning.ToJudgeSettings();

        return role.Kind switch
        {
            PlayerKind.Random => new RandomPlayer(setup, random),
            PlayerKind.Planner => new PlanningPlayer(judgeSettings, level, random),
            PlayerKind.Run => new PlanningPlayer(Change(judgeSettings, tricks.Run, setup, side), level, random, NeverStrikes),
            PlayerKind.Hide => new PlanningPlayer(Change(judgeSettings, tricks.Hide, setup, side), level, random),
            PlayerKind.Alone => new PlanningPlayer(Change(judgeSettings, tricks.Alone, setup, side), level, random, OnlyTheHeroineGoes),
            _ => throw new ArgumentOutOfRangeException(nameof(role), role.Kind, "There is no such player."),
        };
    }

    private static bool NeverStrikes(Battle imagined, PieceAction action)
    {
        return action.Last.Kind != CommandKind.Strike;
    }

    private static bool OnlyTheHeroineGoes(Battle imagined, PieceAction action)
    {
        return action.Way is null || imagined.GetKind(action.Piece).Key == Heroine;
    }

    /// <summary>Changes what is important to the people of a side. How they judge the others stays the same.</summary>
    private static JudgeSettings Change(JudgeSettings settings, TrickEntry trick, BattleSetup setup, Side side)
    {
        HashSet<string> own = [.. setup.Pieces.Where(piece => piece.Side == side).Select(piece => piece.Kind.Key)];
        return settings with
        {
            // Whoever trusts in a trick does not give it up in the middle of the battle.
            CautionLostEachRound = 0,
            Pieces = settings.Pieces.ToDictionary(piece => piece.Key, piece => own.Contains(piece.Key) ? Change(piece.Value, trick) : piece.Value),
        };
    }

    private static PieceWeights Change(PieceWeights weights, TrickEntry trick)
    {
        return weights with
        {
            CautionPercent = weights.CautionPercent * trick.CautionPercent / 100,
            StepToGoal = weights.StepToGoal * trick.StepToGoalPercent / 100,
            FriendNear = weights.FriendNear * trick.FriendNearPercent / 100,
        };
    }
}

// 261227_code
// 261227_documentation
namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>How important each question about a situation is for one kind of piece. Only the relations between the numbers count.</summary>
/// <param name="Standing">What it is worth that somebody of this kind is not out.</param>
/// <param name="Heart">What each of their hearts is worth.</param>
/// <param name="MissedTurn">What it costs when they miss a turn. When they only cannot go, it costs half as much.</param>
/// <param name="CautionPercent">
/// How much of what they can lose in the next turn counts, in percent. Somebody who dares a lot has a small number.
/// </param>
/// <param name="StepToGoal">What each step costs that they are too far away from somebody to strike them.</param>
/// <param name="FriendNear">What it is worth to have a friend near.</param>
internal sealed record PieceWeights(int Standing, int Heart, int MissedTurn, int CautionPercent, int StepToGoal, int FriendNear);

/// <summary>How important the goal of a battle is.</summary>
/// <param name="Won">What it is worth that the battle is won.</param>
/// <param name="Sack">What it costs the villagers that a sack of grain is gone, and what it is worth to the raiders.</param>
/// <param name="HoleClosed">What it is worth to the villagers that a hole is closed.</param>
/// <param name="StepToGrain">What each step costs that a raider is from the grain.</param>
/// <param name="StepToHole">What each step costs that whoever digs is from the next open hole.</param>
internal sealed record GoalWeights(int Won, int Sack, int HoleClosed, int StepToGrain, int StepToHole)
{
    public static GoalWeights None { get; } = new(0, 0, 0, 0, 0);
}

/// <summary>How the computer judges a situation.</summary>
/// <param name="AttackPercent">
/// How much the others count, in percent, compared with the own side. With 100 an even exchange of blows is worth nothing, so both
/// sides could wait for each other forever. More makes somebody attack.
/// </param>
/// <param name="LaterPercent">
/// How much danger counts, in percent, for a side that can answer before anybody strikes. It is less than 100, because they can go away.
/// </param>
/// <param name="FarthestSteps">More steps to the goal than this do not make a situation worse.</param>
/// <param name="NearSteps">How many tiles away a friend counts as near.</param>
/// <param name="PatientRounds">For how many rounds everybody is as careful as their <see cref="PieceWeights.CautionPercent"/> says.</param>
/// <param name="CautionLostEachRound">
/// How much of their caution they lose in each later round, in percent. Without this, a few careful people who are left could go around
/// each other forever.
/// </param>
/// <param name="Pieces">The weights for each kind of piece, by its key.</param>
internal sealed record JudgeSettings(
    int AttackPercent,
    int LaterPercent,
    int FarthestSteps,
    int NearSteps,
    int PatientRounds,
    int CautionLostEachRound,
    IReadOnlyDictionary<string, PieceWeights> Pieces)
{
    /// <summary>How important the goal of a battle is. A test without goals needs none.</summary>
    public GoalWeights Goal { get; init; } = GoalWeights.None;

    /// <summary>Says how much of their caution everybody of a side still has in a round, in percent.</summary>
    public int GetCautionLeft(int round)
    {
        return Math.Clamp(100 - (Math.Max(round - PatientRounds, 0) * CautionLostEachRound), 0, 100);
    }
}

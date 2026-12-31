// 261227_code
// 261227_documentation
namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>What only the badger can do. <see cref="Badgers"/> has its rules.</summary>
/// <param name="HeartsForCharge">How many hearts somebody loses whom it runs into.</param>
/// <param name="HeartsForBurst">How many hearts somebody loses who stands where it bursts up.</param>
/// <param name="TurnsStuck">How many turns it misses in a ditch before it climbs out.</param>
/// <param name="Stages">How it gets angrier, from the calmest stage to the angriest. There is at least one.</param>
/// <param name="Cloud">The cloud that it leaves when it is angry enough.</param>
/// <param name="Choosing">How the computer chooses what it announces. The rules do not use it.</param>
internal sealed record BadgerKind(
    int HeartsForCharge,
    int HeartsForBurst,
    int TurnsStuck,
    IReadOnlyList<BadgerStage> Stages,
    CloudNumbers Cloud,
    ChoosingNumbers Choosing)
{
    /// <summary>Says how angry it is.</summary>
    /// <param name="hearts">How many hearts it has left.</param>
    /// <returns>The number of the stage in <see cref="Stages"/>.</returns>
    public int FindStage(int hearts)
    {
        int stage = 0;

        while (stage + 1 < Stages.Count && hearts <= Stages[stage + 1].Hearts)
        {
            stage++;
        }

        return stage;
    }
}

/// <summary>One stage of the badger's anger.</summary>
/// <param name="Hearts">The stage begins when it has this many hearts left. The first one has all of them.</param>
/// <param name="ChargeSteps">How many tiles far it charges.</param>
/// <param name="BurrowSteps">How many tiles away it can burst up.</param>
/// <param name="LeavesCloud">True when it leaves a stink cloud each time it climbs out of a ditch.</param>
internal sealed record BadgerStage(int Hearts, int ChargeSteps, int BurrowSteps, bool LeavesCloud);

/// <summary>The numbers of the stink cloud.</summary>
/// <param name="Hearts">How many hearts somebody loses who ends a turn in it.</param>
/// <param name="Reach">How many tiles far it goes around the badger, also diagonally.</param>
/// <param name="Rounds">For how many rounds it stays.</param>
internal sealed record CloudNumbers(int Hearts, int Reach, int Rounds);

/// <summary>What is important to the computer when it chooses for the badger. Only the relations between the numbers count.</summary>
/// <param name="HeartTaken">What each heart is worth that one of the others would lose.</param>
/// <param name="SomebodyOut">What it is worth more when one of them would be out.</param>
/// <param name="HeartOfFriend">What each heart costs that one of its own raiders would lose.</param>
/// <param name="FriendNear">What it is worth for each raider who stands near somebody whom it would hit.</param>
/// <param name="NearSteps">How many tiles away counts as near.</param>
/// <param name="StepAway">What each tile costs between where it ends up and the nearest of the others.</param>
/// <param name="DitchInTheWay">What it costs to run into a ditch that is there already.</param>
/// <param name="AlmostEqual">How far a choice may be below the best one, so that chance can still choose it.</param>
internal sealed record ChoosingNumbers(
    int HeartTaken,
    int SomebodyOut,
    int HeartOfFriend,
    int FriendNear,
    int NearSteps,
    int StepAway,
    int DitchInTheWay,
    int AlmostEqual);

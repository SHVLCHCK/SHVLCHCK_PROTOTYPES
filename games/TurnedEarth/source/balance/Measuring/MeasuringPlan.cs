// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Balance.Files;
using Shvlchck.Games.TurnedEarth.Balance.Players;
using Shvlchck.Games.TurnedEarth.Balance.Playing;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Measuring;
using PlayedContests = Shvlchck.Measuring.MeasuredGames<
    Shvlchck.Games.TurnedEarth.Balance.Playing.Contest, Shvlchck.Games.TurnedEarth.Balance.Playing.PlayedBattle>;
using Question = Shvlchck.Measuring.Question<
    Shvlchck.Games.TurnedEarth.Balance.Playing.Contest, Shvlchck.Games.TurnedEarth.Balance.Playing.PlayedBattle>;

namespace Shvlchck.Games.TurnedEarth.Balance.Measuring;

/// <summary>Says which battles have to be played to find out how fair the game is, and what the results should be.</summary>
internal sealed class MeasuringPlan
{
    private const string Heroine = "heroine";
    private static readonly PlayerRole ComputerOnNormal = PlayerRole.Careful;
    private static readonly PlayerRole ComputerOnEasy = PlayerRole.Beginner;
    private static readonly PlayerRole ComputerOnHard = new(PlayerKind.Planner, ComputerLevel.Hard);

    private readonly List<Contest> contests = [];
    private readonly List<Question> questions = [];
    private readonly List<Contest> mainContests = [];
    private readonly TargetsEntry targets;

    /// <param name="targets">What the results should be.</param>
    /// <param name="mirror">The mirrored battle.</param>
    /// <param name="battles">The battles that a player should be able to win.</param>
    public MeasuringPlan(TargetsEntry targets, MeasuredBattle mirror, IEnumerable<MeasuredBattle> battles)
    {
        this.targets = targets;
        AskAboutMirror(mirror);

        foreach (MeasuredBattle battle in battles)
        {
            if (battle.Setup.Badger == Battle.Nobody)
            {
                AskAboutBattle(battle);
            }
            else
            {
                AskAboutBadger(battle);
            }
        }

        AskAboutRules(mirror);
    }

    public IReadOnlyList<Contest> Contests => contests;

    public IReadOnlyList<Question> Questions => questions;

    /// <summary>The contests between a careful player and the computer on normal. The report says more about them.</summary>
    public IReadOnlyList<Contest> MainContests => mainContests;

    /// <summary>Leaves out all contests but some, and every question that needs one of the others.</summary>
    /// <param name="names">What to keep: contests, such as <c>orchard-careful</c>, or everything about a battle, such as <c>orchard</c>.</param>
    public void KeepOnly(IReadOnlyCollection<string> names)
    {
        bool IsLeftOut(Contest contest)
        {
            return !names.Contains(contest.Name) && !names.Contains(contest.Battle.Name);
        }

        contests.RemoveAll(IsLeftOut);
        mainContests.RemoveAll(IsLeftOut);
        questions.RemoveAll(question => question.Needed.Any(IsLeftOut));
    }

    private static double ToNumber(PlayedBattle battle)
    {
        return battle.IsWon ? 1 : 0;
    }

    private static MeasuredShare MeasureWins(IEnumerable<PlayedBattle> battles)
    {
        PlayedBattle[] all = [.. battles];
        return MeasuredShare.OfYesAndNo(all.Count(battle => battle.IsWon), all.Length);
    }

    private static MeasuredShare MeasureDecidedWins(IEnumerable<PlayedBattle> battles)
    {
        return MeasureWins(battles.Where(battle => battle.Winner is not null));
    }

    private static string Describe(TargetEntry target)
    {
        return (target.Least, target.Most) switch
        {
            (int least, int most) => $"{least} to {most}",
            (int least, null) => $"at least {least}",
            (null, int most) => $"at most {most}",
            _ => "anything",
        };
    }

    private static Goal ToGoal(TargetEntry target)
    {
        return new Goal(target.Least, target.Most);
    }

    private static IEnumerable<PieceKind> ListSpecialVillagers(BattleSetup setup)
    {
        // In a mirrored battle a boar is on their side too. Its push belongs to its charge.
        return setup.Pieces
            .Where(piece => piece.Side == Side.Villagers && piece.Kind.Blow.Way != BlowWay.Charge)
            .Select(piece => piece.Kind)
            .DistinctBy(kind => kind.Key)
            .Where(PlayerRole.IsSpecial);
    }

    private Contest Add(MeasuredBattle battle, string name, PlayerRole tested, PlayerRole opponent, bool swapsSides = false)
    {
        Contest contest = new($"{battle.Name}-{name}", battle, tested, opponent) { SwapsSides = swapsSides };
        contests.Add(contest);
        return contest;
    }

    private void Ask(string group, string text, string goalText, Goal goal, Contest[] needed, Func<PlayedContests, MeasuredShare> measure)
    {
        questions.Add(new Question(group, text, goalText, goal, needed, measure));
    }

    private void AskForShare(Contest contest, string text, TargetEntry target)
    {
        Ask(contest.Battle.Name, text, Describe(target), ToGoal(target), [contest], results => MeasureWins(results[contest]));
    }

    private void AskAboutMirror(MeasuredBattle mirror)
    {
        Contest equal = Add(mirror, "careful", PlayerRole.Careful, PlayerRole.Careful);
        mainContests.Add(equal);
        Ask(
            mirror.Name,
            "Whoever begins wins",
            Describe(targets.WhoeverBegins),
            ToGoal(targets.WhoeverBegins),
            [equal],
            results => MeasureDecidedWins(results[equal]));

        foreach (PieceKind kind in ListSpecialVillagers(mirror.Setup))
        {
            Contest without = Add(
                mirror, $"without-{kind.Key}", PlayerRole.Careful with { Without = kind.Key }, PlayerRole.Careful, swapsSides: true);
            Ask(
                mirror.Name,
                $"Without {DescribeSpecial(kind)}, a careful player wins against one who has it",
                "fewer than 50",
                new Goal(null, 50),
                [without],
                results => MeasureDecidedWins(results[without]));
        }

        Contest heart = Add(mirror, "heart", PlayerRole.Careful with { WithOneHeartMore = Heroine }, PlayerRole.Careful, swapsSides: true);
        Ask(
            mirror.Name,
            "Check: with one heart more for the heroine, a careful player wins",
            "more than 50",
            new Goal(50, null) { IsMoreThanLeast = true },
            [heart],
            results => MeasureDecidedWins(results[heart]));
    }

    private void AskAboutBattle(MeasuredBattle battle)
    {
        Contest careful = Add(battle, "careful", PlayerRole.Careful, ComputerOnNormal);
        mainContests.Add(careful);
        AskForShare(careful, "Careful wins on normal", targets.CarefulOnNormal);
        AskForShare(Add(battle, "careful-hard", PlayerRole.Careful, ComputerOnHard), "Careful wins on hard", targets.CarefulOnHard);
        AskForShare(Add(battle, "beginner-easy", PlayerRole.Beginner, ComputerOnEasy), "Beginner wins on easy", targets.BeginnerOnEasy);
        AskForShare(Add(battle, "beginner", PlayerRole.Beginner, ComputerOnNormal), "Beginner wins on normal", targets.BeginnerOnNormal);
        AskForShare(
            Add(battle, "random", new PlayerRole(PlayerKind.Random, ComputerLevel.Normal), ComputerOnNormal), "Random wins on normal", targets.RandomOnNormal);
        AskAboutSpecials(careful);
        AskAboutTrick(careful, "Only runs", Add(battle, "run", new PlayerRole(PlayerKind.Run, ComputerLevel.Normal), ComputerOnNormal));
        AskAboutTrick(careful, "Hides behind heaps", Add(battle, "hide", new PlayerRole(PlayerKind.Hide, ComputerLevel.Normal), ComputerOnNormal));
        AskAboutTrick(careful, "Sends only the heroine", Add(battle, "alone", new PlayerRole(PlayerKind.Alone, ComputerLevel.Normal), ComputerOnNormal));

        TargetEntry rounds = targets.RoundsOfGoodLength;
        Ask(
            battle.Name,
            $"Battles won by careful that take {Describe(rounds)} rounds",
            Describe(targets.WonWithGoodLength),
            ToGoal(targets.WonWithGoodLength),
            [careful],
            results => MeasureLength(results[careful], rounds));
    }

    /// <summary>
    /// Asks only whether a fight against the badger works at all: it can be beaten, with ditches and not without them, and it ends.
    /// Without digging, a player who always gets out of its way could go on forever, so only the last round ends that.
    /// </summary>
    private void AskAboutBadger(MeasuredBattle battle)
    {
        Contest careful = Add(battle, "careful", PlayerRole.Careful, ComputerOnNormal);
        Contest without = Add(battle, $"without-{Heroine}", PlayerRole.Careful with { Without = Heroine }, ComputerOnNormal);
        mainContests.Add(careful);
        Goal some = new(0, null) { IsMoreThanLeast = true };
        Goal none = new(null, 0);
        Ask(battle.Name, "Careful wins on normal", "more than 0", some, [careful], results => MeasureWins(results[careful]));
        Ask(
            battle.Name,
            "Won battles in which the badger got stuck",
            "more than 50",
            new Goal(50, null) { IsMoreThanLeast = true },
            [careful],
            results => MeasureStuck(results[careful]));
        Ask(battle.Name, "Without digging, careful wins", "0", none, [without], results => MeasureWins(results[without]));
        Ask(
            battle.Name,
            $"Battles that nobody has won after {battle.LastRound} rounds, although the heroine still stands",
            "0",
            none,
            [careful],
            results => MeasuredShare.OfYesAndNo(results[careful].Count(IsOpenWithHeroine), results.Count));
    }

    /// <summary>Says whether a battle was still open after its last round, with somebody there who can dig.</summary>
    private static bool IsOpenWithHeroine(PlayedBattle battle)
    {
        return battle.Winner is null && battle.Deeds.Any(one => one.Key == Heroine && !one.IsOut);
    }

    private static MeasuredShare MeasureStuck(IEnumerable<PlayedBattle> battles)
    {
        PlayedBattle[] won = [.. battles.Where(battle => battle.IsWon)];
        return MeasuredShare.OfYesAndNo(won.Count(battle => battle.TimesBadgerStuck > 0), won.Length);
    }

    private static MeasuredShare MeasureLength(IEnumerable<PlayedBattle> battles, TargetEntry rounds)
    {
        PlayedBattle[] won = [.. battles.Where(battle => battle.IsWon)];
        return MeasuredShare.OfYesAndNo(
            won.Count(battle => battle.Round >= (rounds.Least ?? 0) && battle.Round <= (rounds.Most ?? int.MaxValue)), won.Length);
    }

    private void AskAboutSpecials(Contest careful)
    {
        foreach (PieceKind kind in ListSpecialVillagers(careful.Battle.Setup))
        {
            Contest without = Add(careful.Battle, $"without-{kind.Key}", PlayerRole.Careful with { Without = kind.Key }, ComputerOnNormal);
            bool isDigging = kind.Special?.Kind == SpecialKind.Dig;
            Goal goal = isDigging ? ToGoal(targets.FewerWithoutDigging) : new Goal(0, null) { IsMoreThanLeast = true };
            Ask(
                careful.Battle.Name,
                $"Without {DescribeSpecial(kind)}, careful wins fewer by",
                isDigging ? Describe(targets.FewerWithoutDigging) : "more than 0",
                goal,
                [careful, without],
                results => MeasuredShare.OfAverage(
                    [.. results[careful].Zip(results[without], (with, less) => ToNumber(with) - ToNumber(less))]));

            if (isDigging)
            {
                AskAboutTrick(careful, "Never digs", without);
            }
        }
    }

    /// <summary>Asks how often a trick wins, compared with a careful player in the same battles.</summary>
    private void AskAboutTrick(Contest careful, string text, Contest trick)
    {
        Ask(
            careful.Battle.Name,
            $"Trick: {text}. For 100 battles that careful wins, it wins",
            Describe(targets.TrickPercentOfCareful),
            ToGoal(targets.TrickPercentOfCareful),
            [careful, trick],
            results => MeasuredShare.OfRatio([.. results[trick].Select(ToNumber)], [.. results[careful].Select(ToNumber)]));
    }

    private void AskAboutRules(MeasuredBattle mirror)
    {
        Ask(
            "all",
            $"Mirrored battles that nobody has won after {mirror.LastRound} rounds",
            "0",
            new Goal(null, 0),
            [],
            results => MeasuredShare.OfYesAndNo(
                contests.Where(contest => contest.Battle.IsMirrored).Sum(contest => results[contest].Count(battle => battle.Winner is null)),
                contests.Where(contest => contest.Battle.IsMirrored).Sum(contest => results[contest].Count)));

        Ask(
            "all",
            "Battles with a move against the rules",
            "0",
            new Goal(null, 0),
            [],
            results => MeasuredShare.OfYesAndNo(results.All.Count(battle => battle.BrokenRule is not null), results.All.Count()));
    }

    private static string DescribeSpecial(PieceKind kind)
    {
        return kind.Special?.Kind switch
        {
            SpecialKind.Dig => "digging",
            SpecialKind.Feed => $"the honey cakes of the {kind.Key}",
            SpecialKind.Whistle => $"the whistle of the {kind.Key}",
            _ => kind.Blow.Pushes ? $"the push of the {kind.Key}" : $"the slowing sting of the {kind.Key}",
        };
    }
}

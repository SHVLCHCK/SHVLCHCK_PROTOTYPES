// 261227_code
// 261227_documentation
using System.Globalization;
using System.Text;
using Shvlchck.Games.TurnedEarth.Balance.Playing;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Measuring;
using static Shvlchck.Measuring.ReportText;
using PlayedContests = Shvlchck.Measuring.MeasuredGames<
    Shvlchck.Games.TurnedEarth.Balance.Playing.Contest, Shvlchck.Games.TurnedEarth.Balance.Playing.PlayedBattle>;

namespace Shvlchck.Games.TurnedEarth.Balance.Measuring;

/// <summary>Writes what the battles say as a text with tables, which is readable in a console and as Markdown.</summary>
internal static class FairnessReport
{
    /// <summary>Writes the whole report.</summary>
    public static string Write(MeasuringPlan plan, PlayedContests results)
    {
        StringBuilder text = new();
        text.AppendLine(CultureInfo.InvariantCulture, $"# How fair are the battles? {results.Count} of each kind");
        text.AppendLine();
        AddQuestions(text, "Battle", plan.Questions, results);
        text.AppendLine();
        text.AppendLine("All results are of 100 battles. \"Close\" means that more battles could still change the answer.");

        foreach (Contest contest in plan.MainContests)
        {
            text.AppendLine();
            text.AppendLine(CultureInfo.InvariantCulture, $"## {contest.Name}");
            text.AppendLine();
            AddLengths(text, results[contest]);
            AddDeeds(text, results[contest]);
            AddStrangest(text, contest, results[contest]);
        }

        AddUnexpected(text, plan, results);
        return text.ToString();
    }

    private static void AddLengths(StringBuilder text, IReadOnlyList<PlayedBattle> battles)
    {
        foreach ((string name, PlayedBattle[] some) in (IEnumerable<(string, PlayedBattle[])>)
            [
                ("won by the villagers", [.. battles.Where(battle => battle.Winner == Side.Villagers)]),
                ("won by the raiders", [.. battles.Where(battle => battle.Winner == Side.Raiders)]),
                ("over before anybody won", [.. battles.Where(battle => battle.Winner is null)]),
            ])
        {
            string rounds = some.Length == 0
                ? string.Empty
                : $"{DescribeStuck(some)}, after {Format(some.Average(battle => battle.Round))} rounds on average, from {some.Min(battle => battle.Round)} to {some.Max(battle => battle.Round)}, with {CountStanding(some, Side.Villagers)} villagers and {CountStanding(some, Side.Raiders)} raiders left";
            text.AppendLine(CultureInfo.InvariantCulture, $"- {some.Length} {name}{rounds}");
        }
    }

    /// <summary>Says how often the badger was stuck. It says nothing about battles without it.</summary>
    private static string DescribeStuck(PlayedBattle[] battles)
    {
        return battles.Any(battle => battle.TimesBadgerStuck > 0)
            ? $", with the badger stuck {Format(battles.Average(battle => battle.TimesBadgerStuck))} times"
            : string.Empty;
    }

    private static string CountStanding(PlayedBattle[] battles, Side side)
    {
        return Format(battles.Average(battle => battle.Deeds.Count(one => one.Side == side && !one.IsOut)));
    }

    private static void AddDeeds(StringBuilder text, IReadOnlyList<PlayedBattle> battles)
    {
        List<string[]> rows =
            [["Who", "How many", "Hearts taken", "Hearts lost", "Went out, of 100", "Special used", "Pushes", "Slowed", "Charges stopped"]];

        foreach (IGrouping<(Side Side, string Key), PieceDeeds> deeds in battles
            .SelectMany(battle => battle.Deeds)
            .GroupBy(deeds => (deeds.Side, deeds.Key))
            .OrderBy(group => group.Key.Side))
        {
            double people = deeds.Count();
            rows.Add(
            [
                $"{deeds.Key.Key} ({deeds.Key.Side.ToString().ToLowerInvariant()})",
                Format(people / battles.Count),
                Format(deeds.Sum(one => one.HeartsTaken) / people),
                Format(deeds.Sum(one => one.HeartsLost) / people),
                Format(deeds.Count(one => one.IsOut) * 100 / people),
                Format(deeds.Sum(one => one.Specials) / people),
                Format(deeds.Sum(one => one.Pushes) / people),
                Format(deeds.Sum(one => one.Slowed) / people),
                Format(deeds.Sum(one => one.StoppedCharges) / people),
            ]);
        }

        text.AppendLine();
        AddTable(text, rows);
        text.AppendLine();
        text.AppendLine("Everything is for one of them in one battle.");
    }

    private static void AddStrangest(StringBuilder text, Contest contest, IReadOnlyList<PlayedBattle> battles)
    {
        text.AppendLine();
        text.AppendLine("Battles to watch:");
        text.AppendLine();
        PlayedBattle[] won = [.. battles.Where(battle => battle.Winner == Side.Villagers)];
        PlayedBattle[] lost = [.. battles.Where(battle => battle.Winner == Side.Raiders)];
        AddBattle(text, contest, "The quickest victory", won.MinBy(battle => battle.Round));
        AddBattle(text, contest, "The longest victory", won.MaxBy(battle => battle.Round));
        AddBattle(text, contest, "The closest victory", won.MinBy(battle => battle.VillagerHeartsLeft));
        AddBattle(text, contest, "The closest defeat", lost.MinBy(battle => battle.RaiderHeartsLeft));
        AddBattle(text, contest, "The worst defeat", lost.MaxBy(battle => battle.RaiderHeartsLeft));
        AddBattle(text, contest, "The most digging", battles.MaxBy(battle => battle.Deeds.Where(one => one.Key == "heroine").Sum(one => one.Specials)));
        AddBattle(text, contest, "No victory for anybody", battles.FirstOrDefault(battle => battle.Winner is null));
    }

    /// <summary>Lists battles with a result that should almost never happen.</summary>
    private static void AddUnexpected(StringBuilder text, MeasuringPlan plan, PlayedContests results)
    {
        foreach (Contest contest in plan.Contests)
        {
            foreach (PlayedBattle broken in results[contest].Where(battle => battle.BrokenRule is not null).Take(3))
            {
                text.AppendLine();
                text.AppendLine(CultureInfo.InvariantCulture, $"Against the rules in {contest.Name} {broken.Number}: {broken.BrokenRule}");
            }
        }
    }

    private static void AddBattle(StringBuilder text, Contest contest, string what, PlayedBattle? battle)
    {
        if (battle is not null)
        {
            text.AppendLine(
                CultureInfo.InvariantCulture,
                $"- {what}: `{contest.Name} {battle.Number}`, {battle.Round} rounds, {battle.VillagerHeartsLeft} hearts left for the villagers and {battle.RaiderHeartsLeft} for the raiders");
        }
    }
}

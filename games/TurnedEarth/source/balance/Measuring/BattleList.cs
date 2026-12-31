// 261227_code
// 261227_documentation
using System.Globalization;
using System.Text;
using Shvlchck.Games.TurnedEarth.Balance.Playing;
using Shvlchck.Games.TurnedEarth.Rules;
using PlayedContests = Shvlchck.Measuring.MeasuredGames<
    Shvlchck.Games.TurnedEarth.Balance.Playing.Contest, Shvlchck.Games.TurnedEarth.Balance.Playing.PlayedBattle>;

namespace Shvlchck.Games.TurnedEarth.Balance.Measuring;

/// <summary>Lists every battle in one line, so that somebody can look for a question that the report does not ask.</summary>
internal static class BattleList
{
    /// <summary>Writes the list with commas between the values, which every spreadsheet can open.</summary>
    public static string Write(MeasuringPlan plan, PlayedContests results)
    {
        StringBuilder text = new("contest,number,winner,round,villagerHeartsLeft,raiderHeartsLeft,villagersLeft,raidersLeft,timesBadgerStuck\n");

        foreach (Contest contest in plan.Contests)
        {
            foreach (PlayedBattle battle in results[contest])
            {
                text.Append(CultureInfo.InvariantCulture, $"{contest.Name},{battle.Number},{Describe(battle.Winner)},{battle.Round},");
                text.Append(CultureInfo.InvariantCulture, $"{battle.VillagerHeartsLeft},{battle.RaiderHeartsLeft},");
                text.Append(CultureInfo.InvariantCulture, $"{ListStanding(battle, Side.Villagers)},{ListStanding(battle, Side.Raiders)},{battle.TimesBadgerStuck}\n");
            }
        }

        return text.ToString();
    }

    private static string Describe(Side? winner)
    {
        return winner?.ToString().ToLowerInvariant() ?? "nobody";
    }

    private static string ListStanding(PlayedBattle battle, Side side)
    {
        return string.Join(' ', battle.Deeds.Where(one => one.Side == side && !one.IsOut).Select(one => one.Key));
    }
}

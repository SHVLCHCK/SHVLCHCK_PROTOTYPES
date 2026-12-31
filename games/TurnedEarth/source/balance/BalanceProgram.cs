// 261227_code
// 261227_documentation
using System.Diagnostics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.TurnedEarth.Balance.Files;
using Shvlchck.Games.TurnedEarth.Balance.Measuring;
using Shvlchck.Games.TurnedEarth.Balance.Playing;
using Shvlchck.Games.TurnedEarth.Balance.Saving;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Measuring;
using PlayedContests = Shvlchck.Measuring.MeasuredGames<
    Shvlchck.Games.TurnedEarth.Balance.Playing.Contest, Shvlchck.Games.TurnedEarth.Balance.Playing.PlayedBattle>;

namespace Shvlchck.Games.TurnedEarth.Balance;

/// <summary>Does what the arguments say.</summary>
internal sealed class BalanceProgram(BalanceArguments arguments, BalanceFiles files, GameData gameData, TextWriter output)
{
    /// <summary>How many battles are played once more on one core, to check that a number always gives the same battle.</summary>
    private const int RepeatedBattles = 20;

    private const string ReportName = "report.md";
    private const string ListName = "battles.csv";

    private readonly MeasuringPlan plan = CreatePlan(arguments, files);

    public void Run()
    {
        switch (arguments.Task)
        {
            case BalanceTask.Report:
                WriteReport();
                break;

            case BalanceTask.List:
                foreach (Contest contest in plan.Contests)
                {
                    output.WriteLine(contest.Name);
                }

                break;

            case BalanceTask.Save:
                Save(PlayOne());
                break;

            case BalanceTask.Watch:
                Watch(arguments.File is string path ? ReadSaved(path) : PlayOne());
                break;

            case BalanceTask.Pictures:
                SavePictures(PlayOne());
                break;
        }
    }

    private static MeasuringPlan CreatePlan(BalanceArguments arguments, BalanceFiles files)
    {
        MeasuringPlan plan = new(files.Fairness.Targets, files.Mirror, files.Battles);

        if (arguments.Only is IReadOnlyList<string> names)
        {
            string all = string.Join(", ", plan.Contests.Select(contest => contest.Name));
            plan.KeepOnly(names);

            if (plan.Contests.Count == 0)
            {
                throw new ShvlchckException(SavedBattle.ErrorCode, $"There is no contest with this name. There are: {all}.");
            }
        }

        return plan;
    }

    private void WriteReport()
    {
        int count = arguments.Battles ?? files.Fairness.BattlesForEachShare;
        int cores = arguments.Cores ?? Math.Max(Environment.ProcessorCount - files.Fairness.CoresLeftFree, 1);
        Measurement<Contest, PlayedBattle> measurement =
            BattlePlay.PrepareMany(plan.Contests, count, files.Fairness.StepsFromStart, files.Players, cores);
        output.WriteLine($"{plan.Contests.Count} contests with {count} battles each, {cores} at the same time. The first ones show how long it takes ...");

        Stopwatch watch = Stopwatch.StartNew();
        TimeSpan left = measurement.Begin();
        output.WriteLine($"It will take about {Describe(left)}, until {DateTime.Now + left:HH:mm}.");
        PlayedContests results = measurement.Finish();
        output.WriteLine($"It took {Describe(watch.Elapsed)}.");
        output.WriteLine();

        string report = FairnessReport.Write(plan, results) + Environment.NewLine + DescribeRepetition(results);
        output.WriteLine(report);
        Directory.CreateDirectory(arguments.OutputFolder);
        string path = Path.Combine(arguments.OutputFolder, ReportName);
        File.WriteAllText(path, report);
        string listPath = Path.Combine(arguments.OutputFolder, ListName);
        File.WriteAllText(listPath, BattleList.Write(plan, results));
        output.WriteLine($"Saved in {path}, and every battle in {listPath}");
    }

    private static string Describe(TimeSpan time)
    {
        return time.TotalMinutes < 2 ? $"{time.TotalSeconds:0} seconds" : $"{time.TotalMinutes:0} minutes";
    }

    /// <summary>Plays some battles once more, one after the other, and compares them.</summary>
    private string DescribeRepetition(PlayedContests results)
    {
        Contest[] contests = [.. plan.Contests];
        int count = Math.Min(RepeatedBattles, results.Count * contests.Length);
        int different = Enumerable.Range(0, count).Count(index =>
        {
            Contest contest = contests[index % contests.Length];
            PlayedBattle before = results[contest][index / contests.Length];
            return BattlePlay.Play(contest, before.Number, files.Fairness.StepsFromStart, files.Players).Result.Fingerprint != before.Fingerprint;
        });
        return $"Played once more on one core: {count} battles, {different} of them went differently.";
    }

    private SavedBattleFile PlayOne()
    {
        Contest contest = FindContest(arguments.Contest!);
        (PlayedBattle result, IReadOnlyList<BattleCommand> commands) =
            BattlePlay.Play(contest, arguments.Number, files.Fairness.StepsFromStart, files.Players);
        string end = result.Winner is Side winner ? $"the {winner.ToString().ToLowerInvariant()} win" : "nobody has won";
        output.WriteLine($"{contest.Name} {arguments.Number}: {end} in round {result.Round}.");
        return SavedBattle.ToFile(contest, arguments.Number, commands);
    }

    private Contest FindContest(string name)
    {
        return plan.Contests.FirstOrDefault(contest => contest.Name == name)
            ?? throw new ShvlchckException(
                SavedBattle.ErrorCode, $"There is no contest with the name '{name}'. There are: {string.Join(", ", plan.Contests.Select(contest => contest.Name))}.");
    }

    private void Save(SavedBattleFile file)
    {
        string name = $"{file.Contest}-{file.Number}.json";
        PlayerFiles.InFolder(arguments.OutputFolder).Write(name, file, SavedBattleFile.Format);
        output.WriteLine($"Saved in {Path.Combine(arguments.OutputFolder, name)}");
    }

    private static SavedBattleFile ReadSaved(string path)
    {
        string fullPath = Path.GetFullPath(path);
        return PlayerFiles.InFolder(Path.GetDirectoryName(fullPath)!).Read(Path.GetFileName(fullPath), SavedBattleFile.Format)
            ?? throw new ShvlchckException(SavedBattle.ErrorCode, $"There is no saved battle '{fullPath}'.");
    }

    private void Watch(SavedBattleFile file)
    {
        RecordedBattle recorded = ToRecording(file);
        GameRunner.Run([], start => new TurnedEarthGame(start, battleName: null, recorded));
    }

    private void SavePictures(SavedBattleFile file)
    {
        string folder = Path.Combine(arguments.OutputFolder, $"{file.Contest}-{file.Number}");
        int count = BattlePictures.Save(ToRecording(file), gameData, folder);
        output.WriteLine($"Saved {count} pictures in {folder}");
    }

    private RecordedBattle ToRecording(SavedBattleFile file)
    {
        return SavedBattle.ToRecording(file, FindContest(file.Contest), files.Fairness.StepsFromStart);
    }
}

// 261230_code
// 261230_documentation
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Records;

namespace Shvlchck.Games.MarbleRun;

/// <summary>The player's best time for each course, which is still there after a restart.</summary>
/// <remarks>A course is known by the name of its file, so its name on the screen and its place in the order can change.</remarks>
internal sealed class BestTimes
{
    private const string Times = "times";

    private readonly GameRecords records;

    /// <summary>Reads the times. Those from before the engine kept them are read from their old file, which stays as it is.</summary>
    public BestTimes(GameData data, SafePlayerFiles files)
    {
        records = GameRecords.Load(data, "records.json", files, [Times]);

        if (!records.HasFile)
        {
            AddOlderTimes(files.Read(BestTimesFile.FileName, BestTimesFile.Format));
        }
    }

    /// <summary>Gives the best time in seconds, or null when the course was never finished.</summary>
    /// <param name="courseFileName">The course's file, such as <c>courses/first-roll.json</c>.</param>
    public double? Get(string courseFileName)
    {
        return records.GetBest(Times, courseFileName);
    }

    /// <summary>Keeps a time if it is the best one for its course.</summary>
    /// <returns>Whether it is. The first time always is.</returns>
    public bool Offer(string courseFileName, double seconds)
    {
        return records.Offer(Times, seconds, courseFileName) == 0;
    }

    private void AddOlderTimes(BestTimesFile? file)
    {
        foreach ((string course, double seconds) in file?.Seconds ?? new Dictionary<string, double>())
        {
            records.AddOlder(Times, [new GameResult { Value = seconds }], course);
        }
    }
}

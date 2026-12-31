// 261230_code
// 261230_documentation
using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Menus;
using Shvlchck.Records;

namespace Shvlchck.Games.Breakout.Menus;

/// <summary>The player's settings and high scores, which are still there after a restart.</summary>
internal sealed class PlayerRecords
{
    private const string Scores = "scores";
    private const string Level = "level";

    private readonly SafePlayerFiles files;
    private readonly GameRecords records;

    /// <summary>
    /// Reads the settings and scores. Scores from before the engine kept them are read from their old file, which stays as it is.
    /// </summary>
    /// <param name="data">The game's data, which says how many high scores to keep.</param>
    /// <param name="files">Where the settings and high scores are.</param>
    /// <param name="newPlayerSettings">The settings of someone who never changed them.</param>
    public PlayerRecords(GameData data, SafePlayerFiles files, PlayerSettings newPlayerSettings)
    {
        this.files = files;
        Settings = new SettingsKeeper(files, newPlayerSettings);
        records = GameRecords.Load(data, "records.json", files, [Scores]);

        if (!records.HasFile)
        {
            IReadOnlyList<HighScore> older = files.Read(HighScoresFile.FileName, HighScoresFile.Format)?.Scores ?? [];
            records.AddOlder(Scores, older.Select(score => new GameResult { Value = score.Score, Details = WriteLevel(score.Level) }));
        }

        HighScores = ReadHighScores();
    }

    public SettingsKeeper Settings { get; }

    /// <summary>The best games, with the highest score first.</summary>
    public IReadOnlyList<HighScore> HighScores { get; private set; }

    /// <summary>The last thing that went wrong.</summary>
    public PlayerFileProblem Problem => files.Problem;

    /// <summary>Adds a game that ended, and saves the list if it is one of the best. A game without points never is.</summary>
    /// <returns>Its place, where 0 is the best, or null when it is not in the list.</returns>
    public int? AddScore(int score, int level)
    {
        if (score <= 0)
        {
            return null;
        }

        int? place = records.Offer(Scores, score, details: WriteLevel(level));
        HighScores = ReadHighScores();
        return place;
    }

    private static Dictionary<string, double> WriteLevel(int level)
    {
        return new Dictionary<string, double> { [Level] = level };
    }

    private HighScore[] ReadHighScores()
    {
        return [.. records.GetResults(Scores).Select(result => new HighScore { Score = (int)result.Value, Level = (int)(result.GetDetail(Level) ?? 1) })];
    }
}

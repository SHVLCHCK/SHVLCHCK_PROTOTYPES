// 261230_code
// 261230_documentation
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Records;

namespace Shvlchck.Games.Roadworks.Tracks;

/// <summary>The player's shortest lap and shortest race on each track, which are still there after a restart.</summary>
/// <remarks>A track is known by the name of its file, so its name on the screen and its place in the menu can change.</remarks>
internal sealed class BestTimes
{
    private const string Laps = "laps";
    private const string Races = "races";

    private readonly GameRecords records;

    /// <summary>Reads the times. Those from before the engine kept them are read from their old file, which stays as it is.</summary>
    public BestTimes(GameData data, SafePlayerFiles files)
    {
        records = GameRecords.Load(data, "records.json", files, [Laps, Races]);

        if (!records.HasFile)
        {
            AddOlderTimes(files.Read(BestTimesFile.FileName, BestTimesFile.Format));
        }
    }

    /// <summary>Gives the shortest lap in seconds, or null when there is none.</summary>
    /// <param name="trackFileName">The file of the track, such as <c>tracks/meadow-loop.json</c>.</param>
    public double? GetLap(string trackFileName)
    {
        return records.GetBest(Laps, trackFileName);
    }

    /// <summary>Gives the shortest race in seconds, or null when the player finished none with this number of laps.</summary>
    public double? GetRace(string trackFileName, int laps)
    {
        return records.GetBest(Races, NameRace(trackFileName, laps));
    }

    /// <summary>Keeps a lap time if it is the best one on its track.</summary>
    /// <returns>Whether it is. The first one always is.</returns>
    public bool OfferLap(string trackFileName, double seconds)
    {
        return records.Offer(Laps, seconds, trackFileName) == 0;
    }

    /// <summary>Keeps the time of a race if it is the best one on its track with this number of laps.</summary>
    /// <returns>Whether it is. The first one always is.</returns>
    public bool OfferRace(string trackFileName, int laps, double seconds)
    {
        return records.Offer(Races, seconds, NameRace(trackFileName, laps)) == 0;
    }

    /// <summary>Races with another number of laps cannot be compared, so each number is a part of the list for itself.</summary>
    private static string NameRace(string trackFileName, int laps)
    {
        return $"{trackFileName}, laps: {laps}";
    }

    private void AddOlderTimes(BestTimesFile? file)
    {
        foreach ((string track, double seconds) in file?.Seconds ?? new Dictionary<string, double>())
        {
            records.AddOlder(Laps, [new GameResult { Value = seconds }], track);
        }

        foreach (BestRace race in file?.Races ?? [])
        {
            records.AddOlder(Races, [new GameResult { Value = race.Seconds }], NameRace(race.Track, race.Laps));
        }
    }
}

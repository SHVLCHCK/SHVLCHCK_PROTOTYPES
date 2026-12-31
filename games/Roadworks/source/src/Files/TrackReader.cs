// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Scenery;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>A track and the file that it comes from.</summary>
/// <param name="FileName">Its file, such as <c>tracks/meadow-loop.json</c>. The best time of the track is kept under this name.</param>
/// <param name="File">What the file says.</param>
internal sealed record TrackEntry(string FileName, TrackFile File);

/// <summary>Reads the tracks and finds the mistakes in them that no schema can express.</summary>
internal static class TrackReader
{
    /// <summary>Reads all tracks. A mistake in any of them is found at the start, and not when the player chooses it.</summary>
    /// <exception cref="ShvlchckException">Thrown when a file is missing or a track has mistakes. It names all mistakes of the track.</exception>
    public static IReadOnlyList<TrackEntry> Read(GameData data, RoadsFile roads, LookFile look, SceneryFile scenery)
    {
        CheckBuildingSurfaces(roads);
        List<TrackEntry> tracks = [];

        foreach (string fileName in data.Read(TracksFile.FileName, TracksFile.Format).Tracks)
        {
            if (tracks.Any(track => track.FileName == fileName))
            {
                throw DataMistake.In(TracksFile.FileName, $"The track '{fileName}' is in the list more than once. Remove one of them.");
            }

            TrackFile file = data.Read(fileName, TrackFile.Format);
            Check(fileName, file, roads, look, scenery);
            tracks.Add(new TrackEntry(fileName, file));
        }

        return tracks;
    }

    private static void CheckBuildingSurfaces(RoadsFile roads)
    {
        foreach (string name in new[] { roads.Building.WallSurface, roads.Building.FenceSurface })
        {
            if (!roads.Surfaces.ContainsKey(name))
            {
                throw DataMistake.In(RoadsFile.FileName, DataMistake.DescribeUnknown("surface", name, roads.Surfaces.Keys));
            }
        }
    }

    private static void Check(string fileName, TrackFile file, RoadsFile roads, LookFile look, SceneryFile scenery)
    {
        List<string> mistakes = [.. RoadBuilder.FindMistakes(file.Road, roads.Building, [.. roads.Surfaces.Keys])];

        if (file.Road.Points.All(point => point.Name != file.Start.After))
        {
            mistakes.Add($"The start needs a point with the name '{file.Start.After}', and there is none.");
        }

        mistakes.AddRange(FindMistakes(file.Scenery, file.Road, look, scenery));

        if (mistakes.Count > 0)
        {
            throw DataMistake.In(fileName, string.Join("\n", mistakes));
        }
    }

    /// <summary>Finds names in the scenery that do not exist.</summary>
    private static IEnumerable<string> FindMistakes(SceneryPlan plan, RoadPlan road, LookFile look, SceneryFile scenery)
    {
        if (!look.Skies.ContainsKey(plan.Sky))
        {
            yield return DataMistake.DescribeUnknown("sky", plan.Sky, look.Skies.Keys);
        }

        if (!look.Fences.ContainsKey(plan.Fence))
        {
            yield return DataMistake.DescribeUnknown("fence", plan.Fence, look.Fences.Keys);
        }

        foreach (string kind in plan.GetKindNames().Distinct().Where(kind => !scenery.Kinds.ContainsKey(kind)))
        {
            yield return DataMistake.DescribeUnknown("kind of thing", kind, scenery.Kinds.Keys);
        }

        string[] pointNames = [.. road.Points.Select(point => point.Name).OfType<string>()];

        foreach (string? name in (plan.Rows ?? []).SelectMany(row => new[] { row.From, row.To }))
        {
            if (name is not null && !pointNames.Contains(name))
            {
                yield return DataMistake.DescribeUnknown("point of the road", name, pointNames);
            }
        }

        if ((plan.Rows ?? []).Any(row => row.Kinds.Count == 0) || (plan.Groups ?? []).Any(group => group.Kinds.Count == 0))
        {
            yield return "A row or a group of the scenery has an empty list of kinds. Name at least one kind.";
        }

        if ((plan.Groups ?? []).Any(group => group.To < group.From))
        {
            yield return "In a group of the scenery, 'to' is below 'from'.";
        }
    }
}

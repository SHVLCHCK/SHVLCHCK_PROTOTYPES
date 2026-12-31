// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Drawing.Instruments;

/// <summary>Where the places of a track are on its map. The map shows the track from above, and never turns.</summary>
internal sealed class TrackMapLayout
{
    private readonly Vector2 lowest;
    private readonly float unitsPerMeter;
    private readonly float border;

    /// <param name="line">The road.</param>
    /// <param name="settings">How large the map is.</param>
    public TrackMapLayout(RoadLine line, TrackMapSettings settings)
    {
        Vector2[] places = [.. line.Places.Select(place => Flatten(place.Middle))];
        lowest = places.Aggregate(Vector2.Min);
        Vector2 extent = places.Aggregate(Vector2.Max) - lowest;

        // The road, its edge and a car at the outermost place are still on the map.
        border = MathF.Max((settings.RoadWidth / 2f) + settings.EdgeWidth, settings.PlayerSize / 2f) + 1f;
        unitsPerMeter = MathF.Max(settings.Size - (border * 2f), 1f) / MathF.Max(extent.X, extent.Y);
        Size = (extent * unitsPerMeter) + new Vector2(border * 2f);
    }

    /// <summary>How large the map is, in the unit of the data file.</summary>
    public Vector2 Size { get; }

    /// <summary>Finds the place on the map, from its top left corner.</summary>
    public Vector2 GetPlace(Vector3 position)
    {
        return ((Flatten(position) - lowest) * unitsPerMeter) + new Vector2(border);
    }

    private static Vector2 Flatten(Vector3 position)
    {
        return new Vector2(position.X, position.Z);
    }
}

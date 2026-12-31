// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Scenery;

/// <summary>The lines from a driver's camera to the road ahead. Nothing beside the road may stand in them.</summary>
internal sealed class SightLines
{
    /// <summary>How far apart the places are from which the drivers look, in meters.</summary>
    private const float EyeGap = 6f;

    /// <summary>How far above the road the camera is when it is low, and how high the part of the road is that must be seen.</summary>
    private const float EyeHeight = 2f;
    private const float SeenHeight = 0.3f;

    /// <summary>How far ahead the road must be seen, in meters.</summary>
    private static readonly float[] SeenDistances = [15f, 25f, 35f, 45f, 55f];

    /// <summary>Where on the road the drivers and the seen places are, as shares of the way from the middle to the edge.</summary>
    private static readonly float[] Sides = [-0.8f, 0.8f];

    private readonly List<(Vector3 Eye, Vector3 Seen)> lines = [];

    public SightLines(RoadLine line)
    {
        for (float distance = 0f; distance < line.Length; distance += EyeGap)
        {
            foreach (float ahead in SeenDistances)
            {
                RoadPlace from = line.GetPlace(distance);
                RoadPlace to = line.GetPlace(distance + ahead);

                foreach (float side in Sides)
                {
                    lines.Add((GetPlace(from, side, EyeHeight), GetPlace(to, side, SeenHeight)));
                }
            }
        }
    }

    /// <summary>Whether a round thing hides a part of the road from a driver.</summary>
    /// <param name="foot">Where it stands.</param>
    /// <param name="radius">How far it goes to each side.</param>
    /// <param name="height">How high it is.</param>
    public bool AreHiddenBy(Vector3 foot, float radius, float height)
    {
        foreach ((Vector3 eye, Vector3 seen) in lines)
        {
            Vector2 way = new(seen.X - eye.X, seen.Z - eye.Z);
            Vector2 toFoot = new(foot.X - eye.X, foot.Z - eye.Z);
            float share = Math.Clamp(Vector2.Dot(way, toFoot) / way.LengthSquared(), 0f, 1f);

            if (Vector2.DistanceSquared(way * share, toFoot) < radius * radius
                && float.Lerp(eye.Y, seen.Y, share) < foot.Y + height)
            {
                return true;
            }
        }

        return false;
    }

    private static Vector3 GetPlace(RoadPlace place, float side, float height)
    {
        return place.Middle + (place.ToRight * place.HalfWidth * side) + new Vector3(0f, height, 0f);
    }
}

// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Games.Roadworks.Files;

namespace Shvlchck.Games.Roadworks.Scenery;

/// <summary>The shape of the country outside of the fence. No car goes there, so it is only a picture.</summary>
internal sealed class Backdrop
{
    /// <summary>How far the country begins below the foot of the fence, so that it never looks over it.</summary>
    private const float StepDown = 0.4f;

    /// <summary>Over how many meters the height of the fence turns into the height of the country.</summary>
    private const float MeetingDistance = 160f;

    private readonly IReadOnlyList<Vector3> outline;
    private readonly BackdropLook look;
    private readonly int seed;
    private readonly float usualHeight;
    private readonly Vector2 lowest;
    private readonly Vector2 highest;

    /// <param name="outline">The corners along the fence.</param>
    /// <param name="look">How high the hills are.</param>
    /// <param name="seed">Another number gives other hills.</param>
    public Backdrop(IReadOnlyList<Vector3> outline, BackdropLook look, int seed)
    {
        this.outline = outline;
        this.look = look;
        this.seed = seed;
        usualHeight = outline.Average(corner => corner.Y);
        lowest = new Vector2(outline.Min(corner => corner.X), outline.Min(corner => corner.Z));
        highest = new Vector2(outline.Max(corner => corner.X), outline.Max(corner => corner.Z));
    }

    public Vector2 Middle => (lowest + highest) / 2f;

    /// <summary>How far a place is outside of the fence. Inside, it is 0.</summary>
    public float GetDistance(Vector2 place)
    {
        return Vector2.Distance(place, Vector2.Clamp(place, lowest, highest));
    }

    /// <summary>The height of the country at a place outside of the fence.</summary>
    public float GetHeight(Vector2 place)
    {
        float distance = GetDistance(place);
        Vector2 fence = Vector2.Clamp(place, lowest, highest);
        float fenceHeight = outline.MinBy(corner => Vector2.DistanceSquared(new Vector2(corner.X, corner.Z), fence)).Y;
        float height = float.Lerp(fenceHeight, usualHeight, GetShare(distance / MeetingDistance)) - StepDown;
        float hills = (ValueNoise.GetRough(place / look.HillSize, seed) - 0.35f) * look.HillHeight * GetShare(distance / MeetingDistance);
        float mountains = ValueNoise.GetRough(place / look.MountainSize, seed + 7) * look.MountainHeight
            * GetShare((distance - look.MountainDistance) / look.MountainDistance);
        return height + hills + mountains;
    }

    private static float GetShare(float share)
    {
        return ValueNoise.Smooth(Math.Clamp(share, 0f, 1f));
    }
}

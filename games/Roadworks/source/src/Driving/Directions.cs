// 261227_code
// 261227_documentation
using System.Numerics;

namespace Shvlchck.Games.Roadworks.Driving;

/// <summary>
/// The few calculations with directions that computer drivers need. They are written out, because the ready ones of .NET may round
/// differently on another kind of computer, and the same race must end in the same way everywhere.
/// </summary>
internal static class Directions
{
    public static float GetLength(Vector3 way)
    {
        return MathF.Sqrt(GetShare(way, way));
    }

    /// <summary>How far a way goes in a direction. The direction has the length 1.</summary>
    public static float GetShare(Vector3 way, Vector3 direction)
    {
        return (way.X * direction.X) + (way.Y * direction.Y) + (way.Z * direction.Z);
    }

    /// <summary>The same direction with the length 1, or null when it points nowhere.</summary>
    public static Vector3? Normalize(Vector3 way)
    {
        float length = GetLength(way);
        return length > 0.0001f ? way / length : null;
    }
}

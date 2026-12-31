// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Physics;

namespace Shvlchck.Games.Roadworks.Scenery;

/// <summary>Finds the ground inside of the fence.</summary>
internal sealed class GroundFinder
{
    /// <summary>How far above the lowest ground the search begins, and how far it goes down, in meters.</summary>
    private const float SearchHeight = 1000f;

    private readonly PhysicsWorld world = new() { Gravity = Vector3.Zero };
    private readonly Surface ground;
    private readonly float start;

    /// <param name="ground">The ground.</param>
    /// <param name="walls">What stands on it.</param>
    /// <param name="lowestHeight">The height of the lowest ground.</param>
    public GroundFinder(Surface ground, Surface walls, float lowestHeight)
    {
        this.ground = ground;
        start = lowestHeight + SearchHeight;
        world.Add(ground);
        world.Add(walls);
    }

    /// <summary>The height of the ground at a place, or null when a building or a wall stands there, or when it is outside.</summary>
    public float? FindHeight(Vector2 place)
    {
        LineHit? hit = world.LookAlong(new Vector3(place.X, start, place.Y), -Vector3.UnitY, SearchHeight * 1.5f);
        return hit is LineHit found && found.Surface == ground ? found.Position.Y : null;
    }
}

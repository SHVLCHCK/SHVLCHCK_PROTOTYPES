// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Games.Roadworks.Art;

namespace Shvlchck.Games.Roadworks.Scenery;

/// <summary>Makes what a car bumps into: a simple pillar for each solid thing.</summary>
internal static class SolidThings
{
    private const int Sides = 6;

    /// <summary>How far a pillar goes into the ground, and how high it is at most. No car gets higher.</summary>
    private const float Depth = 1f;
    private const float MostHeight = 5f;

    /// <summary>Gives the triangles of all pillars. Their corners run counterclockwise, seen from outside.</summary>
    public static IEnumerable<(Vector3 First, Vector3 Second, Vector3 Third)> CreateTriangles(
        IEnumerable<PlacedThing> things, IReadOnlyDictionary<string, ThingKind> kinds)
    {
        foreach (PlacedThing thing in things)
        {
            ThingKind kind = kinds[thing.Kind];

            if (kind.SolidRadius is float radius)
            {
                foreach ((Vector3, Vector3, Vector3) triangle in CreatePillar(
                    thing.Position, radius * thing.Size, MathF.Min(kind.Height * thing.Size, MostHeight)))
                {
                    yield return triangle;
                }
            }
        }
    }

    /// <summary>Gives the triangles of one pillar.</summary>
    public static IEnumerable<(Vector3 First, Vector3 Second, Vector3 Third)> CreatePillar(Vector3 foot, float radius, float height)
    {
        Vector3 top = foot + new Vector3(0f, height, 0f);

        for (int side = 0; side < Sides; side++)
        {
            Vector3 way = GetWay(side) * radius;
            Vector3 next = GetWay(side + 1) * radius;
            Vector3 down = new(0f, -Depth, 0f);
            yield return (foot + way + down, foot + next + down, top + next);
            yield return (foot + way + down, top + next, top + way);
            yield return (top, top + way, top + next);
        }
    }

    private static Vector3 GetWay(int side)
    {
        (float sine, float cosine) = MathF.SinCos(side % Sides * MathF.Tau / Sides);
        return new Vector3(cosine, 0f, -sine);
    }
}

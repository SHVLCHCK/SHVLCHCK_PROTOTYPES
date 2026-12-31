// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Scenery;
using Shvlchck.Graphics;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Makes the pictures of the walls beside a road and of what stands along the fence.</summary>
internal static class WallMesh
{
    private const int NoiseSeed = 31;

    /// <summary>How thick a hedge is, and how deep it goes into the ground, in meters.</summary>
    private const float HedgeThickness = 1.4f;
    private const float HedgeDepth = 3f;

    /// <summary>Draws walls in the light and dark bands of their surface.</summary>
    public static void AddWalls(MeshCorners corners, IEnumerable<LandTriangle> walls, IReadOnlyDictionary<string, RoadSurface> surfaces)
    {
        foreach (LandTriangle triangle in walls)
        {
            RoadSurface surface = surfaces[triangle.Surface];
            Color color = triangle.IsDark ? surface.DarkColor : surface.LightColor;
            corners.Add(triangle.First, color);
            corners.Add(triangle.Second, color);
            corners.Add(triangle.Third, color);
        }
    }

    /// <summary>Draws a hedge or a wall along the outside of the land.</summary>
    /// <param name="corners">Where to add it.</param>
    /// <param name="outline">The corners along the outside of the ground, counterclockwise.</param>
    /// <param name="height">How high it is.</param>
    /// <param name="look">Its colors, and how even it is.</param>
    public static void AddFence(MeshCorners corners, IReadOnlyList<Vector3> outline, float height, FenceLook look)
    {
        Vector3 middle = outline.Aggregate(Vector3.Add) / outline.Count;

        for (int index = 0; index < outline.Count; index++)
        {
            Post post = GetPost(outline[index]);
            Post next = GetPost(outline[(index + 1) % outline.Count]);

            // Seen from inside, the next post is on the left.
            AddSide(next.InnerFoot, post.InnerFoot, post.InnerTop, next.InnerTop);
            corners.AddQuad(next.InnerTop, post.InnerTop, post.OuterTop, next.OuterTop, look.Top);
            AddSide(post.OuterFoot, next.OuterFoot, next.OuterTop, post.OuterTop);
        }

        Post GetPost(Vector3 place)
        {
            float bump = ValueNoise.GetRough(new Vector2(place.X, place.Z) / 9f, NoiseSeed) * look.Bumps;
            Vector3 up = new(0f, height + bump, 0f);
            Vector3 down = new(0f, -HedgeDepth, 0f);
            Vector3 outward = Vector3.Normalize((place - middle) with { Y = 0f }) * HedgeThickness;
            return new Post(place + down, place + up, place + outward + down, place + outward + up);
        }

        void AddSide(Vector3 leftFoot, Vector3 rightFoot, Vector3 rightTop, Vector3 leftTop)
        {
            corners.Add(leftFoot, look.Bottom);
            corners.Add(rightFoot, look.Bottom);
            corners.Add(rightTop, look.Top);
            corners.Add(leftFoot, look.Bottom);
            corners.Add(rightTop, look.Top);
            corners.Add(leftTop, look.Top);
        }
    }

    /// <summary>A place along the hedge.</summary>
    private readonly record struct Post(Vector3 InnerFoot, Vector3 InnerTop, Vector3 OuterFoot, Vector3 OuterTop);
}

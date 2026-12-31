// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Which way the ground faces at each of its corners, so that hills look round in the light and not folded.</summary>
internal sealed class GroundNormals
{
    private readonly Dictionary<Vector3, Vector3> sums = [];

    public GroundNormals(IEnumerable<LandTriangle> ground)
    {
        foreach (LandTriangle triangle in ground)
        {
            // Large triangles count more, because the length of this vector is twice their area.
            Vector3 facing = Vector3.Cross(triangle.Second - triangle.First, triangle.Third - triangle.First);
            Add(triangle.First, facing);
            Add(triangle.Second, facing);
            Add(triangle.Third, facing);
        }
    }

    /// <summary>Gives the direction at a corner of the ground. Anywhere else, it is straight up.</summary>
    public Vector3 Get(Vector3 corner)
    {
        return sums.TryGetValue(corner, out Vector3 sum) ? Vector3.Normalize(sum) : Vector3.UnitY;
    }

    private void Add(Vector3 corner, Vector3 facing)
    {
        sums[corner] = sums.GetValueOrDefault(corner) + facing;
    }
}

// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Games.Roadworks.Art;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Scenery;

/// <summary>Says where the arch over the start line stands.</summary>
internal static class StartArch
{
    /// <summary>How far the middle of each tower is from the middle of the road.</summary>
    public static float GetReach(RoadPlace line, float edgeWidth, ArchLook look)
    {
        return line.HalfWidth + edgeWidth + look.Distance + (look.TowerWidth / 2f);
    }

    /// <summary>Where the two towers stand, at the height of the road.</summary>
    public static IEnumerable<Vector3> GetFeet(RoadPlace line, float edgeWidth, ArchLook look)
    {
        Vector3 toSide = line.ToRight * GetReach(line, edgeWidth, look);
        return [line.Middle - toSide, line.Middle + toSide];
    }
}

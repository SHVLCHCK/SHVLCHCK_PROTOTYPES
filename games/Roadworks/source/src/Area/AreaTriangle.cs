// 261226_code
// 261226_documentation
using System.Numerics;

namespace Shvlchck.Games.Roadworks.Area;

/// <summary>What a triangle of the test area belongs to.</summary>
internal enum AreaPart
{
    LightGround,
    DarkGround,
    LightRoughGround,
    DarkRoughGround,
    Wall,
}

/// <summary>A triangle of the test area. Seen from its front, the corners run counterclockwise.</summary>
internal readonly record struct AreaTriangle(Vector3 First, Vector3 Second, Vector3 Third, AreaPart Part);

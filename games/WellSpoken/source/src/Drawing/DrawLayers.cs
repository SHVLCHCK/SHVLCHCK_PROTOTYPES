// 261228_code
// 261228_documentation
namespace Shvlchck.Games.WellSpoken.Drawing;

/// <summary>What covers what on the stage. The layers of a painted place come first, from 0.</summary>
internal static class DrawLayers
{
    public const int People = 100;
    public const int Air = 110;
    public const int Jars = 120;
    public const int Pieces = 130;

    /// <summary>The first of the layers of a place that are in front of the people, such as a branch.</summary>
    public const int InFront = 140;
}

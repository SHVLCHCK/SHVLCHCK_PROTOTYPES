// 261227_code
// 261227_documentation
using System.Numerics;

namespace Shvlchck.Games.Roadworks.Scenery;

/// <summary>Something that stands beside a road.</summary>
/// <param name="Kind">The name of its kind.</param>
/// <param name="Position">Where it stands on the ground.</param>
/// <param name="Around">How far it is turned to the left, seen from above, in radians.</param>
/// <param name="Size">How much larger it is than its kind says.</param>
/// <param name="Look">A number that decides which of the colors and shapes of its kind it has.</param>
/// <param name="IsMirrored">Whether left and right are swapped, as for a sign in a corner to the left.</param>
internal readonly record struct PlacedThing(string Kind, Vector3 Position, float Around, float Size, int Look, bool IsMirrored)
{
    /// <summary>Brings the shape of its kind to its place.</summary>
    public Matrix4x4 GetPlace()
    {
        return Matrix4x4.CreateScale(IsMirrored ? -Size : Size, Size, Size)
            * Matrix4x4.CreateRotationY(Around)
            * Matrix4x4.CreateTranslation(Position);
    }
}

// 261227_code
// 261227_documentation
using System.Numerics;

namespace Shvlchck.Games.Roadworks.Scenery;

/// <summary>Numbers that change smoothly from place to place and look random, for hills and for colors.</summary>
/// <remarks>The same place always gives the same number, on every computer.</remarks>
internal static class ValueNoise
{
    /// <summary>Gives the number at a place.</summary>
    /// <param name="place">The place. The number changes from one whole step to the next.</param>
    /// <param name="seed">Another seed gives other numbers.</param>
    /// <returns>A number from 0 to 1.</returns>
    public static float Get(Vector2 place, int seed)
    {
        (float left, float top) = (MathF.Floor(place.X), MathF.Floor(place.Y));
        (int column, int row) = ((int)left, (int)top);
        float across = Smooth(place.X - left);
        float down = Smooth(place.Y - top);
        float upper = float.Lerp(GetCorner(column, row, seed), GetCorner(column + 1, row, seed), across);
        float lower = float.Lerp(GetCorner(column, row + 1, seed), GetCorner(column + 1, row + 1, seed), across);
        return float.Lerp(upper, lower, down);
    }

    /// <summary>Gives a number that also has finer changes: half as strong, over half the way.</summary>
    /// <returns>A number from 0 to 1.</returns>
    public static float GetRough(Vector2 place, int seed)
    {
        const float FineShare = 1f / 3f;
        return (Get(place, seed) * (1f - FineShare)) + (Get(place * 2f, seed + 1) * FineShare);
    }

    /// <summary>Lets a share from 0 to 1 begin and end slowly.</summary>
    public static float Smooth(float share)
    {
        return share * share * (3f - (2f * share));
    }

    /// <summary>Mixes the bits of the three numbers, so that neighbors have nothing to do with each other.</summary>
    private static float GetCorner(int column, int row, int seed)
    {
        unchecked
        {
            uint mixed = ((uint)column * 0x8DA6B343u) ^ ((uint)row * 0xD8163841u) ^ ((uint)seed * 0xCB1AB31Fu);
            mixed = (mixed ^ (mixed >> 15)) * 0x2C1B3C6Du;
            mixed = (mixed ^ (mixed >> 12)) * 0x297A2D39u;
            mixed ^= mixed >> 15;
            return (mixed >> 8) / (float)0xFFFFFF;
        }
    }
}

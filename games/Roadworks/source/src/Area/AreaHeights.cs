// 261226_code
// 261226_documentation
using Shvlchck.Games.Roadworks.Files;

namespace Shvlchck.Games.Roadworks.Area;

/// <summary>Says how high the ground of the test area is at each place.</summary>
internal sealed class AreaHeights(AreaFile file)
{
    /// <summary>The height at a corner of the fields. Hills, curves, ramps and bumps are added up.</summary>
    /// <param name="column">The number of the corner from the left.</param>
    /// <param name="row">The number of the corner from the far side.</param>
    public float GetHeight(int column, int row)
    {
        float x = GetPlace(column);
        float z = GetPlace(row);
        float height = 0f;

        foreach (AreaHill hill in file.Hills)
        {
            height += GetHeightOf(hill, x, z);
        }

        foreach (AreaBankedCurve curve in file.BankedCurves)
        {
            height += GetHeightOf(curve, x, z);
        }

        foreach (AreaRamp ramp in file.Ramps)
        {
            height += GetHeightOf(ramp, x, z);
        }

        foreach (AreaRoughPlace rough in file.RoughPlaces)
        {
            height += IsIn(rough, x, z) ? rough.BumpHeight * GetRandomShare(column, row) : 0f;
        }

        return height;
    }

    /// <summary>Where a line between two fields is, from the left or from the far side.</summary>
    public float GetPlace(int line)
    {
        return (line * file.FieldSize) - (file.Fields * file.FieldSize / 2f);
    }

    public bool IsRough(float x, float z)
    {
        return file.RoughPlaces.Any(rough => IsIn(rough, x, z));
    }

    private static float GetHeightOf(AreaHill hill, float x, float z)
    {
        float share = 1f - (GetSquare(x - hill.X, z - hill.Z) / (hill.Radius * hill.Radius));
        return share > 0f ? hill.Height * share * share : 0f;
    }

    private static float GetHeightOf(AreaBankedCurve curve, float x, float z)
    {
        float distance = MathF.Sqrt(GetSquare(x - curve.X, z - curve.Z));
        float rising = Math.Clamp((distance - curve.InnerRadius) / (curve.OuterRadius - curve.InnerRadius), 0f, 1f);
        float falling = Math.Clamp(1f - ((distance - curve.OuterRadius) / curve.FallWidth), 0f, 1f);
        float end = Math.Clamp((curve.Z - z) / curve.EndLength, 0f, 1f);
        return curve.Height * rising * rising * Smooth(falling) * Smooth(end);
    }

    private static float GetHeightOf(AreaRamp ramp, float x, float z)
    {
        float share = (ramp.Z - z) / ramp.Length;
        bool isOnRamp = MathF.Abs(x - ramp.X) <= ramp.Width / 2f && share is >= 0f and <= 1f;
        return isOnRamp ? ramp.Height * share : 0f;
    }

    private static bool IsIn(AreaRoughPlace rough, float x, float z)
    {
        return MathF.Abs(x - rough.X) < rough.Width / 2f && MathF.Abs(z - rough.Z) < rough.Length / 2f;
    }

    private static float GetSquare(float x, float z)
    {
        return (x * x) + (z * z);
    }

    /// <summary>Begins and ends flat, so that the ground has no sharp bend there.</summary>
    private static float Smooth(float share)
    {
        return share * share * (3f - (2f * share));
    }

    /// <summary>A number from 0 to 1 that looks like chance, but is always the same for the same corner.</summary>
    private static float GetRandomShare(int column, int row)
    {
        uint mixed = unchecked(((uint)column * 73856093u) ^ ((uint)row * 19349663u));
        mixed = unchecked((mixed ^ (mixed >> 13)) * 1540483477u);
        return ((mixed ^ (mixed >> 15)) & 0xFFFF) / 65535f;
    }
}

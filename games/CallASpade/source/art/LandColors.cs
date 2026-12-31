// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.CallASpade.Art;

/// <summary>The colors of the land behind a tool.</summary>
internal sealed record LandColors
{
    public static LandColors SnowyEvening { get; } = new()
    {
        Sky = [Hex(0x24407a), Hex(0x345a9a), Hex(0x4f7fb8), Hex(0x86aed0), Hex(0xf0c9a0)],
        HasStars = true,
        FarHill = Hex(0x5a78ad), FarHillLight = Hex(0x86a4cf),
        Field = Hex(0xe9f1fb), FieldShade = Hex(0xa9bde0),
        EarthDark = Hex(0x45332c), Earth = Hex(0x6b4a36), EarthLight = Hex(0x93694a),
    };

    public static LandColors Quarry { get; } = new()
    {
        Sky = [Hex(0xf0a030), Hex(0xf6b545), Hex(0xfbca62), Hex(0xfddd86), Hex(0xfeefb4)],
        IsRocky = true,
        Roughness = 5f,
        FarHill = Hex(0xc98a4e), FarHillLight = Hex(0xe6ac6a),
        Field = Hex(0xe0b27a), FieldShade = Hex(0xb98552),
        EarthDark = Hex(0x5e4a3c), Earth = Hex(0x877060), EarthLight = Hex(0xb39c86),
    };

    public static LandColors GardenAtNight { get; } = new()
    {
        Sky = [Hex(0x2c1238), Hex(0x43194f), Hex(0x5d2463), Hex(0x7d3473), Hex(0xa04d80)],
        HasStars = true,
        FarHill = Hex(0x3a1c4a), FarHillLight = Hex(0x573066),
        Field = Hex(0x56385c), FieldShade = Hex(0x3b2442),
        EarthDark = Hex(0x25161f), Earth = Hex(0x3f2832), EarthLight = Hex(0x644350),
    };

    /// <summary>From the top to the horizon.</summary>
    public required IReadOnlyList<Color> Sky { get; init; }

    public bool HasStars { get; init; }

    public bool IsRocky { get; init; }

    /// <summary>How high the far hills are.</summary>
    public float Roughness { get; init; } = 3f;

    public required Color FarHill { get; init; }

    public required Color FarHillLight { get; init; }

    public required Color Field { get; init; }

    public required Color FieldShade { get; init; }

    public required Color EarthDark { get; init; }

    public required Color Earth { get; init; }

    public required Color EarthLight { get; init; }

    private static Color Hex(int color)
    {
        return Palette.FromHex(color);
    }
}

// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art;

/// <summary>
/// The colors of the cards. The three tools differ in brightness as well as in color, so that people who see red and green alike can
/// tell them apart, and each has its own shape too.
/// </summary>
internal static class Palette
{
    public static readonly Color Paper = FromBytes(0xf6, 0xee, 0xdb);
    public static readonly Color PaperShade = FromBytes(0xe0, 0xd2, 0xb4);
    public static readonly Color Ink = FromBytes(0x2a, 0x1e, 0x18);
    public static readonly Color Night = FromBytes(0x1d, 0x1a, 0x2b);
    public static readonly Color Shovel = FromBytes(0x3f, 0x7f, 0xbf);
    public static readonly Color Pick = FromBytes(0xe0, 0x86, 0x1c);
    public static readonly Color Hoe = FromBytes(0xb0, 0x5c, 0xae);
    public static readonly Color Handle = FromBytes(0x7a, 0x4e, 0x2c);
    public static readonly Color Special = FromBytes(0x3d, 0x3a, 0x44);
    public static readonly Color Honey = FromBytes(0xf2, 0xab, 0x22);
    public static readonly Color HoneyShade = FromBytes(0xb8, 0x6d, 0x12);
    public static readonly Color Earth = FromBytes(0x7b, 0x55, 0x36);
    public static readonly Color EarthLight = FromBytes(0xa4, 0x78, 0x4e);
    public static readonly Color Steel = FromBytes(0x8d, 0x97, 0xa4);
    public static readonly Color Wing = FromBytes(0xc4, 0xdc, 0xea);
    public static readonly Color Back = FromBytes(0x8c, 0x2f, 0x2b);
    public static readonly Color BackLight = FromBytes(0xc7, 0x5a, 0x45);

    /// <summary>Gives the color of a number such as 0x1f5fa8.</summary>
    public static Color FromHex(int color)
    {
        return FromBytes(color >> 16, (color >> 8) & 0xff, color & 0xff);
    }

    public static Color FromBytes(int red, int green, int blue)
    {
        return new Color(red / 255f, green / 255f, blue / 255f);
    }

    /// <summary>Makes all colors of a material from one. Light is warm and shadows are cold, as in a room with a fire.</summary>
    public static Ramp CreateRamp(Color color)
    {
        Color warm = FromBytes(0xff, 0xe6, 0xb0);
        return new Ramp(
            Color.Blend(color, Night, 0.72f),
            Color.Blend(color, Night, 0.36f),
            color,
            Color.Blend(color, warm, 0.28f),
            Color.Blend(color, warm, 0.6f));
    }
}

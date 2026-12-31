// 261228_code
// 261227_documentation
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art.Guests;

/// <summary>The materials of the guests. They are the same as in Turned Earth, where these people are drawn much smaller.</summary>
internal static class GuestColors
{
    public static readonly Ramp Skin = Create(0x6e3527, 0xc07c5e, 0xe8b08e, 0xfbd6b6);
    public static readonly Ramp BlueCloth = Create(0x152a4a, 0x2c5186, 0x4274b4, 0x74a4d8);
    public static readonly Ramp WhiteCloth = Create(0x77788a, 0xbfc1cd, 0xeceaee, 0xffffff);
    public static readonly Ramp RedCloth = Create(0x541416, 0x94262a, 0xcb3f3c, 0xec7466);
    public static readonly Ramp BrownHair = Create(0x24140f, 0x48291b, 0x6d4229, 0x99643f);
    public static readonly Ramp CreamCloth = Create(0x6e5f48, 0xbda988, 0xe2d3b2, 0xf8efd8);
    public static readonly Ramp OliveCloth = Create(0x26280f, 0x4b4e22, 0x6d7032, 0x929549);
    public static readonly Ramp Straw = Create(0x6b4a1c, 0xb0822f, 0xdeb354, 0xf8da8c);
    public static readonly Ramp Leather = Create(0x1a1110, 0x3a2620, 0x5a3c2e, 0x805a44);
    public static readonly Ramp LeatherApron = Create(0x1d120e, 0x3e2a20, 0x5e4231, 0x846249);
    public static readonly Ramp RustCloth = Create(0x451a0c, 0x84381c, 0xb4552c, 0xdc8450);
    public static readonly Ramp BlackHair = Create(0x0f0c14, 0x1c1a22, 0x2f2c36, 0x54505c);
    public static readonly Ramp WhiteHair = Create(0x6c6a78, 0xa9a7b4, 0xd6d4dc, 0xf6f5f7);
    public static readonly Ramp PurpleCloth = Create(0x2c1440, 0x542a78, 0x7a45a4, 0xa878cc);
    public static readonly Ramp PurpleShawl = Create(0x2c1440, 0x47236a, 0x663890, 0x9164b8);
    public static readonly Ramp GreyCloth = Create(0x1c1c24, 0x3c3d49, 0x5a5c6a, 0x80828f);
    public static readonly Ramp Wood = Create(0x2e1712, 0x6b3a26, 0xa05f3a, 0xcf8f58);
    public static readonly Ramp BadgerFur = Create(0x0f0c14, 0x1e1a24, 0x332e3a, 0x544d5c);
    public static readonly Ramp BadgerMantle = Create(0x5c5757, 0xa39c94, 0xd6cfc2, 0xf7f2e6);
    public static readonly Ramp BadgerNose = Create(0x0f0c14, 0x241c22, 0x4a3c42, 0x8d7a80);
    public static readonly Ramp Tusk = Create(0x6b5a3c, 0xc7b48c, 0xefe3c4, 0xfffaea);

    private static Ramp Create(int line, int dark, int middle, int light)
    {
        return Ramp.FromHex(line, dark, middle, light, shine: light);
    }
}

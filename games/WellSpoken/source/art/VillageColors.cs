// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>The materials of the people. They are those of the other games in this village, with one brighter tone more.</summary>
internal static class VillageColors
{
    public static readonly Ramp Skin = Ramp.FromHex(0x6e3527, 0xc07c5e, 0xe8b08e, 0xfbd6b6, 0xffe6cc);
    public static readonly Ramp HeroineSkin = Ramp.FromHex(0x6e3527, 0xb56f52, 0xe3a583, 0xf8cfae, 0xffe2c6);
    public static readonly Ramp HeroineHair = Ramp.FromHex(0x0f0c14, 0x1d1721, 0x30262f, 0x5c4650, 0x8a6b70);
    public static readonly Ramp Shirt = Ramp.FromHex(0x2c2422, 0x57483f, 0x8a7566, 0xb39d8a, 0xcdb9a4);
    public static readonly Ramp Trousers = Ramp.FromHex(0x1a1a26, 0x383a4e, 0x5a5f7c, 0x838aa8, 0xa0a7c2);
    public static readonly Ramp Belt = Ramp.FromHex(0x0f0c14, 0x1f1a20, 0x3b3034, 0x6b5650, 0x8d7468);
    public static readonly Ramp Metal = Ramp.FromHex(0x14151c, 0x3c4150, 0x79839a, 0xcfd6e0, 0xf4f7fa);

    public static readonly Ramp SmithSkin = Ramp.FromHex(0x6a3222, 0xb06a4c, 0xdb9d7a, 0xf3c6a4, 0xffdcc0);
    public static readonly Ramp OldSkin = Ramp.FromHex(0x73402f, 0xc48a6c, 0xebbd9e, 0xfbdcc2, 0xffeadb);
    public static readonly Ramp BlueCloth = Ramp.FromHex(0x152a4a, 0x2c5186, 0x4274b4, 0x74a4d8, 0x9cc2ea);
    public static readonly Ramp WhiteCloth = Ramp.FromHex(0x77788a, 0xb7b9c8, 0xe2e0e8, 0xf8f7fa, 0xffffff);
    public static readonly Ramp RedCloth = Ramp.FromHex(0x541416, 0x94262a, 0xcb3f3c, 0xec7466, 0xf79c8c);
    public static readonly Ramp BrownHair = Ramp.FromHex(0x24140f, 0x48291b, 0x6d4229, 0x99643f, 0xb98356);
    public static readonly Ramp CreamCloth = Ramp.FromHex(0x6e5f48, 0xbda988, 0xe2d3b2, 0xf5ebd2, 0xfffaea);
    public static readonly Ramp OliveCloth = Ramp.FromHex(0x26280f, 0x4b4e22, 0x6d7032, 0x929549, 0xb0b368);
    public static readonly Ramp Straw = Ramp.FromHex(0x6b4a1c, 0xb0822f, 0xdeb354, 0xf4d17c, 0xfde7a8);
    public static readonly Ramp Leather = Ramp.FromHex(0x1a1110, 0x3a2620, 0x5a3c2e, 0x805a44, 0xa07860);
    public static readonly Ramp RustCloth = Ramp.FromHex(0x451a0c, 0x84381c, 0xb4552c, 0xd67a46, 0xec9c66);
    public static readonly Ramp BlackHair = Ramp.FromHex(0x0f0c14, 0x1c1a22, 0x2f2c36, 0x54505c, 0x77727e);
    public static readonly Ramp WhiteHair = Ramp.FromHex(0x6c6a78, 0xa9a7b4, 0xd6d4dc, 0xf0eff3, 0xffffff);
    public static readonly Ramp PurpleCloth = Ramp.FromHex(0x2c1440, 0x542a78, 0x7a45a4, 0xa070c6, 0xbf98dc);
    public static readonly Ramp PurpleShawl = Ramp.FromHex(0x26103a, 0x47236a, 0x663890, 0x8c5cb2, 0xaa80ca);
    public static readonly Ramp GreenCloth = Ramp.FromHex(0x0e3a22, 0x1f6b3a, 0x2f9a50, 0x68c274, 0x93d996);
    public static readonly Ramp YellowCloth = Ramp.FromHex(0x6b4410, 0xc08a20, 0xedb834, 0xfad662, 0xffea98);
    public static readonly Ramp BrownCloth = Ramp.FromHex(0x2e1a10, 0x5c3b26, 0x80573a, 0xa67a54, 0xc0966e);
    public static readonly Ramp BadgerFur = Ramp.FromHex(0x0f0c14, 0x1e1a24, 0x332e3a, 0x524b5a, 0x716979);
    public static readonly Ramp BadgerSnout = Ramp.FromHex(0x0f0c14, 0x2b2631, 0x453f4e, 0x665f70, 0x857d8f);
    public static readonly Ramp BadgerMantle = Ramp.FromHex(0x5c5757, 0xa39c94, 0xd0c8ba, 0xefe8d9, 0xfffaee);
    public static readonly Ramp BadgerNose = Ramp.FromHex(0x0f0c14, 0x241c22, 0x4a3c42, 0x7d6b71, 0xb09ea4);
    public static readonly Ramp Tusk = Ramp.FromHex(0x6b5a3c, 0xc7b48c, 0xefe3c4, 0xfffaea, 0xffffff);
    public static readonly Ramp Gold = Ramp.FromHex(0x6e4712, 0xa06c1e, 0xd9a036, 0xf6d272, 0xfff0b8);

    /// <summary>The color that lines around people come close to.</summary>
    private static readonly Color Night = Ramp.FromHex(0x15121f, 0, 0, 0, 0).Line;

    /// <summary>Chooses the line beside a color: almost black, with a little of the color, so that it is softer inside a person.</summary>
    public static Color ChooseOutline(Color beside)
    {
        return Color.Blend(beside, Night, 0.78f);
    }

    /// <summary>Gives the color of a number such as 0x1f5fa8.</summary>
    public static Color FromHex(int color)
    {
        return Ramp.FromHex(color, 0, 0, 0, 0).Line;
    }
}

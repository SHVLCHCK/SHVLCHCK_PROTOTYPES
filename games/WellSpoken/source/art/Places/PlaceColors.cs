// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art.Places;

/// <summary>The materials of the places. They are close to those of Deep Sett and Call a Spade, and a little paler than the people in front.</summary>
internal static class PlaceColors
{
    public static readonly Ramp Sky = Ramp.FromHex(0x5f9cc4, 0x7db3d2, 0x9dc8dd, 0xbfdde6, 0xe0eeec);
    public static readonly Ramp Cloud = Ramp.FromHex(0xa9c6d6, 0xc4d8e0, 0xdde8ea, 0xf1f4f0, 0xfdfbf4);
    public static readonly Ramp FarHill = Ramp.FromHex(0x5e8a86, 0x6d9a8e, 0x7ea998, 0x93b9a2, 0xaac9ae);
    public static readonly Ramp NearHill = Ramp.FromHex(0x3f6a4c, 0x527f54, 0x67935c, 0x7da667, 0x98ba78);
    public static readonly Ramp Meadow = Ramp.FromHex(0x3a5c33, 0x55803f, 0x6f9a4b, 0x88b05a, 0xa6c872);
    public static readonly Ramp Path = Ramp.FromHex(0x5f4c38, 0x86704f, 0xa48c66, 0xbda67e, 0xd3c099);
    public static readonly Ramp Leaf = Ramp.FromHex(0x1d3b2a, 0x2e5b38, 0x437b43, 0x6fa453, 0x98c26c);
    public static readonly Ramp Blossom = Ramp.FromHex(0x8a5a6e, 0xc48a9c, 0xe6b8c2, 0xf6dcdc, 0xfff4f0);
    public static readonly Ramp Wood = Ramp.FromHex(0x2e1a14, 0x5d3d2a, 0x83593b, 0xaa7d55, 0xc79c70);
    public static readonly Ramp OldWood = Ramp.FromHex(0x231613, 0x43302a, 0x62493c, 0x826453, 0xa08270);
    public static readonly Ramp Timber = Ramp.FromHex(0x1f1210, 0x3a231b, 0x553526, 0x744c35, 0x926447);
    public static readonly Ramp Plaster = Ramp.FromHex(0x7e6c58, 0xc3af90, 0xe2d3b4, 0xf2e8d0, 0xfcf6e6);
    public static readonly Ramp RedRoof = Ramp.FromHex(0x4c1f1e, 0x803730, 0xa64f3f, 0xc87358, 0xdf9474);
    public static readonly Ramp BlueRoof = Ramp.FromHex(0x1f2b42, 0x374c6b, 0x4c6789, 0x7390ae, 0x9ab4ca);
    public static readonly Ramp Stone = Ramp.FromHex(0x38373f, 0x5f6069, 0x83858c, 0xaeb0b2, 0xcfd0cc);
    public static readonly Ramp Glass = Ramp.FromHex(0x1f2f40, 0x35536b, 0x5688a0, 0x8fbccb, 0xc9e6e8);
    public static readonly Ramp Rope = Ramp.FromHex(0x4a3a24, 0x8a7148, 0xb99c68, 0xd9c292, 0xefe0b8);
    public static readonly Ramp Iron = Ramp.FromHex(0x1d1e26, 0x40444f, 0x666d7a, 0x99a2ae, 0xc4ccd4);
    public static readonly Ramp Mud = Ramp.FromHex(0x1f1a18, 0x3a2d26, 0x574438, 0x77604e, 0x9c8168);
    public static readonly Ramp Water = Ramp.FromHex(0x1f4c70, 0x38759f, 0x4f9ac0, 0x8cc8dc, 0xd2f0f2);

    // The well gets older with its depth.
    public static readonly Ramp CutStone = Ramp.FromHex(0x2f2a2c, 0x565051, 0x7d7672, 0xa39a90, 0xc4bbac);
    public static readonly Ramp FieldStone = Ramp.FromHex(0x2a2526, 0x4d4543, 0x716660, 0x96887b, 0xb8a995);
    public static readonly Ramp OldStone = Ramp.FromHex(0x22212a, 0x3f404d, 0x5d6170, 0x818897, 0xa6aeb8);
    public static readonly Ramp Clay = Ramp.FromHex(0x251a1c, 0x46312d, 0x68493e, 0x8b6552, 0xaf866c);
    public static readonly Ramp BlueClay = Ramp.FromHex(0x1c1e29, 0x343a49, 0x4d5767, 0x6c7a88, 0x92a1a9);
    public static readonly Ramp Earth = Ramp.FromHex(0x14100f, 0x241b19, 0x362924, 0x4b3a31, 0x655042);
    public static readonly Ramp Root = Ramp.FromHex(0x2b1d1c, 0x5a4235, 0x80624b, 0xa18162, 0xc0a180);
    public static readonly Ramp Moss = Ramp.FromHex(0x1f3324, 0x35522f, 0x50733a, 0x739649, 0x9bb865);

    public static readonly Ramp Wall = Ramp.FromHex(0x5a4436, 0x84684f, 0x9c7c5e, 0xb39272, 0xcbad8a);
    public static readonly Ramp Brick = Ramp.FromHex(0x2e1614, 0x6a2f25, 0x964434, 0xb9634a, 0xd48668);
    public static readonly Ramp Curtain = Ramp.FromHex(0x4a1620, 0x75242e, 0x96333a, 0xb5504f, 0xcf7468);
    public static readonly Ramp Herb = Ramp.FromHex(0x1c2a1c, 0x3c5a34, 0x587f46, 0x84a862, 0xa9c67f);
    public static readonly Ramp Pot = Ramp.FromHex(0x3a1c14, 0x8a4a30, 0xb96a42, 0xdd935f, 0xf0b684);
    public static readonly Ramp Honey = Ramp.FromHex(0x6e4712, 0xb0761a, 0xe0a22e, 0xf8cd5c, 0xfff0b8);
    public static readonly Ramp Snow = Ramp.FromHex(0x7c8fb4, 0xa6b7d2, 0xc9d6e6, 0xe6eef5, 0xffffff);
    public static readonly Ramp Den = Ramp.FromHex(0x1a1319, 0x332529, 0x503a38, 0x6f5349, 0x91705f);

    public static readonly Color Dark = VillageColors.FromHex(0x120d11);
    public static readonly Color MoonLight = VillageColors.FromHex(0xf4f1dc);
    public static readonly Color FireLight = VillageColors.FromHex(0xffc85a);
}

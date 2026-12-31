// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.WellSpoken.Art.People;

/// <summary>The smith: as broad as a door, bald, with a black beard, a rust red shirt and a leather apron.</summary>
internal sealed class Smith : Person
{
    private static readonly Ramp Skin = VillageColors.SmithSkin;
    private static readonly Ramp Beard = VillageColors.BlackHair;
    private static readonly Ramp Shirt = VillageColors.RustCloth;
    private static readonly Ramp Apron = VillageColors.Leather;

    public override string Name => "smith";

    public override float HipsY => 60f;

    public override float ShouldersY => 190f;

    public override float NeckY => 220f;

    protected override EyeLook Eyes { get; } = new()
    {
        X = 12.5f, Y = 262f, Z = 21f, HalfWidth = 6f, Above = 4f, Below = 3f, IrisRadius = 3.2f, OuterLift = 0f,
        Iris = VillageColors.FromHex(0x4a3222), IrisLight = VillageColors.FromHex(0x75543a), Fold = Skin.Dark,
    };

    protected override BrowLook Brows { get; } = new() { X = 13f, Y = 271f, Z = 23f, HalfWidth = 9f, Thickness = 5f, Bow = 1.5f, Colors = Beard };

    protected override MouthLook Mouth { get; } =
        new() { Y = 235f, Z = 26f, HalfWidth = 9f, Drop = 10f, Line = Beard.Line, Lips = VillageColors.FromHex(0xa8604c) };

    private static HumanHead Head { get; } = new()
    {
        Y = 270f, Skin = Skin, Width = 28f, CheekWidth = 26f, ChinWidth = 15f, ChinDepth = 35f, NoseRadius = 6f, EarSize = 1.25f,
    };

    private static ArmLook Arms { get; } = new()
    {
        Shoulder = new Vector2(56f, 180f),
        Down = new ArmPose(new Vector2(70f, 118f), new Vector2(67f, 66f), Hand: 262f, Curl: 0.5f),
        Low = new ArmPose(new Vector2(92f, 126f), new Vector2(54f, 80f), Hand: 212f, Curl: 0.5f),
        High = new ArmPose(new Vector2(74f, 134f), new Vector2(24f, 176f), Hand: 128f, Curl: 0.45f),
        Sleeve = Shirt,
        Skin = Skin,
        UpperRadius = 18f,
        ElbowRadius = 14f,
        WristRadius = 9f,
        HandSize = 1.45f,
    };

    public override IReadOnlyList<ArtPart> CreateParts()
    {
        return
        [
            CreateBody(DrawBody),
            CreateHeadPart("head", DrawHead),
            CreateJaw("beard", DrawBeard),
            .. CreateFace(),
            CreateHeadPart("moustache", DrawMoustache) with { Follows = "face" },
            .. CreateArms(Arms),
        ];
    }

    private static void DrawBody(PortraitPainter painter, Turn turn)
    {
        painter.Draw(VillageColors.BrownCloth, 0f, turn.Stick(new(0f, 60f, 0f), new(0f, -20f, 0f), 44f, 52f));
        painter.Draw(
            Shirt, 14f, turn.Stick(new(0f, 160f, 0f), new(0f, 70f, 0f), 50f, 43f), turn.Stick(new(-24f, 196f, 0f), new(-54f, 182f, 0f), 13f, 17f),
            turn.Stick(
                new(24f, 196f, 0f), new(54f, 182f, 0f), 13f, 17f), turn.Ball(-22f, 160f, 18f, 27f, 20f, 18f), turn.Ball(22f, 160f, 18f,
                27f, 20f, 18f));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            Cloth.Crease(painter, Shirt, turn.Place(side * 48f, 158f, 8f), turn.Place(side * 34f, 176f, 24f), 7f);
            Cloth.Crease(painter, Shirt, turn.Place(side * 46f, 128f, 8f), turn.Place(side * 32f, 120f, 26f), 7f);
        }

        Head.DrawNeck(painter, turn, lowerEnd: 206f, radius: 16f, Cloth.FindOpening(turn, top: 214f, width: 18f, opening: 34f, depth: 34f));
        Cloth.DrawCollar(painter, Shirt, turn, top: 214f, width: 17f, opening: 34f, depth: 34f);

        // The apron reaches from the chest to below the belt, and its straps go over the shoulders.
        painter.Draw(
            Apron, 5f, turn.Stick(new(0f, 148f, 14f), new(0f, 90f, 14f), 28f, 34f), turn.Stick(new(-24f, 171f, 24f), new(24f, 171f, 24f), 5f, 5f),
            turn.Stick(new(0f, 80f, 14f), new(0f, -20f, 14f), 38f, 42f));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.Draw(Apron, 0f, turn.Stick(new(side * 24f, 172f, 26f), new(side * 32f, 204f, 2f), 4f, 4f));
            Vector2 rivet = turn.Place(side * 24f, 172f, 28f);
            painter.Draw(VillageColors.Metal, 0f, Ball(rivet.X, rivet.Y, 2.6f, 2.6f));
            Cloth.Crease(painter, Apron, turn.Place(side * 30f, 128f, 26f), turn.Place(side * 8f, 118f, 38f), 6f);
            Cloth.Crease(painter, Apron, turn.Place(side * 32f, 98f, 26f), turn.Place(side * 10f, 104f, 38f), 6f);
        }

        // A pocket with the handle of a hammer.
        Vector2 pocket = turn.Place(12f, 140f, 36f);
        painter.Draw(VillageColors.BrownCloth, 0f, Stick(pocket.X + 6f, pocket.Y, pocket.X + 9f, pocket.Y + 17f, 2.6f, 2.6f));
        painter.Draw(
            Apron, 0f,
            Flat(new(0f, 0.2f), pocket + new Vector2(-2f, 5f), pocket + new Vector2(17f, 5f), pocket + new Vector2(16f, -14f), pocket + new Vector2(-1f, -14f)));
    }

    private static void DrawHead(PortraitPainter painter, Turn turn)
    {
        Head.Draw(painter, turn);
        Head.DrawEars(painter, turn, isInFront: true);
        painter.DrawFold(Skin.Dark, turn.Place(-10f, 281f, 24f), turn.Place(0f, 282f, 26f), turn.Place(10f, 281f, 24f));

        // An old burn from the forge.
        painter.DrawFold(Skin.Shine, turn.Place(15f, 252f, 20f), turn.Place(20f, 247f, 16f));
        painter.DrawFold(Skin.Dark, turn.Place(15f, 251f, 20f), turn.Place(20f, 246f, 16f));
    }

    private static void DrawBeard(PortraitPainter painter, Turn turn, float open)
    {
        float jaw = open * 7f;
        painter.Draw(
            Beard, 7f, turn.Ball(0f, 230f - jaw, 12f, 25f, 15f + (jaw * 0.4f), 18f), turn.Ball(0f, 212f - jaw, 14f, 16f, 15f, 14f),
            turn.Stick(
                new(-27f, 258f, 4f), new(-23f, 238f - (jaw * 0.6f), 10f), 3f, 8f), turn.Stick(new(27f, 258f, 4f),
                new(23f, 238f - (jaw * 0.6f), 10f), 3f, 8f));

        foreach (float x in (ReadOnlySpan<float>)[-15f, -8f, -1f, 6f, 13f])
        {
            painter.DrawFold(
                Beard.Light, turn.Place(x, 226f - jaw, 27f), turn.Place(x * 0.75f, 212f - jaw, 28f),
                turn.Place(x * 0.45f, 203f - jaw, 26f));
            painter.DrawFold(
                Beard.Line, turn.Place(x + 3f, 224f - jaw, 27f), turn.Place((x + 3f) * 0.75f, 210f - jaw, 28f),
                turn.Place((x + 3f) * 0.5f, 200f - jaw, 26f));
        }
    }

    private static void DrawMoustache(PortraitPainter painter, Turn turn)
    {
        painter.Draw(
            Beard, 2f, turn.Stick(new(0f, 243f, 30f), new(-11f, 239f, 26f), 4f, 4f), turn.Stick(new(-11f, 239f, 26f), new(-19f, 232f, 20f), 4f, 1.6f),
            turn.Stick(new(0f, 243f, 30f), new(11f, 239f, 26f), 4f, 4f), turn.Stick(new(11f, 239f, 26f), new(19f, 232f, 20f), 4f, 1.6f));
        painter.DrawFold(Beard.Light, turn.Place(-2f, 244f, 30f), turn.Place(-11f, 241f, 26f), turn.Place(-17f, 235f, 21f));
        painter.DrawFold(Beard.Light, turn.Place(4f, 244f, 30f), turn.Place(11f, 241f, 26f), turn.Place(17f, 235f, 21f));
    }
}

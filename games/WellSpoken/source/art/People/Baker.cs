// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.WellSpoken.Art.People;

/// <summary>The baker: round and warm, with a red headscarf, a blue shirt with rolled sleeves and a white apron.</summary>
internal sealed class Baker : Person
{
    private static readonly Ramp Skin = VillageColors.Skin;
    private static readonly Ramp Hair = VillageColors.BrownHair;
    private static readonly Ramp Shirt = VillageColors.BlueCloth;
    private static readonly Ramp Apron = VillageColors.WhiteCloth;
    private static readonly Ramp Scarf = VillageColors.RedCloth;

    public override string Name => "baker";

    public override float HipsY => 50f;

    public override float ShouldersY => 172f;

    public override float NeckY => 198f;

    protected override EyeLook Eyes { get; } = new()
    {
        X = 12f, Y = 236f, Z = 21f, HalfWidth = 6.2f, Above = 4.6f, Below = 3.2f, IrisRadius = 3.4f, OuterLift = 0f, Fold = Skin.Dark,
    };

    protected override BrowLook Brows { get; } = new() { X = 12.5f, Y = 246f, Z = 22f, HalfWidth = 7f, Thickness = 3f, Bow = 2.5f, Colors = Hair };

    protected override MouthLook Mouth { get; } = new()
    {
        Y = 215f, Z = 24f, HalfWidth = 8.5f, Line = VillageColors.FromHex(0x8a3a30), Shadow = Skin.Dark,
    };

    private static HumanHead Head { get; } = new()
    {
        Y = 243f, Skin = Skin, Width = 27f, CheekWidth = 27f, ChinWidth = 14f, ChinDepth = 34f, NoseRadius = 5.4f, EarSize = 1.1f,
    };

    private static ArmLook Arms { get; } = new()
    {
        Shoulder = new Vector2(45f, 165f),
        Down = new ArmPose(new Vector2(60f, 112f), new Vector2(56f, 64f), Hand: 262f, Curl: 0.3f),
        Low = new ArmPose(new Vector2(80f, 118f), new Vector2(50f, 78f), Hand: 212f, Curl: 0.35f),
        High = new ArmPose(new Vector2(62f, 120f), new Vector2(20f, 152f), Hand: 125f, Curl: 0.3f),
        Sleeve = Shirt,
        Skin = Skin,
        UpperRadius = 14f,
        ElbowRadius = 11.5f,
        WristRadius = 7f,
        HandSize = 1.12f,
    };

    public override IReadOnlyList<ArtPart> CreateParts()
    {
        return
        [
            CreateHangingPart("knot", hasOutline: true, DrawKnot),
            CreateBody(DrawBody),
            CreateHeadPart("head", DrawHead),
            .. CreateFace(),
            CreateHeadPart("scarf", DrawScarf),
            .. CreateArms(Arms),
        ];
    }

    private static void DrawKnot(PortraitPainter painter, Turn turn, float swing)
    {
        // The headscarf is tied behind the right ear, and its two ends hang down.
        Vector2 knot = turn.Place(28f, 236f, -10f);
        float side = swing * 7f;
        painter.Draw(
            Scarf, 2f, Stick(knot.X, knot.Y, knot.X + 9f + (side * 0.5f), knot.Y - 16f, 4f, 7f),
            Stick(knot.X + 9f + (side * 0.5f), knot.Y - 16f, knot.X + 8f + side, knot.Y - 34f, 7f, 2f));
        painter.Draw(
            Scarf, 2f, Stick(knot.X, knot.Y, knot.X + 14f + (side * 0.4f), knot.Y - 7f, 4f, 6f),
            Stick(knot.X + 14f + (side * 0.4f), knot.Y - 7f, knot.X + 21f + side, knot.Y - 20f, 6f, 1.6f));
        painter.Draw(Scarf, 0f, Ball(knot.X + 2f, knot.Y, 6f, 6f));
    }

    private static void DrawBody(PortraitPainter painter, Turn turn)
    {
        painter.Draw(VillageColors.BrownCloth, 0f, turn.Stick(new(0f, 50f, 0f), new(0f, -20f, 0f), 45f, 50f));
        painter.Draw(
            Shirt, 14f, turn.Stick(new(0f, 150f, 0f), new(0f, 92f, 4f), 41f, 46f), turn.Ball(0f, 74f, 6f, 47f, 30f, 38f),
            turn.Stick(new(-18f, 180f, 0f), new(-45f, 167f, 0f), 10f, 13f), turn.Stick(new(18f, 180f, 0f), new(45f, 167f, 0f), 10f, 13f));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            Cloth.Crease(painter, Shirt, turn.Place(side * 41f, 144f, 8f), turn.Place(side * 28f, 160f, 24f), 6f);
            Cloth.Crease(painter, Shirt, turn.Place(side * 44f, 116f, 8f), turn.Place(side * 31f, 108f, 28f), 6f);
        }

        Head.DrawNeck(painter, turn, lowerEnd: 184f, radius: 12f, Cloth.FindOpening(turn, top: 193f, width: 14f, opening: 28f, depth: 28f));
        Cloth.DrawCollar(painter, Shirt, turn, top: 193f, width: 14f, opening: 28f, depth: 28f);

        // The apron lies on a belly that likes bread.
        painter.Draw(
            Apron, 6f, turn.Stick(new(0f, 134f, 16f), new(0f, 96f, 18f), 24f, 33f), turn.Ball(0f, 78f, 20f, 38f, 34f, 28f),
            turn.Stick(new(-21f, 157f, 24f), new(21f, 157f, 24f), 4f, 4f), turn.Stick(new(0f, 40f, 14f), new(0f, -20f, 14f), 38f, 42f));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.Draw(Apron, 0f, turn.Stick(new(side * 21f, 158f, 26f), new(side * 25f, 187f, 2f), 3f, 3f));
            Cloth.Crease(painter, Apron, turn.Place(side * 28f, 132f, 26f), turn.Place(side * 6f, 122f, 40f), 6f);
            Cloth.Crease(painter, Apron, turn.Place(side * 34f, 100f, 26f), turn.Place(side * 10f, 94f, 44f), 5f);
        }

        painter.DrawFold(Apron.Dark, turn.Place(-20f, 153f, 28f), turn.Place(0f, 151f, 36f), turn.Place(20f, 153f, 28f));
    }

    private static void DrawHead(PortraitPainter painter, Turn turn)
    {
        painter.Draw(Hair, 4f, turn.Ball(0f, 245f, -5f, 29f, 28f, 27f));
        Head.Draw(painter, turn);
        Blush.Draw(painter, turn, new(-17f, 224f, 18f), 6f);
        Blush.Draw(painter, turn, new(17f, 224f, 18f), 6f);

        // Flour on the cheek, as always.
        Vector2 flour = turn.Place(-19f, 219f, 17f);

        foreach ((int right, int up) in (ReadOnlySpan<(int Right, int Up)>)[(0, 0), (1, 0), (2, 1), (1, 1), (3, 1), (3, 2), (5, 2), (-1, -1), (2, -1)])
        {
            painter.DrawPixel(flour.X, flour.Y, right, up, Apron.Light);
        }
    }

    private static void DrawScarf(PortraitPainter painter, Turn turn)
    {
        painter.Draw(Hair, 0f, turn.Cover(new(0f, 245f, -2f), new(28.5f, 28.5f, 28f), place => IsCovered(place, forehead: 256f, ear: 232f)));
        Head.DrawEars(painter, turn, isInFront: true);
        painter.Draw(Scarf, 0f, turn.Cover(new(0f, 248f, -2f), new(31f, 31f, 30f), place => IsCovered(place, forehead: 262f, ear: 240f)));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            Cloth.Crease(painter, Scarf, turn.Place(side * 27f, 246f, 12f), turn.Place(side * 4f, 270f, 18f), 7f);
            Cloth.Crease(painter, Scarf, turn.Place(side * 29f, 254f, 4f), turn.Place(side * 10f, 276f, 8f), 5f);
        }

        painter.DrawFold(
            Scarf.Dark, turn.Place(-24f, 252f, 16f), turn.Place(-12f, 263f, 25f), turn.Place(0f, 266f, 27f), turn.Place(12f, 263f, 25f),
            turn.Place(24f, 252f, 16f));
    }

    private static bool IsCovered(Vector3 place, float forehead, float ear)
    {
        float side = float.RadiansToDegrees(MathF.Abs(MathF.Atan2(place.X, place.Z)));
        float line = float.Lerp(forehead, ear, MathF.Pow(MathF.Min(1f, side / 90f), 1.6f));
        return place.Y > line || (place.Z < -7f && place.Y > 226f);
    }
}

// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.WellSpoken.Art.People;

/// <summary>The child from the end of Deep Sett: a green hat with a red feather, a yellow shirt and brown trousers.</summary>
internal sealed class Child : Person
{
    private static readonly Ramp Skin = VillageColors.Skin;
    private static readonly Ramp Hair = VillageColors.BrownHair;
    private static readonly Ramp Shirt = VillageColors.YellowCloth;
    private static readonly Ramp Hat = VillageColors.GreenCloth;

    public override string Name => "child";

    public override float HipsY => 60f;

    public override float ShouldersY => 134f;

    public override float NeckY => 146f;

    protected override EyeLook Eyes { get; } = new()
    {
        X = 11.5f, Y = 176f, Z = 21f, HalfWidth = 6.6f, Above = 5.8f, Below = 4f, IrisRadius = 4f, OuterLift = 0f,
        Iris = VillageColors.FromHex(0x5a3a22), IrisLight = VillageColors.FromHex(0x94643a), Fold = Skin.Dark,
    };

    protected override BrowLook Brows { get; } = new() { X = 12f, Y = 188f, Z = 22f, HalfWidth = 6f, Thickness = 2f, Colors = Hair };

    protected override MouthLook Mouth { get; } = new()
    {
        Y = 159f, Z = 23f, HalfWidth = 7f, Drop = 10f, Line = VillageColors.FromHex(0x8f4034), Shadow = Skin.Dark,
    };

    private static HumanHead Head { get; } = new()
    {
        Y = 183f, Skin = Skin, Width = 26f, CheekWidth = 24f, ChinWidth = 9f, ChinDepth = 30f, NoseRadius = 3.2f, EarSize = 1.15f,
    };

    private static ArmLook Arms { get; } = new()
    {
        Shoulder = new Vector2(24f, 130f),
        Down = new ArmPose(new Vector2(32f, 96f), new Vector2(31f, 64f), Hand: 264f, Curl: 0.3f),
        Low = new ArmPose(new Vector2(46f, 100f), new Vector2(26f, 72f), Hand: 212f, Curl: 0.4f),
        High = new ArmPose(new Vector2(37f, 104f), new Vector2(12f, 134f), Hand: 122f, Curl: 0.35f),
        Sleeve = Shirt,
        Skin = Skin,
        SleeveLength = 0.8f,
        UpperRadius = 8f,
        ElbowRadius = 7f,
        WristRadius = 4f,
        HandSize = 0.78f,
    };

    public override IReadOnlyList<ArtPart> CreateParts()
    {
        return
        [
            CreateBody(DrawBody),
            CreateHeadPart("head", DrawHead),
            .. CreateFace(),
            CreateHangingPart("feather", hasOutline: true, DrawFeather),
            CreateHeadPart("hat", DrawHat),
            .. CreateArms(Arms),
        ];
    }

    private static void DrawBody(PortraitPainter painter, Turn turn)
    {
        painter.Draw(
            Shirt, 9f, turn.Stick(new(0f, 118f, 0f), new(0f, 72f, 0f), 21f, 22f), turn.Stick(new(-9f, 138f, 0f), new(-24f, 131f, 0f), 6f, 7.5f),
            turn.Stick(new(9f, 138f, 0f), new(24f, 131f, 0f), 6f, 7.5f));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            Cloth.Crease(painter, Shirt, turn.Place(side * 21f, 112f, 6f), turn.Place(side * 5f, 104f, 18f), 5f);
            Cloth.Crease(painter, Shirt, turn.Place(side * 20f, 92f, 6f), turn.Place(side * 6f, 84f, 18f), 5f);
        }

        painter.Draw(VillageColors.BrownCloth, 0f, Cloth.FindTrousers(turn, top: 60f, waist: 21.5f, legs: 28f));
        painter.DrawFold(VillageColors.BrownCloth.Line, turn.Place(0f, 58f, 18f), turn.Place(0f, 0f, 18f));
        painter.Draw(VillageColors.Belt, 0f, turn.Stick(new(-20f, 60f, 0f), new(20f, 60f, 0f), 3.6f, 3.6f));
        Head.DrawNeck(painter, turn, lowerEnd: 145f, radius: 7f);
        painter.Draw(
            Shirt, 1f, turn.Stick(new(-10f, 143f, 2f), new(0f, 137f, 12f), 3f, 3f),
            turn.Stick(new(10f, 143f, 2f), new(0f, 137f, 12f), 3f, 3f));
    }

    private static void DrawHead(PortraitPainter painter, Turn turn)
    {
        painter.Draw(Hair, 4f, turn.Ball(0f, 184f, -5f, 28.5f, 28f, 27f));
        Head.Draw(painter, turn);
        Blush.Draw(painter, turn, new(-15f, 165f, 18f), 5f);
        Blush.Draw(painter, turn, new(15f, 165f, 18f), 5f);
    }

    private static void DrawFeather(PortraitPainter painter, Turn turn, float swing)
    {
        Vector2 root = turn.Place(-25f, 206f, 9f);
        Vector2 bend = root + new Vector2(-9f + (swing * 4f), 17f);
        Vector2 tip = root + new Vector2(-6f + (swing * 11f), 36f);
        painter.Draw(VillageColors.RedCloth, 2f, Stick(root.X, root.Y, bend.X, bend.Y, 2f, 5f), Stick(bend.X, bend.Y, tip.X, tip.Y, 5f, 1f));
        painter.DrawFold(VillageColors.RedCloth.Line, root, bend, tip);
    }

    private static void DrawHat(PortraitPainter painter, Turn turn)
    {
        painter.Draw(Hair, 0f, turn.Cover(new(0f, 184f, -2f), new(28f, 28f, 27.5f), IsHair));
        Head.DrawEars(painter, turn, isInFront: true);

        // Hair that nobody combed.
        foreach (float x in (ReadOnlySpan<float>)[-20f, -13f, -5f, 4f, 12f, 19f])
        {
            painter.Draw(Hair, 0f, turn.Stick(new(x, 199f, 21f), new(x * 1.1f + 3f, 190f - (MathF.Abs(x) * 0.2f), 21f), 4f, 0.8f));
        }

        painter.Draw(
            Hat, 9f, turn.Ball(0f, 206f, 0f, 29f, 12f, 28f), turn.Stick(new(2f, 214f, 0f), new(12f, 232f, -6f), 21f, 10f),
            turn.Stick(new(12f, 232f, -6f), new(24f, 243f, -14f), 10f, 3f));
        Cloth.Crease(painter, Hat, turn.Place(26f, 222f, 0f), turn.Place(2f, 228f, 16f), 6f);
        Cloth.Crease(painter, Hat, turn.Place(24f, 234f, -6f), turn.Place(8f, 236f, 4f), 5f);
        painter.Draw(
            Hat, 3f, turn.Stick(new(-29f, 203f, 0f), new(0f, 199f, 27f), 4.5f, 5f),
            turn.Stick(new(0f, 199f, 27f), new(29f, 203f, 0f), 5f, 4.5f));
    }

    private static bool IsHair(Vector3 place)
    {
        float side = float.RadiansToDegrees(MathF.Abs(MathF.Atan2(place.X, place.Z)));
        float line = side < 45f ? 196f : float.Lerp(196f, 176f, MathF.Min(1f, (side - 45f) / 35f));
        return place.Y > line || (place.Z < -7f && place.Y > 167f);
    }
}

// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.WellSpoken.Art.People;

/// <summary>Grandmother: small, with a white bun, golden spectacles and a purple shawl over a purple dress.</summary>
internal sealed class Grandmother : Person
{
    private static readonly Ramp Skin = VillageColors.OldSkin;
    private static readonly Ramp Hair = VillageColors.WhiteHair;
    private static readonly Ramp Dress = VillageColors.PurpleCloth;
    private static readonly Ramp Shawl = VillageColors.PurpleShawl;

    public override string Name => "grandmother";

    public override float HipsY => 40f;

    public override float ShouldersY => 150f;

    public override float NeckY => 170f;

    protected override EyeLook Eyes { get; } = new()
    {
        X = 11.5f, Y = 203f, Z = 21f, HalfWidth = 6f, Above = 4f, Below = 3f, IrisRadius = 3.2f, OuterLift = -0.6f,
        Iris = VillageColors.FromHex(0x5a6e86), IrisLight = VillageColors.FromHex(0x86a0b6), Fold = Skin.Dark,
    };

    protected override BrowLook Brows { get; } = new()
    {
        X = 12f, Y = 214f, Z = 21f, HalfWidth = 7f, Thickness = 2f, Colors = Hair with { Dark = VillageColors.FromHex(0x8d8a98) },
    };

    protected override MouthLook Mouth { get; } = new()
    {
        Y = 184f, Z = 23f, HalfWidth = 7f, Drop = 9f, Line = VillageColors.FromHex(0x8a4038), Shadow = Skin.Dark,
    };

    private static HumanHead Head { get; } = new()
    {
        Y = 211f, Skin = Skin, Width = 26f, CheekWidth = 23f, ChinWidth = 10f, ChinDepth = 32f, NoseRadius = 5f, EarSize = 1.1f,
    };

    private static ArmLook Arms { get; } = new()
    {
        Shoulder = new Vector2(36f, 126f),
        Down = new ArmPose(new Vector2(48f, 96f), new Vector2(13f, 84f), Hand: 165f, Curl: 0.4f),
        Low = new ArmPose(new Vector2(62f, 100f), new Vector2(35f, 66f), Hand: 212f, Curl: 0.4f),
        High = new ArmPose(new Vector2(50f, 102f), new Vector2(17f, 138f), Hand: 122f, Curl: 0.35f),
        CoveredAbove = 118f,
        Sleeve = Dress,
        Skin = Skin,
        SleeveLength = 0.85f,
        UpperRadius = 12f,
        ElbowRadius = 10f,
        HandSize = 0.92f,
    };

    public override IReadOnlyList<ArtPart> CreateParts()
    {
        return
        [
            CreateHangingPart("bun", hasOutline: true, DrawBun),
            CreateBody(DrawBody),
            CreateSwingingCloth("shawl", DrawShawl),
            CreateHeadPart("head", DrawHead),
            .. CreateFace(),
            CreateHeadPart("hair", DrawHair),
            CreateSpectacles(),
            .. CreateArms(Arms),
        ];
    }

    private static void DrawBun(PortraitPainter painter, Turn turn, float swing)
    {
        float side = swing * 2.5f;
        painter.Draw(Hair, 2f, turn.Ball(side, 247f, -9f, 15f, 13f, 14f));
        Vector2 middle = turn.Place(side, 247f, -4f);
        painter.DrawFold(Hair.Dark, middle + new Vector2(-11f, 3f), middle + new Vector2(-2f, 8f), middle + new Vector2(9f, 5f));
        painter.DrawFold(Hair.Dark, middle + new Vector2(-12f, -3f), middle + new Vector2(0f, 2f), middle + new Vector2(12f, -2f));

        // Two wisps that the pins did not catch.
        Vector2 wisp = turn.Place(-13f, 243f, -6f);
        painter.Draw(Hair, 0f, Stick(wisp.X, wisp.Y, wisp.X - 7f + side, wisp.Y + 6f, 1.6f, 0.6f));
        wisp = turn.Place(12f, 251f, -6f);
        painter.Draw(Hair, 0f, Stick(wisp.X, wisp.Y, wisp.X + 8f + side, wisp.Y + 3f, 1.6f, 0.6f));
    }

    private static void DrawBody(PortraitPainter painter, Turn turn)
    {
        painter.Draw(
            Dress, 12f, turn.Stick(new(0f, 126f, 0f), new(0f, 60f, 0f), 31f, 34f), turn.Stick(new(0f, 60f, 0f), new(0f, -20f, 0f), 34f, 48f),
            turn.Stick(new(-32f, 145f, 0f), new(32f, 145f, 0f), 12f, 12f));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            Cloth.Crease(painter, Dress, turn.Place(side * 13f, 0f, 24f), turn.Place(side * 10f, 58f, 24f), 7f);
            Cloth.Crease(painter, Dress, turn.Place(side * 32f, 0f, 14f), turn.Place(side * 24f, 52f, 18f), 7f);
        }

        Head.DrawNeck(painter, turn, lowerEnd: 160f, radius: 9f);

        // A white collar with a small brooch.
        painter.Draw(
            VillageColors.WhiteCloth, 2f, turn.Stick(new(-13f, 165f, 4f), new(0f, 157f, 16f), 4f, 4f),
            turn.Stick(new(13f, 165f, 4f), new(0f, 157f, 16f), 4f, 4f));
        painter.Draw(VillageColors.Gold, 0f, turn.Ball(0f, 154f, 20f, 4f, 4f, 3f));
    }

    private static void DrawShawl(PortraitPainter painter, float swing)
    {
        // It lies over the shoulders and the upper arms, and its ends hang from a knot.
        Vector2 left = new(-9f + (swing * 5f), 78f);
        Vector2 right = new(8f + (swing * 6f), 72f);
        painter.Draw(Shawl, 3f, Stick(-1f, 116f, left.X, left.Y, 5f, 7f), Stick(1f, 116f, right.X, right.Y, 5f, 7f));
        painter.DrawFold(Shawl.Line, new(0f, 112f), new(swing * 3f, 80f));
        SoftShape neck = Flat(Vector2.Zero, new(-15f, 172f), new(15f, 172f), new(0f, 126f));
        painter.Draw(
            Shawl, 8f, Without(Ball(0f, 134f, 56f, 27f), neck), Without(Stick(-12f, 158f, -38f, 138f, 9f, 14f), neck),
            Without(Stick(12f, 158f, 38f, 138f, 9f, 14f), neck));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            Cloth.Crease(painter, Shawl, new(side * 6f, 121f), new(side * 34f, 150f), 6f);
            Cloth.Crease(painter, Shawl, new(side * 8f, 118f), new(side * 45f, 138f), 6f);
            Cloth.Crease(painter, Shawl, new(side * 8f, 114f), new(side * 43f, 124f), 5f);
        }

        painter.Draw(Shawl, 0f, Ball(0f, 116f, 7f, 7f));

        // Fringes.
        foreach (Vector2 end in (ReadOnlySpan<Vector2>)[left, right])
        {
            for (int fringe = -2; fringe <= 2; fringe++)
            {
                painter.Draw(Shawl, 0f, Stick(end.X + (fringe * 3f), end.Y - 5f, end.X + (fringe * 3.6f) + swing, end.Y - 13f, 1.2f, 0.8f));
            }
        }
    }

    private static void DrawHead(PortraitPainter painter, Turn turn)
    {
        painter.Draw(Hair, 4f, turn.Ball(0f, 213f, -5f, 30f, 30f, 28f));
        Head.Draw(painter, turn);

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            // Wrinkles beside the nose and the eyes, and warm cheeks.
            painter.DrawFold(Skin.Dark, turn.Place(side * 7f, 192f, 25f), turn.Place(side * 11f, 187f, 23f), turn.Place(side * 11.5f, 182f, 21f));
            painter.DrawFold(Skin.Dark, turn.Place(side * 20f, 204f, 15f), turn.Place(side * 23f, 206f, 11f));
            painter.DrawFold(Skin.Dark, turn.Place(side * 20f, 201f, 15f), turn.Place(side * 23f, 199f, 11f));
            Blush.Draw(painter, turn, new(side * 15f, 192f, 18f), 5f);
        }

        painter.DrawFold(Skin.Dark, turn.Place(-9f, 222f, 23f), turn.Place(0f, 223f, 25f), turn.Place(8f, 222f, 23f));
    }

    private static void DrawHair(PortraitPainter painter, Turn turn)
    {
        painter.Draw(Hair, 0f, turn.Cover(new(0f, 214f, -2f), new(29.5f, 31f, 28.5f), IsHair));
        Head.DrawEars(painter, turn, isInFront: true);
        painter.Draw(
            Hair, 3f, turn.Stick(new(0f, 236f, 21f), new(-17f, 230f, 20f), 5f, 6f), turn.Stick(new(-17f, 230f, 20f), new(-28f, 212f, 6f), 6f, 3f));
        painter.Draw(
            Hair, 3f, turn.Stick(new(0f, 236f, 21f), new(17f, 230f, 20f), 5f, 6f), turn.Stick(new(17f, 230f, 20f), new(28f, 212f, 6f), 6f, 3f));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.DrawFold(Hair.Dark, turn.Place(side * 2f, 240f, 14f), turn.Place(side * 14f, 237f, 15f), turn.Place(side * 25f, 224f, 10f));
            painter.DrawFold(Hair.Dark, turn.Place(side * 6f, 235f, 24f), turn.Place(side * 16f, 231f, 22f), turn.Place(side * 25f, 218f, 13f));
        }
    }

    private static bool IsHair(Vector3 place)
    {
        float side = float.RadiansToDegrees(MathF.Abs(MathF.Atan2(place.X, place.Z)));
        float line = float.Lerp(232f, 206f, MathF.Min(1f, side / 90f));
        return place.Y > line || (place.Z < -7f && place.Y > 196f);
    }

    private static ArtPart CreateSpectacles()
    {
        return new ArtPart("spectacles", "face", new ArtArea(-45, 220, 90, 34), [HeadTurn], (painter, numbers) =>
        {
            Turn turn = new(numbers[0] * HeadDegrees);
            Ramp gold = VillageColors.Gold;

            foreach (int side in (ReadOnlySpan<int>)[-1, 1])
            {
                Vector2 middle = turn.Place(side * 11.5f, 203f, 24f);
                float width = MathF.Max(0.45f, turn.FindWidth(side * 11.5f, 30f));

                for (int up = -10; up <= 10; up++)
                {
                    for (int right = -10; right <= 10; right++)
                    {
                        float distance = new Vector2(right / width, up).Length();

                        if (distance is > 8.4f and < 9.6f)
                        {
                            painter.DrawPixel(middle.X, middle.Y, right, up, right < up ? gold.Light : gold.Middle);
                        }
                    }
                }
            }

            Vector2 bridge = turn.Place(0f, 205f, 28f);

            for (int right = -2; right <= 2; right++)
            {
                painter.DrawPixel(bridge.X, bridge.Y, right, right == 0 ? 1 : 0, gold.Middle);
            }
        });
    }
}

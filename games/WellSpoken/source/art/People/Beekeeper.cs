// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.WellSpoken.Art.People;

/// <summary>The beekeeper: tall and thin, with a wide straw hat, a cream shirt and olive green braces.</summary>
internal sealed class Beekeeper : Person
{
    private static readonly Ramp Skin = VillageColors.Skin;
    private static readonly Ramp Hair = VillageColors.BrownHair;
    private static readonly Ramp Shirt = VillageColors.CreamCloth;
    private static readonly Ramp Braces = VillageColors.OliveCloth;
    private static readonly Ramp Hat = VillageColors.Straw;

    public override string Name => "beekeeper";

    public override float HipsY => 60f;

    public override float ShouldersY => 184f;

    public override float NeckY => 210f;

    protected override EyeLook Eyes { get; } = new()
    {
        X = 11.5f, Y = 247f, Z = 21f, HalfWidth = 6f, Above = 4.2f, Below = 3f, IrisRadius = 3.3f, OuterLift = -0.5f,
        Iris = VillageColors.FromHex(0x4e6a34), IrisLight = VillageColors.FromHex(0x7c9a50), Fold = Skin.Dark,
    };

    protected override BrowLook Brows { get; } = new() { X = 12f, Y = 256f, Z = 22f, Thickness = 3f, Bow = 1.5f, Colors = Hair };

    protected override MouthLook Mouth { get; } = new()
    {
        Y = 226f, Z = 23f, HalfWidth = 8.5f, Line = VillageColors.FromHex(0x7c3c30), Shadow = Skin.Dark,
    };

    private static HumanHead Head { get; } = new()
    {
        Y = 254f, Skin = Skin, Width = 25f, CheekWidth = 19f, ChinWidth = 9f, ChinDepth = 36f, NoseRadius = 4.6f, EarSize = 1.1f,
    };

    private static ArmLook Arms { get; } = new()
    {
        Shoulder = new Vector2(37f, 179f),
        Down = new ArmPose(new Vector2(47f, 124f), new Vector2(45f, 72f), Hand: 264f, Curl: 0.25f),
        Low = new ArmPose(new Vector2(70f, 130f), new Vector2(38f, 84f), Hand: 212f, Curl: 0.3f),
        High = new ArmPose(new Vector2(54f, 134f), new Vector2(17f, 164f), Hand: 126f, Curl: 0.3f),
        Sleeve = Shirt,
        Skin = Skin,
        SleeveLength = 0.9f,
        ElbowRadius = 9.5f,
        UpperRadius = 11f,
    };

    public override IReadOnlyList<ArtPart> CreateParts()
    {
        return
        [
            CreateBody(DrawBody),
            CreateHeadPart("head", DrawHead),
            .. CreateFace(),
            CreateHeadPart("hair", DrawHair),
            CreateHangingPart("hat", hasOutline: true, DrawHat),
            .. CreateArms(Arms),
        ];
    }

    private static void DrawBody(PortraitPainter painter, Turn turn)
    {
        painter.Draw(
            Shirt, 12f, turn.Stick(new(0f, 168f, 0f), new(0f, 84f, 0f), 31f, 28f), turn.Stick(new(-14f, 190f, 0f), new(-37f, 180f, 0f), 7f, 10f),
            turn.Stick(new(14f, 190f, 0f), new(37f, 180f, 0f), 7f, 10f));
        painter.Draw(Braces, 0f, Cloth.FindTrousers(turn, top: 74f, waist: 31f, legs: 40f));
        painter.DrawFold(Braces.Line, turn.Place(0f, 72f, 26f), turn.Place(1f, 0f, 28f));
        painter.Draw(Braces, 0f, turn.Stick(new(-26f, 74f, 0f), new(26f, 74f, 0f), 6f, 6f));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            Cloth.Crease(painter, Shirt, turn.Place(side * 31f, 140f, 8f), turn.Place(side * 10f, 132f, 25f), 6f);
            Cloth.Crease(painter, Shirt, turn.Place(side * 30f, 116f, 8f), turn.Place(side * 8f, 106f, 25f), 6f);
            Cloth.Crease(painter, Shirt, turn.Place(side * 8f, 84f, 24f), turn.Place(side * 12f, 104f, 22f), 5f);
            Cloth.Crease(painter, Shirt, turn.Place(side * 32f, 164f, 8f), turn.Place(side * 27f, 150f, 14f), 6f);
            painter.Draw(
                Braces, 0f, turn.Stick(new(side * 18f, 80f, 20f), new(side * 21f, 150f, 23f), 3f, 3f),
                turn.Stick(new(side * 21f, 150f, 23f), new(side * 20f, 194f, 2f), 3f, 3f));
            Vector2 buckle = turn.Place(side * 20f, 104f, 22f);
            painter.Draw(VillageColors.Gold, 0f, Ball(buckle.X, buckle.Y, 3.2f, 3.2f));
        }

        painter.DrawFold(Shirt.Line, turn.Place(0f, 170f, 26f), turn.Place(0f, 80f, 26f));
        Head.DrawNeck(painter, turn, lowerEnd: 196f, radius: 9.5f, Cloth.FindOpening(turn, top: 205f, width: 11f, opening: 36f, depth: 25f));
        painter.DrawFold(Skin.Dark, turn.Place(0f, 206f, 11f), turn.Place(1f, 200f, 12f));
        Cloth.DrawCollar(painter, Shirt, turn, top: 205f, width: 11f, opening: 36f, depth: 25f);
    }

    private static void DrawHead(PortraitPainter painter, Turn turn)
    {
        painter.Draw(Hair, 4f, turn.Ball(0f, 255f, -6f, 28f, 27f, 27f));
        Head.Draw(painter, turn);

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.DrawFold(Skin.Dark, turn.Place(side * 8f, 234f, 25f), turn.Place(side * 12f, 229f, 21f), turn.Place(side * 12f, 224f, 19f));

            // Freckles of somebody who is outside all day.
            foreach ((float x, float y) in (ReadOnlySpan<(float X, float Y)>)[(12f, 239f), (15f, 237f), (9f, 237f), (17f, 240f)])
            {
                Vector2 place = turn.Place(side * x, y, 21f);
                painter.DrawPixel(place.X, place.Y, 0, 0, Skin.Dark);
            }
        }
    }

    private static void DrawHair(PortraitPainter painter, Turn turn)
    {
        painter.Draw(Hair, 0f, turn.Cover(new(0f, 256f, -2f), new(27.5f, 28f, 27.5f), IsHair));
        Head.DrawEars(painter, turn, isInFront: true);

        // Locks that come out below the hat.
        foreach (float x in (ReadOnlySpan<float>)[-19f, -11f, 9f, 17f])
        {
            painter.Draw(Hair, 0f, turn.Stick(new(x, 268f, 19f), new(x * 1.18f, 257f, 19f), 4f, 1f));
        }

        // The hat throws a shadow on the forehead.
        painter.Shade(Skin, 0f, turn.Ball(0f, 272f, 10f, 27f, 10f, 20f));
    }

    private static bool IsHair(Vector3 place)
    {
        float side = float.RadiansToDegrees(MathF.Abs(MathF.Atan2(place.X, place.Z)));
        float line = side < 50f ? 266f : float.Lerp(266f, 246f, MathF.Min(1f, (side - 50f) / 35f));
        return place.Y > line || (place.Z < -7f && place.Y > 238f);
    }

    private static void DrawHat(PortraitPainter painter, Turn turn, float swing)
    {
        float lean = swing * 2.5f;
        painter.Draw(Hat, 2f, turn.Ball(0f, 272f, 4f, 60f, 9.5f, 54f, lean));
        Vector2 rim = turn.Place(0f, 270f, 8f);

        // The underside of the brim is dark, and the straw is braided in rings.
        painter.Shade(Hat, 0f, Ball(rim.X, rim.Y - 4f, 48f, 6f, lean));
        painter.Draw(Hat, 7f, turn.Ball(0f, 288f, 0f, 27f, 19f, 26f, lean), turn.Ball(0f, 280f, 0f, 28.5f, 8f, 28f, lean));
        Vector2 band = turn.Place(0f, 280f, 4f);
        float drop = MathF.Tan(float.DegreesToRadians(lean)) * 27f;
        painter.Draw(
            VillageColors.Leather, 0f, Stick(band.X - 26f, band.Y - drop + 1f, band.X, band.Y - 2f, 3f, 3f),
            Stick(band.X, band.Y - 2f, band.X + 26f, band.Y + drop + 1f, 3f, 3f));

        for (int ring = 0; ring < 3; ring++)
        {
            Vector2 top = turn.Place(0f, 289f + (ring * 6f), 14f - (ring * 5f));
            float half = 23f - (ring * 5f);
            painter.DrawFold(
                Hat.Dark, top + new Vector2(-half, 1f - drop * 0.6f), top + new Vector2(-half * 0.4f, -1.5f),
                top + new Vector2(half * 0.4f, -1.5f), top + new Vector2(half, 1f + (drop * 0.6f)));
        }
    }
}

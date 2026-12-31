// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.WellSpoken.Art.People;

/// <summary>
/// The woman of Spadework and Deep Sett: dark hair in a loose ponytail, a work shirt with an open collar and rolled sleeves, a belt with a
/// large buckle and trousers for digging. The reference is <c>docs/dev/platformer/hero-reference.png</c>.
/// </summary>
internal sealed class Heroine : Person
{
    private static readonly Ramp Skin = VillageColors.HeroineSkin;
    private static readonly Ramp Hair = VillageColors.HeroineHair;
    private static readonly Ramp Shirt = VillageColors.Shirt;
    private static readonly Ramp Trousers = VillageColors.Trousers;

    public override string Name => "heroine";

    public override float HipsY => 60f;

    public override float ShouldersY => 175f;

    public override float NeckY => 198f;

    protected override EyeLook Eyes { get; } = new() { X = 11.5f, Y = 232f, Z = 21f, Above = 4.6f, HasLashes = true, Fold = Skin.Dark };

    protected override BrowLook Brows { get; } = new() { X = 12.5f, Y = 241f, Z = 22f, Colors = Hair };

    protected override MouthLook Mouth { get; } = new()
    {
        Y = 212f, Z = 23f, HalfWidth = 7.5f, Line = VillageColors.FromHex(0x7a3230), Lips = VillageColors.FromHex(0xc4705f), Shadow = Skin.Dark,
    };

    private static HumanHead Head { get; } = new() { Y = 240f, Skin = Skin };

    private static ArmLook Arms { get; } = new()
    {
        Shoulder = new Vector2(37f, 171f),
        Down = new ArmPose(new Vector2(48f, 119f), new Vector2(47f, 72f), Hand: 264f, Curl: 0.25f),
        Low = new ArmPose(new Vector2(69f, 124f), new Vector2(39f, 84f), Hand: 212f, Curl: 0.3f),
        High = new ArmPose(new Vector2(52f, 127f), new Vector2(18f, 152f), Hand: 128f, Curl: 0.35f),
        Sleeve = Shirt,
        Skin = Skin,
    };

    public override IReadOnlyList<ArtPart> CreateParts()
    {
        return
        [
            CreateHangingPart("ponytail", hasOutline: true, DrawPonytail),
            CreateBody(DrawBody),
            CreateHeadPart("head", DrawHead),
            .. CreateFace(),
            CreateHeadPart("hair", DrawHair),
            CreateHangingPart("strands", hasOutline: false, DrawStrands),
            .. CreateArms(Arms),
        ];
    }

    private static void DrawPonytail(PortraitPainter painter, Turn turn, float swing)
    {
        // The ponytail begins high at the back of her head, falls behind her shoulder on the left of the picture and ends in loose curls.
        Vector2 root = turn.Place(-14f, 258f, -22f);
        Vector2 top = turn.Place(-35f, 247f, -14f) + new Vector2(swing * 2f, 0f);
        Vector2 middle = turn.Place(-43f, 226f, -12f) + new Vector2(swing * 7f, 0f);
        Vector2 low = turn.Place(-38f, 200f, -12f) + new Vector2(swing * 13f, 0f);
        Vector2 end = turn.Place(-47f, 178f, -12f) + new Vector2(swing * 17f, MathF.Abs(swing) * 3f);
        painter.Draw(
            Hair,
            6f,
            Stick(root.X, root.Y, top.X, top.Y, 7f, 10f),
            Stick(top.X, top.Y, middle.X, middle.Y, 10f, 12f),
            Stick(middle.X, middle.Y, low.X, low.Y, 12f, 7f),
            Stick(low.X, low.Y, end.X, end.Y, 7f, 1.4f),
            Stick(low.X + 3f, low.Y, end.X + 16f, end.Y + 2f, 4.5f, 1.2f),
            Stick(middle.X - 6f, middle.Y - 4f, middle.X - 19f, middle.Y - 20f, 5f, 1f),
            Stick(top.X - 5f, top.Y, middle.X - 18f, middle.Y + 8f, 5f, 1f));
        painter.DrawFold(
            Hair.Light, root + new Vector2(-8f, 4f), top + new Vector2(-3f, 5f), middle + new Vector2(-6f, 10f),
            middle + new Vector2(-6f, -4f));
        painter.DrawFold(
            Hair.Light, top + new Vector2(2f, 3f), middle + new Vector2(0f, 8f), middle + new Vector2(0f, -8f), low + new Vector2(-1f, 0f));
        painter.DrawFold(Hair.Line, top + new Vector2(5f, -4f), middle + new Vector2(5f, 4f), low + new Vector2(3f, 2f));
        painter.DrawFold(Hair.Line, middle + new Vector2(-4f, -6f), low + new Vector2(-2f, -6f), end + new Vector2(2f, 6f));
    }

    private static void DrawBody(PortraitPainter painter, Turn turn)
    {
        DrawTrousers(painter, turn);
        painter.Draw(
            Shirt,
            12f,
            turn.Stick(new(0f, 160f, 0f), new(0f, 88f, 0f), 31f, 25f),
            turn.Stick(new(-14f, 180f, 0f), new(-37f, 172f, 0f), 7f, 10f),
            turn.Stick(new(14f, 180f, 0f), new(37f, 172f, 0f), 7f, 10f),
            turn.Ball(-14f, 147f, 14f, 17f, 15f, 13f),
            turn.Ball(14f, 147f, 14f, 17f, 15f, 13f),
            turn.Ball(0f, 79f, 0f, 31f, 10f, 22f));
        DrawShirtFolds(painter, turn);
        DrawBelt(painter, turn);

        // The neck, and the skin between the open collar.
        Head.DrawNeck(
            painter, turn, lowerEnd: 178f, radius: 9.5f,
            Flat(new(0.1f, 0.1f), turn.Place(-16f, 187f, 6f), turn.Place(16f, 187f, 6f), turn.Place(0f, 148f, 25f)));
        painter.DrawFold(Skin.Dark, turn.Place(-11f, 181f, 12f), turn.Place(-3f, 177f, 16f), turn.Place(-2f, 173f, 17f));
        painter.DrawFold(Skin.Dark, turn.Place(11f, 181f, 12f), turn.Place(3f, 177f, 16f), turn.Place(2f, 173f, 17f));
        DrawCollar(painter, turn);
    }

    private static void DrawTrousers(PortraitPainter painter, Turn turn)
    {
        painter.Draw(Trousers, 10f, turn.Stick(new(0f, 62f, 0f), new(0f, -20f, 0f), 30f, 42f), turn.Ball(0f, 32f, 0f, 38f, 34f, 26f));
        painter.DrawFold(Trousers.Line, turn.Place(0f, 66f, 26f), turn.Place(2f, 36f, 28f), turn.Place(0f, 0f, 26f));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.DrawFold(Trousers.Line, turn.Place(side * 18f, 64f, 20f), turn.Place(side * 24f, 52f, 18f), turn.Place(side * 33f, 48f, 8f));
            Cloth.Crease(painter, Trousers, turn.Place(side * 2f, 40f, 27f), turn.Place(side * 21f, 46f, 20f), 5f);
            Cloth.Crease(painter, Trousers, turn.Place(side * 1f, 26f, 27f), turn.Place(side * 25f, 34f, 18f), 6f);
            Cloth.Crease(painter, Trousers, turn.Place(side * 1f, 10f, 27f), turn.Place(side * 27f, 20f, 18f), 6f);
            Cloth.Crease(painter, Trousers, turn.Place(side * 39f, 22f, 2f), turn.Place(side * 20f, 12f, 20f), 5f);
        }
    }

    private static void DrawShirtFolds(PortraitPainter painter, Turn turn)
    {
        // A shadow below the breast, and folds that run from the sides and the belt to the buttons.
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            Cloth.Crease(painter, Shirt, turn.Place(side * 33f, 140f, 6f), turn.Place(side * 6f, 131f, 25f), 7f);
            Cloth.Crease(painter, Shirt, turn.Place(side * 29f, 126f, 8f), turn.Place(side * 9f, 116f, 22f), 6f);
            Cloth.Crease(painter, Shirt, turn.Place(side * 27f, 108f, 8f), turn.Place(side * 6f, 96f, 22f), 6f);
            Cloth.Crease(painter, Shirt, turn.Place(side * 9f, 78f, 21f), turn.Place(side * 20f, 98f, 16f), 6f);
            Cloth.Crease(painter, Shirt, turn.Place(side * 22f, 78f, 14f), turn.Place(side * 27f, 94f, 8f), 5f);
            Cloth.Crease(painter, Shirt, turn.Place(side * 33f, 158f, 8f), turn.Place(side * 25f, 146f, 18f), 6f);
            Cloth.Crease(painter, Shirt, turn.Place(side * 2f, 143f, 26f), turn.Place(side * 17f, 150f, 24f), 4f);
        }

        painter.DrawFold(Shirt.Line, turn.Place(0f, 150f, 26f), turn.Place(1f, 120f, 24f), turn.Place(0f, 74f, 22f));

        for (int button = 0; button < 3; button++)
        {
            Vector2 place = turn.Place(3.5f, 140f - (button * 21f), 25f);

            for (int up = -2; up <= 1; up++)
            {
                for (int right = 0; right <= 3; right++)
                {
                    bool isCorner = (up is -2 or 1) && (right is 0 or 3);

                    if (!isCorner)
                    {
                        painter.DrawPixel(place.X, place.Y, right, up, up is 0 or -1 && right is 1 or 2 ? Shirt.Light : Shirt.Line);
                    }
                }
            }
        }
    }

    private static void DrawBelt(PortraitPainter painter, Turn turn)
    {
        painter.Draw(VillageColors.Belt, 0f, turn.Stick(new(-28f, 69f, 0f), new(28f, 69f, 0f), 6f, 6f));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.Draw(Trousers, 0f, turn.Stick(new(side * 17f, 74f, 18f), new(side * 17f, 63f, 18f), 1.6f, 1.6f));
        }

        Vector2 middle = turn.Place(0f, 69f, 24f);

        for (int up = -7; up <= 7; up++)
        {
            for (int right = -8; right <= 8; right++)
            {
                bool isFrame = Math.Abs(up) >= 5 || Math.Abs(right) >= 6;
                bool isEdge = Math.Abs(up) == 7 || Math.Abs(right) == 8;
                bool isPin = up == 0 && right is > -6 and < 2;

                if (isFrame || isPin)
                {
                    Ramp metal = VillageColors.Metal;
                    painter.DrawPixel(middle.X, middle.Y, right, up, isEdge ? metal.Line : right - up > 6 ? metal.Middle : metal.Light);
                }
            }
        }
    }

    private static void DrawCollar(PortraitPainter painter, Turn turn)
    {
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.Draw(Shirt, 0f, Flat(
                new(side * 0.35f, 0.3f),
                turn.Place(side * 11f, 194f, -2f),
                turn.Place(side * 20f, 188f, 2f),
                turn.Place(side * 25f, 164f, 18f),
                turn.Place(side * 14f, 169f, 21f),
                turn.Place(side * 1.5f, 147f, 26f),
                turn.Place(side * 7f, 174f, 17f)));
            Cloth.Crease(painter, Shirt, turn.Place(side * 13f, 171f, 20f), turn.Place(side * 13f, 188f, 8f), 5f);
        }
    }

    private static void DrawHead(PortraitPainter painter, Turn turn)
    {
        painter.Draw(Hair, 4f, turn.Ball(0f, 243f, -5f, 29f, 30f, 28f));
        Head.Draw(painter, turn);
    }

    private static void DrawHair(PortraitPainter painter, Turn turn)
    {
        painter.Draw(Hair, 0f, turn.Cover(new(0f, 244f, -2f), new(28.5f, 30.5f, 28.5f), IsHair));
        Head.DrawEars(painter, turn, isInFront: true);

        // Locks from the parting on the right to both sides.
        painter.Draw(
            Hair, 3f, turn.Stick(new(9f, 265f, 20f), new(-10f, 259f, 25f), 5f, 5.5f),
            turn.Stick(new(-10f, 259f, 25f), new(-23f, 246f, 17f), 5.5f, 4f),
            turn.Stick(new(-23f, 246f, 17f), new(-28f, 232f, 8f), 4f, 1.4f));
        painter.Draw(
            Hair, 3f, turn.Stick(new(10f, 266f, 20f), new(21f, 256f, 18f), 4f, 4f), turn.Stick(new(21f, 256f, 18f), new(28f, 238f, 7f), 4f, 1.4f));

        foreach (float lift in (ReadOnlySpan<float>)[0f, 5f, 11f])
        {
            painter.DrawFold(
                Hair.Light, turn.Place(5f - (lift * 0.4f), 266f + (lift * 0.55f), 20f - lift),
                turn.Place(-9f - (lift * 0.4f), 262f + (lift * 0.45f), 23f - lift),
                turn.Place(-21f - (lift * 0.2f), 250f + (lift * 0.6f), 17f - lift));
        }

        painter.DrawFold(Hair.Light, turn.Place(13f, 267f, 18f), turn.Place(21f, 260f, 15f), turn.Place(26f, 247f, 9f));
        painter.DrawFold(Hair.Light, turn.Place(11f, 271f, 10f), turn.Place(21f, 264f, 8f), turn.Place(27f, 252f, 2f));
    }

    /// <summary>Hair grows above a line that goes from the forehead down to the ear, and behind the ear down to the neck.</summary>
    private static bool IsHair(Vector3 place)
    {
        float side = float.RadiansToDegrees(MathF.Abs(MathF.Atan2(place.X, place.Z)));
        float line = side < 55f ? float.Lerp(260f, 246f, side / 55f) : float.Lerp(246f, 234f, MathF.Min(1f, (side - 55f) / 35f));
        return place.Y > line || (place.Z < -7f && place.Y > 221f);
    }

    private static void DrawStrands(PortraitPainter painter, Turn turn, float swing)
    {
        // Loose curls that never stay in the ponytail.
        DrawCurl(painter, turn.Place(27f, 250f, 10f), new(4f, -7f), new(swing * 5f, -17f));
        DrawCurl(painter, turn.Place(-27f, 238f, 9f), new(-2f, -9f), new(swing * 5f + 2f, -19f));
        DrawCurl(painter, turn.Place(14f, 272f, 6f), new(9f, 3f), new(17f + (swing * 3f), -2f));
        DrawCurl(painter, turn.Place(20f, 268f, 6f), new(10f, 0f), new(15f + (swing * 4f), -8f));
    }

    private static void DrawCurl(PortraitPainter painter, Vector2 root, Vector2 bend, Vector2 tip)
    {
        const int Pieces = 6;
        Vector2 last = root;

        for (int piece = 1; piece <= Pieces; piece++)
        {
            float share = (float)piece / Pieces;
            Vector2 next = root + (bend * 2f * share * (1f - share)) + (tip * share * share);
            painter.Draw(
                Hair with { Dark = Hair.Line, Middle = Hair.Line, Light = Hair.Middle, Shine = Hair.Middle }, 0f,
                Stick(last.X, last.Y, next.X, next.Y, 1.1f, 0.8f));
            last = next;
        }
    }
}

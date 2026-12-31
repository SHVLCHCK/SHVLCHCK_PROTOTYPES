// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.WellSpoken.Art.People;

/// <summary>
/// The giant honey badger: a mountain of black fur with a light mantle from the head to the back, amber eyes, two tusks and long claws. It is
/// proud, and more of what it feels is in its ears and its brows than in its words.
/// </summary>
internal sealed class Badger : Person
{
    private static readonly ArtAxis Ears = new("ears", -1f, 1f, 7);
    private static readonly Ramp Fur = VillageColors.BadgerFur;
    private static readonly Ramp Snout = VillageColors.BadgerSnout;
    private static readonly Ramp Mantle = VillageColors.BadgerMantle;

    public override string Name => "badger";

    public override float HipsY => 60f;

    public override float ShouldersY => 190f;

    public override float NeckY => 205f;

    protected override EyeLook Eyes { get; } = new()
    {
        X = 26f, Y = 263f, Z = 36f, HalfWidth = 7f, Above = 5f, Below = 3.6f, IrisRadius = 2.6f, OuterLift = 2f,
        EyeWhite = VillageColors.FromHex(0xffb03a), EyeShade = VillageColors.FromHex(0xc87420), Iris = VillageColors.FromHex(0x24100a),
        IrisLight = VillageColors.FromHex(0x3a1c10), LidLine = VillageColors.FromHex(0x0f0c14), Fold = Snout.Light,
    };

    protected override BrowLook Brows { get; } = new()
    {
        X = 27f, Y = 274f, Z = 37f, HalfWidth = 11f, Thickness = 6f, Bow = 2f, Colors = Fur with { Dark = Fur.Line, Middle = Snout.Light },
    };

    protected override MouthLook Mouth { get; } = new()
    {
        Y = 229f, Z = 52f, HalfWidth = 19f, Drop = 15f, Line = VillageColors.FromHex(0x0f0c14), Lips = Snout.Light,
    };

    private static ArmLook Arms { get; } = new()
    {
        Shoulder = new Vector2(76f, 172f),
        Down = new ArmPose(new Vector2(94f, 112f), new Vector2(82f, 60f), Hand: 258f, Curl: 0.4f),
        Low = new ArmPose(new Vector2(112f, 118f), new Vector2(74f, 74f), Hand: 208f, Curl: 0.4f),
        High = new ArmPose(new Vector2(96f, 122f), new Vector2(40f, 158f), Hand: 135f, Curl: 0.4f),
        Sleeve = Fur,
        Skin = Fur,
        Claws = VillageColors.Tusk,
        SleeveLength = 1f,
        UpperRadius = 27f,
        ElbowRadius = 21f,
        WristRadius = 14f,
        HandSize = 1.5f,
    };

    public override IReadOnlyList<ArtPart> CreateParts()
    {
        return
        [
            CreateHangingPart("mane", hasOutline: true, DrawMane),
            CreateBody(DrawBody),
            .. CreateArms(Arms),
            CreateMantle(),
            CreateEars(),
            CreateHeadPart("head", DrawHead),
            CreateJaw("jaw", DrawJaw),
            CreateHeadPart("snout", DrawSnout) with { Follows = "face" },
            .. CreateFace(),
            CreateJaw("tusks", DrawTusks),
            CreateHeadPart("nose", DrawNose) with { Follows = "face" },
        ];
    }

    private static ArtPart CreateEars()
    {
        return new ArtPart("ears", "head", Everywhere, [HeadTurn, Ears], (painter, numbers) =>
        {
            Turn turn = new(numbers[0] * HeadDegrees);

            foreach (int side in (ReadOnlySpan<int>)[-1, 1])
            {
                Vector2 root = turn.Place(side * 46f, 276f, -6f);
                Vector2 tip = root + new Vector2(side * (9f - (numbers[1] * 3f)), 3f + (numbers[1] * 11f));
                painter.Draw(Fur, 3f, Stick(root.X, root.Y, tip.X, tip.Y, 12f, 9f));
                painter.Draw(Snout with { Line = Fur.Dark }, 0f, Stick(root.X + (side * 2f), root.Y, tip.X, tip.Y, 6f, 4.5f));
            }

            painter.DrawOutline(VillageColors.ChooseOutline);
        });
    }

    private static void DrawBody(PortraitPainter painter, Turn turn)
    {
        painter.Draw(
            Fur, 22f, turn.Stick(new(0f, 140f, 0f), new(0f, 60f, 0f), 76f, 80f), turn.Stick(new(0f, 60f, 0f), new(0f, -30f, 0f), 80f, 88f),
            turn.Ball(-62f, 166f, 0f, 38f, 36f, 36f), turn.Ball(62f, 166f, 0f, 38f, 36f, 36f));

        ReadOnlySpan<(float X, float Y)> tufts =
        [
            (-34f, 150f), (-12f, 138f), (16f, 146f), (38f, 132f), (-46f, 118f), (-22f, 106f), (6f, 112f), (30f, 98f), (-6f, 162f), (52f, 150f),
            (-36f, 82f), (0f, 78f), (44f, 72f),
        ];

        foreach ((float x, float y) in tufts)
        {
            DrawTuft(painter, turn.Place(x, y, 60f));
        }
    }

    private static ArtPart CreateMantle()
    {
        return CreateBody(DrawMantle) with { Name = "mantle" };
    }

    private static void DrawMantle(PortraitPainter painter, Turn turn)
    {
        // The light mantle comes over the shoulders and ends in tufts.
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.Draw(
                Mantle, 8f, turn.Stick(new(side * 26f, 206f, -4f), new(side * 62f, 196f, 2f), 14f, 11f),
                turn.Stick(new(side * 62f, 196f, 2f), new(side * 86f, 180f, 0f), 11f, 3f),
                turn.Stick(new(side * 58f, 194f, 6f), new(side * 66f, 176f, 14f), 8f, 1.5f),
                turn.Stick(new(side * 42f, 198f, 8f), new(side * 47f, 178f, 18f), 9f, 1.5f),
                turn.Stick(new(side * 74f, 188f, 4f), new(side * 82f, 170f, 8f), 6f, 1.2f));
            painter.DrawFold(Mantle.Dark, turn.Place(side * 34f, 206f, 6f), turn.Place(side * 44f, 192f, 14f));
            painter.DrawFold(Mantle.Dark, turn.Place(side * 52f, 202f, 6f), turn.Place(side * 61f, 188f, 12f));
            painter.DrawFold(Mantle.Dark, turn.Place(side * 68f, 196f, 4f), turn.Place(side * 76f, 182f, 6f));
        }
    }

    /// <summary>Draws a few hairs, so that the fur does not look like cloth.</summary>
    private static void DrawTuft(PortraitPainter painter, Vector2 place)
    {
        painter.DrawFold(Fur.Light, place, place + new Vector2(2f, -6f), place + new Vector2(6f, -10f));
        painter.DrawFold(Fur.Light, place + new Vector2(5f, 1f), place + new Vector2(7f, -5f), place + new Vector2(10f, -8f));
        painter.DrawFold(Fur.Line, place + new Vector2(1f, -1f), place + new Vector2(3f, -7f), place + new Vector2(6f, -11f));
    }

    private static void DrawMane(PortraitPainter painter, Turn turn, float swing)
    {
        // The mantle goes from the head down the back. Its longest hair swings after the head.
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            Vector2 root = turn.Place(side * 34f, 272f, -14f);
            Vector2 middle = turn.Place(side * 48f, 236f, -14f) + new Vector2(swing * 2f, 0f);
            Vector2 low = new((side * 56f) + (swing * 3f), 198f);
            painter.Draw(Mantle, 6f, Stick(root.X, root.Y, middle.X, middle.Y, 14f, 14f), Stick(middle.X, middle.Y, low.X, low.Y, 14f, 18f));

            foreach ((float y, float length) in (ReadOnlySpan<(float Y, float Length)>)[(250f, 9f), (236f, 11f), (222f, 12f), (209f, 12f)])
            {
                float x = float.Lerp(middle.X, low.X, Math.Clamp((236f - y) / 38f, -0.4f, 1f)) + (side * 9f);
                painter.Draw(Mantle with { Line = Mantle.Middle }, 0f, Stick(x, y, x + (side * length) + (swing * 5f), y - 11f, 6f, 0.8f));
                painter.DrawFold(Mantle.Dark, new Vector2(x - (side * 6f), y + 4f), new Vector2(x + (side * 3f) + (swing * 2f), y - 7f));
            }
        }
    }

    private static void DrawHead(PortraitPainter painter, Turn turn)
    {
        painter.Draw(Fur, 16f, turn.Ball(0f, 256f, 0f, 52f, 40f, 44f), turn.Ball(0f, 236f, 14f, 42f, 27f, 34f));
        painter.Draw(Mantle, 0f, turn.Cover(new(0f, 258f, -1f), new(53.5f, 43f, 45f), IsMantle));

        foreach (float x in (ReadOnlySpan<float>)[-34f, -21f, -9f, 4f, 16f, 29f])
        {
            painter.DrawFold(Mantle.Dark, turn.Place(x * 0.8f, 299f, 14f), turn.Place(x, 291f, 28f), turn.Place(x * 1.06f, 285f, 34f));
        }
    }

    private static bool IsMantle(Vector3 place)
    {
        float side = float.RadiansToDegrees(MathF.Abs(MathF.Atan2(place.X, place.Z)));

        // The edge has tufts, which are longer in the middle of the brow.
        float tuft = MathF.Abs(((side / 13f) % 2f) - 1f) * 6f;
        return place.Y > float.Lerp(283f, 262f, MathF.Pow(MathF.Min(1f, side / 90f), 2f)) - tuft;
    }

    private static void DrawJaw(PortraitPainter painter, Turn turn, float open)
    {
        painter.Draw(Snout, 6f, turn.Ball(0f, 224f - (open * 14f), 34f, 24f, 14f, 22f), turn.Ball(0f, 230f - (open * 7f), 26f, 28f, 14f, 24f));
    }

    private static void DrawSnout(PortraitPainter painter, Turn turn)
    {
        // The bridge of the nose, and a cheek on each side of it.
        painter.Draw(
            Snout, 7f, turn.Stick(new(0f, 262f, 40f), new(0f, 246f, 52f), 9f, 13f), turn.Ball(-13f, 237f, 42f, 18f, 13f, 17f),
            turn.Ball(13f, 237f, 42f, 18f, 13f, 17f));

        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            foreach ((float x, float y) in (ReadOnlySpan<(float X, float Y)>)[(17f, 239f), (22f, 236f), (18f, 233f)])
            {
                Vector2 place = turn.Place(side * x, y, 52f);
                painter.DrawPixel(place.X, place.Y, 0, 0, Fur.Line);
            }
        }
    }

    private static void DrawTusks(PortraitPainter painter, Turn turn, float open)
    {
        // Two teeth of the lower jaw always stand out.
        float drop = open * 12f;
        painter.Draw(
            VillageColors.Tusk, 0f, turn.Stick(new(-14f, 226f - drop, 50f), new(-15f, 239f - drop, 51f), 3.4f, 1f),
            turn.Stick(new(14f, 226f - drop, 50f), new(15f, 239f - drop, 51f), 3.4f, 1f));
    }

    private static void DrawNose(PortraitPainter painter, Turn turn)
    {
        painter.Draw(VillageColors.BadgerNose, 4f, turn.Ball(0f, 250f, 58f, 13f, 7.5f, 8f), turn.Ball(0f, 245f, 59f, 8f, 6f, 6f));
        painter.DrawFold(Fur.Line, turn.Place(0f, 243f, 62f), turn.Place(0f, 239f, 60f));
    }
}

// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art.Places;

/// <summary>
/// The den of the badger, dug into the earth of Deep Sett and held up by timber and roots. The mother's empty honey jars stand in a row on
/// the upper shelf. The lower shelf was meant for the next row.
/// </summary>
internal static class DenArt
{
    private const int Width = 1280;
    private const int Height = 540;
    private const int UpperShelf = 318;
    private const int LowerShelf = 278;

    /// <summary>The round door to the outside.</summary>
    private static readonly Shape Door = Shapes.Ellipse(4f, 226f, 47f, 50f);

    public static DrawnPlace Draw()
    {
        return new DrawnPlace(
            "den",
            [
                new DrawnLayer("outside", 0.45f, false, OutsideArt.Draw()),
                new DrawnLayer("wall", 0.92f, false, DrawWall()),
                new DrawnLayer("roots", 1f, true, DrawRoots()),
            ],
            [
                new DrawnThing("snow behind the door", 0, 0, 0, [OutsideArt.DrawSnow()]),
                new DrawnThing("snow at the door", 1, 4, 174, [DrawSnowAtDoor()]),
                new DrawnThing("den candle flame", 1, 88, LowerShelf + 30, [RoomArt.DrawFlame(0), RoomArt.DrawFlame(1), RoomArt.DrawFlame(2)], 0.23f),
                new DrawnThing("mushrooms", 1, 292, 262, [DrawMushrooms()]),
                new DrawnThing("two halves on the shelf", 1, -76, LowerShelf + 7, [DrawHalves()]),
                new DrawnThing("full jar on the shelf", 1, -76, LowerShelf + 7, [RoomArt.DrawHoney()]),
            ]);
    }

    private static PixelPicture DrawWall()
    {
        PlacePainter painter = new(Width, Height);
        painter.PaintAll((x, y) =>
        {
            float door = Door(new Vector2(x + 0.5f, y + 0.5f));

            if (door < 0f)
            {
                return default;
            }

            // The hollow is round: its walls get darker toward the edges and the ceiling.
            float away = new Vector2(x / 470f, (y - 190f) / 330f).LengthSquared();
            float light = 0.6f - (0.42f * MathF.Min(1.3f, away));
            StonePlace pebble = painter.FindStone(x, y, 40, 30, 1f, 111);

            if (pebble.Own > 0.83f && pebble.Way.Length() < 0.3f)
            {
                return painter.ChooseStone(pebble with { ToGap = (0.3f - pebble.Way.Length()) * 34f }, PlaceColors.FieldStone, 0.9f, light - 0.06f, x, y);
            }

            float dug = MathF.Sin((x * 0.11f) + (y * 0.29f) + (6f * painter.FindSpots(x, y, 64, 112)));
            return PlacePainter.ChooseTone(PlaceColors.Den, light + (0.05f * dug) + (0.3f * (painter.FindSpots(x, y, 16, 113) - 0.5f)), x, y);
        });
        painter.Paint(-640, 0, Width, 130, (x, y) => y < 122 + (5f * Noise.GetSmooth(x, 20, Width, 114))
            ? PlacePainter.ChooseTone(PlaceColors.Den, 0.62f + (0.5f * (painter.FindSpots(x, y * 3, 16, 115) - 0.5f)) - (Math.Abs(x) / 1100f), x, y) : default);
        PaintDoorFrame(painter);
        PaintTimbers(painter);
        PaintShelves(painter);
        PaintBesideTheView(painter);
        return painter.Picture;
    }

    private static void PaintDoorFrame(PlacePainter painter)
    {
        painter.Paint(-62, 160, 132, 134, (x, y) =>
        {
            Vector2 place = new(x + 0.5f, y + 0.5f);
            float door = Door(place);

            if (door is < 0f or > 12f)
            {
                return default;
            }

            float angle = MathF.Atan2(place.Y - 226f, place.X - 4f) / MathF.Tau * 14f;
            bool isGap = angle - MathF.Floor(angle) < 0.07f || door > 10.8f || door < 1f;
            return isGap ? PlaceColors.Wood.Line
                : PlacePainter.ChooseTone(PlaceColors.Wood, 0.42f + (0.25f * Noise.Get((int)MathF.Floor(angle), 0, 116)) + (door < 4f ? 0.18f : 0f), x, y);
        });
    }

    private static void PaintTimbers(PlacePainter painter)
    {
        foreach (int x in (ReadOnlySpan<int>)[-560, -334, 334, 560])
        {
            painter.PaintBeam(x - 10, 118, 20, 262, PlaceColors.Timber, x);
        }

        painter.PaintBeam(-640, 372, Width, 22, PlaceColors.Timber, 117);

        foreach (int x in (ReadOnlySpan<int>)[-324, 324])
        {
            int way = -Math.Sign(x);
            painter.PaintSolid(
                Shapes.Line(11f, new(x, 330f), new(x + (way * 42f), 376f)), new PaintArea(Math.Min(x, x + (way * 42)) - 8, 322, 60, 62), PlaceColors.Timber, 3f);
        }
    }

    private static void PaintShelves(PlacePainter painter)
    {
        foreach (int shelf in (ReadOnlySpan<int>)[UpperShelf, LowerShelf])
        {
            painter.PaintBeam(-316, shelf, 264, 7, PlaceColors.Wood, shelf);

            foreach (int x in (ReadOnlySpan<int>)[-300, -184, -70])
            {
                painter.PaintBeam(x, shelf - 10, 5, 10, PlaceColors.Timber, x);
            }
        }

        // The mother's row. No two jars are the same, and all are empty.
        for (int jar = 0; jar < 8; jar++)
        {
            PaintEmptyJar(painter, -297 + (jar * 31), UpperShelf + 7, jar);
        }

        // Rings in the dust show where nobody put a jar yet.
        for (int place = 0; place < 8; place++)
        {
            painter.Fill(-305 + (place * 31), LowerShelf + 6, 16, 1, PlaceColors.Wood.Line);
        }

        // On the right: a shelf with a candle, a cup and a spoon.
        painter.PaintBeam(70, LowerShelf, 232, 7, PlaceColors.Wood, 118);
        painter.PaintBeam(110, LowerShelf - 10, 5, 10, PlaceColors.Timber, 119);
        painter.PaintBeam(280, LowerShelf - 10, 5, 10, PlaceColors.Timber, 120);
        painter.PaintSolid(Shapes.Box(79f, LowerShelf + 7f, 18f, 5f, 2f), new PaintArea(77, LowerShelf + 6, 22, 8), PlaceColors.Pot, 1.5f);
        painter.PaintSolid(Shapes.Box(84f, LowerShelf + 11f, 8f, 18f, 1f), new PaintArea(82, LowerShelf + 10, 12, 21), PlaceColors.Plaster, 2f);
        painter.PaintSolid(Shapes.Box(236f, LowerShelf + 7f, 26f, 20f, 6f), new PaintArea(234, LowerShelf + 6, 30, 24), PlaceColors.Pot, 4f);
        painter.PaintSolid(Shapes.Line(3f, new(250f, LowerShelf + 26f), new(264f, LowerShelf + 46f)), new PaintArea(246, LowerShelf + 24, 24, 26), PlaceColors.Wood, 1f);
    }

    private static void PaintEmptyJar(PlacePainter painter, int x, int bottom, int number)
    {
        float width = 17f + (6f * Noise.Get(number, 0, 121));
        float height = 23f + (9f * Noise.Get(number, 1, 121));
        Ramp ramp = number % 3 == 0 ? PlaceColors.Pot : number % 3 == 1 ? PlaceColors.Stone : PlaceColors.Rope;
        PaintArea area = new(x - 14, bottom, 28, 40);
        painter.PaintSolid(Shapes.Box(x - (width / 2f), bottom, width, height, 6f), area, ramp, 4f);

        // An open top without a lid: whoever looks sees the dark inside.
        painter.PaintSolid(Shapes.Ellipse(x, bottom + height, (width / 2f) - 1f, 3.4f), area, ramp, 1f);
        painter.Paint(Shapes.Ellipse(x, bottom + height, (width / 2f) - 3.4f, 2f), area, (_, _) => PlaceColors.Dark);
    }

    /// <summary>Only wide windows show these: a bed of leaves on the left, and roots with a heap of firewood on the right.</summary>
    private static void PaintBesideTheView(PlacePainter painter)
    {
        Vector3[] heaps = [new(-520f, 128f, 26f), new(-480f, 134f, 30f), new(-440f, 130f, 28f), new(-400f, 124f, 24f)];
        Plants.PaintLeaves(painter, heaps, PlaceColors.Rope, null, 122);

        for (int log = 0; log < 10; log++)
        {
            int row = log < 4 ? 0 : log < 7 ? 1 : log < 9 ? 2 : 3;
            int inRow = log - (row == 0 ? 0 : row == 1 ? 4 : row == 2 ? 7 : 9);
            Vector2 middle = new(400f + (row * 13f) + (inRow * 26f), 130f + (row * 22f));
            PaintArea area = new((int)middle.X - 14, (int)middle.Y - 14, 28, 28);
            painter.PaintSolid(Shapes.Ellipse(middle.X, middle.Y, 12f, 12f), area, PlaceColors.Wood, 3f);
            painter.Paint(Shapes.Outline(Shapes.Ellipse(middle.X, middle.Y, 6f, 6f), 1.3f), area, (_, _) => PlaceColors.Wood.Dark);
        }
    }

    /// <summary>Roots hang from the ceiling in front of everybody, at the edges of the view.</summary>
    private static PixelPicture DrawRoots()
    {
        PlacePainter painter = new(Width, Height);
        painter.PaintAll((x, y) =>
        {
            float corner = MathF.Max(0f, MathF.Abs(x) - 236f);
            float edge = 392f - (corner * 0.42f) - (12f * Noise.GetSmooth(x, 20, Width, 123)) - (4f * Noise.GetSmooth(x, 5, Width, 124));
            return y > edge ? PlacePainter.ChooseTone(PlaceColors.Earth, (y < edge + 2f ? 0.6f : 0.3f) + (0.4f * (painter.FindSpots(x, y, 16, 125) - 0.5f)), x, y) : default;
        });

        foreach ((float x, float y, float toX, float toY, float thickness) in (ReadOnlySpan<(float, float, float, float, float)>)
                 [
                     (-352f, 372f, -318f, 250f, 8f), (-60f, 400f, -34f, 338f, 4f), (322f, 372f, 306f, 292f, 7f), (286f, 380f, 238f, 334f, 5f),
                     (-420f, 350f, -372f, 226f, 10f), (420f, 350f, 384f, 214f, 10f), (120f, 400f, 104f, 346f, 4f), (-560f, 330f, -500f, 190f, 11f), (560f, 330f, 520f, 180f, 11f),
                 ])
        {
            Plants.PaintRoot(painter, new(x, y), new(toX, toY), thickness, PlaceColors.Root, (int)(x + 900f), 3);
        }

        return painter.Picture;
    }

    private static PixelPicture DrawSnowAtDoor()
    {
        PlacePainter painter = new(92, 26);
        painter.PaintAll((x, y) =>
        {
            bool isInDoor = Door(new Vector2(x + 4.5f, y + 174.5f)) < 0f;
            float edge = 13f + (4f * MathF.Sin(x * 0.07f)) + (Math.Abs(x) * 0.1f);
            return isInDoor && y < edge ? PlacePainter.ChooseTone(PlaceColors.Snow, 0.5f + (y / 40f), x, y) : default;
        });
        return painter.Picture;
    }

    /// <summary>Mushrooms that glow, as in all burrows of Deep Sett.</summary>
    private static PixelPicture DrawMushrooms()
    {
        PlacePainter painter = new(44, 34);
        Ramp cap = Ramp.FromHex(0x15424a, 0x2a7f84, 0x4cbcb4, 0x92ead4, 0xdcfff0);
        PaintArea area = new(-22, 0, 44, 34);

        foreach ((float x, float height, float size) in (ReadOnlySpan<(float, float, float)>)[(-10f, 14f, 8f), (10f, 11f, 7f), (0f, 24f, 9f)])
        {
            painter.PaintSolid(Shapes.Line(3f, new(x * 0.5f, 1f), new(x, height)), area, PlaceColors.Plaster, 1f);
            painter.PaintSolid(Shapes.Inside(Shapes.Ellipse(x, height, size, size * 0.8f), Shapes.Box(x - 12f, height - 1f, 24f, 14f)), area, cap, 2f);
        }

        return painter.Picture;
    }

    /// <summary>The mother's broken jar, whose halves the badger put on the shelf side by side.</summary>
    private static PixelPicture DrawHalves()
    {
        PlacePainter painter = new(52, 30);
        PaintArea area = new(-26, 0, 52, 30);
        Ramp clay = Jars.JarArt.All[3].Clay;
        painter.PaintSolid(Shapes.Polygon(new(-23f, 1f), new(-7f, 1f), new(-4f, 9f), new(-8f, 15f), new(-3f, 24f), new(-19f, 25f), new(-24f, 14f)), area, clay, 3f);
        painter.PaintSolid(Shapes.Polygon(new(8f, 1f), new(22f, 1f), new(24f, 14f), new(19f, 24f), new(6f, 22f), new(9f, 15f), new(4f, 8f)), area, clay, 3f);

        foreach (int x in (ReadOnlySpan<int>)[-18, -14, 14, 18])
        {
            painter.Paint(Shapes.Line(1.3f, new(x, 18f), new(x - 2f, 8f)), area, (_, _) => clay.Line);
        }

        return painter.Picture;
    }
}

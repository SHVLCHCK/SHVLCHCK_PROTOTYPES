// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.PixelArt;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art.Places;

/// <summary>
/// The inside of the well, from the rim to the great stone, in one tall picture. The deeper it goes, the older are its walls: cut stones,
/// stones from the fields, great old blocks, and clay. A badger was here first, so its claw marks are everywhere for those who look.
/// </summary>
internal static class WellArt
{
    private const int Width = 1280;
    private const int Height = 1600;

    /// <summary>The earth moves faster than the wall behind it, so its meadow is this much higher to be beside the rim.</summary>
    private const int EarthHigher = 108;

    /// <summary>How far the round wall reaches to both sides.</summary>
    private const float Radius = 372f;

    /// <summary>Where the mud at the bottom begins.</summary>
    private const int MudY = 146;

    /// <summary>The lower edge of the view in each chapter, and near the rim for the last jar.</summary>
    private static readonly int[] Views = [1040, 800, 560, 300, 1240];

    public static DrawnPlace Draw()
    {
        PixelPicture wall = DrawWall();
        List<DrawnThing> things = [];

        for (int chapter = 0; chapter < Views.Length; chapter++)
        {
            things.Add(new DrawnThing($"{Jars.JarArt.All[chapter].Name} in the wall", 0, 34, Views[chapter] + 246, [DrawJarInWall(chapter)]));
        }

        things.Add(new DrawnThing("hole in the wall", 0, 34, Views[0] + 242, [DrawHole()]));
        things.Add(new DrawnThing("lantern", 0, -238, 0, [DrawLantern()]));
        things.Add(new DrawnThing("gap beside the stone", 0, -80, 196, [DrawGap()]));
        things.Add(new DrawnThing("great stone", 0, 0, 96, [DrawGreatStone()]));
        things.Add(new DrawnThing("water in the shaft", 0, 0, 0, [DrawWater(0), DrawWater(1), DrawWater(2)], 0.4f));
        return new DrawnPlace(
            "well",
            [new DrawnLayer("wall", 0.92f, false, wall), new DrawnLayer("earth", 1f, true, DrawEarth())],
            things);
    }

    private static PixelPicture DrawWall()
    {
        PlacePainter painter = new(Width, Height);
        painter.PaintAll((x, y) => MathF.Abs(x) >= Radius ? PlaceColors.Dark : ChooseWall(painter, x, y));

        PaintRim(painter);
        PaintClaws(painter);
        PaintRoots(painter);
        PaintLadder(painter);
        VillageArt.PaintRope(painter, -238, 150, Height - 150);
        PaintBottom(painter);

        return painter.Picture;
    }

    private static Color ChooseWall(PlacePainter painter, int x, int y)
    {
        float across = x / Radius;
        float around = MathF.Asin(across) * Radius * 1.02f;

        // The rows bend down in the middle, because the wall is round and everybody looks down a little.
        float bend = 26f * MathF.Sqrt(1f - (across * across));
        float height = y + bend;
        float light = 0.56f - (0.5f * MathF.Pow(MathF.Abs(across), 2.2f)) - (0.05f * across);
        float change = 26f * (painter.FindSpots((int)around, y, 64, 17) - 0.5f);
        float damp = painter.FindSpots((int)around, y, 32, 18);

        if (height + change > 1230f)
        {
            bool isMoss = damp > 0.66f;
            return painter.ChooseStone(painter.FindStone(around, height, 40, 20, 0.12f, 1), isMoss ? PlaceColors.Moss : PlaceColors.CutStone, 1.5f, light, x, y);
        }

        if (height + change > 985f)
        {
            bool isMoss = damp > 0.74f;
            return painter.ChooseStone(painter.FindStone(around, height, 40, 26, 0.45f, 2), isMoss ? PlaceColors.Moss : PlaceColors.CutStone, 2f, light - 0.03f, x, y);
        }

        if (height + change > 735f)
        {
            return painter.ChooseStone(painter.FindStone(around, height, 40, 32, 0.85f, 3), PlaceColors.FieldStone, 2.6f, light - 0.02f, x, y);
        }

        if (height + change > 500f)
        {
            return painter.ChooseStone(painter.FindStone(around, height, 80, 52, 0.5f, 4), PlaceColors.OldStone, 2.6f, light - 0.03f, x, y);
        }

        // Below all stones is clay in bands, with pebbles in it.
        StonePlace pebble = painter.FindStone(around, height, 40, 34, 1f, 5);

        if (pebble.Own > 0.72f && pebble.Way.Length() < 0.36f)
        {
            return painter.ChooseStone(pebble with { ToGap = (0.36f - pebble.Way.Length()) * 34f }, PlaceColors.OldStone, 0.9f, light, x, y);
        }

        float band = MathF.Sin((height / 21f) + (5f * painter.FindSpots((int)around, y, 64, 19)));
        Ramp ramp = band > 0.55f ? PlaceColors.BlueClay : PlaceColors.Clay;
        float edge = MathF.Abs(band - 0.55f) < 0.09f ? -0.2f : 0f;
        return PlacePainter.ChooseTone(ramp, light - 0.05f + edge + (0.5f * (painter.FindSpots((int)around, y * 2, 16, 20) - 0.5f)), x, y);
    }

    /// <summary>Daylight at the top, with the rope and the roof of the well against the sky.</summary>
    private static void PaintRim(PlacePainter painter)
    {
        painter.PaintAll((x, y) =>
        {
            float across = Math.Clamp(x / Radius, -1f, 1f);
            float edge = 1548f - (26f * MathF.Sqrt(1f - (across * across)));
            return y > edge + 16f ? PlacePainter.ChooseTone(PlaceColors.Sky, 0.85f, x, y)
                : y > edge ? (Noise.Repeat(x, 46) == 0 || y < edge + 2f ? PlaceColors.Stone.Dark : PlaceColors.Stone.Light)
                : default;
        });
    }

    /// <summary>Three scratches side by side. They are faint above, and clear in the clay, where the badger dug.</summary>
    private static void PaintClaws(PlacePainter painter)
    {
        foreach ((int x, int y, int length, Ramp ramp) in (ReadOnlySpan<(int, int, int, Ramp)>)
                 [
                     (-66, 1322, 26, PlaceColors.CutStone), (126, 1262, 22, PlaceColors.CutStone), (-58, 1090, 30, PlaceColors.FieldStone),
                     (112, 1022, 26, PlaceColors.FieldStone), (-64, 842, 36, PlaceColors.OldStone), (120, 776, 30, PlaceColors.OldStone),
                     (-62, 618, 66, PlaceColors.Clay), (-20, 520, 52, PlaceColors.Clay), (108, 604, 60, PlaceColors.Clay), (128, 500, 54, PlaceColors.Clay),
                 ])
        {
            bool isClear = length > 40;

            for (int claw = 0; claw < 3; claw++)
            {
                float left = x + (claw * (isClear ? 11f : 7f));
                float top = y + (claw == 1 ? 5f : 0f);
                Vector2 from = new(left, top);
                Vector2 to = new(left - (length * 0.22f), top - length);
                PaintArea area = new(x - 24, y - length - 6, 60, length + 16);
                painter.Paint(Shapes.Line(isClear ? 4.4f : 1.5f, from, to), area, (_, _) => isClear ? ramp.Line : ramp.Dark);

                if (isClear)
                {
                    painter.Paint(Shapes.Line(1.4f, from + new Vector2(2.6f, -1f), to + new Vector2(2.6f, 1f)), area, (_, _) => ramp.Light);
                }
            }
        }
    }

    private static void PaintRoots(PlacePainter painter)
    {
        foreach ((Vector2 from, Vector2 to, float thickness) in (ReadOnlySpan<(Vector2, Vector2, float)>)
                 [
                     (new(-330f, 1050f), new(-120f, 960f), 6f), (new(330f, 1010f), new(150f, 930f), 5f),
                     (new(-340f, 880f), new(-90f, 740f), 11f), (new(340f, 900f), new(110f, 770f), 10f), (new(300f, 760f), new(90f, 660f), 8f),
                     (new(-330f, 700f), new(-110f, 560f), 13f), (new(335f, 640f), new(140f, 470f), 12f), (new(-335f, 520f), new(-130f, 400f), 9f),
                 ])
        {
            Plants.PaintRoot(painter, from, to, thickness, PlaceColors.Root, (int)from.Y, 3);
        }
    }

    private static void PaintLadder(PlacePainter painter)
    {
        const int left = 214;

        for (int rung = 0; rung < 48; rung++)
        {
            // The smith made four of them new.
            bool isNew = rung is 31 or 36 or 37 or 41;
            painter.PaintBeam(left, 150 + (rung * 30), 58, 7, isNew ? PlaceColors.Wood : PlaceColors.OldWood, rung);
        }

        painter.PaintBeam(left - 5, 130, 9, Height - 130, PlaceColors.OldWood, 90);
        painter.PaintBeam(left + 54, 130, 9, Height - 130, PlaceColors.OldWood, 91);
    }

    private static void PaintBottom(PlacePainter painter)
    {
        // The way of the water and of the badgers begins behind the great stone.
        PaintHole(painter, -4, 176, 56f, 46f);
        painter.Paint((int)-Radius, 0, (int)(2 * Radius), MudY + 20, (x, y) =>
        {
            float across = x / Radius;
            float edge = MudY + 8f - (18f * MathF.Sqrt(1f - (across * across))) + (3f * Noise.GetSmooth(x, 16, Width, 30));

            if (y > edge)
            {
                return default;
            }

            bool isWet = painter.FindSpots(x, y * 3, 32, 31) > 0.62f;
            float light = 0.46f - (0.3f * across * across) + (0.6f * (painter.FindSpots(x, y * 3, 16, 32) - 0.5f));
            return PlacePainter.ChooseTone(PlaceColors.Mud, isWet ? light + 0.2f : light, x, y);
        });
    }

    private static void PaintHole(PlacePainter painter, int middle, int middleY, float radiusX, float radiusY)
    {
        Shape hole = Shapes.Ellipse(middle, middleY, radiusX, radiusY);
        PaintArea area = new(middle - (int)radiusX - 5, middleY - (int)radiusY - 5, ((int)radiusX * 2) + 10, ((int)radiusY * 2) + 10);
        painter.Paint(area.Left, area.Bottom, area.Width, area.Height, (x, y) =>
        {
            float distance = hole(new Vector2(x + 0.5f, y + 0.5f)) + (3f * (Noise.Get(x / 3, y / 3, 33) - 0.5f));
            return distance >= 2f ? default
                : distance >= 0f ? (y < middleY ? PlaceColors.Clay.Middle : PlaceColors.Clay.Line)
                : distance > -7f && y < middleY ? PlacePainter.ChooseTone(PlaceColors.Clay, 0.3f + (distance / 40f), x, y)
                : PlaceColors.Dark;
        });
    }

    /// <summary>What is left in the wall when a jar was taken out.</summary>
    private static PixelPicture DrawHole()
    {
        PlacePainter painter = new(68, 60);
        PaintHole(painter, 0, 30, 27f, 24f);
        return painter.Picture;
    }

    /// <summary>The lower end of a jar that lies in the wall, with clay around it.</summary>
    private static PixelPicture DrawJarInWall(int chapter)
    {
        PlacePainter painter = new(64, 56);
        Ramp ramp = Jars.JarArt.All[chapter].Clay;
        float radius = chapter == 2 ? 17f : 22f;
        PaintArea area = new(-32, 0, 64, 56);
        painter.Paint(Shapes.Ellipse(0f, 26f, 30f, 26f), area, (x, y) => PlacePainter.ChooseTone(PlaceColors.Clay, 0.3f + (0.2f * Noise.Get(x / 3, y / 3, 34)), x, y));
        painter.PaintSolid(Shapes.Ellipse(0f, 27f, radius, radius * 0.92f), area, ramp, 4f);
        painter.Paint(Shapes.Outline(Shapes.Ellipse(-1f, 28f, radius * 0.62f, radius * 0.56f), 1.4f), area, (_, _) => ramp.Dark);
        painter.Paint(Shapes.Outline(Shapes.Ellipse(-1f, 28f, radius * 0.3f, radius * 0.27f), 1.2f), area, (_, _) => ramp.Dark);
        return painter.Picture;
    }

    private static PixelPicture DrawLantern()
    {
        PlacePainter painter = new(26, 46);
        PaintArea area = new(-13, 0, 26, 46);
        painter.Paint(Shapes.Outline(Shapes.Ellipse(0f, 34f, 7f, 9f), 1.6f), area, (_, _) => PlaceColors.Iron.Middle);
        painter.PaintSolid(Shapes.Polygon(new(-10f, 28f), new(10f, 28f), new(4f, 36f), new(-4f, 36f)), area, PlaceColors.Iron);
        painter.Fill(-8, 5, 16, 23, PlaceColors.Honey.Light);
        painter.Paint(Shapes.Ellipse(0f, 14f, 4f, 8f), area, (_, _) => PlaceColors.Honey.Shine);

        foreach (int x in (ReadOnlySpan<int>)[-9, -1, 7])
        {
            painter.Fill(x, 5, 2, 23, PlaceColors.Iron.Dark);
        }

        painter.PaintSolid(Shapes.Box(-11f, 1f, 22f, 5f, 1f), area, PlaceColors.Iron);
        return painter.Picture;
    }

    private static PixelPicture DrawGreatStone()
    {
        PlacePainter painter = new(280, 170);
        Shape stone = Shapes.Polygon(
            new(-128f, 0f), new(-134f, 52f), new(-112f, 104f), new(-66f, 142f), new(2f, 156f), new(70f, 146f), new(118f, 108f), new(134f, 56f), new(126f, 0f));
        painter.Paint(stone, new PaintArea(-140, 0, 280, 170), (x, y) =>
        {
            Vector2 place = new(x + 0.5f, y + 0.5f);
            float distance = stone(place);
            float leaning = stone(place + new Vector2(-14f, 16f)) > -8f ? 0.2f : 0f;
            float plane = painter.FindStone(x, y + (x * 0.4f) + 300f, 70, 56, 0.8f, 36).Own * 0.16f;
            float crack = MathF.Abs(MathF.Sin((x * 0.021f) + (y * 0.034f) + (2.2f * Noise.GetSmooth(x + 640, 40, 1280, 37)))) < 0.03f ? -0.25f : 0f;
            float grain = 0.2f * (Noise.Get(x / 2, y / 2, 38) - 0.5f);
            bool isMud = y < 40 + (10f * Noise.GetSmooth(x + 640, 20, 1280, 39));
            return distance > -1.4f ? PlaceColors.OldStone.Line
                : PlacePainter.ChooseTone(isMud ? PlaceColors.Mud : PlaceColors.OldStone, 0.3f + leaning + plane + crack + grain + (y / 700f), x, y);
        });
        return painter.Picture;
    }

    /// <summary>A narrow crack in the wall, too narrow for a smith.</summary>
    private static PixelPicture DrawGap()
    {
        PlacePainter painter = new(40, 84);
        Shape gap = Shapes.Line(13f, new(6f, 0f), new(2f, 26f), new(6f, 46f), new(-2f, 66f));
        painter.PaintAll((x, y) =>
        {
            float distance = gap(new Vector2(x + 0.5f, y + 0.5f)) + (3f * (Noise.Get(x / 2, y / 3, 41) - 0.5f));
            return distance >= 3f ? default
                : distance >= 0f ? PlacePainter.ChooseTone(PlaceColors.Clay, x < 2 ? 0.15f : 0.7f, x, y)
                : PlaceColors.Dark;
        });
        return painter.Picture;
    }

    private static PixelPicture DrawWater(int frame)
    {
        PlacePainter painter = new((int)(2 * Radius) - 24, 158);
        painter.PaintAll((x, y) =>
        {
            float across = x / Radius;
            float edge = 156f - (18f * MathF.Sqrt(Math.Max(0f, 1f - (across * across))));

            if (y > edge)
            {
                return default;
            }

            float wave = MathF.Sin((x * 0.05f) + (y * 0.5f) + (frame * 2.1f)) * MathF.Sin((y * 0.8f) - (x * 0.021f) + frame);
            return PlacePainter.ChooseTone(PlaceColors.Water, 0.32f + (y > edge - 2f ? 0.35f : 0f) + (wave > 0.78f ? 0.34f : 0f) - (0.2f * across * across), x, y);
        });
        return painter.Picture;
    }

    /// <summary>The earth around the well, cut open in front. In usual windows only its edge shows.</summary>
    private static PixelPicture DrawEarth()
    {
        PlacePainter painter = new(Width, Height + EarthHigher);
        painter.PaintAll((x, y) =>
        {
            float edge = 306f + (10f * Noise.GetSmooth(y, 40, 1600, 51)) + (5f * Noise.GetSmooth(y + (x > 0 ? 700 : 0), 10, 1600, 52));
            float inside = MathF.Abs(x) - edge;

            if (inside < 0f)
            {
                return default;
            }

            // Near the rim it is the meadow, and above that the sky.
            if (y > 1552f + EarthHigher + (5f * Noise.Get(x / 2, 0, 53)))
            {
                return default;
            }

            if (y > 1534 + EarthHigher)
            {
                return PlacePainter.ChooseTone(PlaceColors.Meadow, 0.6f, x, y);
            }

            StonePlace pebble = painter.FindStone(x, y, 40, 36, 1f, 54);

            if (pebble.Own > 0.8f && pebble.Way.Length() < 0.33f)
            {
                return painter.ChooseStone(pebble with { ToGap = (0.33f - pebble.Way.Length()) * 34f }, PlaceColors.FieldStone, 0.9f, 0.3f, x, y);
            }

            float light = 0.4f - (MathF.Min(inside, 60f) / 260f) + (0.5f * (painter.FindSpots(x, y, 32, 55) - 0.5f));
            return inside < 1.5f ? PlaceColors.Earth.Light : PlacePainter.ChooseTone(PlaceColors.Earth, light, x, y);
        });

        for (int root = 0; root < 20; root++)
        {
            int side = root % 2 == 0 ? -1 : 1;
            float y = 420f + (root * 54f);
            Plants.PaintRoot(painter, new(side * (520f + (60f * Noise.Get(root, 0, 56))), y + 50f), new(side * (302f - (24f * Noise.Get(root, 1, 56))), y - 30f), 9f, PlaceColors.Root, 100 + root, 2);
        }

        return painter.Picture;
    }
}

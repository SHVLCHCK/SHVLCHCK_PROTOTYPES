// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.PixelArt;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art.Places;

/// <summary>
/// The square of the village above the badgers of Deep Sett, on a spring day. Evening and night come from the lights of the game. The well
/// is seen a little from above, so that everybody can see how much water it has.
/// </summary>
internal static class VillageArt
{
    private const int Width = 1280;
    private const int Height = 540;

    /// <summary>The mill stands on a hill of its own, where the moon comes up.</summary>
    private const int MillX = -118;

    /// <summary>The middle of the opening of the well.</summary>
    private const int RimY = 172;

    private static readonly Shape Opening = Shapes.Ellipse(0f, RimY, 62f, 17f);

    public static DrawnPlace Draw()
    {
        return new DrawnPlace(
            "village",
            [
                new DrawnLayer("sky", 0.05f, false, DrawSky()),
                new DrawnLayer("hills", 0.25f, false, DrawHills()),
                new DrawnLayer("houses", 0.6f, false, DrawHouses()),
                new DrawnLayer("square", 0.9f, false, DrawSquare()),
                new DrawnLayer("branch", 1f, true, DrawBranch()),
            ],
            [
                new DrawnThing("moon", 0, -112, 276, [DrawMoon(17)]),
                new DrawnThing("stars", 0, 0, 215, [DrawStars()]),
                new DrawnThing("lit window left", 2, -276, 207, [DrawLitWindow()]),
                new DrawnThing("lit window right", 2, 233, 201, [DrawLitWindow()]),
                new DrawnThing("lit window far", 2, 77, 195, [DrawLitWindow()]),
                new DrawnThing("a little water", 3, 0, RimY - 17, [DrawWater(-9f, 0), DrawWater(-9f, 1), DrawWater(-9f, 2)], 0.45f),
                new DrawnThing("much water", 3, 0, RimY - 17, [DrawWater(-1.5f, 0), DrawWater(-1.5f, 1), DrawWater(-1.5f, 2)], 0.35f),
            ]);
    }

    public static PixelPicture DrawMoon(int radius)
    {
        PlacePainter painter = new((2 * radius) + 2, (2 * radius) + 2);
        int middle = radius + 1;
        painter.Paint(Shapes.Ellipse(0f, middle, radius, radius), new PaintArea(-middle, 0, 2 * middle, 2 * middle), (x, y) =>
        {
            bool isSpot = new Vector2(x + 5, y - middle - 3).Length() < radius * 0.28f || new Vector2(x - 6, y - middle + 5).Length() < radius * 0.2f
                || new Vector2(x - 4, y - middle - 8).Length() < radius * 0.15f;
            return isSpot ? VillageColors.FromHex(0xd8d6c4) : PlaceColors.MoonLight;
        });
        return painter.Picture;
    }

    private static PixelPicture DrawSky()
    {
        PlacePainter painter = new(Width, Height);
        painter.PaintAll((x, y) => PlacePainter.ChooseTone(PlaceColors.Sky, 1f - ((y - 170) / 300f), x, y));

        foreach ((int x, int y, int size) in (ReadOnlySpan<(int, int, int)>)
                 [(-250, 318, 34), (150, 336, 26), (420, 300, 36), (-520, 290, 30), (20, 420, 44), (-330, 470, 36), (350, 455, 40), (585, 390, 28)])
        {
            PaintCloud(painter, x, y, size);
        }

        return painter.Picture;
    }

    private static void PaintCloud(PlacePainter painter, int middleX, int bottom, int size)
    {
        Vector3[] heaps =
        [
            new(-1.5f, 0.15f, 0.42f), new(-0.8f, 0.3f, 0.6f), new(0.1f, 0.45f, 0.75f), new(0.95f, 0.25f, 0.55f), new(1.6f, 0.1f, 0.35f),
        ];
        painter.Paint(middleX - (2 * size), bottom, 4 * size, 2 * size, (x, y) =>
        {
            Vector2 place = new Vector2(x - middleX, y - bottom) / size;
            float best = float.MaxValue;

            foreach (Vector3 heap in heaps)
            {
                Vector2 way = (place - new Vector2(heap.X, heap.Y)) / heap.Z;

                best = MathF.Min(best, way.Length());
            }

            // Its round upper edges are bright, and it is a little gray below.
            float light = 0.25f + (0.55f * place.Y) + (0.35f * MathF.Pow(MathF.Min(best, 1f), 3f)) + (0.3f * (painter.FindSpots(x, y, 16, bottom) - 0.5f));
            return best > 1f ? default : PlacePainter.ChooseTone(PlaceColors.Cloud, light, x, y);
        });
    }

    private static PixelPicture DrawHills()
    {
        PlacePainter painter = new(Width, Height);
        painter.PaintAll((x, y) =>
        {
            float far = 222f + Wave(x, 2, 16f, 0.4f) + Wave(x, 5, 7f, 1.9f);
            return y < far ? PlacePainter.ChooseTone(PlaceColors.FarHill, 0.45f + ((y - far) / 60f) + (0.3f * painter.FindSpots(x, y, 32, 3)), x, y) : default;
        });
        PaintMill(painter, MillX, 238);
        painter.PaintAll((x, y) =>
        {
            float near = FindNearHill(x);
            float light = 0.62f + ((y - near) / 90f) + (0.45f * (painter.FindSpots(x, y, 32, 8) - 0.5f));
            return y < near ? PlacePainter.ChooseTone(PlaceColors.NearHill, y > near - 1.5f ? 0.85f : light, x, y) : default;
        });

        for (int tree = 0; tree < 34; tree++)
        {
            int x = (int)(Noise.Get(tree, 0, 21) * Width) - (Width / 2);
            int size = 7 + (int)(5f * Noise.Get(tree, 1, 21));

            if (Math.Abs(x - MillX) > 26)
            {
                Plants.PaintTree(painter, x, (int)FindNearHill(x) - 5, size, PlaceColors.Leaf, null, 30 + tree);
            }
        }

        return painter.Picture;

        static float FindNearHill(int x)
        {
            return 211f + Wave(x, 3, 13f, 2.4f) + Wave(x, 7, 4f, 0.3f) + (24f * MathF.Exp(-MathF.Pow((x - MillX) / 70f, 2f)));
        }
    }

    /// <summary>A height that is the same at both sides of the picture.</summary>
    private static float Wave(int x, int times, float height, float start)
    {
        return height * MathF.Sin((x * times * MathF.Tau / Width) + start);
    }

    private static void PaintMill(PlacePainter painter, int x, int bottom)
    {
        painter.PaintSolid(
            Shapes.Polygon(new(x - 13f, bottom - 6), new(x + 13f, bottom - 6), new(x + 9f, bottom + 40), new(x - 9f, bottom + 40)),
            new PaintArea(x - 15, bottom - 7, 30, 50),
            PlaceColors.Plaster,
            3f);
        painter.PaintSolid(
            Shapes.Polygon(new(x - 12f, bottom + 40), new(x + 12f, bottom + 40), new(x, bottom + 56)), new PaintArea(x - 13, bottom + 39, 26, 19), PlaceColors.RedRoof);
        painter.Fill(x - 2, bottom + 22, 4, 6, PlaceColors.Timber.Dark);

        for (int wing = 0; wing < 4; wing++)
        {
            float angle = 0.5f + (wing * MathF.PI / 2f);
            Vector2 way = new(MathF.Cos(angle), MathF.Sin(angle));
            Vector2 side = new(-way.Y, way.X);
            Vector2 hub = new(x, bottom + 42);
            painter.Paint(
                Shapes.Polygon(hub + (way * 7f), hub + (way * 34f), hub + (way * 34f) + (side * 7f), hub + (way * 7f) + (side * 6f)),
                new PaintArea(x - 40, bottom, 80, 84),
                (atX, atY) => (atX + atY) % 4 == 0 ? PlaceColors.OldWood.Middle : PlaceColors.Plaster.Light);
            painter.Paint(Shapes.Line(1.8f, hub, hub + (way * 35f)), new PaintArea(x - 40, bottom, 80, 84), (_, _) => PlaceColors.Timber.Dark);
        }
    }

    private static PixelPicture DrawHouses()
    {
        PlacePainter painter = new(Width, Height);
        painter.PaintAll((x, y) => y < 176 + Wave(x, 4, 3f, 0f)
            ? PlacePainter.ChooseTone(PlaceColors.Meadow, 0.42f + (0.4f * (painter.FindSpots(x, y, 32, 4) - 0.5f)), x, y) : default);

        Plants.PaintTree(painter, -345, 168, 40, PlaceColors.Leaf, null, 61);
        Plants.PaintTree(painter, 345, 168, 44, PlaceColors.Leaf, null, 62);
        Plants.PaintTree(painter, 178, 172, 26, PlaceColors.Leaf, PlaceColors.Blossom, 64);
        Plants.PaintTree(painter, 520, 168, 38, PlaceColors.Leaf, null, 65);
        PaintHouse(painter, 92, 172, 56, 42, 34, PlaceColors.RedRoof, 5);
        PaintHouse(painter, -246, 166, 118, 78, 58, PlaceColors.RedRoof, 1);
        PaintHouse(painter, 262, 166, 112, 66, 56, PlaceColors.BlueRoof, 2);
        PaintHouse(painter, -470, 166, 110, 64, 52, PlaceColors.BlueRoof, 3);
        PaintHouse(painter, 440, 166, 104, 74, 54, PlaceColors.RedRoof, 4);
        PaintHouse(painter, 608, 166, 96, 60, 50, PlaceColors.BlueRoof, 6);

        // A low fence joins the gardens.
        for (int x = -640; x < 640; x += 9)
        {
            bool isWay = Math.Abs(x) < 54 || Math.Abs(x - 330) < 14 || Math.Abs(x + 372) < 14;

            if (!isWay)
            {
                painter.PaintBeam(x, 160, 4, 19 + (int)(3f * Noise.Get(x, 0, 9)), PlaceColors.OldWood, x);
                painter.Fill(x + 4, 170, 5, 2, PlaceColors.OldWood.Middle);
                painter.Fill(x + 4, 169, 5, 1, PlaceColors.OldWood.Line);
            }
        }

        return painter.Picture;
    }

    private static void PaintHouse(PlacePainter painter, int middle, int bottom, int width, int wallHeight, int roofHeight, Ramp roof, int seed)
    {
        int left = middle - (width / 2);
        painter.Paint(left, bottom, width, wallHeight, (x, y) =>
        {
            float shade = y > bottom + wallHeight - 7 ? -0.3f : 0f;
            return x == left || x == left + width - 1 ? PlaceColors.Plaster.Line
                : PlacePainter.ChooseTone(PlaceColors.Plaster, 0.62f - (0.2f * (x - left) / width) + shade + (0.3f * (painter.FindSpots(x, y, 16, seed) - 0.5f)), x, y);
        });
        painter.Paint(left, bottom, width, 11, (x, y) => painter.ChooseStone(painter.FindStone(x, y, 10, 6, 0.4f, seed), PlaceColors.Stone, 1.1f, 0.5f, x, y));

        foreach (int post in (ReadOnlySpan<int>)[left, middle - 3, left + width - 5])
        {
            painter.PaintBeam(post, bottom + 10, 5, wallHeight - 10, PlaceColors.Timber, seed);
        }

        painter.PaintBeam(left, bottom + 10, width, 5, PlaceColors.Timber, seed);
        painter.PaintBeam(left, bottom + wallHeight - 5, width, 5, PlaceColors.Timber, seed);

        // The gable has beams in it, and the roof stands out over both sides.
        painter.Paint(
            Shapes.Polygon(new(left, bottom + wallHeight), new(left + width, bottom + wallHeight), new(middle, bottom + wallHeight + roofHeight)),
            new PaintArea(left, bottom + wallHeight, width, roofHeight),
            (x, y) => Math.Abs(x - middle) < 3 || (y - bottom - wallHeight) % 22 < 3
                ? PlaceColors.Timber.Middle : PlacePainter.ChooseTone(PlaceColors.Plaster, 0.45f, x, y));
        PaintRoofSide(-1);
        PaintRoofSide(1);

        // Two windows with shutters and flowers, and a door.
        int windowY = bottom + (wallHeight / 2) + 2;
        PaintWindow(painter, middle - (width / 4) - 1, windowY);
        PaintWindow(painter, middle + (width / 4), windowY);

        if (width > 100)
        {
            painter.PaintBeam(middle + 6, bottom, 17, 32, PlaceColors.Wood, seed + 3);
            painter.Fill(middle + 19, bottom + 15, 2, 2, PlaceColors.Honey.Light);
        }

        void PaintRoofSide(int side)
        {
            Vector2 top = new(middle, bottom + wallHeight + roofHeight + 7);
            Vector2 low = new(middle + (side * ((width / 2f) + 11f)), bottom + wallHeight - 6);
            Vector2 inside = new(0f, -13f);
            painter.Paint(
                Shapes.Polygon(top, low, low + inside + new Vector2(-side * 3f, 4f), top + inside),
                new PaintArea(middle - width, bottom + wallHeight - 20, 2 * width, roofHeight + 32),
                (x, y) =>
                {
                    float along = Math.Abs(x - middle);
                    float across = top.Y - (along * (top.Y - low.Y) / ((width / 2f) + 11f)) - y;
                    bool isGap = (int)along % 7 == 0 || across > 8f;
                    return across < 1.6f ? roof.Light : PlacePainter.ChooseTone(roof, (side < 0 ? 0.62f : 0.42f) - (isGap ? 0.27f : 0f), x, y);
                });
        }
    }

    private static void PaintWindow(PlacePainter painter, int middle, int bottom)
    {
        painter.PaintBeam(middle - 8, bottom - 2, 16, 21, PlaceColors.Timber);
        painter.Paint(middle - 6, bottom, 12, 17, (x, y) =>
            x == middle || y == bottom + 9 ? PlaceColors.Timber.Middle : PlacePainter.ChooseTone(PlaceColors.Glass, 0.35f + ((y - bottom - x + middle) / 44f), x, y));

        for (int flower = 0; flower < 8; flower++)
        {
            painter.Fill(middle - 8 + (flower * 2), bottom - 3 + (flower % 2), 2, 3, flower % 3 == 0 ? PlaceColors.Curtain.Shine : PlaceColors.Leaf.Light);
        }
    }

    private static PixelPicture DrawSquare()
    {
        PlacePainter painter = new(Width, Height);
        painter.PaintAll((x, y) =>
        {
            float edge = 158f + Wave(x, 5, 2f, 0.7f) + (2f * Noise.Get(x / 2, 0, 5));

            if (y > edge)
            {
                return default;
            }

            // A trodden way leads around the well and up to the houses.
            float way = MathF.Min(new Vector2(x / 190f, (y - 122f) / 34f).Length(), MathF.Abs(x - ((y - 120) * 0.5f)) / (40f + (150 - y)));
            float rough = 0.35f * (painter.FindSpots(x, y * 2, 16, 6) - 0.5f);

            if (way + rough < 1f)
            {
                float stone = Noise.Get(x / 5, y / 3, 7) < 0.1f ? 0.22f : 0f;
                return PlacePainter.ChooseTone(PlaceColors.Path, 0.56f + rough + stone, x, y);
            }

            float blade = Noise.Get(x, y / 4, 8) < 0.2f ? 0.17f : 0f;
            return PlacePainter.ChooseTone(PlaceColors.Meadow, 0.5f + (0.5f * (painter.FindSpots(x, y * 2, 32, 12) - 0.5f)) + blade, x, y);
        });

        // Small flowers in the grass.
        for (int flower = 0; flower < 160; flower++)
        {
            int x = (int)(Noise.Get(flower, 0, 14) * Width) - 640;
            int y = 100 + (int)(Noise.Get(flower, 1, 14) * 56f);

            if (Math.Abs(x) > 185)
            {
                Color color = (flower % 3) switch { 0 => PlaceColors.Blossom.Shine, 1 => PlaceColors.Honey.Light, _ => PlaceColors.Curtain.Shine };
                painter.Fill(x, y, 2, 2, color);
                painter.Fill(x, y - 2, 1, 2, PlaceColors.Leaf.Middle);
            }
        }

        PaintWell(painter);
        return painter.Picture;
    }

    private static void PaintWell(PlacePainter painter)
    {
        const int half = 82;
        const int wallBottom = 104;
        Shape outside = Shapes.Ellipse(0f, RimY, half, 24f);
        Shape foot = Shapes.Ellipse(0f, wallBottom, half + 2f, 24f);

        // Its shadow, and then the round wall.
        painter.Paint(Shapes.Ellipse(14f, wallBottom - 4f, half + 14f, 27f), new PaintArea(-100, 60, 220, 80), (x, y) =>
            Dithering.IsSecond(x, y, 0.75f) ? PlaceColors.Path.Line : default);
        Shape wall = Shapes.Together(Shapes.Box(-half, wallBottom, 2 * half, RimY - wallBottom), foot);
        painter.Paint(wall, new PaintArea(-half - 3, 70, (2 * half) + 6, 110), (x, y) =>
        {
            float across = Math.Clamp(x / (half + 2f), -0.999f, 0.999f);
            float around = MathF.Asin(across) * half;
            float drop = 24f * (1f - MathF.Sqrt(1f - (across * across)));
            StonePlace stone = painter.FindStone(around, y - drop + 400, 32, 17, 0.35f, 40);
            float moss = painter.FindSpots(x, y, 16, 41) - ((y - 80f) / 90f);
            Ramp ramp = moss > 0.12f ? PlaceColors.Moss : PlaceColors.Stone;
            return painter.ChooseStone(stone, ramp, 1.6f, 0.56f - (0.3f * MathF.Abs(across + 0.35f)), x, y);
        });

        // The rim is a ring of flat stones, and the far wall shows inside.
        painter.Paint(outside, new PaintArea(-half, 146, 2 * half, 52), (x, y) =>
        {
            float angle = MathF.Atan2((y - RimY) / 24f, x / (float)half);
            float piece = angle / MathF.Tau * 15f;
            bool isGap = piece - MathF.Floor(piece) < 0.08f;
            bool isEdge = outside(new Vector2(x + 0.5f, y - 0.5f)) >= -0.6f;
            float own = Noise.Get((int)MathF.Floor(piece), 0, 44) * 0.16f;
            return isEdge ? PlaceColors.Stone.Dark : isGap ? PlaceColors.Stone.Dark : PlacePainter.ChooseTone(PlaceColors.Stone, 0.66f + own - (x / 600f), x, y);
        });
        painter.Paint(Opening, new PaintArea(-64, 152, 128, 40), (x, y) =>
        {
            StonePlace stone = painter.FindStone(x, y + 400, 20, 9, 0.3f, 45);
            float deep = (RimY + 17f - y) / 34f;
            float edge = 17f * MathF.Sqrt(Math.Max(0f, 1f - (x * x / (62f * 62f))));
            float below = RimY + edge - y;
            return below > 19f ? PlaceColors.Dark : painter.ChooseStone(stone, PlaceColors.OldStone, 1.2f, 0.42f - (0.5f * deep), x, y);
        });

        // The posts, the roof, the crank and the bucket.
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.PaintBeam((side * 72) - 5, RimY - 2, 10, 132, PlaceColors.Wood, side + 4);
        }

        painter.PaintBeam(-70, 264, 140, 9, PlaceColors.OldWood, 8);
        painter.PaintSolid(Shapes.Box(-17f, 260f, 34f, 17f, 3f), new PaintArea(-18, 259, 36, 19), PlaceColors.Rope, 3f);

        for (int turn = -14; turn < 16; turn += 4)
        {
            painter.Fill(turn, 261, 1, 15, PlaceColors.Rope.Dark);
        }

        PaintRope(painter, 9, 222, 40);
        painter.PaintBeam(77, 266, 16, 4, PlaceColors.Iron);
        painter.PaintBeam(90, 250, 4, 20, PlaceColors.Iron);
        painter.PaintSolid(Shapes.Polygon(new(-3f, 218), new(21f, 218), new(18f, 194), new(0f, 194)), new PaintArea(-4, 193, 27, 26), PlaceColors.Wood, 3f);
        painter.Fill(-2, 212, 22, 2, PlaceColors.Iron.Middle);
        painter.Fill(0, 199, 18, 2, PlaceColors.Iron.Middle);
        painter.Paint(
            Shapes.Outline(Shapes.Ellipse(9f, 217f, 11f, 10f), 1.6f), new PaintArea(-4, 218, 28, 14), (_, _) => PlaceColors.Iron.Light);
        PaintRoof(painter);
    }

    private static void PaintRoof(PlacePainter painter)
    {
        Shape roof = Shapes.Polygon(new(-108f, 292), new(108f, 292), new(80f, 338), new(-80f, 338));
        painter.Paint(Shapes.Grow(roof, 1f), new PaintArea(-111, 290, 222, 51), (x, y) =>
        {
            Vector2 place = new(x + 0.5f, y + 0.5f);

            if (roof(place) >= 0f)
            {
                return PlaceColors.RedRoof.Line;
            }

            int row = (y - 292) / 8;
            int shift = row % 2 * 6;
            int inRow = (y - 292) % 8;
            int inTile = Noise.Repeat(x + shift, 12);
            bool isGap = inTile == 0 || (inRow == 0 && inTile is > 1 and < 11) || (inRow == 1 && inTile is 1 or 11);
            float own = Noise.Get((x + shift + 1200) / 12, row, 47) * 0.22f;
            float moss = painter.FindSpots(x, y, 16, 48);
            return moss > 0.74f ? PlacePainter.ChooseTone(PlaceColors.Moss, isGap ? 0.3f : 0.6f, x, y)
                : PlacePainter.ChooseTone(PlaceColors.RedRoof, isGap ? 0.22f : 0.48f + own - (x / 900f), x, y);
        });
        painter.PaintBeam(-112, 286, 224, 8, PlaceColors.Wood, 12);
        painter.PaintBeam(-84, 335, 168, 7, PlaceColors.Wood, 13);
    }

    public static void PaintRope(PlacePainter painter, int x, int bottom, int height)
    {
        painter.Paint(x - 1, bottom, 3, height, (atX, atY) => (atY + (atX * 2)) % 5 < 2 ? PlaceColors.Rope.Dark : atX == x - 1 ? PlaceColors.Rope.Light : PlaceColors.Rope.Middle);
    }

    /// <summary>A tree beside the view reaches in with one branch.</summary>
    private static PixelPicture DrawBranch()
    {
        PlacePainter painter = new(Width, Height);
        painter.PaintBeam(-520, 60, 46, Height - 60, PlaceColors.OldWood, 71);
        Plants.PaintRoot(painter, new(-480f, 306f), new(-215f, 350f), 13f, PlaceColors.OldWood, 72, 3);
        Vector3[] heaps = new Vector3[26];

        for (int heap = 0; heap < heaps.Length; heap++)
        {
            float along = Noise.Get(heap, 0, 73);
            heaps[heap] = new(-500f + (290f * along), 322f + (30f * along) + (34f * Noise.Get(heap, 1, 73)), 12f + (11f * Noise.Get(heap, 2, 73)));
        }

        Plants.PaintLeaves(painter, heaps, PlaceColors.Leaf, PlaceColors.Blossom, 74);
        return painter.Picture;
    }

    private static PixelPicture DrawStars()
    {
        PlacePainter painter = new(640, 320);

        for (int star = 0; star < 90; star++)
        {
            int x = (int)(Noise.Get(star, 0, 81) * 638f) - 319;
            int y = (int)(MathF.Sqrt(Noise.Get(star, 1, 81)) * 318f);
            bool isBright = star % 9 == 0;
            Color color = isBright ? PlaceColors.Snow.Shine : star % 2 == 0 ? PlaceColors.Snow.Middle : PlaceColors.Snow.Dark;
            painter.Fill(x, y, 1, 1, color);

            if (isBright)
            {
                painter.Fill(x - 1, y, 3, 1, PlaceColors.Snow.Dark);
                painter.Fill(x, y - 1, 1, 3, PlaceColors.Snow.Dark);
                painter.Fill(x, y, 1, 1, color);
            }
        }

        return painter.Picture;
    }

    private static PixelPicture DrawLitWindow()
    {
        PlacePainter painter = new(12, 17);
        painter.PaintAll((x, y) => x == 0 || y == 9 ? PlaceColors.Honey.Line : y is > 3 and < 13 ? PlaceColors.Honey.Light : PlaceColors.Honey.Middle);
        return painter.Picture;
    }

    /// <summary>Draws the water in the opening of the well.</summary>
    /// <param name="level">How far it is above the lower edge of the opening, seen from here. Below 0 there is less of it.</param>
    /// <param name="frame">Its waves are different in each picture.</param>
    private static PixelPicture DrawWater(float level, int frame)
    {
        PlacePainter painter = new(128, 36);
        Shape opening = Shapes.Ellipse(0f, 17f, 62f, 17f);
        Shape water = Shapes.Ellipse(0f, 17f + level, 61f + level, 16f + (level * 0.4f));
        painter.Paint(Shapes.Inside(opening, water), new PaintArea(-64, 0, 128, 36), (x, y) =>
        {
            float wave = MathF.Sin((x * 0.13f) + (y * 0.9f) + (frame * 2.1f)) * MathF.Sin((y * 1.7f) - (x * 0.05f) + frame);
            float light = 0.45f + (y / 80f) + (wave > 0.72f ? 0.4f : 0f) + (level < -5f ? -0.2f : 0f);
            return PlacePainter.ChooseTone(PlaceColors.Water, light, x, y);
        });
        return painter.Picture;
    }
}

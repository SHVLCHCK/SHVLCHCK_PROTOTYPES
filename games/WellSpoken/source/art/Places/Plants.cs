// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art.Places;

/// <summary>Trees, bushes, roots and moss.</summary>
internal static class Plants
{
    /// <summary>Paints leaves in round heaps, brighter toward the light at the upper left.</summary>
    /// <param name="painter">Where they go.</param>
    /// <param name="heaps">The middle of each heap, and its radius as Z.</param>
    /// <param name="ramp">The color of the leaves.</param>
    /// <param name="blossoms">The color of the flowers between them, or null for none.</param>
    /// <param name="seed">Another seed gives other leaves.</param>
    public static void PaintLeaves(PlacePainter painter, Vector3[] heaps, Ramp ramp, Ramp? blossoms, int seed)
    {
        foreach (Vector3 heap in heaps)
        {
            int radius = (int)heap.Z + 4;
            painter.Paint((int)heap.X - radius, (int)heap.Y - radius, 2 * radius, 2 * radius, (x, y) =>
            {
                Vector2 way = new Vector2(x + 0.5f - heap.X, y + 0.5f - heap.Y) / heap.Z;
                float leaf = Noise.Get(x / 3, y / 2, seed);
                float distance = way.Length() + ((leaf - 0.5f) * 0.28f);

                if (distance > 1f)
                {
                    return default;
                }

                if (blossoms is Ramp blossom && Noise.Get(x / 2, y / 2, seed + 5) < 0.16f + (0.12f * way.Y))
                {
                    return PlacePainter.ChooseTone(blossom, 0.55f + (0.3f * way.Y) - (0.2f * way.X), x, y);
                }

                float light = 0.44f + (0.3f * way.Y) - (0.2f * way.X) + ((leaf - 0.5f) * 0.5f);
                return distance > 0.93f && way.Y < 0.3f ? ramp.Line : PlacePainter.ChooseTone(ramp, light, x, y);
            });
        }
    }

    /// <summary>Paints a tree that stands on the ground.</summary>
    /// <param name="painter">Where it goes.</param>
    /// <param name="x">The middle of its trunk.</param>
    /// <param name="bottom">Where the trunk begins.</param>
    /// <param name="size">The radius of its leaves.</param>
    /// <param name="ramp">The color of the leaves.</param>
    /// <param name="blossoms">The color of its flowers, or null for none.</param>
    /// <param name="seed">Another seed gives other leaves.</param>
    public static void PaintTree(PlacePainter painter, int x, int bottom, int size, Ramp ramp, Ramp? blossoms, int seed)
    {
        int trunk = Math.Max(4, size / 5);
        painter.PaintBeam(x - (trunk / 2), bottom, trunk, size + 6, PlaceColors.OldWood, seed);
        float middle = bottom + (size * 1.5f);
        PaintLeaves(
            painter,
            [
                new(x - (size * 0.5f), middle - (size * 0.2f), size * 0.55f),
                new(x + (size * 0.55f), middle - (size * 0.15f), size * 0.55f),
                new(x, middle, size * 0.75f),
                new(x - (size * 0.3f), middle + (size * 0.45f), size * 0.5f),
                new(x + (size * 0.3f), middle + (size * 0.35f), size * 0.5f),
            ],
            ramp,
            blossoms,
            seed);
    }

    /// <summary>Paints a root or branch that winds and gets thinner.</summary>
    /// <param name="painter">Where it goes.</param>
    /// <param name="from">Its thick end.</param>
    /// <param name="to">Its thin end.</param>
    /// <param name="thickness">How thick it begins.</param>
    /// <param name="ramp">Its color.</param>
    /// <param name="seed">Another seed gives another way.</param>
    /// <param name="twigs">How many thinner ones grow from it.</param>
    public static void PaintRoot(PlacePainter painter, Vector2 from, Vector2 to, float thickness, Ramp ramp, int seed, int twigs = 2)
    {
        const int pieces = 9;
        Vector2 way = to - from;
        Vector2 side = Vector2.Normalize(new Vector2(-way.Y, way.X));
        Vector2[] places = new Vector2[pieces + 1];

        for (int piece = 0; piece <= pieces; piece++)
        {
            float share = piece / (float)pieces;
            float bend = (Noise.Get(piece, 0, seed) - 0.5f) * way.Length() * 0.2f * MathF.Sin(share * MathF.PI);
            places[piece] = from + (way * share) + (side * bend);
        }

        for (int twig = 0; twig < twigs; twig++)
        {
            Vector2 start = places[2 + (twig * 5 / Math.Max(1, twigs))];
            float turn = (Noise.Get(twig, 1, seed) - 0.5f) * 2.4f;
            Vector2 end = start + (Vector2.Transform(way, Matrix3x2.CreateRotation(turn)) * (0.25f + (0.2f * Noise.Get(twig, 2, seed))));
            PaintRoot(painter, start, end, thickness * 0.5f, ramp, seed + 11 + twig, 0);
        }

        for (int piece = 0; piece < pieces; piece++)
        {
            float thick = Math.Max(1.2f, thickness * (1f - (0.85f * piece / pieces)));
            Shape line = Shapes.Line(thick, places[piece], places[piece + 1]);
            Vector2 low = Vector2.Min(places[piece], places[piece + 1]) - new Vector2(thick + 2f);
            Vector2 high = Vector2.Max(places[piece], places[piece + 1]) + new Vector2(thick + 2f);
            PaintArea area = new((int)low.X, (int)low.Y, (int)(high.X - low.X) + 1, (int)(high.Y - low.Y) + 1);
            Vector2 toLight = new(-thick * 0.3f, thick * 0.3f);
            painter.Paint(area.Left, area.Bottom, area.Width, area.Height, (x, y) =>
            {
                Vector2 place = new(x + 0.5f, y + 0.5f);
                return line(place) >= 0f ? default
                    : line(place - toLight) >= -0.4f ? ramp.Line
                    : line(place + toLight) >= -0.4f ? ramp.Light
                    : ramp.Middle;
            });
        }
    }
}

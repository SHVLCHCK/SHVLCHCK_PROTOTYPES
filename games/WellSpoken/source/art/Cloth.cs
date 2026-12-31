// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>Draws what clothes have in common.</summary>
internal static class Cloth
{
    /// <summary>Draws a fold as a dark wedge, which is wide at one end, bends a little and ends in a tip.</summary>
    /// <param name="painter">Where to draw.</param>
    /// <param name="cloth">The material. Other materials stay as they are.</param>
    /// <param name="from">The wide end.</param>
    /// <param name="to">The tip.</param>
    /// <param name="width">How wide the wide end is.</param>
    public static void Crease(PortraitPainter painter, Ramp cloth, Vector2 from, Vector2 to, float width)
    {
        Vector2 way = Vector2.Normalize(to - from);
        Vector2 across = new Vector2(-way.Y, way.X) * (width / 2f);
        Vector2 bend = Vector2.Lerp(from, to, 0.45f) - (across * 0.8f);
        painter.Shade(cloth, 0f, Flat(Vector2.Zero, from + across, bend + (across * 0.9f), to, bend - (across * 0.5f), from - across));
    }

    /// <summary>Draws an open collar with its two points.</summary>
    /// <param name="painter">Where to draw.</param>
    /// <param name="cloth">The material.</param>
    /// <param name="turn">How the body is turned.</param>
    /// <param name="top">The height of the collar at the neck.</param>
    /// <param name="width">How far it is from the middle there.</param>
    /// <param name="opening">How far below it the two sides meet.</param>
    /// <param name="depth">How far the breast is in front of the middle of the body.</param>
    public static void DrawCollar(PortraitPainter painter, Ramp cloth, Turn turn, float top, float width, float opening, float depth)
    {
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            painter.Draw(cloth, 0f, Flat(
                new Vector2(side * 0.35f, 0.3f),
                turn.Place(side * width, top, -2f),
                turn.Place(side * (width + 7f), top - 6f, 2f),
                turn.Place(side * (width + 9f), top - 24f, depth * 0.7f),
                turn.Place(side * width, top - 20f, depth * 0.85f),
                turn.Place(side * 1.5f, top - opening, depth),
                turn.Place(side * (width - 4f), top - (opening * 0.45f), depth * 0.7f)));
        }
    }

    /// <summary>The skin that an open collar shows.</summary>
    public static SoftShape FindOpening(Turn turn, float top, float width, float opening, float depth)
    {
        return Flat(new Vector2(0.1f, 0.1f), turn.Place(-width, top - 6f, 6f), turn.Place(width, top - 6f, 6f), turn.Place(0f, top - opening, depth));
    }

    /// <summary>Trousers that begin straight at a belt.</summary>
    public static SoftShape FindTrousers(Turn turn, float top, float waist, float legs)
    {
        SoftShape belowBelt = Flat(Vector2.Zero, new(-200f, top), new(200f, top), new(200f, -200f), new(-200f, -200f));
        return Inside(turn.Stick(new(0f, top, 0f), new(0f, -20f, 0f), waist, legs), belowBelt);
    }
}

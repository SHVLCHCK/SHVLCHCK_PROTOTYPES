// 261228_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art;

/// <summary>
/// Draws the cards without a number: the heap, the special cards of the guests, the treasure and the back. A special card shows one large
/// thing in a round light, so that one sees at once that it has no tool.
/// </summary>
internal static class SpecialCard
{
    private const float MiddleX = CardFrame.Width / 2f;
    private const float MiddleY = CardFrame.Height / 2f;
    private const float IconSize = 40f;

    /// <summary>Draws a special card.</summary>
    /// <param name="icon">What is on it.</param>
    /// <param name="ground">The color around it. The light behind the thing is made from it.</param>
    public static PixelPicture Draw(Icon icon, Color ground)
    {
        PixelPicture card = new(CardFrame.Width, CardFrame.Height);
        Color light = Color.Blend(ground, Palette.Paper, 0.8f);
        Color between = Color.Blend(ground, Palette.Paper, 0.4f);
        Color dark = Color.Blend(ground, Palette.Night, 0.4f);

        card.Fill((x, y) =>
        {
            // The light is brightest in the middle and gets darker in rings with a soft edge.
            float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(MiddleX, MiddleY));
            float place = Math.Clamp((distance - 19f) / 9f, 0f, 2.99f);
            Color[] rings = [light, between, ground, dark];
            int ring = (int)place;
            return rings[Dither.IsAbove(place - ring, x, y) ? ring + 1 : ring];
        });
        DrawCorners(card, between);
        icon.Draw(card, MiddleX, MiddleY, IconSize);
        CardFrame.Draw(card, Palette.Special);
        return card;
    }

    /// <summary>
    /// Draws a treasure: old paper with a clear place for the depth, and a honey drop beside the place for its worth. The game puts both
    /// numbers on it, because they can change.
    /// </summary>
    public static PixelPicture DrawTreasure()
    {
        PixelPicture card = new(CardFrame.Width, CardFrame.Height);
        card.Fill((_, _) => Palette.Paper);
        CardFrame.Draw(card, Palette.HoneyShade);

        // A field of honey color below tells the worth from the depth.
        card.Fill(Shapes.Box(6f, 50f, CardFrame.Width - 12f, 21f), Palette.FromHex(0xffdf8c));
        card.Fill(Shapes.Box(6f, 49f, CardFrame.Width - 12f, 1f), Palette.HoneyShade);
        Icon.HoneyDrop.Draw(card, 17f, 60f, 17f);
        return card;
    }

    /// <summary>Draws the back of all cards: a honeycomb with the mark of a claw.</summary>
    public static PixelPicture DrawBack()
    {
        PixelPicture card = new(CardFrame.Width, CardFrame.Height);
        Color dark = Color.Blend(Palette.Back, Palette.Night, 0.35f);
        card.Fill((x, y) => IsBetweenCells(x, y) ? dark : Palette.Back);
        card.Fill(Shapes.Ellipse(MiddleX, MiddleY, 14f, 14f), Palette.Night);
        card.Fill(Shapes.Ellipse(MiddleX, MiddleY, 13f, 13f), Palette.HoneyShade);
        card.Fill(Shapes.Ellipse(MiddleX, MiddleY, 11.5f, 11.5f), Palette.Honey);

        for (int claw = -1; claw <= 1; claw++)
        {
            float x = MiddleX + (claw * 5f);
            card.Fill(
                Shapes.Polygon(new(x + 1.5f, MiddleY - 7f), new(x + 2.8f, MiddleY - 5f), new(x + 0.4f, MiddleY + 3f), new(x - 2.4f, MiddleY + 7.5f), new(x - 0.8f, MiddleY)),
                Palette.Night);
        }

        CardFrame.Draw(card, Palette.BackLight);
        return card;
    }

    private static void DrawCorners(PixelPicture card, Color color)
    {
        foreach (int x in (ReadOnlySpan<int>)[9, CardFrame.Width - 10])
        {
            foreach (int y in (ReadOnlySpan<int>)[9, CardFrame.Height - 10])
            {
                card.Fill(point => MathF.Abs(point.X - x - 0.5f) + MathF.Abs(point.Y - y - 0.5f) - 2.6f, color);
            }
        }
    }

    /// <summary>Finds the lines between the cells of a honeycomb.</summary>
    private static bool IsBetweenCells(int x, int y)
    {
        const float width = 9f;
        const float rowHeight = 7.8f;
        Vector2 place = new(x + 0.5f - MiddleX, y + 0.5f - MiddleY);
        float nearest = float.MaxValue;
        float second = float.MaxValue;

        for (int row = -6; row <= 6; row++)
        {
            for (int column = -4; column <= 4; column++)
            {
                Vector2 cell = new((column + (row % 2 == 0 ? 0f : 0.5f)) * width, row * rowHeight);
                float distance = Vector2.Distance(place, cell);
                second = MathF.Min(second, MathF.Max(distance, nearest));
                nearest = MathF.Min(nearest, distance);
            }
        }

        return second - nearest < 1.3f;
    }
}

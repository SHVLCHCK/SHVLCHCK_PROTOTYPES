// 261228_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art;

/// <summary>
/// Draws a card with a number and a tool that stands in the earth. Each tool has its own land: a snowy field on a winter evening for the
/// shovel, a bright quarry for the pick, and a dark garden below the moon for the hoe. So they differ in brightness and in shape too.
/// </summary>
/// <param name="tool">The tool.</param>
/// <param name="color">The color of the tool.</param>
/// <param name="land">The land behind it.</param>
internal sealed class DiggingCard(Icon tool, Color color, LandColors land)
{
    private const float ToolMiddle = CardFrame.Width / 2f;
    private const float ToolTop = 52f;
    private const float ToolSize = 26f;

    /// <summary>The earth begins here in the middle of the card.</summary>
    private const int EarthTop = 62;

    private const int MarkTop = 67;

    public static DiggingCard Shovel { get; } = new(Icon.Shovel, Palette.Shovel, LandColors.SnowyEvening);

    public static DiggingCard Pick { get; } = new(Icon.Pick, Palette.Pick, LandColors.Quarry);

    public static DiggingCard Hoe { get; } = new(Icon.Hoe, Palette.Hoe, LandColors.GardenAtNight);

    public PixelPicture Draw(int number)
    {
        PixelPicture card = new(CardFrame.Width, CardFrame.Height);
        card.Fill(ChooseLand);
        tool.Draw(card, ToolMiddle, ToolTop, ToolSize);
        DrawEarth(card);
        DrawMarks(card, number);
        CardFrame.Draw(card, color);
        CardFrame.DrawNumber(card, number);
        return card;
    }

    private Color ChooseLand(int x, int y)
    {
        int farHill = 43 + (int)MathF.Round(land.Roughness * MathF.Sin((x + 6) * 0.13f)) + (land.IsRocky ? x * 7 % 5 / 2 : 0);
        int field = 50 + (int)MathF.Round(2f * MathF.Sin((x + 30) * 0.09f));

        if (y < farHill)
        {
            return ChooseSky(x, y);
        }

        if (y < field)
        {
            return y < farHill + 2 ? land.FarHillLight : land.FarHill;
        }

        // Every second pixel makes the edge of a shadow softer.
        bool isShade = y > field + 5 && y < field + 9 && (x + y) % 2 == 0;
        return isShade || y >= field + 9 ? land.FieldShade : land.Field;
    }

    /// <summary>The sky changes in few colors. A pattern of pixels mixes two of them.</summary>
    private Color ChooseSky(int x, int y)
    {
        bool isStar = land.HasStars && y < 38 && ((x * 31) + (y * 17)) % 211 == 0;

        if (isStar)
        {
            return Palette.Paper;
        }

        float place = (y - 4) / 40f * (land.Sky.Count - 1);
        int index = Math.Clamp((int)place, 0, land.Sky.Count - 2);
        return land.Sky[Dither.IsAbove(place - index, x, y) ? index + 1 : index];
    }

    /// <summary>The heap of earth around the tool.</summary>
    private void DrawEarth(PixelPicture card)
    {
        for (int x = 0; x < CardFrame.Width; x++)
        {
            float fromMiddle = (x - 27.5f) / 22f;
            int top = EarthTop + (int)MathF.Round((fromMiddle * fromMiddle * 7f) + (x % 5 == 0 ? 1f : 0f));

            for (int y = top; y < CardFrame.Height; y++)
            {
                int grain = ((x * 7) + (y * 13)) % 17;
                card[x, y] = y == top || (grain is 5 or 6 && y < top + 3) ? land.EarthLight
                    : grain == 0 ? land.EarthDark
                    : land.Earth;
            }
        }
    }

    /// <summary>One light peg for each number that the card digs. They tell the number once more, without reading.</summary>
    private static void DrawMarks(PixelPicture card, int number)
    {
        const int width = 4;
        const int space = 2;
        int left = (CardFrame.Width - (number * width) - ((number - 1) * space)) / 2;

        for (int mark = 0; mark < number; mark++)
        {
            int x = left + (mark * (width + space));
            card.Fill(Shapes.Box(x - 1, MarkTop - 1, width + 2, 5f), Palette.Night);
            card.Fill(Shapes.Box(x, MarkTop, width, 3f), Palette.Paper);
        }
    }
}

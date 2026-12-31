// 261228_code
// 261227_documentation
using Shvlchck.Graphics;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art;

/// <summary>Draws all cards into one picture. <c>look.json</c> says where each is.</summary>
internal static class CardArt
{
    /// <summary>
    /// Each pixel of the art is drawn as a square of 4 by 4. A card in the hand is about 113 pixels wide in a window of 1280 by 720, 170 at
    /// 1920 by 1080 and 226 at 2560 by 1440. A pixel of the art is then 2, 3 or 4 pixels of the window.
    /// </summary>
    public const int PixelSize = 4;
    public const int Width = CardFrame.Width * PixelSize;
    public const int Height = CardFrame.Height * PixelSize;

    /// <summary>The highest number on a card.</summary>
    public const int HighestNumber = 6;

    private const int Columns = 8;
    private const int Rows = 4;

    public static Image Draw()
    {
        Image image = new(Columns * Width, Rows * Height);

        // The engine draws a picture without clear pixels as something solid, which throws shadows.
        PixelPicture paper = new(Columns * CardFrame.Width, Rows * CardFrame.Height);
        paper.Fill((_, _) => Palette.Paper);
        paper.CopyTo(image, 0, 0, PixelSize);

        for (int number = 1; number <= HighestNumber; number++)
        {
            Place(image, DiggingCard.Shovel.Draw(number), number - 1, row: 0);
            Place(image, DiggingCard.Pick.Draw(number), number - 1, row: 1);
            Place(image, DiggingCard.Hoe.Draw(number), number - 1, row: 2);
        }

        Place(image, SpecialCard.Draw(Icon.Heap, Palette.FromHex(0x6f8f5a)), column: 6, row: 0);
        Place(image, SpecialCard.Draw(Icon.HoneyCake, Palette.FromHex(0xb0566a)), column: 7, row: 0);
        Place(image, SpecialCard.Draw(Icon.Bees, Palette.FromHex(0x4f93a8)), column: 6, row: 1);
        Place(image, SpecialCard.Draw(Icon.Hammer, Palette.FromHex(0xa8482c)), column: 7, row: 1);
        Place(image, SpecialCard.Draw(Icon.Spectacles, Palette.FromHex(0x7a5ca0)), column: 6, row: 2);
        Place(image, SpecialCard.Draw(Icon.Claw, Palette.FromHex(0x6c7684)), column: 7, row: 2);
        Place(image, SpecialCard.DrawTreasure(), column: 0, row: 3);
        Place(image, SpecialCard.DrawBack(), column: 1, row: 3);
        return image;
    }

    private static void Place(Image image, PixelPicture card, int column, int row)
    {
        card.CopyTo(image, column * Width, row * Height, PixelSize);
    }
}

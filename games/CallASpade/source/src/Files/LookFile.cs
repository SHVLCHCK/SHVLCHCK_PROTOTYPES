// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>look.json</c>: light, colors and pictures.</summary>
internal sealed record LookFile
{
    public const string FileName = "look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 1, "The light, the colors and the pictures.", CallASpadeJson.Default.LookFile);

    [DataValue("The color around the table.")]
    public required Color Background { get; init; }

    [DataValue("The one light over the table.")]
    public required LightLook Light { get; init; }

    [DataValue("The pictures of the wood and the earth.")]
    public required TablePictures Table { get; init; }

    [DataValue("The colors of the wall of a hole, one for each number from the top. After the last one, they begin again, so that one can count the depth.")]
    public required IReadOnlyList<Color> HoleWalls { get; init; }

    [DataValue("The color of the bottom of a hole.")]
    public required Color HoleBottom { get; init; }

    [DataValue("The color of the honey.")]
    public required Color Honey { get; init; }

    [DataValue("The color of the numbers on the earth.")]
    public required Color HoleNumbers { get; init; }

    [DataValue("The color of the numbers on a treasure card.")]
    public required Color TreasureNumbers { get; init; }

    [DataValue("The color of the edge of a card.")]
    public required Color CardEdge { get; init; }

    [DataValue("What the hand that waits is multiplied by, so that one sees whose turn it is.")]
    public required Color WaitingHand { get; init; }

    [DataValue("Where the numbers and signs lie, and how large they are.")]
    public required NumberPlaces Numbers { get; init; }

    [DataValue("The pictures of the cards.")]
    public required CardPictures Cards { get; init; }

    [DataValue("The pictures of numbers and signs that lie on the table.")]
    public required SignPictures Signs { get; init; }
}

/// <summary>The light over the table.</summary>
internal sealed record LightLook
{
    [DataValue("How far the light comes from the right. Below 0 it comes from the left.", Minimum = -10, Maximum = 10)]
    public required float Right { get; init; }

    [DataValue("How far the light comes from above.", Minimum = 0.1, Maximum = 10)]
    public required float Up { get; init; }

    [DataValue("How far the light comes from the front. Below 0 it comes from the back.", Minimum = -10, Maximum = 10)]
    public required float Near { get; init; }

    [DataValue("Its color.")]
    public required Color Color { get; init; }

    [DataValue("Its strength.", Minimum = 0, Maximum = 5)]
    public required float Strength { get; init; }

    [DataValue("The color of the light that comes from everywhere.")]
    public required Color AmbientColor { get; init; }

    [DataValue("The strength of the light that comes from everywhere.", Minimum = 0, Maximum = 5)]
    public required float AmbientStrength { get; init; }

    [DataValue("How far from the middle there are shadows.", Minimum = 1, Maximum = 200)]
    public required float ShadowDistance { get; init; }
}

/// <summary>The pictures of the wood and the earth.</summary>
internal sealed record TablePictures
{
    [DataValue("The picture with all parts of the table.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("How often the width and height are halved, for smaller copies of the picture. They keep the table calm far away.", Minimum = 0, Maximum = 8)]
    public required int SmallerCopies { get; init; }

    [DataValue("How many pixels are as wide as one unit of the table.", Minimum = 1, Maximum = 1000)]
    public required float PixelsPerUnit { get; init; }

    [DataValue("The boards. They take turns. Each must be as high as a board of the table.")]
    public required IReadOnlyList<PictureArea> Boards { get; init; }

    [DataValue("The earth around one hole.")]
    public required PictureArea Earth { get; init; }

    [DataValue("The wood of the frame around the earth.")]
    public required PictureArea Frame { get; init; }
}

/// <summary>A part of a picture.</summary>
internal sealed record PictureArea
{
    [DataValue("The left edge in pixels.", Minimum = 0, Maximum = 16384)]
    public required int X { get; init; }

    [DataValue("The upper edge in pixels.", Minimum = 0, Maximum = 16384)]
    public required int Y { get; init; }

    [DataValue("The width in pixels.", Minimum = 1, Maximum = 16384)]
    public required int Width { get; init; }

    [DataValue("The height in pixels.", Minimum = 1, Maximum = 16384)]
    public required int Height { get; init; }
}

/// <summary>Where the numbers and signs lie, and how large they are.</summary>
internal sealed record NumberPlaces
{
    [DataValue("The height of the depth on a treasure card.", Minimum = 0.01, Maximum = 5)]
    public required float DepthSize { get; init; }

    [DataValue("Where the middle of the depth is on a treasure card, from the middle of the card to the front.", Minimum = -5, Maximum = 5)]
    public required float DepthZ { get; init; }

    [DataValue("The height of the worth on a treasure card.", Minimum = 0.01, Maximum = 5)]
    public required float WorthSize { get; init; }

    [DataValue("Where the middle of the worth is on a treasure card, from the middle of the card to the right.", Minimum = -5, Maximum = 5)]
    public required float WorthX { get; init; }

    [DataValue("Where the middle of the worth is on a treasure card, from the middle of the card to the front.", Minimum = -5, Maximum = 5)]
    public required float WorthZ { get; init; }

    [DataValue("The height of the numbers in front of a hole.", Minimum = 0.01, Maximum = 5)]
    public required float HoleSize { get; init; }

    [DataValue("How far the numbers in front of a hole go to the right when a tool stands before them.", Minimum = 0, Maximum = 5)]
    public required float HoleShift { get; init; }

    [DataValue("The size of the tool that was last in a hole.", Minimum = 0.01, Maximum = 5)]
    public required float ToolSize { get; init; }

    [DataValue("Where the middle of the tool is, from the middle of the hole to the left.", Minimum = 0, Maximum = 5)]
    public required float ToolLeft { get; init; }

    [DataValue("The size of the bees over a hole that is closed.", Minimum = 0.01, Maximum = 5)]
    public required float BeesSize { get; init; }
}

/// <summary>Where the pictures of the cards are. All have the same size.</summary>
internal sealed record CardPictures
{
    [DataValue("The picture with all cards.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("The width of one card in pixels.", Minimum = 1, Maximum = 4096)]
    public required int Width { get; init; }

    [DataValue("The height of one card in pixels.", Minimum = 1, Maximum = 4096)]
    public required int Height { get; init; }

    [DataValue("How often the width and height of a card are halved, for smaller copies of the picture. They keep a small or tilted card calm.", Minimum = 0, Maximum = 8)]
    public required int SmallerCopies { get; init; }

    [DataValue("The 1 of the shovel. The higher numbers follow to the right.")]
    public required PictureCell Shovel { get; init; }

    [DataValue("The 1 of the pick. The higher numbers follow to the right.")]
    public required PictureCell Pick { get; init; }

    [DataValue("The 1 of the hoe. The higher numbers follow to the right.")]
    public required PictureCell Hoe { get; init; }

    [DataValue("The heap.")]
    public required PictureCell Heap { get; init; }

    [DataValue("The honey cake.")]
    public required PictureCell HoneyCake { get; init; }

    [DataValue("The bees.")]
    public required PictureCell Bees { get; init; }

    [DataValue("The hammer.")]
    public required PictureCell Hammer { get; init; }

    [DataValue("The spectacles.")]
    public required PictureCell Spectacles { get; init; }

    [DataValue("The claw.")]
    public required PictureCell Claw { get; init; }

    [DataValue("The card of a treasure, without its numbers.")]
    public required PictureCell Treasure { get; init; }

    [DataValue("The back of all cards.")]
    public required PictureCell Back { get; init; }
}

/// <summary>Where the pictures of the signs are. All have the same size.</summary>
internal sealed record SignPictures
{
    [DataValue("The picture with all signs.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("The width and height of one sign in pixels.", Minimum = 1, Maximum = 4096)]
    public required int Size { get; init; }

    [DataValue("How often the width and height of a sign are halved, for smaller copies of the picture. They keep a small sign calm.", Minimum = 0, Maximum = 8)]
    public required int SmallerCopies { get; init; }

    [DataValue("How wide a number is, compared with its height. The rest of its picture is empty.", Minimum = 0.1, Maximum = 1)]
    public required float NumberWidth { get; init; }

    [DataValue("The 0. The other numbers follow to the right.")]
    public required PictureCell Zero { get; init; }

    [DataValue("The line between two numbers.")]
    public required PictureCell Slash { get; init; }

    [DataValue("The shovel. It shows which tool was last in a hole.")]
    public required PictureCell Shovel { get; init; }

    [DataValue("The pick.")]
    public required PictureCell Pick { get; init; }

    [DataValue("The hoe.")]
    public required PictureCell Hoe { get; init; }

    [DataValue("The bees over a hole that is closed.")]
    public required PictureCell Bees { get; init; }
}

/// <summary>A place in a picture that has rows of equal cells.</summary>
internal sealed record PictureCell
{
    [DataValue("The column, from 0.", Minimum = 0, Maximum = 1000)]
    public required int Column { get; init; }

    [DataValue("The row, from 0.", Minimum = 0, Maximum = 1000)]
    public required int Row { get; init; }
}

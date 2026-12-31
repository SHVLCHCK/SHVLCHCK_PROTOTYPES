// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>table.json</c>: where everything lies on the table, and from where one looks at it.</summary>
/// <remarks>X goes right, Y goes up from the table, and Z goes toward the player. The middle between the holes is at 0.</remarks>
internal sealed record TableFile
{
    public const string FileName = "table.json";

    public static DataFormat<TableFile> Format { get; } = new(
        "table",
        version: 1,
        "Where everything lies on the table, and from where one looks at it. X goes right, Y goes up from the table, and Z goes toward the player.",
        CallASpadeJson.Default.TableFile);

    [DataValue("From where one looks.")]
    public required TableCamera Camera { get; init; }

    [DataValue("The size of the cards.")]
    public required CardShape Card { get; init; }

    [DataValue("The holes.")]
    public required HoleRow Holes { get; init; }

    [DataValue("The hand of the player in front.")]
    public required HandRow NearHand { get; init; }

    [DataValue("The hand of the player at the back.")]
    public required HandRow FarHand { get; init; }

    [DataValue("The cards that nobody has drawn.")]
    public required TablePlace Deck { get; init; }

    [DataValue("The cards that were played. The last one lies on top.")]
    public required TablePlace Played { get; init; }

    [DataValue("The honey of the player in front.")]
    public required HoneyPlace NearHoney { get; init; }

    [DataValue("The honey of the player at the back.")]
    public required HoneyPlace FarHoney { get; init; }

    [DataValue("The wooden table.")]
    public required WoodShape Wood { get; init; }
}

/// <summary>From where one looks at the table.</summary>
internal sealed record TableCamera
{
    [DataValue("The point in the middle of the picture, from left to right.", Minimum = -100, Maximum = 100)]
    public required float TargetX { get; init; }

    [DataValue("The point in the middle of the picture, from the back to the front.", Minimum = -100, Maximum = 100)]
    public required float TargetZ { get; init; }

    [DataValue("How steeply one looks down, in degrees. 90 is straight from above.", Minimum = 10, Maximum = 90)]
    public required float DownAngle { get; init; }

    [DataValue("How much one sees from top to bottom, in degrees. A small angle looks from farther away.", Minimum = 5, Maximum = 120)]
    public required float FieldOfView { get; init; }

    [DataValue("How much of the table one sees from top to bottom, at the point in the middle.", Minimum = 1, Maximum = 100)]
    public required float ViewHeight { get; init; }

    [DataValue("How much must always be seen from left to right. A narrow window shows more above and below.", Minimum = 1, Maximum = 100)]
    public required float LeastViewWidth { get; init; }
}

/// <summary>The size of a card.</summary>
internal sealed record CardShape
{
    [DataValue("The width.", Minimum = 0.1, Maximum = 10)]
    public required float Width { get; init; }

    [DataValue("The height, from the lower to the upper edge.", Minimum = 0.1, Maximum = 10)]
    public required float Height { get; init; }

    [DataValue("The thickness.", Minimum = 0.001, Maximum = 1)]
    public required float Thickness { get; init; }

    [DataValue("The radius of the corners.", Minimum = 0, Maximum = 1)]
    public required float CornerRadius { get; init; }

    [DataValue("How much higher a pile gets with each card. Less than the thickness keeps a pile low.", Minimum = 0.001, Maximum = 1)]
    public required float PileThickness { get; init; }
}

/// <summary>Where the four holes and what belongs to them are.</summary>
internal sealed record HoleRow
{
    [DataValue("How far it is from the middle of one hole to the next. The earth around each hole is as wide and deep as this.", Minimum = 0.5, Maximum = 20)]
    public required float Spacing { get; init; }

    [DataValue("The radius of a hole.", Minimum = 0.1, Maximum = 10)]
    public required float Radius { get; init; }

    [DataValue("How much deeper a hole looks for each number that is dug.", Minimum = 0.01, Maximum = 1)]
    public required float DepthOfOne { get; init; }

    [DataValue("The largest depth that can be seen. A hole that is deeper looks the same.", Minimum = 1, Maximum = 60)]
    public required int DeepestSeen { get; init; }

    [DataValue("Where the middle of the treasure cards is, from the back to the front.", Minimum = -50, Maximum = 50)]
    public required float TreasureZ { get; init; }

    [DataValue("How large a treasure card is, compared with other cards.", Minimum = 0.1, Maximum = 3)]
    public required float TreasureScale { get; init; }

    [DataValue("Where the middle of the numbers of each hole is, from the back to the front.", Minimum = -50, Maximum = 50)]
    public required float NumbersZ { get; init; }

    [DataValue("Where a place for dropping a card begins at the back.", Minimum = -50, Maximum = 50)]
    public required float DropBack { get; init; }

    [DataValue("Where a place for dropping a card ends in front.", Minimum = -50, Maximum = 50)]
    public required float DropFront { get; init; }
}

/// <summary>Where the cards of one hand are.</summary>
internal sealed record HandRow
{
    [DataValue("The middle of the hand, from left to right.", Minimum = -50, Maximum = 50)]
    public required float X { get; init; }

    [DataValue("How high the middle of the cards is.", Minimum = 0, Maximum = 20)]
    public required float Y { get; init; }

    [DataValue("The middle of the hand, from the back to the front.", Minimum = -50, Maximum = 50)]
    public required float Z { get; init; }

    [DataValue("How far it is from one card to the next.", Minimum = 0.1, Maximum = 10)]
    public required float Spacing { get; init; }

    [DataValue("How far the cards are tilted toward the player in front, in degrees. 0 is flat.", Minimum = -90, Maximum = 90)]
    public required float Tilt { get; init; }

    [DataValue("How large the cards are, compared with other cards.", Minimum = 0.1, Maximum = 3)]
    public required float Scale { get; init; }

    [DataValue("How far each card is turned from the one beside it, in degrees, like cards that somebody holds. 0 puts them in a straight row.", Minimum = 0, Maximum = 30)]
    public required float Fan { get; init; }
}

/// <summary>A place on the table.</summary>
internal sealed record TablePlace
{
    [DataValue("From left to right.", Minimum = -50, Maximum = 50)]
    public required float X { get; init; }

    [DataValue("From the back to the front.", Minimum = -50, Maximum = 50)]
    public required float Z { get; init; }
}

/// <summary>Where one side piles up its honey.</summary>
internal sealed record HoneyPlace
{
    [DataValue("The first pile, from left to right.", Minimum = -50, Maximum = 50)]
    public required float X { get; init; }

    [DataValue("The first pile, from the back to the front.", Minimum = -50, Maximum = 50)]
    public required float Z { get; init; }

    [DataValue("How far it is from one pile to the next.", Minimum = 0.1, Maximum = 10)]
    public required float Spacing { get; init; }

    [DataValue("How many piles are beside each other. The next ones begin a new row in front.", Minimum = 1, Maximum = 20)]
    public required int PilesInRow { get; init; }

    [DataValue("How many pieces of honey are in a pile.", Minimum = 1, Maximum = 50)]
    public required int PileHeight { get; init; }

    [DataValue("The radius of a piece.", Minimum = 0.05, Maximum = 5)]
    public required float Radius { get; init; }

    [DataValue("The thickness of a piece.", Minimum = 0.01, Maximum = 5)]
    public required float Thickness { get; init; }
}

/// <summary>The wooden table and the frame around the earth.</summary>
internal sealed record WoodShape
{
    [DataValue("The width of the table.", Minimum = 1, Maximum = 200)]
    public required float Width { get; init; }

    [DataValue("The far edge of the table. The room and the guest are behind it.", Minimum = -100, Maximum = 0)]
    public required float Back { get; init; }

    [DataValue("The near edge of the table, which is usually outside the picture.", Minimum = 0, Maximum = 100)]
    public required float Front { get; init; }

    [DataValue("The width of one board.", Minimum = 0.1, Maximum = 20)]
    public required float BoardWidth { get; init; }

    [DataValue("How high the frame around the earth is.", Minimum = 0.01, Maximum = 5)]
    public required float FrameHeight { get; init; }

    [DataValue("How wide the frame around the earth is.", Minimum = 0.01, Maximum = 5)]
    public required float FrameWidth { get; init; }
}

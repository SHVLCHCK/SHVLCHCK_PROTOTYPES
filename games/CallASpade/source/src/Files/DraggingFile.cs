// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Dragging;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>dragging.json</c>: how dragging feels, and where a card is while it is carried.</summary>
internal sealed record DraggingFile
{
    public const string FileName = "dragging.json";

    public static DataFormat<DraggingFile> Format { get; } = new(
        "dragging", version: 1, "How dragging feels, and where a card is while it is carried.", CallASpadeJson.Default.DraggingFile);

    [DataValue("What is a click and what is a drag.")]
    public required DragSettings Drag { get; init; }

    [DataValue("How high above the table a card is carried.", Minimum = 0, Maximum = 10)]
    public required float CarryHeight { get; init; }

    [DataValue("How far a carried card is tilted toward the player, in degrees. 0 is flat.", Minimum = -90, Maximum = 90)]
    public required float CarryTilt { get; init; }

    [DataValue("How far a card in the hand comes up when the player points at it.", Minimum = 0, Maximum = 5)]
    public required float PointedLift { get; init; }

    [DataValue("How far a card in the hand comes up when it was clicked or chosen with a key.", Minimum = 0, Maximum = 5)]
    public required float ChosenLift { get; init; }
}

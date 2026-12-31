// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>deck.json</c>: the cards that are in every game, and what each kind of card does.</summary>
internal sealed record DeckFile
{
    public const string FileName = "deck.json";

    public static DataFormat<DeckFile> Format { get; } = new(
        "deck", version: 1, "The cards that are in every game, and what each kind of card does.", CallASpadeJson.Default.DeckFile);

    [DataValue("How many cards both hold.", Minimum = 1, Maximum = 8)]
    public required int HandSize { get; init; }

    [DataValue("The highest number of a digging card. For each tool there are cards from 1 to this number.", Minimum = 1, Maximum = 6)]
    public required int HighestNumber { get; init; }

    [DataValue("How often each digging card is in the deck.", Minimum = 1, Maximum = 10)]
    public required int Copies { get; init; }

    [DataValue("How many heaps are in the deck.", Minimum = 0, Maximum = 20)]
    public required int Heaps { get; init; }

    [DataValue("How much deeper a treasure is after a heap.", Minimum = 1, Maximum = 20)]
    public required int HeapDepth { get; init; }

    [DataValue("How much more honey a treasure is worth after a honey cake.", Minimum = 1, Maximum = 20)]
    public required int CakeHoney { get; init; }

    [DataValue("How deep the hammer digs in every hole.", Minimum = 1, Maximum = 20)]
    public required int HammerDepth { get; init; }

    [DataValue("The least that the claw can dig.", Minimum = 1, Maximum = 9)]
    public required int ClawLeast { get; init; }

    [DataValue("The most that the claw can dig.", Minimum = 1, Maximum = 9)]
    public required int ClawMost { get; init; }
}

// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>lesson.json</c>: the prepared first game, and the sentence for each rule.</summary>
internal sealed record LessonFile
{
    public const string FileName = "lesson.json";

    public static DataFormat<LessonFile> Format { get; } = new(
        "lesson", version: 1, "The prepared first game and its sentences.", CallASpadeJson.Default.LessonFile);

    [DataValue("The number from which the cards and treasures that are not listed here are shuffled.", Minimum = 0, Maximum = 999_999)]
    public required int Seed { get; init; }

    [DataValue("The cards that the player holds at first, such as \"shovel 4\", \"heap\" or \"honeyCake\". They, the guest's cards and the next ones can all be empty, and then all are shuffled.")]
    public required IReadOnlyList<string> YourHand { get; init; }

    [DataValue("The cards that the guest holds at first.")]
    public required IReadOnlyList<string> TheirHand { get; init; }

    [DataValue("The cards that are drawn next, one after the other.")]
    public required IReadOnlyList<string> NextCards { get; init; }

    [DataValue("The names of the first treasures, from the first hole on. The first four lie on the table at once.")]
    public required IReadOnlyList<string> Treasures { get; init; }

    [DataValue("What the news say at the beginning. It tells openly that this game is prepared.")]
    public required string Prepared { get; init; }

    [DataValue("One short sentence for each rule.")]
    public required LessonSentences Sentences { get; init; }
}

/// <summary>One short sentence for each rule, which is shown when it is needed for the first time.</summary>
internal sealed record LessonSentences
{
    [DataValue("How a turn goes.")]
    public required string Turn { get; init; }

    [DataValue("Reaching a treasure exactly.")]
    public required string Exact { get; init; }

    [DataValue("Digging too deep.")]
    public required string TooDeep { get; init; }

    [DataValue("The same tool as before.")]
    public required string SameTool { get; init; }

    [DataValue("The heap.")]
    public required string Heap { get; init; }

    [DataValue("The honey cake.")]
    public required string HoneyCake { get; init; }

    [DataValue("Drawing new cards, and hidden hands.")]
    public required string Drawing { get; init; }

    [DataValue("The next treasure comes to an empty place.")]
    public required string NextTreasure { get; init; }

    [DataValue("How the game ends.")]
    public required string LastCards { get; init; }
}

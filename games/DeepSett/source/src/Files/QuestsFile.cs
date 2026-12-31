// 261226_code
// 261226_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of <c>quests.json</c>: what the quest page says.</summary>
internal sealed record QuestsFile
{
    public const string FileName = "quests.json";

    /// <summary>The names of the quests, for finding the place of a mistake.</summary>
    public const string MainPath = "main";
    public const string SidePath = "side";

    public static DataFormat<QuestsFile> Format { get; } = new(
        "quests", version: 1, "The main quest and the side quest, and what to do next in each.", DeepSettJson.Default.QuestsFile);

    [DataValue("The quest that the story is about. A game without a story yet leaves it out.")]
    public QuestEntry? Main { get; init; }

    [DataValue("The small quest beside it, which can be left out too.")]
    public QuestEntry? Side { get; init; }
}

/// <summary>One quest.</summary>
internal sealed record QuestEntry
{
    [DataValue("Its name.")]
    public required string Name { get; init; }

    [DataValue(
        "The facts after which the page shows the quest. It also shows as soon as one of its steps is done. Without this, it always shows.")]
    public IReadOnlyList<string>? StartsWith { get; init; }

    [DataValue("The steps, in the order in which they are usually done. The page shows the first one that is not done.")]
    public required IReadOnlyList<QuestStep> Steps { get; init; }

    [DataValue("What the page says when every step is done.")]
    public required string Finished { get; init; }
}

/// <summary>One thing to do in a quest.</summary>
internal sealed record QuestStep
{
    [DataValue(
        "The facts that say that this is done. All of them must be set. Conversations set facts, and the game sets 'found-' and the name of "
            + "an item when she first gets it, and 'visited-' and the name of an area's file.")]
    public required IReadOnlyList<string> DoneWith { get; init; }

    [DataValue("What the page says while this is the next thing to do.")]
    public required string Says { get; init; }
}

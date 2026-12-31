// 261226_code
// 261226_documentation
using Shvlchck.Games.DeepSett.Files;

namespace Shvlchck.Games.DeepSett.Items;

/// <summary>
/// Says what to do next in a quest. It only asks which facts are set, so it is right whatever was done first.
/// </summary>
internal static class QuestPage
{
    /// <summary>Gives what the page says about a quest, or null while the quest has not begun.</summary>
    /// <param name="quest">The quest.</param>
    /// <param name="hasFact">Says whether a fact is set.</param>
    public static string? FindNextThing(QuestEntry quest, Func<string, bool> hasFact)
    {
        bool hasBegun = quest.StartsWith is null
            || quest.StartsWith.All(hasFact)
            || quest.Steps.Any(step => IsDone(step, hasFact));

        if (!hasBegun)
        {
            return null;
        }

        return quest.Steps.FirstOrDefault(step => !IsDone(step, hasFact))?.Says ?? quest.Finished;
    }

    private static bool IsDone(QuestStep step, Func<string, bool> hasFact)
    {
        return step.DoneWith.All(hasFact);
    }
}

// 261226_code
// 261226_documentation
using Shvlchck.Games.DeepSett.Files;

namespace Shvlchck.Games.DeepSett.Items;

/// <summary>Notices when a quest is finished. It never changes the game.</summary>
internal sealed class QuestWatcher
{
    private Playthrough? watched;
    private bool isMainFinished;
    private bool isSideFinished;

    /// <summary>Looks at the quests. Call this once in every step.</summary>
    /// <param name="quests">The quests.</param>
    /// <param name="playthrough">The game that is played, or null on the title screen.</param>
    /// <returns>
    /// Whether one was finished since the last call. What was already finished in a saved game that goes on does not count. A quest whose
    /// end was lost, because she was beaten before it was saved, can be finished again.
    /// </returns>
    public bool Step(QuestsFile quests, Playthrough? playthrough)
    {
        bool isNewGame = playthrough != watched;
        bool wasMainFinished = isMainFinished;
        bool wasSideFinished = isSideFinished;
        watched = playthrough;
        isMainFinished = IsFinished(quests.Main, playthrough);
        isSideFinished = IsFinished(quests.Side, playthrough);

        return !isNewGame && ((isMainFinished && !wasMainFinished) || (isSideFinished && !wasSideFinished));
    }

    private static bool IsFinished(QuestEntry? quest, Playthrough? playthrough)
    {
        if (quest is null || playthrough is null)
        {
            return false;
        }

        // This runs in every step, and a foreach over these lists would make garbage.
        for (int step = 0; step < quest.Steps.Count; step++)
        {
            IReadOnlyList<string> facts = quest.Steps[step].DoneWith;

            for (int fact = 0; fact < facts.Count; fact++)
            {
                if (!playthrough.Memory.HasFact(facts[fact]))
                {
                    return false;
                }
            }
        }

        return true;
    }
}

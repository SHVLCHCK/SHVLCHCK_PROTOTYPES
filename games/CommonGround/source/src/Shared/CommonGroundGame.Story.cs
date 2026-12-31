// 261230_code
// 261230_documentation
// Only with the lane.
using Shvlchck.Menus;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>The part for the story of the lane, which leads through the other corners.</summary>
internal sealed partial class CommonGroundGame
{
    /// <summary>The player shall see the end of a corner before the lane comes back.</summary>
    private const int SecondsBeforeReturn = 3;

    private bool hasRecordedWin;
    private int stepsUntilBack;

    /// <summary>The saved game of the lane.</summary>
    public Story Story => story;

    /// <summary>Forgets the corner before, and gives the next one what a story needs.</summary>
    private StoryTools BeginStory()
    {
        hasRecordedWin = false;
        stepsUntilBack = 0;
        return new StoryTools(story, FindSentenceMistake);
    }

    /// <summary>
    /// Follows the ways of the lane, and remembers in the story what was won. After a win in a corner that was entered from the lane,
    /// the player comes back there.
    /// </summary>
    private void FollowStory()
    {
        if (Corner is IStoryCorner lane)
        {
            if (lane.WantedCorner is string name)
            {
                Flow.EnterFromLane(CornerList.Find(name) ?? throw DataMistake.In("lane/lane.json", $"There is no corner '{name}'."));
            }
            else if (lane.IsQuestPageWanted)
            {
                Flow.ShowQuests();
            }

            return;
        }

        if (Corner!.IsWon && !hasRecordedWin)
        {
            hasRecordedWin = true;
            story.Win(Flow.Corner!.Name);
            stepsUntilBack = Flow.IsFromLane ? SecondsBeforeReturn * stepsPerSecond : 0;
        }

        if (stepsUntilBack > 0 && --stepsUntilBack == 0 && Flow.IsFromLane)
        {
            Flow.ReturnToLane();
        }
    }

    private QuestsMenu CreateQuestsPage()
    {
        // The frame makes one before there is a corner, so that a mistake in the page stops the game at the start.
        IReadOnlyList<QuestLine> quests = Corner is IStoryCorner lane ? lane.ListQuests() : [];
        return new QuestsMenu(menus.Quests, menus.Style, menuFont, quests, Settings.TextSize);
    }

    private string? FindSentenceMistake(string sentence)
    {
        return QuestsMenu.FindMistake(menus.Quests, menus.Style, menuFont, sentence);
    }
}

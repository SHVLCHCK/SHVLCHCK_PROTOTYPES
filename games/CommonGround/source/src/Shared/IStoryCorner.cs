// 261230_code
// 261230_documentation
using Shvlchck.Menus;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>A corner that leads to the other ones and follows quests, which is what the frame needs to know about it.</summary>
internal interface IStoryCorner : ICorner
{
    /// <summary>The name of the corner whose way the player took in the last step, or null.</summary>
    string? WantedCorner { get; }

    /// <summary>Whether the player asked for the page with the quests in the last step.</summary>
    bool IsQuestPageWanted { get; }

    /// <summary>Gives the quests that the player knows of, for their page.</summary>
    IReadOnlyList<QuestLine> ListQuests();
}

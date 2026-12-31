// 261230_code
// 261230_documentation
// Only with the lane.
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>The part for the story of the lane: its page with the quests, its menus, and the ways into the other corners and back.</summary>
internal sealed partial class GameFlow
{
    private Func<QuestsMenu>? createQuestsPage;

    /// <summary>The page with the quests while it is open, or null.</summary>
    public QuestsMenu? QuestsPage { get; private set; }

    /// <summary>Whether the corner was entered from the lane, so that the player can go back there.</summary>
    public bool IsFromLane { get; private set; }

    /// <summary>True when the player asked to start the story of the lane again in the last step.</summary>
    public bool IsStoryRestartRequested { get; private set; }

    /// <summary>Adds the page with the quests. Call it once, before the first step.</summary>
    /// <param name="createPage">Creates the page with the quests of the corner where the player is.</param>
    /// <exception cref="ShvlchckException">Thrown when the page or a menu of the story has a mistake.</exception>
    public void AddStory(Func<QuestsMenu> createPage)
    {
        _ = createPage();
        _ = CreateMenu(menus.PausedInLane);
        _ = CreateMenu(menus.PausedFromLane);
        createQuestsPage = createPage;
    }

    /// <summary>Goes from the lane into a corner, from where the player can come back.</summary>
    public void EnterFromLane(CornerEntry corner)
    {
        Enter(corner);
        IsFromLane = true;
    }

    /// <summary>Comes back to the lane.</summary>
    public void ReturnToLane()
    {
        Enter(CornerList.Find(MenuAction.Lane) ?? throw new InvalidOperationException("There is no lane."));
    }

    /// <summary>Shows the page with the quests over the corner, which goes on after it.</summary>
    public void ShowQuests()
    {
        beforePage = (GameScreen.Playing, 0);
        Open(GameScreen.Quests);
        QuestsPage = createQuestsPage!();
    }

    private void DoInStory(MenuAction action)
    {
        if (action == MenuAction.Quests)
        {
            OpenPage(GameScreen.Quests);
            QuestsPage = createQuestsPage!();
            return;
        }

        IsStoryRestartRequested = action == MenuAction.StartStory;
        ReturnToLane();
    }

    /// <summary>The lane has a pause menu of its own, and so has a corner that was entered from it.</summary>
    private MenuScreen<MenuAction>? FindPauseMenuOfStory()
    {
        return Corner?.Action == MenuAction.Lane ? menus.PausedInLane : IsFromLane ? menus.PausedFromLane : null;
    }

    private void StepQuestsPage(QuestsMenu page, InputState input)
    {
        QuestsMenuResponse response = page.Step(input);
        MenuSounds = (response.HasMoved, response.IsLeaving);

        if (response.IsLeaving)
        {
            QuestsPage = null;
            GoBackToMenu();
        }
    }
}

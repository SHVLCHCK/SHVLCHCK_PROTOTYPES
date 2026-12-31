// 261230_code
// 261230_documentation
// Only with the green or the hillside.
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>The part with the page of the best results, for corners that have a list.</summary>
internal sealed partial class GameFlow
{
    private Func<ResultsMenu>? createResultsPage;

    /// <summary>The page with results while it is open, or null.</summary>
    public ResultsMenu? ResultsPage { get; private set; }

    /// <summary>Adds the page with the best results. Call it once, before the first step.</summary>
    /// <param name="createPage">Creates the page.</param>
    /// <exception cref="ShvlchckException">Thrown when the page has a mistake.</exception>
    public void AddResults(Func<ResultsMenu> createPage)
    {
        _ = createPage();
        createResultsPage = createPage;
    }

    /// <summary>Shows the new place in a list over the corner, which goes on after it.</summary>
    public void ShowResult(ResultsMenu page)
    {
        beforePage = (GameScreen.Playing, 0);
        Open(GameScreen.Results);
        ResultsPage = page;
    }

    private void OpenResultsPage()
    {
        OpenPage(GameScreen.Results);
        ResultsPage = createResultsPage!();
    }

    private void StepResultsPage(ResultsMenu page, InputState input)
    {
        ResultsMenuResponse response = page.Step(input);
        MenuSounds = (response.HasMoved, response.IsLeaving);

        if (response.IsLeaving)
        {
            ResultsPage = null;
            GoBackToMenu();
        }
    }
}

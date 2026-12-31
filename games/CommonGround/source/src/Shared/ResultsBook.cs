// 261230_code
// 261230_documentation
using System.Globalization;
using Shvlchck.Core;
using Shvlchck.Menus;
using Shvlchck.Records;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>What a corner has to say when something in it has ended well, such as a round.</summary>
/// <param name="List">The name of the list in <c>records.json</c>.</param>
/// <param name="Value">The result. A time is in seconds.</param>
/// <param name="Part">The part of the list, such as a difficulty, or null.</param>
/// <param name="Details">Numbers that belong to it, by the names that the pattern in <c>menus.json</c> has, or null.</param>
internal sealed record CornerResult(string List, double Value, string? Part = null, IReadOnlyDictionary<string, double>? Details = null);

/// <summary>How a list of results is shown.</summary>
internal sealed record ShownResults
{
    [DataValue("The name of the list in records.json.")]
    public required string List { get; init; }

    [DataValue("The part of the list, such as a difficulty. Leave it out for a list without parts.")]
    public string? Part { get; init; }

    [DataValue("What the page calls it.")]
    public required string Name { get; init; }

    [DataValue("What stands beside each result. A number that belongs to it has its name in braces, such as {hearts}.")]
    public string? Text { get; init; }
}

/// <summary>Keeps the best results of all corners, and makes the pages that show them. A corner only says what its result is.</summary>
internal sealed class ResultsBook
{
    /// <summary>The player shall see the end first. It is not longer than the time in which no corner can begin again.</summary>
    private const float SecondsBeforePage = 1f;

    private readonly GameRecords records;
    private readonly MenusFile menus;
    private readonly SettingsKeeper settings;
    private readonly int stepsBeforePage;

    private CornerResult? followed;
    private int? place;
    private int stepsLeft;

    /// <exception cref="ShvlchckException">Thrown when a file has a mistake, or the menus show a list that is not in <c>records.json</c>.</exception>
    public ResultsBook(GameData data, SafePlayerFiles files, MenusFile menus, SettingsKeeper settings, int stepsPerSecond)
    {
        this.menus = menus;
        this.settings = settings;
        stepsBeforePage = (int)(SecondsBeforePage * stepsPerSecond);
        records = GameRecords.Load(data, "records.json", files, [.. menus.ResultLists.Select(list => list.List).Distinct()]);
    }

    /// <summary>Creates the page with all lists.</summary>
    public ResultsMenu CreatePage()
    {
        return new ResultsMenu(menus.Results, menus.Style, [.. menus.ResultLists.Select(CreateList)], settings.Current.TextSize);
    }

    /// <summary>Keeps the result of a corner as soon as there is one. Call it once in each step in which the corner goes on.</summary>
    /// <param name="result">The result of the corner, or null while there is none.</param>
    /// <returns>The page with the new place, once the player has seen the end, or null.</returns>
    public ResultsMenu? Follow(CornerResult? result)
    {
        if (result != followed)
        {
            followed = result;
            stepsLeft = stepsBeforePage;
            place = result is null ? null : records.Offer(result.List, result.Value, result.Part, result.Details);
        }

        if (result is null || stepsLeft == 0)
        {
            return null;
        }

        stepsLeft--;
        return stepsLeft == 0 ? CreatePageAfter(result) : null;
    }

    public void ReportState(GameState state)
    {
        records.ReportState(state);
    }

    private ResultsMenu CreatePageAfter(CornerResult result)
    {
        ShownResults shown = menus.ResultLists.FirstOrDefault(list => (list.List, list.Part) == (result.List, result.Part))
            ?? throw new InvalidOperationException(
                $"'resultLists' in {MenusFile.FileName} has no line for the list '{result.List}' with the part '{result.Part}'. Add one.");
        return ResultsMenu.AfterGame(
            menus.Results, menus.Style, CreateList(shown), records.Format(result.List, result.Value), place, settings.Current.TextSize);
    }

    private ResultsList CreateList(ShownResults shown)
    {
        return new ResultsList(
            shown.Name,
            [.. records.GetResults(shown.List, shown.Part).Select(result => new ResultLine(records.Format(shown.List, result.Value), WriteText(shown, result)))]);
    }

    private static string? WriteText(ShownResults shown, GameResult result)
    {
        string? text = shown.Text;

        foreach ((string name, double number) in result.Details ?? new Dictionary<string, double>())
        {
            text = text?.Replace("{" + name + "}", number.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        return text;
    }
}

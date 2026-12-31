// 261227_code
// 261227_documentation
using System.Globalization;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Racing;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>A line of the list after a race.</summary>
/// <param name="Name">The place and the name.</param>
/// <param name="Time">The time of the whole race, or what is shown until there is one.</param>
/// <param name="IsPlayer">Whether it is the player's line.</param>
internal readonly record struct ResultRow(string Name, string Time, bool IsPlayer)
{
    /// <summary>Makes the lines of a race, from the winner to the last.</summary>
    public static IEnumerable<ResultRow> CreateAll(ResultTexts texts, Race race)
    {
        return race.Order.Select((racer, index) => new ResultRow(
            texts.Row
                .Replace("{place}", (index + 1).ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
                .Replace("{name}", racer.Name, StringComparison.Ordinal),
            racer.FinishSeconds is double seconds ? ClockText.Format(seconds) : texts.StillDriving,
            racer.IsPlayer));
    }

    /// <summary>Gives the height of a line. With many drivers it is lower, so that the list ends above the menu.</summary>
    /// <param name="texts">Where the list is.</param>
    /// <param name="menuTop">Where the first line of the menu is.</param>
    /// <param name="count">How many lines the list has.</param>
    public static float GetHeight(ResultTexts texts, float menuTop, int count)
    {
        return MathF.Min(texts.RowHeight, MathF.Max(menuTop - texts.Top, 1f) / count);
    }
}

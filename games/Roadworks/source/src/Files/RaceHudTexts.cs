// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>What the screen says in a race, besides what it says while driving alone.</summary>
internal sealed record RaceHudTexts
{
    [DataValue("The player's place, at the top right. {place} and {cars} are replaced by numbers.")]
    public required string PlaceText { get; init; }

    [DataValue("The lap, below it. {lap} and {laps} are replaced by numbers.")]
    public required string LapText { get; init; }

    [DataValue("How high the number of the countdown is, as a part of the height of a window that is 16 wide and 9 high. A narrower one has smaller text.", Minimum = 0.01, Maximum = 0.8)]
    public required float CountdownLineHeight { get; init; }

    [DataValue("Shown at the start, where the countdown was.")]
    public required string GoText { get; init; }

    [DataValue("How many seconds it stays.", Minimum = 0, Maximum = 60)]
    public required float GoSeconds { get; init; }

    [DataValue("The color of the countdown and the start.")]
    public required Color HighlightColor { get; init; }
}

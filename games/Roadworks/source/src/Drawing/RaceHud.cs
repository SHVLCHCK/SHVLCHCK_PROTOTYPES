// 261227_code
// 261227_documentation
using System.Globalization;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Racing;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Draws the countdown of a race, and finds the words for the place and the lap.</summary>
/// <param name="file">The texts, sizes and colors.</param>
/// <param name="writer">Writes the text.</param>
internal sealed class RaceHud(HudFile file, HudText writer)
{
    /// <summary>How far down the countdown begins, as a part of the height of the window.</summary>
    private const float CountdownTop = 0.2f;

    public static string GetPlaceText(HudFile file, Race race)
    {
        return Put(Put(file.Race.PlaceText, "{place}", race.GetPlaceOf(race.Player)), "{cars}", race.Racers.Count);
    }

    /// <summary>The words for the lap. Before the line, it is already the first one.</summary>
    public static string GetLapText(HudFile file, Race race)
    {
        int lap = Math.Clamp(race.Player.Laps.LapNumber, 1, race.LapCount);
        return Put(Put(file.Race.LapText, "{lap}", lap), "{laps}", race.LapCount);
    }

    /// <summary>The number before the start, the word at the start, or null later.</summary>
    public static string? GetCountdownText(HudFile file, Race race)
    {
        if (!race.HasStarted)
        {
            return MathF.Ceiling(race.SecondsUntilStart).ToString("0", CultureInfo.InvariantCulture);
        }

        return -race.SecondsUntilStart < file.Race.GoSeconds ? file.Race.GoText : null;
    }

    public void Draw(Frame frame, Race race)
    {
        (float width, float height) = (frame.ScreenSize.Width, frame.ScreenSize.Height);

        if (GetCountdownText(file, race) is string countdown)
        {
            Vector2 middle = new(width / 2f, height * CountdownTop);
            float lineHeight = HudFile.GetTextHeight(frame.ScreenSize) * file.Race.CountdownLineHeight;
            writer.Draw(frame, countdown, middle, lineHeight, TextAlignment.Center, file.Race.HighlightColor);
        }
    }

    private static string Put(string text, string name, int number)
    {
        return text.Replace(name, number.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }
}

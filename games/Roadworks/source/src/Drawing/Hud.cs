// 261227_code
// 261227_documentation
using System.Globalization;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Racing;
using Shvlchck.Games.Roadworks.Tracks;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>
/// Draws the text on the screen: the laps at the top right, the keys at the top left and messages in the middle.
/// </summary>
/// <param name="file">The texts, sizes and colors.</param>
/// <param name="writer">Writes the text.</param>
internal sealed class Hud(HudFile file, HudText writer)
{
    /// <summary>How far down the messages are, as a part of the height of the window.</summary>
    private const float MessageShare = 0.24f;

    /// <summary>Puts a time into one of the texts of the file.</summary>
    public static string PutTimeInto(string text, double seconds)
    {
        return text.Replace("{time}", ClockText.Format(seconds), StringComparison.Ordinal);
    }

    /// <summary>The message about the laps that matters most now, or null when there is none.</summary>
    /// <param name="file">The texts.</param>
    /// <param name="laps">The laps.</param>
    /// <param name="lapDone">The message about the last lap, as long as it is shown.</param>
    public static (string Text, bool IsWarning)? GetMessage(HudFile file, LapRun laps, string? lapDone)
    {
        if (laps.HasMissedGate)
        {
            return (file.MissedCheckpointText, true);
        }

        if (laps.IsWrongWay)
        {
            return (file.WrongWayText, true);
        }

        return lapDone is null ? null : (lapDone, false);
    }

    /// <summary>The words for the lap while driving alone.</summary>
    public static string GetLapText(HudFile file, LapRun laps)
    {
        string lap = laps.LapNumber.ToString(CultureInfo.InvariantCulture);
        return laps.LapNumber == 0 ? file.BeforeLapText : file.LapText.Replace("{lap}", lap, StringComparison.Ordinal);
    }

    /// <summary>Draws the lap and its clock at the top right, and a message in the middle.</summary>
    /// <param name="frame">The picture.</param>
    /// <param name="laps">The laps.</param>
    /// <param name="race">The race, or null when the player drives alone.</param>
    /// <param name="bestSeconds">The best lap on this track, or null when there is none.</param>
    /// <param name="lapDone">The message about the last lap, as long as it is shown.</param>
    public void DrawLaps(Frame frame, LapRun laps, Race? race, double? bestSeconds, string? lapDone)
    {
        (float width, float height) = (frame.ScreenSize.Width, frame.ScreenSize.Height);
        float textHeight = HudFile.GetTextHeight(frame.ScreenSize);
        float lineHeight = textHeight * file.LineHeight;
        float clockLineHeight = textHeight * file.ClockLineHeight;
        Vector2 place = new(width - lineHeight, lineHeight);

        if (race is not null)
        {
            DrawText(frame, RaceHud.GetPlaceText(file, race), place, clockLineHeight, TextAlignment.Right, file.TextColor);
            place.Y += clockLineHeight;
        }

        string lapText = race is null ? GetLapText(file, laps) : RaceHud.GetLapText(file, race);
        DrawText(frame, lapText, place, lineHeight, TextAlignment.Right, file.TextColor);
        place.Y += lineHeight;
        DrawText(frame, ClockText.Format(laps.LapSeconds), place, clockLineHeight, TextAlignment.Right, file.TextColor);
        place.Y += clockLineHeight;

        foreach ((string text, double? seconds) in new[] { (file.LastLapText, laps.LastLapSeconds), (file.BestLapText, bestSeconds) })
        {
            if (seconds is double time)
            {
                DrawText(frame, PutTimeInto(text, time), place, lineHeight, TextAlignment.Right, file.TextColor);
                place.Y += lineHeight;
            }
        }

        if (GetMessage(file, laps, lapDone) is (string message, bool isWarning))
        {
            Vector2 middle = new(width / 2f, height * MessageShare);
            Color color = isWarning ? file.WarningColor : file.TextColor;
            DrawText(frame, message, middle, textHeight * file.MessageLineHeight, TextAlignment.Center, color);
        }
    }

    /// <summary>Draws the keys at the top left.</summary>
    public void DrawHints(Frame frame)
    {
        float lineHeight = HudFile.GetTextHeight(frame.ScreenSize) * file.LineHeight;

        for (int index = 0; index < file.Hints.Count; index++)
        {
            DrawText(frame, file.Hints[index], new Vector2(lineHeight, lineHeight * (index + 1)), lineHeight, TextAlignment.Left, file.TextColor);
        }
    }

    /// <summary>Draws a message at the bottom left, such as that the data files were read again.</summary>
    public void DrawNotice(Frame frame, string text, bool isMistake)
    {
        float lineHeight = HudFile.GetTextHeight(frame.ScreenSize) * file.LineHeight;
        Color color = isMistake ? file.MistakeColor : file.TextColor;
        float wrapWidth = frame.ScreenSize.Width * 0.6f;
        int lines = writer.CountLines(text, lineHeight, wrapWidth);
        Vector2 place = new(lineHeight, frame.ScreenSize.Height - (lineHeight * (lines + 1)));
        DrawText(frame, text, place, lineHeight, TextAlignment.Left, color, wrapWidth);
    }

    private void DrawText(
        Frame frame, string content, Vector2 place, float lineHeight, TextAlignment alignment, Color color, float? wrapWidth = null)
    {
        writer.Draw(frame, content, place, lineHeight, alignment, color, wrapWidth);
    }
}

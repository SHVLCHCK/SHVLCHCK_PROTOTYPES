// 261227_code
// 261227_documentation
using System.Globalization;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Drawing.Instruments;

/// <summary>A round speed display at the bottom right: a needle at the edge, and the speed and the gear as text in the middle.</summary>
internal sealed class SpeedDial : IDisposable
{
    /// <summary>The needle goes this far to each side from the top. Below, the dial is open.</summary>
    private const float FarthestAngle = MathF.Tau / 3f;

    /// <summary>Where the marks and the needle begin and end, and how thick they are, as parts of the radius.</summary>
    private const float MarkEnd = 0.93f;
    private const float LongMarkStart = 0.8f;
    private const float ShortMarkStart = 0.86f;
    private const float MarkThickness = 0.03f;
    private const float NeedleStart = 0.58f;
    private const float NeedleThickness = 0.06f;

    /// <summary>The middle of the number, above the middle of the dial, as a part of the height of the number.</summary>
    private const float NumberRise = 0.72f;

    private readonly HudFile file;
    private readonly HudText writer;
    private readonly ScaledPicture face;
    private readonly ScaledPicture marks;
    private readonly ScaledPicture highMarks;
    private readonly ScaledPicture needle;

    public SpeedDial(GraphicsDevice graphics, HudFile file, HudText writer)
    {
        this.file = file;
        this.writer = writer;
        DialSettings dial = file.Dial;
        Vector2 whole = new(dial.Radius * 2f);
        Vector2 middle = new(dial.Radius);
        face = new ScaledPicture(graphics, whole, (canvas, scale) => canvas.AddDisc(middle * scale, (dial.Radius - 1f) * scale));
        marks = new ScaledPicture(graphics, whole, (canvas, scale) => AddMarks(canvas, scale, isHigh: false));
        highMarks = new ScaledPicture(graphics, whole, (canvas, scale) => AddMarks(canvas, scale, isHigh: true));

        float thickness = dial.Radius * NeedleThickness;
        float length = dial.Radius * (MarkEnd - NeedleStart);
        Vector2 needleSize = new(thickness + 2f, length + 2f);
        needle = new ScaledPicture(graphics, needleSize, (canvas, scale) => canvas.AddLine(
            new Vector2(needleSize.X / 2f, 1f + (thickness / 2f)) * scale,
            new Vector2(needleSize.X / 2f, needleSize.Y - 1f - (thickness / 2f)) * scale,
            thickness * scale));
    }

    public void Dispose()
    {
        face.Dispose();
        marks.Dispose();
        highMarks.Dispose();
        needle.Dispose();
    }

    /// <summary>The number of the speed. Backward counts like forward.</summary>
    public static string GetSpeedText(HudFile file, float forwardSpeed)
    {
        return MathF.Round(MathF.Abs(forwardSpeed) * file.SpeedPerMeter).ToString("0", CultureInfo.InvariantCulture);
    }

    public static string GetGearText(HudFile file, int gear)
    {
        return gear == 0
            ? file.ReverseText
            : file.GearText.Replace("{gear}", gear.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }

    /// <summary>Where the needle points, in radians clockwise from the top. It stops at the last mark.</summary>
    /// <param name="dial">The dial.</param>
    /// <param name="shownSpeed">The speed in the unit of the number.</param>
    public static float GetAngle(DialSettings dial, float shownSpeed)
    {
        return ((Math.Clamp(shownSpeed / dial.MostSpeed, 0f, 1f) * 2f) - 1f) * FarthestAngle;
    }

    /// <param name="frame">The picture.</param>
    /// <param name="scale">How many pixels one unit of the data file has in this window.</param>
    /// <param name="forwardSpeed">How fast the car drives, in meters per second.</param>
    /// <param name="gear">The gear, or 0 for backward.</param>
    public void Draw(Frame frame, float scale, float forwardSpeed, int gear)
    {
        DialSettings dial = file.Dial;
        float toCorner = (dial.Radius + dial.Margin) * scale;
        Vector2 center = new(frame.ScreenSize.Width - toCorner, frame.ScreenSize.Height - toCorner);
        face.Draw(frame, scale, center, dial.FaceColor);
        marks.Draw(frame, scale, center, dial.MarkColor);
        highMarks.Draw(frame, scale, center, dial.HighMarkColor);

        float angle = GetAngle(dial, MathF.Abs(forwardSpeed) * file.SpeedPerMeter);
        Vector2 toNeedle = GetDirection(angle) * dial.Radius * ((NeedleStart + MarkEnd) / 2f) * scale;
        needle.DrawMoving(frame, scale, center + toNeedle, dial.NeedleColor, angle);

        float numberHeight = dial.NumberLineHeight * scale;
        float smallHeight = dial.SmallLineHeight * scale;
        Vector2 place = center - new Vector2(0f, numberHeight * NumberRise);
        writer.Draw(frame, GetSpeedText(file, forwardSpeed), place, numberHeight, TextAlignment.Center, file.TextColor);
        place.Y += numberHeight;
        writer.Draw(frame, file.SpeedUnit, place, smallHeight, TextAlignment.Center, file.TextColor);
        place.Y += smallHeight * 1.2f;
        writer.Draw(frame, GetGearText(file, gear), place, smallHeight, TextAlignment.Center, file.TextColor);
    }

    /// <summary>There is a short mark in the middle between two long ones.</summary>
    private void AddMarks(ShapeCanvas canvas, float scale, bool isHigh)
    {
        DialSettings dial = file.Dial;
        Vector2 middle = new(dial.Radius * scale);
        float radius = dial.Radius * scale;
        int count = (int)MathF.Floor(dial.MostSpeed / dial.MarkStep * 2f);

        for (int index = 0; index <= count; index++)
        {
            float speed = index * dial.MarkStep / 2f;

            if (speed >= dial.HighSpeed == isHigh)
            {
                Vector2 direction = GetDirection(GetAngle(dial, speed));
                float start = index % 2 == 0 ? LongMarkStart : ShortMarkStart;
                canvas.AddLine(middle + (direction * radius * start), middle + (direction * radius * MarkEnd), radius * MarkThickness);
            }
        }
    }

    private static Vector2 GetDirection(float clockwise)
    {
        return new Vector2(MathF.Sin(clockwise), -MathF.Cos(clockwise));
    }
}

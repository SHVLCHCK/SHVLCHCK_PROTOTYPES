// 261226_code
// 261226_documentation
using System.Globalization;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Writes times the way a lap clock shows them.</summary>
internal static class ClockText
{
    /// <summary>Writes a time such as 1:05.23. Parts of a hundredth are left out, as on a clock that is still running.</summary>
    public static string Format(double seconds)
    {
        // The tiny part makes up for rounding, so that a time of exactly 65.23 seconds does not become 65.22.
        long hundredths = (long)Math.Floor((seconds * 100.0) + 0.000001);
        return string.Create(
            CultureInfo.InvariantCulture, $"{hundredths / 6000}:{hundredths / 100 % 60:00}.{hundredths % 100:00}");
    }
}

// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>Reports mistakes in a data file that no schema can express, so the check command cannot find them.</summary>
internal static class DataMistake
{
    /// <summary>Errors in the game's data start with this, the way the engine's errors start with a code.</summary>
    public const string ErrorCode = "WELLSPOKEN1";

    /// <summary>Makes the exception for the mistakes of a file.</summary>
    /// <param name="fileName">The file to correct.</param>
    /// <param name="mistakes">What is wrong and how to correct it.</param>
    public static ShvlchckException In(string fileName, IEnumerable<string> mistakes)
    {
        return new ShvlchckException(
            ErrorCode, string.Join(Environment.NewLine, mistakes.Select(mistake => $"{fileName}: {mistake}")));
    }
}

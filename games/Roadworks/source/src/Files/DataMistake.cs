// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>Reports a mistake in a data file that no schema can express, so the check command cannot find it.</summary>
internal static class DataMistake
{
    /// <summary>Errors in the game's data start with this, the way the engine's errors start with a code.</summary>
    public const string ErrorCode = "ROADWORKS1";

    /// <summary>Makes the exception for a mistake.</summary>
    /// <param name="fileName">The file to correct.</param>
    /// <param name="message">What is wrong and how to correct it.</param>
    public static ShvlchckException In(string fileName, string message)
    {
        return new ShvlchckException(ErrorCode, $"{fileName}: {message}");
    }

    /// <summary>Says that a name does not exist, and which names do.</summary>
    /// <param name="thing">What has the name, such as "surface".</param>
    /// <param name="name">The name that the file uses.</param>
    /// <param name="names">The names that exist.</param>
    public static string DescribeUnknown(string thing, string name, IEnumerable<string> names)
    {
        return $"There is no {thing} with the name '{name}'. There are: {string.Join(", ", names)}.";
    }
}

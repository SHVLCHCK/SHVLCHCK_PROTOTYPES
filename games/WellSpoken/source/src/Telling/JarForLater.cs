// 261228_code
// 261228_documentation
namespace Shvlchck.Games.WellSpoken.Telling;

/// <summary>
/// Leads from the jar that the heroine closes at the end of a story to the one that is found at the beginning of the next. Each sentence
/// that she speaks into it is a fact, such as <c>my-jar-boots</c>. The next story starts with <c>found-jar-boots</c>. The names differ,
/// because she speaks into a new jar in that story too.
/// </summary>
internal static class JarForLater
{
    private const string SpokenPrefix = "my-jar-";
    private const string FoundPrefix = "found-jar-";

    /// <summary>Gives the fact that the next story starts with, or null when the fact is no sentence in her jar.</summary>
    /// <param name="fact">A fact at the end of a story.</param>
    public static string? FindFoundFact(string fact)
    {
        return fact.StartsWith(SpokenPrefix, StringComparison.Ordinal) ? FoundPrefix + fact[SpokenPrefix.Length..] : null;
    }
}

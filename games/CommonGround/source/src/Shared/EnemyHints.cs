// 261230_code
// 261230_documentation
using Shvlchck.Enemies;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>What helps against the enemies.</summary>
internal static class EnemyHints
{
    /// <summary>Finds what helps against the first enemy who is after the player and has a hint, or gives null.</summary>
    /// <param name="hints">The hints, by the names of the enemies.</param>
    /// <param name="enemies">The enemies.</param>
    public static string? Find(IReadOnlyDictionary<string, string> hints, ReadOnlySpan<Enemy> enemies)
    {
        foreach (Enemy enemy in enemies)
        {
            if (enemy.Activity == EnemyActivity.Following && hints.TryGetValue(enemy.Name, out string? hint))
            {
                return hint;
            }
        }

        return null;
    }
}

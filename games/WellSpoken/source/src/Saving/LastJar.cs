// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;

namespace Shvlchck.Games.WellSpoken.Saving;

/// <summary>
/// Keeps what the heroine said into her jar when a story ended, for the beginning of the next one. A story that is already going on has its
/// own copy, so a later ending does not change it.
/// </summary>
internal sealed class LastJar(SafePlayerFiles files)
{
    /// <summary>The facts that a new story starts with. Before the first ending there are none.</summary>
    public IReadOnlyList<string> Facts { get; private set; } = files.Read(LastJarFile.FileName, LastJarFile.Format)?.Facts ?? [];

    /// <summary>Keeps the jar of a story that has ended, in place of the one before.</summary>
    /// <param name="found">The facts that the next story starts with.</param>
    public void Keep(IReadOnlyList<string> found)
    {
        Facts = found;
        files.Write(LastJarFile.FileName, new LastJarFile { Facts = Facts }, LastJarFile.Format);
    }
}

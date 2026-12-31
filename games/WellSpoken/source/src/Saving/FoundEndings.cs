// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;

namespace Shvlchck.Games.WellSpoken.Saving;

/// <summary>Remembers which endings the player has found.</summary>
internal sealed class FoundEndings
{
    private readonly SafePlayerFiles files;
    private readonly List<string> found;

    public FoundEndings(SafePlayerFiles files)
    {
        this.files = files;
        found = [.. files.Read(EndingsFile.FileName, EndingsFile.Format)?.Found ?? []];
    }

    public bool Has(string ending)
    {
        return found.Contains(ending, StringComparer.Ordinal);
    }

    public void Add(string ending)
    {
        if (!Has(ending))
        {
            found.Add(ending);
            files.Write(EndingsFile.FileName, new EndingsFile { Found = found }, EndingsFile.Format);
        }
    }
}

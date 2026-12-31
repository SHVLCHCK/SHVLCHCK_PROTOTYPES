// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;

namespace Shvlchck.Games.WellSpoken.Saving;

/// <summary>Keeps what the player chose about voices, words and movements.</summary>
internal sealed class Preferences
{
    private readonly SafePlayerFiles files;

    public Preferences(SafePlayerFiles files)
    {
        this.files = files;
        PreferencesFile? kept = files.Read(PreferencesFile.FileName, PreferencesFile.Format);
        IsFirstStart = kept is null;
        Current = kept ?? PreferencesFile.AtFirst;
    }

    /// <summary>True until the player has left the screen for the first start, which shows the choices once.</summary>
    public bool IsFirstStart { get; private set; }

    public PreferencesFile Current { get; private set; }

    /// <summary>Keeps a choice.</summary>
    public void Choose(PreferencesFile preferences)
    {
        Current = preferences;
        Keep();
    }

    /// <summary>Takes a choice without writing it, while the player is on the screen for the first start.</summary>
    public void Try(PreferencesFile preferences)
    {
        Current = preferences;
    }

    /// <summary>Writes the choices, so that the first start does not come again.</summary>
    public void Keep()
    {
        IsFirstStart = false;
        files.Write(PreferencesFile.FileName, Current, PreferencesFile.Format);
    }
}

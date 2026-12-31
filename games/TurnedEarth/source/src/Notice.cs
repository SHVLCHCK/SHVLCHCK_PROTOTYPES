// 261227_code
// 261227_documentation
namespace Shvlchck.Games.TurnedEarth;

/// <summary>A message to whoever changes the data files.</summary>
/// <param name="Text">What it says.</param>
/// <param name="IsMistake">True when a file has a mistake. Then the message stays until the files are read again.</param>
/// <param name="SecondsLeft">How long it stays.</param>
internal sealed record Notice(string Text, bool IsMistake, float SecondsLeft)
{
    /// <summary>Lets time pass.</summary>
    /// <returns>The message, or null when its time is over.</returns>
    public Notice? Step(float seconds)
    {
        if (IsMistake)
        {
            return this;
        }

        return SecondsLeft > seconds ? this with { SecondsLeft = SecondsLeft - seconds } : null;
    }
}

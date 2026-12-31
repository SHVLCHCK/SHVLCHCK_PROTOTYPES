// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Voices;

namespace Shvlchck.Games.Voices;

/// <summary>All data files of the program that can be read again while it runs.</summary>
/// <param name="Bank">The voices, with the program's own pronunciations.</param>
/// <param name="Feelings">How each feeling changes a voice.</param>
/// <param name="Cast">Who speaks.</param>
/// <param name="Listening">What can be changed.</param>
/// <param name="Look">How it looks.</param>
internal sealed record ProgramFiles(
    VoiceBank Bank, FeelingsFile Feelings, CastFile Cast, ListeningFile Listening, LookFile Look)
{
    public const string VoicesFileName = "voices/voices.json";
    public const string WordsFileName = "voices/words.json";
    public const string FeelingsFileName = "voices/feelings.json";

    /// <summary>Reads the files.</summary>
    /// <exception cref="ShvlchckException">Thrown when one of them has a mistake.</exception>
    public static ProgramFiles Read(GameData data)
    {
        ProgramFiles files = new(
            VoiceBank.Load(data, VoicesFileName, WordsFileName),
            data.Read(FeelingsFileName, FeelingsFile.Format),
            data.Read(CastFile.FileName, CastFile.Format),
            data.Read(ListeningFile.FileName, ListeningFile.Format),
            data.Read(LookFile.FileName, LookFile.Format));
        files.CheckSpeakers();
        return files;
    }

    private void CheckSpeakers()
    {
        if (Cast.Speakers.Count == 0 || Cast.Speakers.Any(speaker => speaker.Lines.Count == 0))
        {
            throw DataMistake.In(CastFile.FileName, "There must be at least one speaker, and each needs at least one line.");
        }

        foreach (Speaker speaker in Cast.Speakers)
        {
            // This throws when there is no such voice, and its message lists all of them.
            Bank.SaysWords(speaker.Voice);

            if (!Listening.Echoes.Any(echo => echo.Name == speaker.Echo))
            {
                throw DataMistake.In(
                    CastFile.FileName,
                    $"The echo of \"{speaker.Name}\" is \"{speaker.Echo}\". Use one of the names in {ListeningFile.FileName}: "
                        + $"{string.Join(", ", Listening.Echoes.Select(echo => $"\"{echo.Name}\""))}.");
            }
        }
    }
}

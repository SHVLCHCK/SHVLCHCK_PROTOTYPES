// 261230_code
// 261230_documentation
using Shvlchck.Audio;
using Shvlchck.Core;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>What happened in one step of a story, for the sounds.</summary>
[Flags]
internal enum StoryEvents
{
    None = 0,
    Spoke = 1,
    Opened = 2,
    StayedShut = 4,
    QuestNews = 8,
}

/// <summary>The files of the sounds of a story.</summary>
internal sealed record StorySoundFiles
{
    [DataValue("The sound when somebody begins to speak.", FileExtension = ".wav")]
    public required string Talk { get; init; }

    [DataValue("The sound when a chest or a door opens.", FileExtension = ".wav")]
    public required string Open { get; init; }

    [DataValue("The sound when it stays shut.", FileExtension = ".wav")]
    public required string Locked { get; init; }

    [DataValue("The sound when a quest has something new.", FileExtension = ".wav")]
    public required string News { get; init; }
}

/// <summary>Plays the sounds of a story.</summary>
internal sealed class StorySounds(CornerTools tools, StorySoundFiles files)
{
    private readonly Sound talk = Sound.Load(tools.Data, files.Talk);
    private readonly Sound open = Sound.Load(tools.Data, files.Open);
    private readonly Sound locked = Sound.Load(tools.Data, files.Locked);
    private readonly Sound news = Sound.Load(tools.Data, files.News);

    /// <param name="events">What happened in the step.</param>
    /// <param name="isAllDone">Whether every quest is finished now, which has the tune of a win.</param>
    public void Play(StoryEvents events, bool isAllDone)
    {
        PlayIf(events.HasFlag(StoryEvents.Spoke), talk);
        PlayIf(events.HasFlag(StoryEvents.Opened), open);
        PlayIf(events.HasFlag(StoryEvents.StayedShut), locked);

        if (events.HasFlag(StoryEvents.QuestNews) && isAllDone)
        {
            CornerMusic.PlayEnd(tools, CornerMusic.Won, news);
        }
        else
        {
            PlayIf(events.HasFlag(StoryEvents.QuestNews), news);
        }
    }

    private void PlayIf(bool isWanted, Sound sound)
    {
        if (isWanted)
        {
            tools.Mixer.PlayEffect(sound);
        }
    }
}

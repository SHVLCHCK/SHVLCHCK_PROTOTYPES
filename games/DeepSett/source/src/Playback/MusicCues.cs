// 261230_code
// 261230_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Music;

namespace Shvlchck.Games.DeepSett.Playback;

/// <summary>Tells the music what happens around the hero. How that sounds is in <c>music.json</c>. It never changes the game.</summary>
internal static class MusicCues
{
    public const string FileName = "music.json";

    /// <summary>The hero fights the giant honey badger.</summary>
    public const string Badger = "badger";

    /// <summary>An enemy is after the hero.</summary>
    public const string Fight = "fight";

    /// <summary>The hero finished a quest.</summary>
    public const string QuestFinished = "questFinished";

    /// <summary>The hero got an item.</summary>
    public const string Item = "item";

    private const string Beaten = "beaten";
    private const string BadgerBeaten = "badgerBeaten";
    private const string BadgerAppears = "badgerAppears";
    private const string Rest = "rest";
    private const string Hit = "hit";

    /// <summary>Reads the music.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="places">The names of all places, each of which needs a song.</param>
    /// <param name="mixer">What plays the music.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <exception cref="ShvlchckException">Thrown when the file or a song has a mistake.</exception>
    public static GameMusic Load(GameData data, IEnumerable<string> places, SoundMixer mixer, int stepsPerSecond)
    {
        GameMusicNames names = new()
        {
            Moods = [Badger, Fight],
            Places = [.. places],
            Tunes = [QuestFinished, Beaten, BadgerBeaten, BadgerAppears, Rest, Item, Hit],
        };
        return GameMusic.Load(data, FileName, mixer, stepsPerSecond, names);
    }

    /// <summary>Says what is true after a step of the hero and her enemies.</summary>
    public static void SetMoods(GameMusic music, AreaRun run)
    {
        music.SetMood(Badger, run.Badger?.IsFighting == true);
        music.SetMood(Fight, run.Enemies.IsAnyoneAfterHero);
    }

    /// <summary>Asks for the tunes of what happened in the last step of a fight.</summary>
    public static void PlayTunes(GameMusic music, FightEvents events)
    {
        for (int index = 0; index < events.Current.Count; index++)
        {
            if (FindTune(events.Current[index].Kind) is string tune)
            {
                music.Play(tune);
            }
        }
    }

    private static string? FindTune(FightEventKind kind)
    {
        return kind switch
        {
            FightEventKind.HeroHurt => Hit,
            FightEventKind.HeroBeaten => Beaten,
            FightEventKind.Rested => Rest,
            FightEventKind.BadgerNoticed => BadgerAppears,
            FightEventKind.BadgerDefeated => BadgerBeaten,
            _ => null,
        };
    }
}

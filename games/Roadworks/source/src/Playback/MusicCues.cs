// 261230_code
// 261230_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Racing;
using Shvlchck.Music;

namespace Shvlchck.Games.Roadworks.Playback;

/// <summary>Tells the music what the player does. How that sounds is in <c>music.json</c>. It never changes the game.</summary>
internal static class MusicCues
{
    public const string FileName = "music.json";

    public const string BestLap = "bestLap";
    public const string Win = "win";
    public const string Finish = "finish";

    private const string LastLap = "lastLap";
    private const string Menus = "menus";
    private const string OnTrack = "track";

    /// <summary>Reads the song.</summary>
    /// <exception cref="ShvlchckException">Thrown when the file or the song has a mistake.</exception>
    public static GameMusic Load(GameData data, SoundMixer mixer)
    {
        GameMusicNames names = new() { Moods = [LastLap], Places = [Menus, OnTrack], Tunes = [Win, Finish, BestLap] };
        return GameMusic.Load(data, FileName, mixer, data.ReadGameFile().StepsPerSecond, names);
    }

    /// <summary>Goes on by one step.</summary>
    /// <param name="music">The music.</param>
    /// <param name="screen">What the player sees.</param>
    /// <param name="hasDrive">Whether a race or a time trial is going on.</param>
    /// <param name="race">The race, or null when the player drives alone.</param>
    public static void Step(GameMusic music, GameScreen screen, bool hasDrive, Race? race)
    {
        music.SetMood(LastLap, race is not null && race.Player.Laps.LapNumber >= race.LapCount);
        music.Step(hasDrive ? OnTrack : Menus, FindScreen(screen, hasDrive));
    }

    private static MusicScreen FindScreen(GameScreen screen, bool hasDrive)
    {
        if (!hasDrive)
        {
            return MusicScreen.Menu;
        }

        return screen is GameScreen.Driving or GameScreen.Results ? MusicScreen.Playing : MusicScreen.Pause;
    }
}

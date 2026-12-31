// 261230_code
// 261230_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Enemies;
using Shvlchck.Music;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>
/// The names that <c>music.json</c> has for what happens in the corners. All corners have the same song, and a corner only says what is true.
/// </summary>
internal static class CornerMusic
{
    public const string FileName = "music.json";

    /// <summary>Somebody with several stages is after the player.</summary>
    public const string Boss = "boss";

    /// <summary>Somebody is after the player.</summary>
    public const string Fight = "fight";

    /// <summary>The player has won.</summary>
    public const string Won = "won";

    /// <summary>The player was driven off.</summary>
    public const string Lost = "lost";

    private const string Menus = "menus";
    private const string Corners = "corners";

    /// <exception cref="ShvlchckException">Thrown when the file or the song has a mistake.</exception>
    public static GameMusic Load(GameData data, SoundMixer mixer, int stepsPerSecond)
    {
        GameMusicNames names = new() { Moods = [Boss, Fight], Places = [Menus, Corners], Tunes = [Won, Lost] };
        return GameMusic.Load(data, FileName, mixer, stepsPerSecond, names);
    }

    /// <summary>Goes on by one step. It follows the corner, which has said already what is true there.</summary>
    public static void Step(GameMusic music, GameScreen screen, bool isInCorner)
    {
        bool isGoingOn = screen == GameScreen.Playing;

        // Only with the green or the hillside. The page with results opens over the corner while the music of the last fight still fades.
        isGoingOn |= screen == GameScreen.Results;

        music.Step(isInCorner ? Corners : Menus, !isInCorner ? MusicScreen.Menu : isGoingOn ? MusicScreen.Playing : MusicScreen.Pause, isGoingOn);
    }

    /// <summary>Says who is after the player.</summary>
    /// <param name="music">The music.</param>
    /// <param name="enemies">The enemies of the corner.</param>
    /// <param name="isOver">Whether the player was driven off. Then nobody is after her any more.</param>
    public static void Follow(GameMusic music, EnemyGroup enemies, bool isOver)
    {
        music.SetMood(Boss, enemies.FollowingBoss is { Fighter.IsBeaten: false } && !isOver);
        music.SetMood(Fight, enemies.IsAnyoneFollowing && !isOver);
    }

    /// <summary>Plays the short tune for an end, or its sound for players without music.</summary>
    public static void PlayEnd(CornerTools tools, string tune, Sound sound)
    {
        if (!tools.Music.Play(tune))
        {
            tools.Mixer.PlayEffect(sound);
        }
    }
}

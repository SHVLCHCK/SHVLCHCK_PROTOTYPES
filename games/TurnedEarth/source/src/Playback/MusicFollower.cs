// 261230_code
// 261230_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Animating;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Music;

namespace Shvlchck.Games.TurnedEarth.Playback;

/// <summary>
/// Tells the music what happens in the battle. It follows only what the villagers know, and never changes the game. How it sounds is in
/// <c>music.json</c>.
/// </summary>
/// <remarks>
/// After a battle the song plays its short tune over the planning music, then its outro, and then nothing. It begins again from its
/// intro with the title or with another battle.
/// </remarks>
internal sealed class MusicFollower
{
    public const string FileName = "music.json";

    private const string Raiders = "raiders";

    private const string Menus = "menus";
    private const string InBattle = "battle";
    private const string BadgerBattle = "badgerBattle";

    private const string Won = "won";
    private const string Lost = "lost";
    private const string BadgerAppears = "badgerAppears";
    private const string BadgerStuck = "badgerStuck";
    private const string HoleClosed = "holeClosed";

    private BattleDesk? followed;

    /// <summary>The battle that is over, or null while none is.</summary>
    private BattleDesk? finished;

    private string place = Menus;
    private bool hasGreetedBadger;
    private int closedHoles;

    /// <summary>Reads the song. Nothing is heard before the first <see cref="Step"/>.</summary>
    /// <exception cref="ShvlchckException">Thrown when the file or the song has a mistake.</exception>
    public MusicFollower(GameData data, SoundMixer mixer, int stepsPerSecond)
    {
        GameMusicNames names = new()
        {
            Moods = [Raiders],
            Places = [Menus, InBattle, BadgerBattle],
            Tunes = [Won, Lost, BadgerAppears, BadgerStuck, HoleClosed],
        };
        Music = GameMusic.Load(data, FileName, mixer, stepsPerSecond, names);
    }

    public GameMusic Music { get; }

    /// <summary>Goes on by one step.</summary>
    /// <param name="screen">What the player sees.</param>
    /// <param name="desk">The battle after the step.</param>
    /// <param name="isPlayed">Whether the battle was played in this step.</param>
    public void Step(GameScreen screen, BattleDesk desk, bool isPlayed)
    {
        if (finished is not null && (desk != finished || screen == GameScreen.Title))
        {
            finished = null;
            followed = null;
            Music.BeginAgain();
        }

        if (finished is null)
        {
            Follow(screen, desk, isPlayed);
        }

        Music.Step(place, isGoingOn: isPlayed);
    }

    /// <summary>Has the short tune for the end of a battle played over the planning music, which then ends.</summary>
    public void EndBattle(BattleDesk desk, bool isWon)
    {
        finished = desk;
        place = InBattle;
        Music.CalmDown();
        Music.Play(isWon ? Won : Lost);
        Music.End(waitsForTune: true);
    }

    private void Follow(GameScreen screen, BattleDesk desk, bool isPlayed)
    {
        if (desk != followed)
        {
            // A battle that has just begun, or was continued, makes no noise about what is there already.
            followed = desk;
            hasGreetedBadger = false;
            closedHoles = desk.Commander.View.ClosedHoles;
            Music.CalmDown();
        }

        if (screen != GameScreen.Playing)
        {
            place = Menus;
        }
        else if (isPlayed)
        {
            place = HasBadger(desk.Commander.Battle) ? BadgerBattle : InBattle;
            Music.SetMood(Raiders, desk.IsWatching);
            PlayTunes(desk);
        }
    }

    private void PlayTunes(BattleDesk desk)
    {
        if (!hasGreetedBadger && HasBadger(desk.Commander.Battle))
        {
            hasGreetedBadger = true;
            Music.Play(BadgerAppears);
        }

        for (int index = 0; index < desk.Acts.Happened.Count; index++)
        {
            if (desk.Acts.Happened[index].Kind == ActMomentKind.GotStuck)
            {
                Music.Play(BadgerStuck);
            }
        }

        if (desk.Commander.View.ClosedHoles > closedHoles)
        {
            Music.Play(HoleClosed);
        }

        closedHoles = desk.Commander.View.ClosedHoles;
    }

    /// <summary>Whether the badger is still in the battle. Both sides always know that.</summary>
    private static bool HasBadger(Battle battle)
    {
        int badger = battle.Setup.Badger;
        return badger != Battle.Nobody && !battle.GetPiece(badger).IsOut;
    }
}

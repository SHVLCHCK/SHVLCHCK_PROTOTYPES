// 261230_code
// 261230_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Games.CallASpade.Showing;
using Shvlchck.Music;

namespace Shvlchck.Games.CallASpade.Playback;

/// <summary>
/// Tells the music what happens at the table. It follows only what the picture shows, and never changes the game. How it sounds is in
/// <c>music.json</c>.
/// </summary>
/// <remarks>
/// After a game, the tune for the end plays over the calm music of that game. After the closing scene the song plays its outro, and begins
/// again from its intro at the menu or with the next game.
/// </remarks>
internal sealed class MusicFollower
{
    public const string FileName = "music.json";

    public const string Knock = "knock";

    private const string LastCards = "lastCards";

    private const string Menus = "menus";
    private const string Villagers = "villagers";
    private const string Badger = "badger";

    private const string Won = "won";
    private const string Lost = "lost";
    private const string CaveIn = "caveIn";
    private const string Treasure = "treasure";
    private const string OtherTreasure = "otherTreasure";
    private const string LastCard = "lastCard";

    private DuelDesk? followed;
    private bool isLastCards;
    private bool isGameOver;

    /// <summary>Whether the game that has just ended is won, or null when its tune has been asked for.</summary>
    private bool? pendingResult;
    private bool isEndWanted;

    /// <summary>Reads the song. Nothing is heard before the first <see cref="Step"/>.</summary>
    /// <exception cref="ShvlchckException">Thrown when the file or the song has a mistake.</exception>
    public MusicFollower(GameData data, SoundMixer mixer, int stepsPerSecond)
    {
        GameMusicNames names = new()
        {
            Moods = [LastCards],
            Places = [Menus, Villagers, Badger],
            Tunes = [Won, Lost, Knock, CaveIn, Treasure, OtherTreasure, LastCard],
        };
        Music = GameMusic.Load(data, FileName, mixer, stepsPerSecond, names);
    }

    public GameMusic Music { get; }

    /// <summary>Has the tune for the end of a game played, once the last card has landed.</summary>
    public void EndGame(bool isWon)
    {
        isGameOver = true;
        pendingResult = isWon;
    }

    /// <summary>Has the song play its outro once the tune is over.</summary>
    public void EndSong()
    {
        isEndWanted = true;
    }

    /// <summary>Goes on by one step.</summary>
    /// <param name="isAtTable">True while a game is on the table, also when it has just ended. Otherwise a menu or a talk is seen.</param>
    /// <param name="desk">The duel after the step.</param>
    /// <param name="movement">The picture of the table after the step.</param>
    public void Step(bool isAtTable, DuelDesk desk, TableMovement movement)
    {
        if (desk != followed)
        {
            Follow(desk);
        }

        if (Music.IsEnding && !isAtTable)
        {
            Music.BeginAgain();
        }

        if (pendingResult is bool isWon && movement.IsTableSettled)
        {
            pendingResult = null;
            isLastCards = false;
            Music.Play(isWon ? Won : Lost);
        }

        if (isAtTable && !isGameOver && !isLastCards && movement.CountDeck(desk) == 0)
        {
            isLastCards = true;

            // The tune for what the last card did is worth more than the one for the empty deck.
            if (Music.Player?.NextStinger is null)
            {
                Music.Play(LastCard);
            }
        }

        Music.SetMood(LastCards, isLastCards);
        Music.Step(FindPlace(isAtTable, desk));

        if (isEndWanted && pendingResult is null && !Music.IsTunePlaying)
        {
            isEndWanted = false;
            Music.End();
        }
    }

    /// <summary>Plays the short tune for what a card did when it hit the ground.</summary>
    public void React(in PlayOutcome outcome)
    {
        bool isPlayers = outcome.Side != ComputerPlayer.ItsSide;

        foreach (HoleChange change in outcome.Holes)
        {
            if (change.Kind == HoleChangeKind.Takes)
            {
                Music.Play(isPlayers ? Treasure : OtherTreasure);
            }
            else if (change.Kind == HoleChangeKind.CavesIn)
            {
                Music.Play(isPlayers ? CaveIn : Treasure);
            }
        }
    }

    private static string FindPlace(bool isAtTable, DuelDesk desk)
    {
        if (!isAtTable)
        {
            return Menus;
        }

        // The guest who takes jars is the badger.
        return desk.Opponent.TakesJar ? Badger : Villagers;
    }

    private void Follow(DuelDesk desk)
    {
        followed = desk;
        isLastCards = false;
        isGameOver = desk.Duel.IsOver;
        pendingResult = null;
        isEndWanted = false;

        if (Music.IsEnding)
        {
            Music.BeginAgain();
        }
    }
}

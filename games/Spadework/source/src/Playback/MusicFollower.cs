// 261230_code
// 261230_documentation
using System.Numerics;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Music;

namespace Shvlchck.Games.Spadework.Playback;

/// <summary>Tells the music what happens in a level. It never changes the level.</summary>
/// <param name="music">The music.</param>
/// <param name="file">When a creature is near, and when the hero is nearly beaten.</param>
internal sealed class MusicFollower(GameMusic music, MoodsFile file)
{
    public const string FileName = "music.json";
    public const string LevelFinished = "levelFinished";
    public const string NearlyBeaten = "nearlyBeaten";
    public const string EnemyNear = "enemyNear";

    private const string Beaten = "beaten";
    private const string GoldenEgg = "goldenEgg";
    private const string Checkpoint = "checkpoint";
    private const string Hurt = "hurt";

    /// <summary>Every name that the game uses, so that a missing one is found at the start.</summary>
    public static GameMusicNames Names { get; } = new()
    {
        Moods = [LevelFinished, NearlyBeaten, EnemyNear],
        Tunes = [Beaten, LevelFinished, GoldenEgg, Checkpoint, Hurt],
    };

    public GameMusic Music => music;

    /// <summary>Goes on by one step.</summary>
    /// <param name="movingRoom">The level after its step, or null when it stood still.</param>
    /// <param name="isBehindMenu">Whether the music is quieter, because the player reads a menu.</param>
    public void Step(RoomRun? movingRoom, bool isBehindMenu)
    {
        if (movingRoom is not null)
        {
            SetMoods(movingRoom);
            PlayTunes(movingRoom.Events);
        }

        music.Step(screen: isBehindMenu ? MusicScreen.Menu : MusicScreen.Playing, isGoingOn: movingRoom is not null);
        bool isFinished = music.Mood == LevelFinished;

        if (isFinished && !music.IsEnding)
        {
            music.End();
        }
        else if (!isFinished && music.IsEnding)
        {
            music.BeginAgain();
        }
    }

    private void SetMoods(RoomRun room)
    {
        music.SetMood(LevelFinished, room.IsFinished);
        music.SetMood(NearlyBeaten, room.Health.HitsLeft <= file.NearlyBeatenHitsLeft);
        music.SetMood(EnemyNear, IsAnyCreatureNear(room, file.EnemyNear));
    }

    /// <summary>Says whether a creature is so near that the music changes.</summary>
    internal static bool IsAnyCreatureNear(RoomRun room, NearDistance near)
    {
        // A foreach over this list would make garbage.
        for (int index = 0; index < room.Creatures.All.Count; index++)
        {
            Creature creature = room.Creatures.All[index];
            Vector2 distance = Vector2.Abs(creature.Feet - room.Character.Feet);

            if (creature.IsAlive && !creature.IsGone && distance.X <= near.TilesToEachSide && distance.Y <= near.TilesUpAndDown)
            {
                return true;
            }
        }

        return false;
    }

    private void PlayTunes(RoomEvents events)
    {
        for (int index = 0; index < events.Current.Count; index++)
        {
            if (FindTune(events.Current[index].Kind) is string tune)
            {
                music.Play(tune);
            }
        }
    }

    private static string? FindTune(RoomEventKind kind)
    {
        return kind switch
        {
            RoomEventKind.GoldenEggCollected => GoldenEgg,
            RoomEventKind.CheckpointReached => Checkpoint,
            RoomEventKind.Hurt => Hurt,
            RoomEventKind.Beaten => Beaten,
            RoomEventKind.LevelFinished => LevelFinished,
            _ => null,
        };
    }
}

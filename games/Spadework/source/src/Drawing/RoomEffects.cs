// 261227_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Hero;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Shows dust, earth and sparks for what happens in a level. It never changes the game.</summary>
/// <param name="file">What they look like.</param>
/// <param name="stepsPerSecond">How many steps make one second.</param>
/// <param name="pixelsPerTile">How many pixels of the art are one tile.</param>
internal sealed class RoomEffects(EffectsFile file, int stepsPerSecond, int pixelsPerTile)
{
    /// <summary>The height of her chest above her feet, in tiles. The blade comes from there.</summary>
    private const float ChestHeight = 1f;

    private readonly BurstMaker bursts = new(file.MostAtOnce, pixelsPerTile);
    private readonly float stepSeconds = 1f / stepsPerSecond;

    /// <summary>Gets how many little squares there are now.</summary>
    public int Count => bursts.Cloud.Count;

    public void Clear()
    {
        bursts.Cloud.Clear();
    }

    /// <summary>Shows what the last step of the level needs. Call this once after every step of it.</summary>
    /// <param name="room">The level after the step.</param>
    /// <param name="hero">The hero's animation after the step, which says when a foot touches the ground.</param>
    public void Step(RoomRun room, AnimationPlayer hero)
    {
        bursts.Cloud.Step(stepSeconds);
        bool hasLanded = false;

        for (int index = 0; index < room.Events.Current.Count; index++)
        {
            RoomEvent roomEvent = room.Events.Current[index];
            hasLanded |= roomEvent.Kind == RoomEventKind.Landed;
            Show(roomEvent, room);
        }

        if (!hasLanded && IsRunningStep(room, hero))
        {
            bursts.Add(file.Step, room.Character.Feet);
        }
    }

    public void Draw(Frame frame, SpriteSheet plainSquare, float blend)
    {
        bursts.Cloud.Draw(frame, plainSquare, blend, DrawLayer.Effects);
    }

    private void Show(RoomEvent roomEvent, RoomRun room)
    {
        switch (roomEvent.Kind)
        {
            case RoomEventKind.Jumped:
                bursts.Add(file.Jump, roomEvent.Place);
                break;

            case RoomEventKind.Landed:
                bursts.Add(file.Landing, roomEvent.Place);
                break;

            case RoomEventKind.LooseEarthDug:
                bursts.Add(file.Earth, roomEvent.Place);
                break;

            case RoomEventKind.HardGroundHit:
                bursts.Add(file.Sparks, FindSideToHer(roomEvent.Place, room.Character.Feet));
                break;

            case RoomEventKind.CreatureStomped:
                bursts.Add(file.Stomp, roomEvent.Place);
                break;

            case RoomEventKind.Hurt:
                bursts.Add(file.Hurt, roomEvent.Place + new Vector2(0f, ChestHeight));
                break;

            case RoomEventKind.SeedCollected:
                bursts.Add(file.Seed, roomEvent.Place);
                break;

            case RoomEventKind.GoldenEggCollected:
                bursts.Add(file.GoldenEgg, roomEvent.Place);
                break;

            case RoomEventKind.CheckpointReached:
                bursts.Add(file.Checkpoint, roomEvent.Place);
                break;

            case RoomEventKind.LevelFinished:
                bursts.Add(file.Exit, roomEvent.Place);
                break;

            case RoomEventKind.Fell or RoomEventKind.Beaten:
                // She is at the checkpoint already, and the place of the event is where it happened.
                bursts.Add(file.Return, room.Character.Feet);
                break;
        }
    }

    private bool IsRunningStep(RoomRun room, AnimationPlayer hero)
    {
        if (!room.Character.IsOnGround || Math.Abs(room.Character.Speed.X) < file.DustFromTilesPerSecond)
        {
            return false;
        }

        for (int index = 0; index < hero.Moments.Count; index++)
        {
            if (hero.Moments[index] == HeroMoment.FootDown)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Sparks start where the blade hits the tile, and not in its middle.</summary>
    private static Vector2 FindSideToHer(Vector2 tileMiddle, Vector2 feet)
    {
        Vector2 half = new(0.5f);
        return Vector2.Clamp(feet + new Vector2(0f, ChestHeight), tileMiddle - half, tileMiddle + half);
    }
}

// 261227_code
// 261227_documentation
using Shvlchck.Animation;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Showing;

/// <summary>What moves in the room: the fire with its light, the candle, and the snow outside.</summary>
internal sealed class RoomMovement
{
    public const string Burning = "burning";
    public const string Falling = "falling";
    public const string Standing = "standing";

    private readonly LampFlicker flicker;
    private double seconds;

    /// <param name="room">The numbers of the room.</param>
    /// <param name="pictures">The pictures.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public RoomMovement(RoomFile room, MovingPictures pictures, int stepsPerSecond)
    {
        flicker = new LampFlicker(room.Light.Amount, room.Light.ChangesPerSecond);
        Fire = new AnimationPlayer(pictures.Fire, Burning, stepsPerSecond);
        Candle = new AnimationPlayer(pictures.Candle, Burning, stepsPerSecond);
        Snow = new AnimationPlayer(pictures.Snow, Falling, stepsPerSecond);
        JarsLeft = room.Jars.Count;
        FireBrightness = SteadyBrightness;
    }

    public AnimationPlayer Fire { get; }

    public AnimationPlayer Candle { get; }

    public AnimationPlayer Snow { get; }

    /// <summary>How bright the fire is now, up to 1.</summary>
    public float FireBrightness { get; private set; }

    /// <summary>How many jars are on the shelf.</summary>
    public int JarsLeft { get; set; }

    /// <summary>The fire of a calm picture is as bright as a flickering one is on average, so that the picture does not get darker.</summary>
    private float SteadyBrightness => 1f - (flicker.Amount / 2f);

    /// <summary>Plays one step.</summary>
    /// <param name="stepSeconds">The length of the step.</param>
    /// <param name="isCalm">True for players who chose calm movements. Then nothing flickers, and only the snow goes on.</param>
    public void Step(float stepSeconds, bool isCalm)
    {
        Snow.Step();

        if (isCalm)
        {
            FireBrightness = SteadyBrightness;
            return;
        }

        const int lampNumber = 1;
        seconds += stepSeconds;
        FireBrightness = flicker.GetBrightness(seconds, lampNumber);
        Fire.Step();
        Candle.Step();
    }
}

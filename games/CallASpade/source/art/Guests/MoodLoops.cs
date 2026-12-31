// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Art.Guests;

/// <summary>
/// The movement of a guest while a mood lasts. Every value changes in whole steps, so that a loop needs only a few different pictures. The
/// first frame is always the face of the mood itself, because the way into the mood ends there and the way out begins there.
/// </summary>
internal static class MoodLoops
{
    /// <summary>How many frames one second has.</summary>
    public const int FramesPerSecond = 12;

    /// <summary>One breath takes this many frames.</summary>
    private const int BreathFrames = 48;

    /// <summary>Gives how many frames a loop has.</summary>
    public static int CountFrames(Mood mood)
    {
        return mood switch
        {
            Mood.Waiting => 2 * BreathFrames,
            Mood.Pleased or Mood.Shocked or Mood.Winning => 24,
            _ => BreathFrames,
        };
    }

    /// <summary>Gives the face in one frame of a loop.</summary>
    /// <param name="mood">The mood.</param>
    /// <param name="face">The face of the guest for it.</param>
    /// <param name="frame">The frame, from 0.</param>
    public static Expression Move(Mood mood, in Expression face, int frame)
    {
        return mood switch
        {
            Mood.Waiting => LookAround(Blink(Breathe(face, frame), frame, 26, 70), frame),
            Mood.Thinking => ReadCards(Blink(Breathe(face, frame), frame, 30), frame),
            Mood.Pleased => face with { HeadY = face.HeadY + (frame / 6 % 2) },
            Mood.Shocked => Blink(face, frame, 15),
            Mood.Winning => face with { HeadY = face.HeadY - (frame / 3 % 2 * 2), Shoulders = face.Shoulders - (frame / 3 % 2), HeadTilt = Sway(frame) },
            _ => Blink(Breathe(face, frame), frame, 20),
        };
    }

    private static Expression Breathe(in Expression face, int frame)
    {
        bool isOut = frame % BreathFrames is >= 16 and < 40;
        return face with { Shoulders = face.Shoulders - (isOut ? 1f : 0f) };
    }

    private static Expression Blink(in Expression face, int frame, params ReadOnlySpan<int> starts)
    {
        foreach (int start in starts)
        {
            float open = (frame - start) switch
            {
                0 => 0.4f,
                1 or 2 => 0f,
                3 => 0.4f,
                _ => 1f,
            };

            if (open < 1f)
            {
                return face with { Lids = face.Lids * open };
            }
        }

        return face;
    }

    private static Expression LookAround(in Expression face, int frame)
    {
        float look = frame switch
        {
            >= 40 and < 52 => -1f,
            >= 78 and < 88 => 1f,
            _ => 0f,
        };
        return face with { LookX = look };
    }

    /// <summary>The eyes go along the cards. They always go in the same way, so they tell nothing about the cards.</summary>
    private static Expression ReadCards(in Expression face, int frame)
    {
        float look = frame switch
        {
            < 2 => face.LookX,
            < 6 => -1f,
            < 9 => 0f,
            < 20 => 1f,
            < 26 => 0f,
            < 38 => -1f,
            _ => 0f,
        };
        return face with { LookX = look };
    }

    private static float Sway(int frame)
    {
        return (frame / 3) switch
        {
            1 or 3 => 2f,
            2 => 4f,
            5 or 7 => -2f,
            6 => -4f,
            _ => 0f,
        };
    }
}

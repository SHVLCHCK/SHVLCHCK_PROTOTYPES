// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Art.Guests;

/// <summary>What a guest can show.</summary>
internal enum Mood
{
    Waiting,
    Thinking,
    Pleased,
    Shocked,
    Winning,
    Losing,
}

/// <summary>The usual face for each mood.</summary>
internal static class Moods
{
    public static Expression GetUsual(Mood mood)
    {
        return mood switch
        {
            Mood.Thinking => new Expression
            {
                Lids = 0.8f, LookY = -1f, BrowLift = -0.5f, BrowTilt = -1f, MouthCurve = -0.15f, MouthWidth = 0.6f, HeadTilt = 5f, HeadY = -1f,
            },
            Mood.Pleased => new Expression
            {
                Lids = 0f, EyeSmile = 1f, BrowLift = 1.5f, MouthCurve = 1f, MouthOpen = 0.35f, Blush = 1f, HeadY = 1f, HeadTilt = -3f, Shoulders = 1f,
            },
            Mood.Shocked => new Expression
            {
                Lids = 1.4f, BrowLift = 4f, BrowTilt = 1f, MouthCurve = -0.4f, MouthOpen = 0.9f, MouthWidth = 0.6f, HeadY = 3f, Shoulders = 3f,
            },
            Mood.Winning => new Expression
            {
                Lids = 0f, EyeSmile = 1f, BrowLift = 3f, MouthCurve = 1f, MouthOpen = 0.8f, MouthWidth = 1.2f, Blush = 1f, HeadY = 2f, Shoulders = 2f,
            },
            Mood.Losing => new Expression
            {
                Lids = 0.5f, LookY = -1f, BrowLift = 0.5f, BrowTilt = 2f, MouthCurve = -1f, MouthWidth = 0.8f, HeadY = -4f, HeadTilt = -4f, Shoulders = -2f,
            },
            _ => new Expression(),
        };
    }
}

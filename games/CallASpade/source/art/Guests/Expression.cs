// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Art.Guests;

/// <summary>A face and how the head and body are held. Everything is a number, so that one face can change softly into another.</summary>
internal readonly record struct Expression()
{
    /// <summary>How far the eyes are open: 0 is closed, 1 is as usual, and more is wide open.</summary>
    public float Lids { get; init; } = 1f;

    /// <summary>Closed eyes that smile bend up instead of down. 1 is a smile.</summary>
    public float EyeSmile { get; init; }

    /// <summary>Where the eyes look, from -1 to 1. Above 0 is right and up.</summary>
    public float LookX { get; init; }

    public float LookY { get; init; }

    /// <summary>How many pixels the brows are higher than usual.</summary>
    public float BrowLift { get; init; }

    /// <summary>How the brows lean: above 0 their inner ends go up, as when somebody worries, and below 0 down, as when somebody is angry.</summary>
    public float BrowTilt { get; init; }

    /// <summary>1 is a smile and -1 the opposite.</summary>
    public float MouthCurve { get; init; } = 0.35f;

    /// <summary>How far the mouth is open, from 0 to 1.</summary>
    public float MouthOpen { get; init; }

    /// <summary>How wide the mouth is, where 1 is usual.</summary>
    public float MouthWidth { get; init; } = 1f;

    /// <summary>How red the cheeks are, from 0 to 1.</summary>
    public float Blush { get; init; }

    /// <summary>How far the head is from its usual place, in pixels.</summary>
    public float HeadX { get; init; }

    public float HeadY { get; init; }

    /// <summary>How far the head leans to the left, in degrees.</summary>
    public float HeadTilt { get; init; }

    /// <summary>How far the shoulders are up, in pixels.</summary>
    public float Shoulders { get; init; }

    /// <summary>Goes from one expression to another.</summary>
    public static Expression Blend(in Expression from, in Expression to, float share)
    {
        return new Expression
        {
            Lids = float.Lerp(from.Lids, to.Lids, share),
            EyeSmile = float.Lerp(from.EyeSmile, to.EyeSmile, share),
            LookX = float.Lerp(from.LookX, to.LookX, share),
            LookY = float.Lerp(from.LookY, to.LookY, share),
            BrowLift = float.Lerp(from.BrowLift, to.BrowLift, share),
            BrowTilt = float.Lerp(from.BrowTilt, to.BrowTilt, share),
            MouthCurve = float.Lerp(from.MouthCurve, to.MouthCurve, share),
            MouthOpen = float.Lerp(from.MouthOpen, to.MouthOpen, share),
            MouthWidth = float.Lerp(from.MouthWidth, to.MouthWidth, share),
            Blush = float.Lerp(from.Blush, to.Blush, share),
            HeadX = float.Lerp(from.HeadX, to.HeadX, share),
            HeadY = float.Lerp(from.HeadY, to.HeadY, share),
            HeadTilt = float.Lerp(from.HeadTilt, to.HeadTilt, share),
            Shoulders = float.Lerp(from.Shoulders, to.Shoulders, share),
        };
    }
}

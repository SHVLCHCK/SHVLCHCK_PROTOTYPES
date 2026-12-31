// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Showing;

/// <summary>How fast things move in this step, and how much of it is only for the show.</summary>
/// <param name="TimeShare">Which part of the usual time a movement takes. With 0 everything is at its goal at once.</param>
/// <param name="IsLively">True when things may hop, tilt and fly apart. It is false for players who chose calm movements.</param>
internal readonly record struct Pace(float TimeShare, bool IsLively)
{
    /// <summary>Gives how long something takes now.</summary>
    public float Time(float seconds)
    {
        return seconds * TimeShare;
    }

    /// <summary>Gives how strong something is that is only for the show.</summary>
    public float Strength(float strength)
    {
        return IsLively ? strength : 0f;
    }
}

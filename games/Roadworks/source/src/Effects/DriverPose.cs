// 261227_code
// 261227_documentation
namespace Shvlchck.Games.Roadworks.Effects;

/// <summary>How a driver sits at one moment.</summary>
/// <param name="Lean">How far the driver leans to the left, in radians. Below 0, it is to the right.</param>
/// <param name="Steering">Where the steering wheel is, from -1 on the left to 1 on the right.</param>
/// <param name="TailAside">How far the ponytail points to the left, in radians.</param>
/// <param name="TailUp">How far it points up, in radians. Below 0, it hangs down.</param>
internal readonly record struct DriverPose(float Lean, float Steering, float TailAside, float TailUp)
{
    /// <summary>A pose between two others.</summary>
    public static DriverPose Blend(DriverPose from, DriverPose to, float share)
    {
        return new DriverPose(
            float.Lerp(from.Lean, to.Lean, share),
            float.Lerp(from.Steering, to.Steering, share),
            float.Lerp(from.TailAside, to.TailAside, share),
            float.Lerp(from.TailUp, to.TailUp, share));
    }
}

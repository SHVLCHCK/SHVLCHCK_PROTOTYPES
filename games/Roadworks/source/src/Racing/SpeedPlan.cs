// 261227_code
// 261227_documentation
using Shvlchck.Games.Roadworks.Tracks;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Racing;

/// <summary>How fast a driver wants to be at each place of a track, so that the car gets through every corner that comes.</summary>
internal sealed class SpeedPlan
{
    private readonly RoadLine line;
    private readonly float[] speeds;

    /// <param name="track">The track.</param>
    /// <param name="driver">How good the driver is.</param>
    public SpeedPlan(Track track, DriverSettings driver)
    {
        line = track.Line;
        speeds = new float[line.Places.Count];

        for (int index = 0; index < speeds.Length; index++)
        {
            speeds[index] = MathF.Min(GetCornerSpeed(track, index, driver.Cornering), driver.TopSpeed);
        }

        BrakeBeforeCorners(track, driver.Braking);
    }

    /// <summary>Gives the planned speed at a distance along the road, in meters per second.</summary>
    public float GetSpeedAt(float distance)
    {
        float place = line.Wrap(distance) / line.PieceLength;
        int before = Math.Min((int)place, speeds.Length - 1);
        float share = place - before;
        return (speeds[before] * (1f - share)) + (speeds[(before + 1) % speeds.Length] * share);
    }

    /// <summary>The push to the side is the speed times itself, times how much the road bends.</summary>
    private float GetCornerSpeed(Track track, int index, float cornering)
    {
        RoadPlace before = line.Places[(index + speeds.Length - 1) % speeds.Length];
        RoadPlace after = line.Places[(index + 1) % speeds.Length];

        // For such a small turn, this is as good as the angle between the two directions.
        float turn = MathF.Abs((before.Forward.X * after.Forward.Z) - (before.Forward.Z * after.Forward.X));
        float bend = MathF.Max(turn / (2f * line.PieceLength), 0.0001f);
        return MathF.Sqrt(cornering * track.GetFrictionAt(line.Places[index].Distance) / bend);
    }

    /// <summary>
    /// Goes backward along the road and lowers each speed from which the car could not slow down in time. The second round is for the
    /// corners just after the first place.
    /// </summary>
    private void BrakeBeforeCorners(Track track, float braking)
    {
        for (int count = (2 * speeds.Length) - 1; count >= 0; count--)
        {
            int index = count % speeds.Length;
            float next = speeds[(index + 1) % speeds.Length];
            float slowing = braking * track.GetFrictionAt(line.Places[index].Distance);
            speeds[index] = MathF.Min(speeds[index], MathF.Sqrt((next * next) + (2f * slowing * line.PieceLength)));
        }
    }
}

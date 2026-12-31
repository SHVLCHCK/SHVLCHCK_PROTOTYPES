// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>
/// Turns round shapes around an upright line, so that a head can look to the side. Besides X and Y, every place has a Z, which goes toward
/// the viewer. What is in front moves to the side, and what is at the side moves to the front or out of sight.
/// </summary>
/// <param name="degrees">How far to turn. Above 0 is to the right of the picture.</param>
internal readonly struct Turn(float degrees)
{
    private readonly float sine = MathF.Sin(float.DegreesToRadians(degrees));
    private readonly float cosine = MathF.Cos(float.DegreesToRadians(degrees));

    /// <summary>How far it is turned, in degrees.</summary>
    public float Degrees => degrees;

    /// <summary>Finds where a place is seen.</summary>
    public Vector2 Place(float x, float y, float z)
    {
        return new Vector2((x * cosine) + (z * sine), y);
    }

    /// <summary>Finds how far a place is in front of the middle, toward the viewer.</summary>
    public float FindDepth(float x, float z)
    {
        return (z * cosine) - (x * sine);
    }

    /// <summary>Says how much of its width a small flat thing keeps that faces the viewer less, such as the eye on the far side.</summary>
    /// <param name="x">Where it is on the head.</param>
    /// <param name="z">Where it is on the head.</param>
    public float FindWidth(float x, float z)
    {
        return MathF.Max(0f, MathF.Cos(MathF.Atan2(x, z) + float.DegreesToRadians(degrees)));
    }

    /// <summary>A ball that can be pressed flat. This is exactly how it looks from the front after the turn.</summary>
    public SoftShape Ball(float x, float y, float z, float radiusX, float radiusY, float radiusZ, float lean = 0f)
    {
        Vector2 middle = Place(x, y, z);
        float width = MathF.Sqrt((radiusX * cosine * radiusX * cosine) + (radiusZ * sine * radiusZ * sine));
        return SoftShapes.Ball(middle.X, middle.Y, width, radiusY, lean);
    }

    /// <summary>A stick with round ends.</summary>
    public SoftShape Stick(Vector3 from, Vector3 to, float fromRadius, float toRadius)
    {
        Vector2 start = Place(from.X, from.Y, from.Z);
        Vector2 end = Place(to.X, to.Y, to.Z);
        return SoftShapes.Stick(start.X, start.Y, end.X, end.Y, fromRadius, toRadius);
    }

    /// <summary>
    /// Only a piece of the front of a ball, such as the hair on a head. The piece is chosen by places on the head itself, before the turn, so
    /// it stays where it belongs when the head turns.
    /// </summary>
    /// <param name="middle">The middle of the ball.</param>
    /// <param name="radius">Half of its width, its height and its depth.</param>
    /// <param name="isPart">Says whether a place on the ball belongs to the piece.</param>
    public SoftShape Cover(Vector3 middle, Vector3 radius, Func<Vector3, bool> isPart)
    {
        SoftShape ball = Ball(middle.X, middle.Y, middle.Z, radius.X, radius.Y, radius.Z);
        Turn turn = this;
        return place =>
        {
            SurfacePoint point = ball(place);
            return point.Distance < 0f && !isPart(turn.FindPlaceOnBall(place, middle, radius)) ? point with { Distance = 1f } : point;
        };
    }

    /// <summary>Finds the place on the front of a ball that is seen somewhere, before the turn.</summary>
    private Vector3 FindPlaceOnBall(Vector2 seen, Vector3 middle, Vector3 radius)
    {
        // Along the line of sight, the place before the turn is start + depth * way. It is on the ball where its share of the radius is 1.
        float right = seen.X - Place(middle.X, middle.Y, middle.Z).X;
        Vector3 start = new Vector3(right * cosine, seen.Y - middle.Y, right * sine) / radius;
        Vector3 way = new Vector3(-sine, 0f, cosine) / radius;
        float square = way.LengthSquared();
        float half = Vector3.Dot(start, way) / square;
        float depth = MathF.Sqrt(MathF.Max(0f, (half * half) - ((start.LengthSquared() - 1f) / square))) - half;
        return ((start + (way * depth)) * radius) + middle;
    }
}

// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>Where the wheels of a buggy are, compared with the middle of its weight.</summary>
/// <param name="ToSide">How far they are to each side.</param>
/// <param name="ToFront">How far the front axle is to the front.</param>
/// <param name="ToBack">How far the rear axle is to the back.</param>
/// <param name="Up">How high they are when the car stands still.</param>
/// <param name="Radius">Their radius.</param>
internal readonly record struct WheelPlaces(float ToSide, float ToFront, float ToBack, float Up, float Radius);

/// <summary>Builds an open buggy with one seat in the middle, without its wheels, its steering wheel and its driver.</summary>
/// <remarks>It has two parts, because only the painted one changes its color from car to car.</remarks>
internal static class BuggyShape
{
    /// <summary>The paint is white here. The game multiplies it by the color of the car.</summary>
    private static readonly Color Paint = Color.White;

    /// <summary>Where the driver sits: the lower end of the back.</summary>
    public static Vector3 GetHip(BuggySizes sizes)
    {
        return new Vector3(0f, sizes.Floor + 0.2f, sizes.CockpitBack - 0.32f);
    }

    /// <summary>The middle of the steering wheel.</summary>
    public static Vector3 GetSteeringWheelPlace(BuggySizes sizes)
    {
        return GetHip(sizes) + new Vector3(0f, 0.29f, -0.46f);
    }

    /// <summary>Where the shovel is strapped to the two bars behind the driver, across both of them.</summary>
    public static Matrix4x4 GetShovelPlace(BuggySizes sizes)
    {
        const float Across = 0.95f;
        Vector3 top = new(0f, sizes.CageTop, sizes.CockpitBack);
        Vector3 bottom = new(0f, sizes.Tail[^1].Top, sizes.Tail[^1].Back - 0.12f);
        Vector3 alongBars = bottom - top;
        float leaning = MathF.Atan2(alongBars.Z, -alongBars.Y);
        Vector3 behindBars = new Vector3(0f, alongBars.Z, -alongBars.Y) / alongBars.Length() * (sizes.BarThickness + 0.03f);
        return Matrix4x4.CreateRotationZ(-Across)
            * Matrix4x4.CreateRotationX(-leaning)
            * Matrix4x4.CreateTranslation(Vector3.Lerp(top, bottom, 0.42f) + behindBars);
    }

    /// <summary>Everything that has the color of the car.</summary>
    public static ShapeBuilder CreatePaintedPart(BuggySizes sizes, WheelPlaces wheels)
    {
        ShapeBuilder shape = new();
        AddHull(shape, sizes.Nose);
        AddHull(shape, sizes.Tail);

        foreach (float side in new[] { -1f, 1f })
        {
            AddSide(shape, sizes, side);
            AddFender(shape, sizes, wheels, side, -wheels.ToFront, fromDegrees: -58f, toDegrees: 62f);
            AddFender(shape, sizes, wheels, side, wheels.ToBack, fromDegrees: -66f, toDegrees: 66f);
        }

        return shape;
    }

    /// <summary>Everything that has the same color on every car.</summary>
    public static ShapeBuilder CreateOtherPart(BuggySizes sizes, BuggyColors colors, WheelPlaces wheels)
    {
        ShapeBuilder shape = new();
        AddFloorAndSeat(shape, sizes, colors);
        AddCage(shape, sizes, colors);
        AddEngine(shape, sizes, colors);
        AddFront(shape, sizes, colors);
        AddAxles(shape, sizes, colors, wheels);
        return shape;
    }

    /// <summary>The steering wheel. Its middle is at 0,0,0, and the driver looks at it along -Z.</summary>
    public static ShapeBuilder CreateSteeringWheel(BuggySizes sizes, BuggyColors colors)
    {
        const int Sides = 12;
        ShapeBuilder shape = new();

        for (int side = 0; side < Sides; side++)
        {
            shape.AddBar(GetPlace(side), GetPlace(side + 1), 0.018f, colors.SteeringWheel);
        }

        foreach (int side in new[] { 0, 6, 9 })
        {
            shape.AddBar(Vector3.Zero, GetPlace(side), 0.014f, colors.Metal, sides: 4);
        }

        shape.AddBar(new Vector3(0f, 0f, -0.2f), new Vector3(0f, 0f, 0.02f), 0.03f, colors.Inside);
        return shape;

        Vector3 GetPlace(int side)
        {
            (float sine, float cosine) = MathF.SinCos(side % Sides * MathF.Tau / Sides);
            return new Vector3(cosine, sine, 0f) * sizes.SteeringWheelRadius;
        }
    }

    /// <summary>The corners of a slice. Its upper corners are cut off, so that light and shadow show its shape.</summary>
    private static Vector3[] GetCorners(HullSlice slice)
    {
        float half = slice.Width / 2f;
        float shoulder = float.Lerp(slice.Bottom, slice.Top, 0.55f);
        return
        [
            new Vector3(-half * 0.85f, slice.Bottom, slice.Back),
            new Vector3(-half, shoulder, slice.Back),
            new Vector3(-half * 0.72f, slice.Top, slice.Back),
            new Vector3(half * 0.72f, slice.Top, slice.Back),
            new Vector3(half, shoulder, slice.Back),
            new Vector3(half * 0.85f, slice.Bottom, slice.Back),
        ];
    }

    private static void AddHull(ShapeBuilder shape, IReadOnlyList<HullSlice> slices)
    {
        for (int index = 0; index < slices.Count - 1; index++)
        {
            // The outline runs counterclockwise when seen from the front, so the tube goes from the back to the front.
            shape.AddTube(GetCorners(slices[index + 1]), GetCorners(slices[index]), Paint, hasEnds: true);
        }
    }

    private static void AddSide(ShapeBuilder shape, BuggySizes sizes, float side)
    {
        float length = sizes.CockpitBack - sizes.CockpitFront;
        float middle = (sizes.CockpitBack + sizes.CockpitFront) / 2f;
        Vector3 bottom = new(side * ((sizes.CockpitWidth / 2f) + 0.03f), sizes.Floor, middle);
        shape.AddTaperedBox(bottom, new Vector3(0.09f, sizes.Sides - sizes.Floor, length), new Vector2(0.05f, length * 0.96f), Paint);

        // A round step below the side, as wide as the bars that the car touches with.
        Vector3 front = new(side * ((sizes.CockpitWidth / 2f) + 0.17f), sizes.Floor + 0.08f, sizes.CockpitFront - 0.02f);
        shape.AddBar(front, front with { Z = sizes.CockpitBack - 0.06f }, 0.06f, Paint, sides: 8);
    }

    /// <summary>Adds a bent plate over a wheel.</summary>
    private static void AddFender(
        ShapeBuilder shape, BuggySizes sizes, WheelPlaces wheels, float side, float back, float fromDegrees, float toDegrees)
    {
        const int Pieces = 6;
        const float Thickness = 0.035f;
        float radius = wheels.Radius + sizes.FenderGap;
        Vector3 toSide = new(sizes.FenderWidth / 2f, 0f, 0f);

        for (int piece = 0; piece < Pieces; piece++)
        {
            Vector3 start = GetWay(piece);
            Vector3 end = GetWay(piece + 1);
            Vector3 middle = new(side * wheels.ToSide, wheels.Up, back);
            shape.AddTube(
                GetSlice(middle, end, toSide, radius, Thickness), GetSlice(middle, start, toSide, radius, Thickness), Paint, hasEnds: true);
        }

        Vector3 GetWay(int piece)
        {
            float degrees = float.Lerp(fromDegrees, toDegrees, (float)piece / Pieces);
            (float sine, float cosine) = MathF.SinCos(float.DegreesToRadians(degrees));
            return new Vector3(0f, cosine, sine);
        }
    }

    private static Vector3[] GetSlice(Vector3 middle, Vector3 way, Vector3 toSide, float radius, float thickness)
    {
        Vector3 inner = middle + (way * radius);
        Vector3 outer = middle + (way * (radius + thickness));
        return [inner - toSide, outer - (toSide * 0.9f), outer + (toSide * 0.9f), inner + toSide];
    }

    private static void AddFloorAndSeat(ShapeBuilder shape, BuggySizes sizes, BuggyColors colors)
    {
        float length = sizes.CockpitBack - sizes.CockpitFront;
        float middle = (sizes.CockpitBack + sizes.CockpitFront) / 2f;
        shape.AddBox(
            new Vector3(0f, sizes.Floor + 0.02f, middle), new Vector3(sizes.CockpitWidth, 0.06f, length + 0.1f), colors.Inside);

        // The dashboard closes the nose.
        shape.AddTaperedBox(
            new Vector3(0f, sizes.Floor + 0.2f, sizes.CockpitFront - 0.02f),
            new Vector3(sizes.CockpitWidth * 0.94f, sizes.Sides - sizes.Floor - 0.08f, 0.12f),
            new Vector2(sizes.CockpitWidth * 0.72f, 0.06f),
            colors.Inside);

        Vector3 hip = GetHip(sizes);
        shape.AddTaperedBox(hip + new Vector3(0f, -0.15f, -0.12f), new Vector3(0.5f, 0.14f, 0.5f), new Vector2(0.46f, 0.46f), colors.Seat);
        shape.AddTaperedBox(
            hip + new Vector3(0f, -0.14f, 0.18f), new Vector3(0.48f, 0.5f, 0.12f), new Vector2(0.4f, 0.09f), colors.Seat, topBack: 0.1f);
    }

    /// <summary>The bars around the driver, open to every side.</summary>
    private static void AddCage(ShapeBuilder shape, BuggySizes sizes, BuggyColors colors)
    {
        float thickness = sizes.BarThickness;
        float lowWidth = sizes.CockpitWidth / 2f;
        float topWidth = sizes.CageWidth / 2f;
        float frontOfTop = sizes.CockpitFront + 0.42f;
        float backOfTop = sizes.CockpitBack - 0.02f;
        (Vector3 frontTop, Vector3 backTop) = (new(0f, sizes.CageTop - 0.05f, frontOfTop), new(0f, sizes.CageTop, backOfTop));

        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 toTop = new(side * topWidth, 0f, 0f);
            Vector3 frontFoot = new(side * lowWidth, sizes.Sides - 0.02f, sizes.CockpitFront);
            Vector3 backFoot = new(side * lowWidth, sizes.Floor + 0.05f, sizes.CockpitBack + 0.04f);
            Vector3 tailFoot = new(side * lowWidth * 0.8f, sizes.Tail[^1].Top, sizes.Tail[^1].Back - 0.12f);
            AddBar(frontFoot, frontTop + toTop);
            AddBar(frontTop + toTop, backTop + toTop);
            AddBar(backTop + toTop, backFoot);
            AddBar(backTop + toTop, tailFoot);

            foreach (Vector3 corner in new[] { frontTop + toTop, backTop + toTop })
            {
                shape.AddBall(corner, new Vector3(thickness * 1.05f), colors.Bars, colors.Bars, sides: 6);
            }
        }

        AddBar(frontTop - new Vector3(topWidth, 0f, 0f), frontTop + new Vector3(topWidth, 0f, 0f));
        AddBar(backTop - new Vector3(topWidth, 0f, 0f), backTop + new Vector3(topWidth, 0f, 0f));

        for (int lamp = 0; lamp < 4; lamp++)
        {
            Vector3 place = frontTop + new Vector3((lamp - 1.5f) * topWidth * 0.52f, 0.085f, -0.01f);
            shape.AddCone(place + new Vector3(0f, 0f, 0.05f), place, 0.035f, 0.06f, colors.Inside);
            shape.AddCone(place, place - new Vector3(0f, 0f, 0.015f), 0.06f, 0.052f, colors.Headlights);
        }

        void AddBar(Vector3 from, Vector3 to)
        {
            shape.AddBar(from, to, thickness, colors.Bars, sides: 8);
        }
    }

    private static void AddEngine(ShapeBuilder shape, BuggySizes sizes, BuggyColors colors)
    {
        float top = sizes.Tail[0].Top;
        float middle = (sizes.Tail[0].Back + sizes.Tail[^1].Back) / 2f;
        shape.AddTaperedBox(new Vector3(0f, top - 0.04f, middle), new Vector3(0.34f, 0.2f, 0.4f), new Vector2(0.24f, 0.34f), colors.Engine);
        shape.AddBar(new Vector3(0f, top + 0.15f, middle), new Vector3(0f, top + 0.23f, middle), 0.1f, colors.Metal, sides: 10);

        foreach (float side in new[] { -1f, 1f })
        {
            for (int cylinder = 0; cylinder < 2; cylinder++)
            {
                float back = middle - 0.09f + (cylinder * 0.18f);
                shape.AddBar(
                    new Vector3(side * 0.1f, top + 0.04f, back), new Vector3(side * 0.29f, top + 0.12f, back), 0.065f, colors.Metal, sides: 8);
            }

            float end = sizes.Tail[^1].Back;
            Vector3 low = new(side * 0.27f, top + 0.02f, middle + 0.14f);
            Vector3 bend = new(side * 0.3f, top - 0.02f, end - 0.08f);
            shape.AddBar(low, bend, 0.035f, colors.Metal, sides: 8);
            shape.AddCone(bend, bend + new Vector3(0f, 0.12f, 0.12f), 0.04f, 0.05f, colors.Metal);
            shape.AddBox(new Vector3(side * 0.34f, sizes.Tail[^1].Top - 0.08f, end + 0.02f), new Vector3(0.14f, 0.08f, 0.04f), colors.TailLights);
        }

        shape.AddBar(
            new Vector3(-0.46f, sizes.Tail[^1].Bottom + 0.05f, sizes.Tail[^1].Back + 0.03f),
            new Vector3(0.46f, sizes.Tail[^1].Bottom + 0.05f, sizes.Tail[^1].Back + 0.03f),
            sizes.BarThickness,
            colors.Bars,
            sides: 8);
    }

    private static void AddFront(ShapeBuilder shape, BuggySizes sizes, BuggyColors colors)
    {
        HullSlice tip = sizes.Nose[0];
        float half = (tip.Width / 2f) + 0.1f;

        foreach (float height in new[] { tip.Bottom + 0.02f, tip.Top - 0.02f })
        {
            shape.AddBar(
                new Vector3(-half, height, tip.Back - 0.03f), new Vector3(half, height, tip.Back - 0.03f), sizes.BarThickness, colors.Bars, sides: 8);
        }

        // The stripe follows the top of the nose.
        for (int index = 0; index < sizes.Nose.Count - 1; index++)
        {
            (HullSlice front, HullSlice back) = (sizes.Nose[index], sizes.Nose[index + 1]);
            shape.AddQuad(GetStripe(back, -1f), GetStripe(back, 1f), GetStripe(front, 1f), GetStripe(front, -1f), colors.Stripe);
        }

        HullSlice lamps = sizes.Nose[Math.Min(1, sizes.Nose.Count - 1)];

        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 place = new(side * lamps.Width * 0.44f, lamps.Top + 0.02f, lamps.Back - 0.02f);
            shape.AddCone(place + new Vector3(0f, 0f, 0.13f), place, 0.05f, 0.1f, colors.Metal, sides: 10);
            shape.AddCone(place, place - new Vector3(0f, 0f, 0.025f), 0.1f, 0.075f, colors.Headlights, sides: 10);
        }

        Vector3 GetStripe(HullSlice slice, float side)
        {
            return new Vector3(side * slice.Width * 0.11f, slice.Top + 0.006f, slice.Back);
        }
    }

    /// <summary>The arms that hold the wheels, and a spring above each of them.</summary>
    private static void AddAxles(ShapeBuilder shape, BuggySizes sizes, BuggyColors colors, WheelPlaces wheels)
    {
        foreach (float back in new[] { -wheels.ToFront, wheels.ToBack })
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 wheel = new(side * (wheels.ToSide - 0.1f), wheels.Up, back);
                Vector3 body = new(side * 0.25f, sizes.Floor + 0.06f, back);
                shape.AddBar(body - new Vector3(0f, 0f, 0.16f), wheel, 0.025f, colors.Bars);
                shape.AddBar(body + new Vector3(0f, 0f, 0.16f), wheel, 0.025f, colors.Bars);
                shape.AddBar(wheel, new Vector3(side * 0.36f, wheels.Up + 0.42f, back), 0.04f, colors.Metal, sides: 8);
            }
        }
    }
}

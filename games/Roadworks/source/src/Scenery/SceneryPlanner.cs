// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Art;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Scenery;

/// <summary>Finds a place for everything that a track's file asks for.</summary>
/// <remarks>
/// It leaves out whatever would stand on the road, in a building or in something else, or would hide the road ahead. Its random
/// numbers are its own, so a track always looks the same, and the race does not change.
/// </remarks>
internal sealed class SceneryPlanner
{
    /// <summary>Lower things than this never hide the road.</summary>
    private const float HidingHeight = 1.1f;

    /// <summary>Narrower things than this may touch each other, such as blades of grass.</summary>
    private const float LeastOwnWidth = 1f;

    /// <summary>How close two things may be, as a share of their two radii together. The crowns of trees may touch.</summary>
    private const float ClosenessShare = 0.72f;

    private readonly Land land;
    private readonly SceneryPlan plan;
    private readonly RoadPlan road;
    private readonly SceneryFile file;
    private readonly GroundFinder ground;
    private readonly Backdrop backdrop;
    private readonly SightLines sight;
    private readonly RandomNumbers random;
    private readonly List<PlacedThing> placed = [];

    /// <summary>The things that need a place of their own, with their radii.</summary>
    private readonly List<(Vector2 Place, float Radius)> taken = [];

    private SceneryPlanner(Land land, RoadPlan road, SceneryPlan plan, SceneryFile file, GroundFinder ground, Backdrop backdrop)
    {
        this.land = land;
        this.road = road;
        this.plan = plan;
        this.file = file;
        this.ground = ground;
        this.backdrop = backdrop;
        sight = new SightLines(land.Line);
        random = new RandomNumbers(plan.Seed);
    }

    /// <summary>Places everything. The single things come first, so that no row and no group takes their place.</summary>
    /// <exception cref="ShvlchckException">Thrown when a single thing cannot stand where the file wants it.</exception>
    public static IReadOnlyList<PlacedThing> Place(
        TrackEntry track, Land land, SceneryFile file, GroundFinder ground, Backdrop backdrop)
    {
        SceneryPlanner planner = new(land, track.File.Road, track.File.Scenery, file, ground, backdrop);
        planner.PlaceSingleThings(track.FileName);
        planner.PlaceCornerSigns();
        planner.PlaceRows();
        planner.PlaceGroups();
        return planner.placed;
    }

    private void PlaceSingleThings(string fileName)
    {
        foreach (SingleThing thing in plan.Things ?? [])
        {
            Vector2 place = new(thing.X, thing.Z);
            float around = float.DegreesToRadians(thing.DegreesAround ?? 0f);

            if (!TryPlace(thing.Kind, place, around, thing.Size ?? 1f, isMirrored: false, mayStandInside: true))
            {
                throw DataMistake.In(fileName, FormattableString.Invariant(
                    $"The '{thing.Kind}' at x {thing.X} and z {thing.Z} is too close to the road, hides it, or stands in something else. Move it."));
            }
        }
    }

    /// <summary>Puts signs on the outer side of each sharp corner. They face the drivers who come to it.</summary>
    private void PlaceCornerSigns()
    {
        if (plan.CornerSigns is not CornerSigns signs)
        {
            return;
        }

        const float Approach = 45f;

        for (int index = 0; index < road.Points.Count; index++)
        {
            if (road.Points[index].Radius is not float radius || radius > signs.MostRadius)
            {
                continue;
            }

            float middle = land.Line.PointDistances[index];
            RoadPlace before = land.Line.GetPlace(middle - Approach);
            bool isToRight = Vector3.Dot(before.ToRight, land.Line.GetPlace(middle + Approach).Middle - before.Middle) > 0f;

            for (int number = 0; number < signs.Count; number++)
            {
                RoadPlace place = land.Line.GetPlace(middle + ((number - ((signs.Count - 1) / 2f)) * signs.Gap));
                Vector3 position = GetPlaceBeside(place, isToRight ? -1f : 1f, signs.Distance);
                Vector3 view = position - land.Line.GetPlace(place.Distance - Approach).Middle;
                TryPlace(signs.Kind, ToFlat(position), GetAround(view), size: 1f, isMirrored: !isToRight);
            }
        }
    }

    private void PlaceRows()
    {
        foreach (ThingRow row in plan.Rows ?? [])
        {
            float from = row.From is null ? 0f : land.GetDistanceOf(row.From);
            float length = row.To is null ? land.Line.Length : land.Line.GetWayAhead(from, land.GetDistanceOf(row.To));
            int count = (int)(length / row.Gap);

            for (int number = 0; number < count; number++)
            {
                RoadPlace place = land.Line.GetPlace(from + ((number + 0.5f) * row.Gap));
                string kind = row.Kinds[number % row.Kinds.Count];

                if (row.Side != RoadSide.Right)
                {
                    PlaceBeside(kind, place, side: -1f, row.Distance);
                }

                if (row.Side != RoadSide.Left)
                {
                    PlaceBeside(kind, place, side: 1f, row.Distance);
                }
            }
        }
    }

    private void PlaceBeside(string kind, RoadPlace place, float side, float distance)
    {
        TryPlace(kind, ToFlat(GetPlaceBeside(place, side, distance)), GetAround(place.Forward), GetRandomSize(kind), isMirrored: false);
    }

    private void PlaceGroups()
    {
        foreach (ThingGroup group in plan.Groups ?? [])
        {
            int together = group.Together ?? 1;
            Vector2 middle = Vector2.Zero;

            for (int number = 0; number < group.Count; number++)
            {
                if (number % together == 0)
                {
                    middle = group.IsOutside == true ? GetRandomPlaceOutside(group) : GetRandomPlaceInside(group);
                }

                string kind = random.Pick(group.Kinds);
                Vector2 place = middle + (together == 1 ? Vector2.Zero : GetRandomStep(group.Spread ?? 0f));
                float around = random.NextFloat(0f, MathF.Tau);
                float size = GetRandomSize(kind);

                if (group.IsOutside == true)
                {
                    PlaceOutside(kind, place, around, size);
                }
                else if (GetDistanceToEdge(place) >= group.From)
                {
                    TryPlace(kind, place, around, size, isMirrored: false);
                }
            }
        }
    }

    private Vector2 GetRandomPlaceInside(ThingGroup group)
    {
        RoadPlace place = land.Line.GetPlace(random.NextFloat(0f, land.Line.Length));
        return ToFlat(GetPlaceBeside(place, random.NextBool() ? 1f : -1f, random.NextFloat(group.From, group.To)));
    }

    /// <summary>A place on the way from the middle of the land over a random corner of the fence.</summary>
    private Vector2 GetRandomPlaceOutside(ThingGroup group)
    {
        Vector2 fence = ToFlat(random.Pick(land.Outline));
        return fence + (Vector2.Normalize(fence - backdrop.Middle) * random.NextFloat(group.From, group.To));
    }

    /// <summary>Few steps are long, so that a group is closer together in its middle.</summary>
    private Vector2 GetRandomStep(float most)
    {
        (float sine, float cosine) = MathF.SinCos(random.NextFloat(0f, MathF.Tau));
        return new Vector2(cosine, sine) * random.NextFloat(0f, most);
    }

    private float GetRandomSize(string kind)
    {
        float variation = file.Kinds[kind].SizeVariation ?? 0f;
        return 1f + random.NextFloat(-variation, variation);
    }

    private void PlaceOutside(string kind, Vector2 place, float around, float size)
    {
        float radius = file.Kinds[kind].Width * size / 2f;

        // The picture of the country has large triangles, so a thing stands a little deeper than its height says.
        if (backdrop.GetDistance(place) > radius && IsFree(place, radius))
        {
            taken.Add((place, radius));
            Add(kind, place, backdrop.GetHeight(place) - 0.5f, around, size, isMirrored: false);
        }
    }

    /// <summary>Places a thing inside of the fence if it can stand there.</summary>
    private bool TryPlace(string kindName, Vector2 place, float around, float size, bool isMirrored, bool mayStandInside = false)
    {
        ThingKind kind = file.Kinds[kindName];
        float radius = kind.Width * size / 2f;
        float height = kind.Height * size;
        bool isLarge = kind.Width >= LeastOwnWidth;
        float gap = kind.SolidRadius is null ? radius : MathF.Max(file.LeastSolidGap, radius);

        if (GetDistanceToEdge(place) < gap || (isLarge && !IsFree(place, radius)))
        {
            return false;
        }

        // A tower may stand in a building. Then it begins at the ground beside it.
        float? found = ground.FindHeight(place) ?? (mayStandInside ? GetHeightOfBuildingAt(place) : null);

        if (found is not float groundHeight
            || (!mayStandInside && isLarge && !IsGroundAround(place, radius))
            || (height > HidingHeight && sight.AreHiddenBy(new Vector3(place.X, groundHeight, place.Y), radius, height)))
        {
            return false;
        }

        if (isLarge)
        {
            taken.Add((place, radius));
        }

        Add(kindName, place, groundHeight, around, size, isMirrored);
        return true;
    }

    private void Add(string kind, Vector2 place, float height, float around, float size, bool isMirrored)
    {
        placed.Add(new PlacedThing(kind, new Vector3(place.X, height, place.Y), around, size, random.NextInteger(0, 1000), isMirrored));
    }

    private float? GetHeightOfBuildingAt(Vector2 place)
    {
        return land.Buildings.FirstOrDefault(building => building.Contains(place))?.Ground;
    }

    private bool IsFree(Vector2 place, float radius)
    {
        foreach ((Vector2 other, float otherRadius) in taken)
        {
            float gap = (radius + otherRadius) * ClosenessShare;

            if (Vector2.DistanceSquared(place, other) < gap * gap)
            {
                return false;
            }
        }

        return true;
    }

    private bool IsGroundAround(Vector2 place, float radius)
    {
        ReadOnlySpan<Vector2> steps = [new(radius, 0f), new(-radius, 0f), new(0f, radius), new(0f, -radius)];

        foreach (Vector2 step in steps)
        {
            if (ground.FindHeight(place + step) is null)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>How far a place is from the outer side of the road's edge. Below 0, it is on the road.</summary>
    private float GetDistanceToEdge(Vector2 place)
    {
        RoadPosition position = land.Line.FindNearest(new Vector3(place.X, 0f, place.Y));
        return Vector2.Distance(place, ToFlat(position.Place.Middle)) - position.Place.HalfWidth - land.Strip.EdgeWidth;
    }

    private Vector3 GetPlaceBeside(RoadPlace place, float side, float distance)
    {
        return place.Middle + (place.ToRight * side * (place.HalfWidth + land.Strip.EdgeWidth + distance));
    }

    /// <summary>How far a thing is turned so that a driver who looks along a direction sees its front.</summary>
    private static float GetAround(Vector3 view)
    {
        return MathF.Atan2(-view.X, -view.Z);
    }

    private static Vector2 ToFlat(Vector3 place)
    {
        return new Vector2(place.X, place.Z);
    }
}

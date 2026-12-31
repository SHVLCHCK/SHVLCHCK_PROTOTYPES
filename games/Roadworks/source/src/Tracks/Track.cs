// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Cars;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Driving;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Scenery;
using Shvlchck.Physics;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Tracks;

/// <summary>A road to drive laps on, with its start line and its checkpoints.</summary>
internal sealed class Track : IDrivingPlace
{
    private readonly RoadsFile roads;
    private readonly (Vector3 First, Vector3 Second, Vector3 Third)[] solids;

    /// <param name="entry">The track. <see cref="TrackReader"/> has found no mistake in it.</param>
    /// <param name="roads">How to build it.</param>
    /// <param name="rules">The rules for laps.</param>
    /// <param name="scenery">What can stand beside the road.</param>
    /// <param name="backdrop">What the country outside of the fence is like.</param>
    /// <exception cref="ShvlchckException">Thrown when the ground would have a hole.</exception>
    public Track(TrackEntry entry, RoadsFile roads, RulesFile rules, SceneryFile scenery, BackdropLook backdrop)
    {
        this.roads = roads;
        FileName = entry.FileName;
        Name = entry.File.Name;
        Land = BuildLand(entry, roads);
        LowestHeight = Land.LowestHeight;
        float lineDistance = Land.GetDistanceOf(entry.File.Start.After) + entry.File.Start.Meters;
        Gates = RoadGate.CreateEvenly(Land.Line, lineDistance, entry.File.Checkpoints, rules.CheckpointReach);
        StartDistance = lineDistance - rules.StartDistance;

        Surface ground = CreateSurface(Land.Ground, roads);
        Surface walls = CreateSurface(Land.Walls, roads);
        Backdrop = new Backdrop(Land.Outline, backdrop, entry.File.Scenery.Seed);
        GroundFinder groundFinder = new(ground, walls, LowestHeight);
        Scenery = SceneryPlanner.Place(entry, Land, scenery, groundFinder, Backdrop);
        Plan = entry.File.Scenery;
        EdgeSurface = entry.File.Road.EdgeSurface;
        solids =
        [
            .. SolidThings.CreateTriangles(Scenery, scenery.Kinds),
            .. StartArch.GetFeet(Gates[0].Place, Land.Strip.EdgeWidth, scenery.Arch)
                .SelectMany(foot => SolidThings.CreatePillar(foot, scenery.Arch.TowerWidth / 2f, scenery.Arch.Clearance)),
        ];
        Surfaces = [ground, walls, CreateSolidSurface(roads.Surfaces[roads.Building.WallSurface].Material)];
    }

    public string FileName { get; }

    /// <summary>The name on the screen.</summary>
    public string Name { get; }

    public Land Land { get; }

    public RoadLine Line => Land.Line;

    /// <summary>The checkpoints in the order of driving. The first one is the start line.</summary>
    public IReadOnlyList<RoadGate> Gates { get; }

    /// <summary>The name of the surface that the edges of the road are made of.</summary>
    public string EdgeSurface { get; }

    /// <summary>What the file says about the look of the land.</summary>
    public SceneryPlan Plan { get; }

    /// <summary>Everything that stands beside the road.</summary>
    public IReadOnlyList<PlacedThing> Scenery { get; }

    /// <summary>The country outside of the fence.</summary>
    public Backdrop Backdrop { get; }

    /// <summary>The ground with the road, and everything that stands on it, for the physics.</summary>
    public IReadOnlyList<Surface> Surfaces { get; }

    public float LowestHeight { get; }

    public StandingPlace Start => GetStandingPlace(StartDistance);

    /// <summary>How far along the road the start is. The start line is a little ahead of it.</summary>
    public float StartDistance { get; }

    /// <summary>How well tires hold on the road itself at a distance.</summary>
    public float GetFrictionAt(float distance)
    {
        return roads.Surfaces[Land.GetSurfaceAt(distance)].Material.Friction;
    }

    /// <summary>Gives a place on the road where a car can stand, in the direction of driving.</summary>
    /// <param name="distance">How far it is along the road.</param>
    /// <param name="toRight">How far it is to the right of the middle of the road. Below 0, it is to the left.</param>
    public StandingPlace GetStandingPlace(float distance, float toRight = 0f)
    {
        RoadPlace place = Line.GetPlace(distance);
        return new StandingPlace(place.Middle + (place.ToRight * toRight), Line.GetRotation(distance));
    }

    public bool HasSameShapeAs(IDrivingPlace other)
    {
        return other is Track track
            && Gates.SequenceEqual(track.Gates)
            && Land.Ground.SequenceEqual(track.Land.Ground)
            && Land.Walls.SequenceEqual(track.Land.Walls)
            && solids.SequenceEqual(track.solids);
    }

    private static Land BuildLand(TrackEntry entry, RoadsFile roads)
    {
        try
        {
            return RoadBuilder.Build(entry.File.Road, roads.Building);
        }
        catch (ShvlchckException exception)
        {
            throw DataMistake.In(entry.FileName, exception.Message);
        }
    }

    private Surface CreateSolidSurface(SurfaceMaterial material)
    {
        SurfaceBuilder builder = new();

        foreach ((Vector3 first, Vector3 second, Vector3 third) in solids)
        {
            builder.AddTriangle(first, second, third, material);
        }

        return builder.Build();
    }

    private static Surface CreateSurface(IReadOnlyList<LandTriangle> triangles, RoadsFile roads)
    {
        SurfaceBuilder builder = new();

        foreach (LandTriangle triangle in triangles)
        {
            builder.AddTriangle(triangle.First, triangle.Second, triangle.Third, roads.Surfaces[triangle.Surface].Material);
        }

        return builder.Build();
    }
}

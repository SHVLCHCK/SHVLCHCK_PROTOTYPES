// 261227_code
// 261227_documentation
using Shvlchck.Cars;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Area;
using Shvlchck.Games.Roadworks.Art;
using Shvlchck.Games.Roadworks.Driving;
using Shvlchck.Games.Roadworks.Effects;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Racing;
using Shvlchck.Games.Roadworks.Tracks;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Everything in the world of the game: the sky, the place to drive in, the cars and their dust.</summary>
internal sealed class WorldPicture : IDisposable
{
    private readonly Texture white;
    private readonly SkyPicture sky;

    /// <summary>The place never moves, so it needs only a few large meshes.</summary>
    private readonly List<Mesh> place = [];

    private readonly CarPicture cars;
    private readonly DustPicture dust;

    public WorldPicture(GraphicsDevice graphics, Texture white, IDrivingPlace drivingPlace, GameFiles files)
    {
        this.white = white;
        string skyName = drivingPlace is Track track ? track.Plan.Sky : files.Look.AreaSky;
        sky = new SkyPicture(graphics, white, files.Look.Skies[skyName]);
        place.AddRange(CreatePlace(drivingPlace, files).Select(graphics.CreateMesh));
        cars = new CarPicture(graphics, white, files.Buggy, files.Car);
        dust = new DustPicture(graphics, files.Look.Dust);
    }

    public void Dispose()
    {
        sky.Dispose();
        place.ForEach(mesh => mesh.Dispose());
        cars.Dispose();
        dust.Dispose();
    }

    /// <summary>Draws the place and all cars.</summary>
    /// <param name="frame">The picture.</param>
    /// <param name="drive">The place and the cars.</param>
    /// <param name="effects">The drivers and the dust.</param>
    /// <param name="playerColor">The color of the player's car when it drives alone.</param>
    /// <param name="blend">How far the drawn moment is between the last two steps.</param>
    public void Draw(Frame frame, Drive drive, DriveEffects effects, Color playerColor, float blend)
    {
        sky.Draw(frame);

        foreach (Mesh mesh in place)
        {
            frame.Draw(new MeshInstance(mesh, white));
        }

        if (drive.Race is null)
        {
            cars.Draw(frame, drive.Car, effects.GetDriver(0), playerColor, isHero: true, blend);
        }
        else
        {
            for (int index = 0; index < drive.Race.Racers.Count; index++)
            {
                Racer racer = drive.Race.Racers[index];
                cars.Draw(frame, racer.Car, effects.GetDriver(index), racer.Color, racer.IsPlayer, blend);
            }
        }

        dust.Draw(frame, effects.Dust.Puffs, blend);
    }

    /// <summary>Builds the meshes of a place.</summary>
    public static IReadOnlyList<MeshData> CreatePlace(IDrivingPlace drivingPlace, GameFiles files)
    {
        return drivingPlace switch
        {
            Track track => CreateTrack(track, files),
            TestArea area => [AreaMesh.Create(area.Triangles, files.Look.Area)],
            _ => throw new ArgumentException("This kind of place has no picture.", nameof(drivingPlace)),
        };
    }

    private static List<MeshData> CreateTrack(Track track, GameFiles files)
    {
        MeshCorners walls = new();
        WallMesh.AddWalls(walls, track.Land.RoadWalls, files.Roads.Surfaces);
        WallMesh.AddFence(walls, track.Land.Outline, files.Roads.Building.FenceHeight, files.Look.Fences[track.Plan.Fence]);

        ShapeBuilder scenery = new();
        SceneryMesh.AddThings(scenery, track.Scenery, files.Scenery.Kinds);
        SceneryMesh.AddHouses(scenery, track, files);
        SceneryMesh.AddArch(scenery, track, files.Scenery.Arch);
        return
        [
            RoadMesh.Create(track.Land, files.Roads.Surfaces, track.EdgeSurface, files.Look.Markings),
            FieldMesh.Create(track.Land, files.Roads.Surfaces),
            StartLineMesh.Create(track, files.Look.Markings),
            walls.CreateMesh(),
            scenery.CreateMesh(),
            BackdropMesh.Create(track.Backdrop, track.Land.Outline, files.Look.Backdrop),
        ];
    }
}

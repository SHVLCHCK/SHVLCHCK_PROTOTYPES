// 261227_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Cars;
using Shvlchck.Games.Roadworks.Driving;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Physics;

namespace Shvlchck.Games.Roadworks.Area;

/// <summary>The gray area to try the car in: flat ground, hills, a banked curve, ramps, walls and rough ground.</summary>
internal sealed class TestArea : IDrivingPlace
{
    /// <summary>How far walls reach into the ground, so that no gap shows below them on a slope.</summary>
    private const float WallDepth = 2f;

    /// <summary>The thickness of the fence. All of it is outside of the ground.</summary>
    private const float FenceThickness = 2f;

    private readonly AreaFile file;
    private readonly AreaHeights heights;
    private readonly List<AreaTriangle> triangles = [];
    private readonly SurfaceBuilder ground = new();
    private readonly SurfaceBuilder walls = new();

    public TestArea(AreaFile file)
    {
        this.file = file;
        heights = new AreaHeights(file);
        AddGround();
        AddWalls();
        Surfaces = [ground.Build(), walls.Build()];
        LowestHeight = triangles.Where(triangle => triangle.Part != AreaPart.Wall)
            .Min(triangle => MathF.Min(triangle.First.Y, MathF.Min(triangle.Second.Y, triangle.Third.Y)));
    }

    /// <summary>All triangles, for the picture.</summary>
    public IReadOnlyList<AreaTriangle> Triangles => triangles;

    /// <summary>The ground and the walls, for the physics.</summary>
    public IReadOnlyList<Surface> Surfaces { get; }

    /// <summary>The height of the lowest ground.</summary>
    public float LowestHeight { get; }

    /// <summary>Where the car starts, on the ground.</summary>
    public Vector3 StartPlace => new(file.Start.X, GetHighestAround(file.Start.X, file.Start.Z), file.Start.Z);

    public Quaternion StartRotation =>
        Quaternion.CreateFromAxisAngle(Vector3.UnitY, float.DegreesToRadians(file.Start.DegreesAround));

    public StandingPlace Start => new(StartPlace, StartRotation);

    public bool HasSameShapeAs(IDrivingPlace other)
    {
        return other is TestArea area && triangles.SequenceEqual(area.triangles);
    }

    /// <summary>The highest corner of the fields around a place. A car that is put there is never in the ground.</summary>
    private float GetHighestAround(float x, float z)
    {
        int column = GetFieldAt(x);
        int row = GetFieldAt(z);
        return MathF.Max(
            MathF.Max(heights.GetHeight(column, row), heights.GetHeight(column + 1, row)),
            MathF.Max(heights.GetHeight(column, row + 1), heights.GetHeight(column + 1, row + 1)));
    }

    private int GetFieldAt(float place)
    {
        return Math.Clamp((int)MathF.Floor((place / file.FieldSize) + (file.Fields / 2f)), 0, file.Fields - 1);
    }

    private void AddGround()
    {
        Vector3[,] corners = new Vector3[file.Fields + 1, file.Fields + 1];

        for (int column = 0; column <= file.Fields; column++)
        {
            for (int row = 0; row <= file.Fields; row++)
            {
                corners[column, row] = new Vector3(
                    heights.GetPlace(column), heights.GetHeight(column, row), heights.GetPlace(row));
            }
        }

        for (int column = 0; column < file.Fields; column++)
        {
            for (int row = 0; row < file.Fields; row++)
            {
                AddField(column, row, corners);
            }
        }
    }

    private void AddField(int column, int row, Vector3[,] corners)
    {
        float halfField = file.FieldSize / 2f;
        bool isRough = heights.IsRough(heights.GetPlace(column) + halfField, heights.GetPlace(row) + halfField);
        bool isLight = ((column / file.FieldsPerSquare) + (row / file.FieldsPerSquare)) % 2 == 0;
        SurfaceMaterial material = isRough ? file.RoughGround : file.SmoothGround;
        AreaPart part = (isRough, isLight) switch
        {
            (false, true) => AreaPart.LightGround,
            (false, false) => AreaPart.DarkGround,
            (true, true) => AreaPart.LightRoughGround,
            (true, false) => AreaPart.DarkRoughGround,
        };
        Vector3 farLeft = corners[column, row];
        Vector3 nearLeft = corners[column, row + 1];
        Vector3 nearRight = corners[column + 1, row + 1];
        Vector3 farRight = corners[column + 1, row];
        Add(ground, new AreaTriangle(farLeft, nearLeft, nearRight, part), material);
        Add(ground, new AreaTriangle(farLeft, nearRight, farRight, part), material);
    }

    private void AddWalls()
    {
        float half = file.Fields * file.FieldSize / 2f;
        float middle = half + (FenceThickness / 2f);
        float length = (half + FenceThickness) * 2f;

        foreach ((float x, float z, float degrees) in new[] { (0f, -middle, 0f), (0f, middle, 0f), (-middle, 0f, 90f), (middle, 0f, 90f) })
        {
            AddWall(new AreaWall
            {
                X = x, Z = z, Length = length, Thickness = FenceThickness, Height = file.FenceHeight, DegreesAround = degrees,
            });
        }

        foreach (AreaWall wall in file.Walls)
        {
            AddWall(wall);
        }
    }

    private void AddWall(AreaWall wall)
    {
        (double sine, double cosine) = Math.SinCos(double.DegreesToRadians(wall.DegreesAround));

        // Rounded, so that the walls are in the same place on every computer, and straight walls are exactly straight.
        Vector3 along = new Vector3((float)Math.Round(cosine, 5), 0f, (float)Math.Round(-sine, 5)) * (wall.Length / 2f);
        Vector3 across = new Vector3((float)Math.Round(sine, 5), 0f, (float)Math.Round(cosine, 5)) * (wall.Thickness / 2f);
        Vector3 middle = new(wall.X, 0f, wall.Z);

        // Seen from above, counterclockwise.
        Vector3[] corners = [middle - along + across, middle + along + across, middle + along - across, middle - along - across];
        Vector3 up = Vector3.UnitY * wall.Height;
        Vector3 down = Vector3.UnitY * -WallDepth;

        for (int index = 0; index < corners.Length; index++)
        {
            Vector3 left = corners[index];
            Vector3 right = corners[(index + 1) % corners.Length];
            AddWallSide(left + down, right + down, right + up, left + up);
        }

        AddWallSide(corners[0] + up, corners[1] + up, corners[2] + up, corners[3] + up);
        AddWallSide(corners[3] + down, corners[2] + down, corners[1] + down, corners[0] + down);
    }

    private void AddWallSide(Vector3 first, Vector3 second, Vector3 third, Vector3 fourth)
    {
        Add(walls, new AreaTriangle(first, second, third, AreaPart.Wall), file.WallMaterial);
        Add(walls, new AreaTriangle(first, third, fourth, AreaPart.Wall), file.WallMaterial);
    }

    private void Add(SurfaceBuilder builder, in AreaTriangle triangle, SurfaceMaterial material)
    {
        builder.AddTriangle(triangle.First, triangle.Second, triangle.Third, material);
        triangles.Add(triangle);
    }
}

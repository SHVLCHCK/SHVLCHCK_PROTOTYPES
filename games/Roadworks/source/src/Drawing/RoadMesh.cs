// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Scenery;
using Shvlchck.Graphics;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Makes the picture of a road: its edges, its lines and the traces of wheels and repairs.</summary>
/// <remarks>
/// The lines are not a layer above the road but a part of it: each piece is cut into strips from side to side. So nothing lies on
/// top of something else, and nothing flickers far away.
/// </remarks>
internal static class RoadMesh
{
    private const int NoiseSeed = 11;

    /// <summary>About how far it is from a light place of the road to a dark one, in meters.</summary>
    private const float ShadeSize = 14f;

    /// <summary>How many patches lie side by side on a road of stones.</summary>
    private const int PatchesAcross = 9;

    public static MeshData Create(Land land, IReadOnlyDictionary<string, RoadSurface> surfaces, string edgeSurface, MarkingLook look)
    {
        MeshCorners corners = new();
        GroundNormals normals = new(land.Ground);
        RoadSurface edge = surfaces[edgeSurface];

        for (int row = 0; row < land.Strip.RowCount; row++)
        {
            Color edgeColor = row % 2 == 1 ? edge.DarkColor : edge.LightColor;
            AddEdge(corners, land.Strip, normals, row, leftColumn: 0, edgeColor);
            AddRoad(corners, land.Strip, normals, row, surfaces[land.Strip.GetSurface(row)], look);
            AddEdge(corners, land.Strip, normals, row, leftColumn: 2, edgeColor);
        }

        return corners.CreateMesh();
    }

    private static void AddEdge(MeshCorners corners, RoadStrip strip, GroundNormals normals, int row, int leftColumn, Color color)
    {
        Slice near = new(strip, normals, row, leftColumn);
        Slice far = new(strip, normals, row + 1, leftColumn);
        AddPiece(corners, near, far, new Strip(0f, 1f, color, color), new Strip(0f, 1f, color, color));
    }

    private static void AddRoad(
        MeshCorners corners, RoadStrip strip, GroundNormals normals, int row, RoadSurface surface, MarkingLook look)
    {
        Slice near = new(strip, normals, row, leftColumn: 1);
        Slice far = new(strip, normals, row + 1, leftColumn: 1);
        Color nearColor = GetColor(surface, near);
        Color farColor = GetColor(surface, far);
        Strip[] nearStrips = [.. GetStrips(near.Width, row, nearColor, surface, look)];
        Strip[] farStrips = [.. GetStrips(far.Width, row, farColor, surface, look)];

        for (int index = 0; index < nearStrips.Length; index++)
        {
            AddPiece(corners, near, far, nearStrips[index], farStrips[index]);
        }
    }

    /// <summary>Cuts a piece of the road into strips, from the left side to the right one.</summary>
    private static IEnumerable<Strip> GetStrips(float width, int row, Color road, RoadSurface surface, MarkingLook look)
    {
        return surface.PatchShade is float shade ? GetPatches(row, road, shade) : GetLinesAndLanes(width, row, road, surface.HasLines == true, look);
    }

    /// <summary>Patches of stones that are a little lighter and darker, instead of lanes and lines.</summary>
    private static IEnumerable<Strip> GetPatches(int row, Color road, float shade)
    {
        for (int patch = 0; patch < PatchesAcross; patch++)
        {
            Color color = Darken(road, ValueNoise.Get(new Vector2(row, patch), NoiseSeed) * shade);
            yield return new Strip((float)patch / PatchesAcross, (patch + 1f) / PatchesAcross, color, color);
        }
    }

    private static IEnumerable<Strip> GetLinesAndLanes(float width, int row, Color road, bool hasLines, MarkingLook look)
    {
        float line = look.LineWidth / width;
        float outer = look.LineDistance / width;
        float dash = line / 2f;
        bool isInDash = row % (look.DashPieces + look.GapPieces) < look.DashPieces;
        Color lineColor = hasLines ? look.Lines : road;
        Color dashColor = hasLines && isInDash ? look.Lines : road;
        yield return new Strip(0f, outer, road, road);
        yield return new Strip(outer, outer + line, lineColor, lineColor);

        foreach (Strip strip in GetLane(outer + line, 0.5f - dash, GetLaneColor(row, lane: 0, road, look), look))
        {
            yield return strip;
        }

        yield return new Strip(0.5f - dash, 0.5f + dash, dashColor, dashColor);

        foreach (Strip strip in GetLane(0.5f + dash, 1f - outer - line, GetLaneColor(row, lane: 1, road, look), look))
        {
            yield return strip;
        }

        yield return new Strip(1f - outer - line, 1f - outer, lineColor, lineColor);
        yield return new Strip(1f - outer, 1f, road, road);
    }

    /// <summary>A lane is darker in its middle, where most wheels go.</summary>
    private static IEnumerable<Strip> GetLane(float left, float right, Color color, MarkingLook look)
    {
        Color worn = Darken(color, look.Wear);
        float middle = (left + right) / 2f;
        float half = (right - left) * 0.2f;
        yield return new Strip(left, middle - half, color, worn);
        yield return new Strip(middle - half, middle + half, worn, worn);
        yield return new Strip(middle + half, right, worn, color);
    }

    /// <summary>Some pieces of a lane have been repaired. Which ones they are, depends only on their number.</summary>
    private static Color GetLaneColor(int row, int lane, Color road, MarkingLook look)
    {
        bool isRepaired = ValueNoise.Get(new Vector2(row, lane * 100f), NoiseSeed) < look.Repairs;
        return isRepaired ? Darken(road, look.RepairShade) : road;
    }

    private static Color GetColor(RoadSurface surface, Slice slice)
    {
        Vector2 place = new(slice.Left.X, slice.Left.Z);
        return Color.Blend(surface.DarkColor, surface.LightColor, ValueNoise.GetRough(place / ShadeSize, NoiseSeed));
    }

    private static Color Darken(Color color, float amount)
    {
        return Color.Blend(color, Color.Black, amount);
    }

    private static void AddPiece(MeshCorners corners, in Slice near, in Slice far, in Strip nearStrip, in Strip farStrip)
    {
        corners.Add(near.GetPlace(nearStrip.From), nearStrip.FromColor, near.Normal);
        corners.Add(near.GetPlace(nearStrip.To), nearStrip.ToColor, near.Normal);
        corners.Add(far.GetPlace(farStrip.To), farStrip.ToColor, far.Normal);
        corners.Add(near.GetPlace(nearStrip.From), nearStrip.FromColor, near.Normal);
        corners.Add(far.GetPlace(farStrip.To), farStrip.ToColor, far.Normal);
        corners.Add(far.GetPlace(farStrip.From), farStrip.FromColor, far.Normal);
    }

    /// <summary>A part of the way across the road, as shares from its left side to its right one.</summary>
    private readonly record struct Strip(float From, float To, Color FromColor, Color ToColor);

    /// <summary>A line across the road or one of its edges.</summary>
    private readonly record struct Slice(Vector3 Left, Vector3 Right, Vector3 Normal)
    {
        public Slice(RoadStrip strip, GroundNormals normals, int row, int leftColumn)
            : this(strip.GetCorner(row, leftColumn), strip.GetCorner(row, leftColumn + 1), normals.Get(strip.GetCorner(row, 1)))
        {
        }

        public float Width => Vector3.Distance(Left, Right);

        /// <summary>Gives the two ends exactly, so that no gap opens to what is beside them.</summary>
        public Vector3 GetPlace(float share)
        {
            return share switch
            {
                <= 0f => Left,
                >= 1f => Right,
                _ => Vector3.Lerp(Left, Right, share),
            };
        }
    }
}

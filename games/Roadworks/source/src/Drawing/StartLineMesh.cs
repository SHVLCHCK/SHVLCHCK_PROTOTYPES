// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Tracks;
using Shvlchck.Graphics;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Makes the picture of the start line: two rows of light and dark squares across the road.</summary>
/// <remarks>It is only a picture. The car does not feel it.</remarks>
internal static class StartLineMesh
{
    private const int Rows = 2;

    /// <summary>How long each square is along the road, and about how wide it is, in meters.</summary>
    private const float SquareSize = 0.8f;

    /// <summary>How far the line is above the road, in meters, so that the road does not show through it.</summary>
    private const float HeightAboveRoad = 0.03f;

    public static MeshData Create(Track track, MarkingLook look)
    {
        float lineDistance = track.Gates[0].Place.Distance;
        int columns = (int)MathF.Round(track.Gates[0].Place.HalfWidth * 2f / SquareSize);
        List<MeshVertex> vertices = [];

        for (int row = 0; row < Rows; row++)
        {
            float distance = lineDistance + (row * SquareSize);

            for (int column = 0; column < columns; column++)
            {
                Color color = (row + column) % 2 == 0 ? look.StartLineLight : look.StartLineDark;
                Vector3 left = GetPlace(track, distance, (float)column / columns);
                Vector3 right = GetPlace(track, distance, (float)(column + 1) / columns);
                Vector3 leftAhead = GetPlace(track, distance + SquareSize, (float)column / columns);
                Vector3 rightAhead = GetPlace(track, distance + SquareSize, (float)(column + 1) / columns);

                foreach (Vector3 corner in new[] { left, right, rightAhead, left, rightAhead, leftAhead })
                {
                    vertices.Add(new MeshVertex(corner, Vector2.Zero, color));
                }
            }
        }

        return new MeshData([.. vertices], [.. Enumerable.Range(0, vertices.Count)]);
    }

    /// <summary>A place on the road, from 0 at its left side to 1 at its right side.</summary>
    private static Vector3 GetPlace(Track track, float distance, float share)
    {
        RoadPlace place = track.Line.GetPlace(distance);
        return place.Middle + (place.ToRight * place.HalfWidth * ((share * 2f) - 1f)) + (Vector3.UnitY * HeightAboveRoad);
    }
}

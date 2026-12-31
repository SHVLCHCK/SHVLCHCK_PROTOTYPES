// 261227_code
// 261227_documentation
using System.Numerics;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>A rectangle seen from above, whose sides go along the two directions of the world.</summary>
internal readonly record struct FlatRectangle(Vector2 Lowest, Vector2 Highest)
{
    public Vector2 Middle => (Lowest + Highest) / 2f;

    public Vector2 Size => Highest - Lowest;
}

/// <summary>Finds out which kind of roof fits on an outline.</summary>
internal static class HouseOutline
{
    /// <summary>
    /// Finds the largest rectangles that fit into an outline with right angles. Together they cover all of it, so a roof on each of
    /// them makes the whole roof: an L has two of them, and so has a cross.
    /// </summary>
    /// <param name="corners">The corners, seen from above. X is to the right, and Y is to the near side.</param>
    /// <returns>The rectangles, or none when a side of the outline is slanted.</returns>
    public static IReadOnlyList<FlatRectangle> FindRectangles(IReadOnlyList<Vector2> corners)
    {
        for (int index = 0; index < corners.Count; index++)
        {
            Vector2 side = corners[(index + 1) % corners.Count] - corners[index];

            if (side.X != 0f && side.Y != 0f)
            {
                return [];
            }
        }

        float[] columns = [.. corners.Select(corner => corner.X).Distinct().Order()];
        float[] rows = [.. corners.Select(corner => corner.Y).Distinct().Order()];
        List<FlatRectangle> inside = [];

        for (int left = 0; left < columns.Length - 1; left++)
        {
            for (int right = left + 1; right < columns.Length; right++)
            {
                for (int top = 0; top < rows.Length - 1; top++)
                {
                    for (int bottom = top + 1; bottom < rows.Length; bottom++)
                    {
                        if (AreAllFieldsInside(corners, columns[left..(right + 1)], rows[top..(bottom + 1)]))
                        {
                            inside.Add(new FlatRectangle(new Vector2(columns[left], rows[top]), new Vector2(columns[right], rows[bottom])));
                        }
                    }
                }
            }
        }

        return [.. inside.Where(rectangle => !inside.Any(other => other != rectangle && IsWithin(rectangle, other)))];
    }

    /// <summary>Whether an outline has no corner that points inward, so that one point can be the top of its roof.</summary>
    public static bool HasNoInwardCorner(IReadOnlyList<Vector2> corners)
    {
        bool turnsLeft = false;
        bool turnsRight = false;

        for (int index = 0; index < corners.Count; index++)
        {
            Vector2 side = corners[(index + 1) % corners.Count] - corners[index];
            Vector2 next = corners[(index + 2) % corners.Count] - corners[(index + 1) % corners.Count];
            float turn = (side.X * next.Y) - (side.Y * next.X);
            turnsLeft |= turn < 0f;
            turnsRight |= turn > 0f;
        }

        return !(turnsLeft && turnsRight);
    }

    private static bool AreAllFieldsInside(IReadOnlyList<Vector2> corners, float[] columns, float[] rows)
    {
        for (int column = 0; column < columns.Length - 1; column++)
        {
            for (int row = 0; row < rows.Length - 1; row++)
            {
                if (!IsInside(corners, new Vector2((columns[column] + columns[column + 1]) / 2f, (rows[row] + rows[row + 1]) / 2f)))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>A line from a place inside crosses the outline an odd number of times.</summary>
    private static bool IsInside(IReadOnlyList<Vector2> corners, Vector2 place)
    {
        bool isInside = false;

        for (int index = 0; index < corners.Count; index++)
        {
            (Vector2 start, Vector2 end) = (corners[index], corners[(index + 1) % corners.Count]);

            if ((start.Y > place.Y) != (end.Y > place.Y)
                && place.X < start.X + ((end.X - start.X) * (place.Y - start.Y) / (end.Y - start.Y)))
            {
                isInside = !isInside;
            }
        }

        return isInside;
    }

    private static bool IsWithin(FlatRectangle inner, FlatRectangle outer)
    {
        return inner.Lowest.X >= outer.Lowest.X
            && inner.Lowest.Y >= outer.Lowest.Y
            && inner.Highest.X <= outer.Highest.X
            && inner.Highest.Y <= outer.Highest.Y;
    }
}

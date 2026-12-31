// 261226_code
// 261226_documentation
using System.Numerics;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>
/// The open ground in which the badger fights: the largest rectangle of free tiles around its home. It never leaves it. The box of the
/// badger is too large for the ways around walls, and nothing in here can hold it up.
/// </summary>
/// <param name="Column">The first column from the left.</param>
/// <param name="Row">The first row from the bottom.</param>
/// <param name="Columns">How many tiles it is wide.</param>
/// <param name="Rows">How many tiles it is high.</param>
internal readonly record struct BadgerDen(int Column, int Row, int Columns, int Rows)
{
    /// <summary>A smaller den would leave no room to step aside.</summary>
    public const int LeastColumns = 14;
    public const int LeastRows = 8;

    /// <summary>With fewer tiles of soft ground it would hardly ever get stuck.</summary>
    public const int LeastSoftTiles = 6;

    /// <summary>Finds the largest rectangle of free tiles that has a tile in it.</summary>
    /// <param name="map">The tiles.</param>
    /// <param name="home">The tile, which must be free.</param>
    public static BadgerDen Find(TileMap map, (int Column, int Row) home)
    {
        BadgerDen largest = new(home.Column, home.Row, Columns: 1, Rows: 1);

        for (int bottom = home.Row; bottom >= 0 && IsFree(map, home.Column, bottom); bottom--)
        {
            int left = 0;
            int right = map.Columns - 1;

            for (int row = bottom; row < map.Rows && IsFree(map, home.Column, row); row++)
            {
                // Each row more can only make the rectangle narrower.
                left = Math.Max(left, FindEnd(map, home.Column, row, direction: -1));
                right = Math.Min(right, FindEnd(map, home.Column, row, direction: 1));
                BadgerDen den = new(left, bottom, right - left + 1, row - bottom + 1);

                if (row >= home.Row && den.Columns * den.Rows > largest.Columns * largest.Rows)
                {
                    largest = den;
                }
            }
        }

        return largest;
    }

    public bool Contains(int column, int row)
    {
        return column >= Column && column < Column + Columns && row >= Row && row < Row + Rows;
    }

    /// <summary>Gives the nearest place in the den for the feet of somebody.</summary>
    /// <param name="feet">Where the feet would be.</param>
    /// <param name="box">The box around them, which stays inside.</param>
    public Vector2 KeepInside(Vector2 feet, BoxSize box)
    {
        float halfWidth = box.TilesWide / 2f;
        return new Vector2(
            Math.Clamp(feet.X, Column + halfWidth, Column + Columns - halfWidth),
            Math.Clamp(feet.Y, Row, Row + Rows - box.TilesHigh));
    }

    private static bool IsFree(TileMap map, int column, int row)
    {
        return map.Contains(column, row) && map.GetShape(column, row) == TileShape.Empty;
    }

    /// <summary>Goes along a row as long as the tiles are free, and gives the last free column.</summary>
    private static int FindEnd(TileMap map, int column, int row, int direction)
    {
        while (IsFree(map, column + direction, row))
        {
            column += direction;
        }

        return column;
    }
}

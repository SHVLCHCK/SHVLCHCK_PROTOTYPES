// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;

namespace Shvlchck.Games.CallASpade.Drawing;

/// <summary>One board of the table.</summary>
/// <param name="Left">Its left end.</param>
/// <param name="Back">Its far edge.</param>
/// <param name="Length">From its left to its right end.</param>
/// <param name="Width">From its far to its near edge.</param>
/// <param name="Number">Which board it is, for choosing its picture.</param>
internal readonly record struct Board(float Left, float Back, float Length, float Width, int Number);

/// <summary>Finds the places of the picture for the wood and the earth of the table.</summary>
/// <param name="pictures">Where each part is.</param>
/// <param name="picture">The size of the picture with all parts.</param>
internal sealed class TableTexture(TablePictures pictures, ScreenSize picture)
{
    /// <summary>How long one board is.</summary>
    public float BoardLength => pictures.Boards[0].Width / pictures.PixelsPerUnit;

    /// <summary>Finds the place for a point of a board.</summary>
    public Vector2 FindOnBoard(Vector3 place, in Board board)
    {
        PictureArea area = pictures.Boards[board.Number % pictures.Boards.Count];
        return Find(area, (place.X - board.Left) / board.Length, (place.Z - board.Back) / board.Width);
    }

    /// <summary>Finds the place for a point of the earth, from the middle of its hole.</summary>
    public Vector2 FindOnEarth(Vector3 fromHole, float halfSize)
    {
        return Find(pictures.Earth, (fromHole.X / halfSize / 2f) + 0.5f, (fromHole.Z / halfSize / 2f) + 0.5f);
    }

    /// <summary>Finds the place for a point of the frame. The picture is drawn out along a side that is longer than it.</summary>
    /// <param name="along">How far the point is along the side.</param>
    /// <param name="across">How far it is from the earth.</param>
    public Vector2 FindOnFrame(float along, float across)
    {
        const float longestSide = 10f;
        PictureArea area = pictures.Frame;
        return Find(area, Math.Clamp(along / longestSide, 0f, 1f), Math.Clamp(across * pictures.PixelsPerUnit / area.Height, 0f, 1f));
    }

    private Vector2 Find(PictureArea area, float right, float down)
    {
        // Half a pixel stays free at each side, so that no color of the neighbor comes in.
        Vector2 pixel = new(area.X + 0.5f + (right * (area.Width - 1)), area.Y + 0.5f + (down * (area.Height - 1)));
        return pixel / new Vector2(picture.Width, picture.Height);
    }
}

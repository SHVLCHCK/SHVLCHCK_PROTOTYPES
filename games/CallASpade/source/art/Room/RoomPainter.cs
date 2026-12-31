// 261228_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art.Room;

/// <summary>Draws in the places of <see cref="RoomPlan"/>, where Y goes up from the edge of the table.</summary>
internal sealed class RoomPainter(PixelPicture picture)
{
    private const int MiddleX = RoomPlan.Width / 2;
    private const int EdgeY = RoomPlan.Height - RoomPlan.BelowTable;

    public PixelPicture Picture => picture;

    /// <summary>Fills a rectangle, with a color for each pixel. The numbers of a pixel count from the lower left corner.</summary>
    public void Fill(int left, int bottom, int width, int height, Func<int, int, Color> chooseColor)
    {
        for (int up = 0; up < height; up++)
        {
            for (int right = 0; right < width; right++)
            {
                Color color = chooseColor(right, up);

                if (color.Alpha > 0f)
                {
                    picture[MiddleX + left + right, EdgeY - 1 - bottom - up] = color;
                }
            }
        }
    }

    public void Fill(int left, int bottom, int width, int height, Color color)
    {
        Fill(left, bottom, width, height, (_, _) => color);
    }

    /// <summary>Draws a block with a line around it, a bright edge at the upper left and a dark one at the lower right.</summary>
    public void Block(int left, int bottom, int width, int height, Ramp ramp)
    {
        Fill(left, bottom, width, height, (right, up) =>
            right == 0 || up == 0 || right == width - 1 || up == height - 1 ? ramp.Line
            : right == 1 || up == height - 2 ? ramp.Light
            : right == width - 2 || up == 1 ? ramp.Dark
            : ramp.Middle);
    }

    /// <summary>Draws a wooden board or beam with a few lines along it.</summary>
    public void Beam(int left, int bottom, int width, int height, Ramp ramp)
    {
        Block(left, bottom, width, height, ramp);
        bool isLevel = width > height;
        Fill(left + 2, bottom + 2, width - 4, height - 4, (right, up) =>
        {
            int along = isLevel ? right : up;
            int across = isLevel ? up : right;
            bool isGrain = across % 4 == 1 && ((along / 9) + (across * 5)) % 4 != 0;
            return isGrain ? ramp.Dark : default;
        });
    }

    /// <summary>Fills a shape that was described around 0, 0 with Y down, as in <see cref="Shapes"/>.</summary>
    public void FillSolid(Shape shape, float x, float y, Ramp ramp, float edge = 1.4f)
    {
        Shape placed = Place(shape, x, y);
        picture.Fill(Shapes.Grow(placed, 1f), ramp.Line);
        picture.FillSolid(placed, ramp, edge);
    }

    public void Fill(Shape shape, float x, float y, Color color)
    {
        picture.Fill(Place(shape, x, y), color);
    }

    private static Shape Place(Shape shape, float x, float y)
    {
        Vector2 origin = new(MiddleX + x, EdgeY - y);
        return point => shape(point - origin);
    }
}

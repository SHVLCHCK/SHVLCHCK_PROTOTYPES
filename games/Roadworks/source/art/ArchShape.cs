// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>Builds the arch over a start line from scaffolding, as builders would. The middle of the road is at 0,0,0.</summary>
internal static class ArchShape
{
    /// <summary>How deep the towers go into the ground beside the road, which can be lower than the road.</summary>
    private const float Depth = 2f;

    /// <param name="toSide">How far the middle of each tower is from the middle of the road.</param>
    /// <param name="look">The sizes and colors.</param>
    public static ShapeBuilder Create(float toSide, ArchLook look)
    {
        ShapeBuilder shape = new();
        float top = look.Clearance + look.BannerHeight;

        foreach (float side in new[] { -1f, 1f })
        {
            AddTower(shape, new Vector3(side * toSide, 0f, 0f), top + 0.3f, look);
        }

        AddBanner(shape, toSide, look);
        return shape;
    }

    private static void AddTower(ShapeBuilder shape, Vector3 foot, float top, ArchLook look)
    {
        const float FloorHeight = 1.5f;
        float half = look.TowerWidth / 2f;
        Vector3[] corners = ShapeBuilder.GetRectangle(foot, new Vector2(look.TowerWidth));

        for (int corner = 0; corner < corners.Length; corner++)
        {
            Vector3 place = corners[corner];
            Vector3 next = corners[(corner + 1) % corners.Length];
            shape.AddBar(place - new Vector3(0f, Depth, 0f), place + new Vector3(0f, top, 0f), 0.05f, look.Towers);
            bool isUpward = corner % 2 == 0;

            for (float height = 0f; height + FloorHeight <= top; height += FloorHeight)
            {
                Vector3 low = new(0f, height, 0f);
                Vector3 high = new(0f, height + FloorHeight, 0f);
                shape.AddBar(place + high, next + high, 0.035f, look.Towers, sides: 4);
                shape.AddBar(isUpward ? place + low : place + high, isUpward ? next + high : next + low, 0.025f, look.Towers, sides: 4);
                isUpward = !isUpward;
            }
        }

        shape.AddBox(foot + new Vector3(0f, look.Clearance - 0.1f, 0f), new Vector3(half * 2.3f, 0.08f, half * 2.3f), look.Stripes);
    }

    /// <summary>The banner has squares on both sides.</summary>
    private static void AddBanner(ShapeBuilder shape, float toSide, ArchLook look)
    {
        const int Rows = 2;
        const float Thickness = 0.12f;
        float stripe = look.BannerHeight * 0.16f;
        float square = (look.BannerHeight - (stripe * 2f)) / Rows;
        int columns = (int)MathF.Round(toSide * 2f / square);
        float width = toSide * 2f / columns;
        float middle = look.Clearance + (look.BannerHeight / 2f);

        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                shape.AddBox(
                    new Vector3(((column + 0.5f) * width) - toSide, look.Clearance + stripe + ((row + 0.5f) * square), 0f),
                    new Vector3(width, square, Thickness),
                    (row + column) % 2 == 0 ? look.LightSquares : look.DarkSquares);
            }
        }

        foreach (float side in new[] { -1f, 1f })
        {
            shape.AddBox(
                new Vector3(0f, middle + (side * (look.BannerHeight - stripe) / 2f), 0f),
                new Vector3(toSide * 2f, stripe, Thickness * 1.3f),
                look.Stripes);
        }
    }
}

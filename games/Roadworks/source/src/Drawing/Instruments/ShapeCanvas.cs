// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Drawing.Instruments;

/// <summary>
/// Makes a white picture from lines and discs with smooth edges. When it is drawn, a sprite gives it its color. Shapes that cover each
/// other do not get more solid there.
/// </summary>
internal sealed class ShapeCanvas
{
    private readonly int width;
    private readonly int height;
    private readonly float[] solid;

    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    public ShapeCanvas(int width, int height)
    {
        this.width = width;
        this.height = height;
        solid = new float[width * height];
    }

    /// <summary>Draws a line with round ends. All places are in pixels from the top left corner.</summary>
    public void AddLine(Vector2 start, Vector2 end, float thickness)
    {
        float reach = (thickness / 2f) + 1f;
        Vector2 way = end - start;
        float lengthSquared = way.LengthSquared();
        (int left, int right) = GetPixels(MathF.Min(start.X, end.X) - reach, MathF.Max(start.X, end.X) + reach, width);
        (int top, int bottom) = GetPixels(MathF.Min(start.Y, end.Y) - reach, MathF.Max(start.Y, end.Y) + reach, height);

        for (int y = top; y < bottom; y++)
        {
            for (int x = left; x < right; x++)
            {
                Vector2 pixel = new(x + 0.5f, y + 0.5f);
                float share = lengthSquared > 0f ? Math.Clamp(Vector2.Dot(pixel - start, way) / lengthSquared, 0f, 1f) : 0f;
                float distance = Vector2.Distance(pixel, start + (way * share));
                ref float value = ref solid[(y * width) + x];

                // A pixel at the edge is covered in part.
                value = MathF.Max(value, Math.Clamp((thickness / 2f) - distance + 0.5f, 0f, 1f));
            }
        }
    }

    /// <summary>Draws a filled circle.</summary>
    public void AddDisc(Vector2 center, float radius)
    {
        AddLine(center, center, radius * 2f);
    }

    public Image CreateImage()
    {
        Image image = new(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                image.SetPixel(x, y, Color.White with { Alpha = solid[(y * width) + x] });
            }
        }

        return image;
    }

    private static (int First, int End) GetPixels(float from, float to, int size)
    {
        return (Math.Max((int)MathF.Floor(from), 0), Math.Min((int)MathF.Ceiling(to), size));
    }
}

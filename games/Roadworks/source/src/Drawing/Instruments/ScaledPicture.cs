// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Drawing.Instruments;

/// <summary>
/// A white picture for the screen that is made again when the window gets another size. So each of its pixels is one pixel of the
/// window, and it is sharp in every window.
/// </summary>
/// <param name="graphics">The graphics card.</param>
/// <param name="size">Its size in the unit of the data files.</param>
/// <param name="paint">Draws it. It gets the canvas and how many pixels one unit has.</param>
internal sealed class ScaledPicture(GraphicsDevice graphics, Vector2 size, Action<ShapeCanvas, float> paint) : IDisposable
{
    private Texture? texture;
    private SpriteSheet? sheet;
    private float paintedScale;

    public void Dispose()
    {
        texture?.Dispose();
    }

    /// <summary>Draws it on the screen, exactly on the pixels.</summary>
    /// <param name="frame">The picture to draw on.</param>
    /// <param name="scale">How many pixels one unit has in this window.</param>
    /// <param name="center">Where its middle is, in pixels.</param>
    /// <param name="color">Its color.</param>
    public void Draw(Frame frame, float scale, Vector2 center, Color color)
    {
        Texture current = GetSheet(scale).Texture;
        Vector2 half = new Vector2(current.Width, current.Height) / 2f;
        Vector2 corner = center - half;
        DrawMoving(frame, scale, new Vector2(MathF.Round(corner.X), MathF.Round(corner.Y)) + half, color);
    }

    /// <summary>Draws it between the pixels too, so that it moves smoothly.</summary>
    /// <param name="frame">The picture to draw on.</param>
    /// <param name="scale">How many pixels one unit has in this window.</param>
    /// <param name="center">Where its middle is, in pixels.</param>
    /// <param name="color">Its color.</param>
    /// <param name="clockwise">How far it is turned, in radians.</param>
    public void DrawMoving(Frame frame, float scale, Vector2 center, Color color, float clockwise = 0f)
    {
        frame.DrawOnScreen(new Sprite(GetSheet(scale)) { Position = new Vector3(center, 0f), Tint = color, Rotation = -clockwise });
    }

    private SpriteSheet GetSheet(float scale)
    {
        if (sheet is null || scale != paintedScale)
        {
            ShapeCanvas canvas = new(Math.Max((int)MathF.Ceiling(size.X * scale), 1), Math.Max((int)MathF.Ceiling(size.Y * scale), 1));
            paint(canvas, scale);
            texture?.Dispose();
            texture = graphics.CreateTexture(canvas.CreateImage());
            sheet = new SpriteSheet(texture, pixelsPerUnit: 1f);
            paintedScale = scale;
        }

        return sheet;
    }
}

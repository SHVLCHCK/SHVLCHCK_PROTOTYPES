// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.WellSpoken.Drawing;

/// <summary>Draws boxes of one color on the screen, in the unit of a design picture.</summary>
internal sealed class PlainShapes
{
    public PlainShapes(GraphicsDevice graphics)
    {
        Image pixel = new(1, 1);
        pixel.SetPixel(0, 0, Color.White);
        White = new SpriteSheet(graphics.CreateTexture(pixel), pixelsPerUnit: 1f);
    }

    /// <summary>One white pixel, for small things that only need a color.</summary>
    public SpriteSheet White { get; }

    public void DrawBox(Frame frame, in DesignFit fit, in MenuBox box, Color color)
    {
        Draw(frame, White, fit.ToScreen(box.Center), new Vector2(box.Width, box.Height) * fit.Scale, color);
    }

    /// <summary>Covers the whole window, also what is beside the design picture.</summary>
    public void Fill(Frame frame, Color color)
    {
        Vector2 size = new(frame.ScreenSize.Width, frame.ScreenSize.Height);
        Draw(frame, White, size / 2f, size, color);
    }

    private static void Draw(Frame frame, SpriteSheet sheet, Vector2 center, Vector2 size, Color color)
    {
        frame.DrawOnScreen(new Sprite(sheet) { Position = new Vector3(center, 0f), Size = size, Tint = color });
    }
}

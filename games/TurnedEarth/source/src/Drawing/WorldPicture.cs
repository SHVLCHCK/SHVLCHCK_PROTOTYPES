// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>
/// A picture with many parts of the map on the graphics card, once in its colors and once in gray. The gray one is for tiles that nobody
/// sees now. It is about as bright as the other and keeps a part of that in the dark, so that it does not look like night.
/// </summary>
internal sealed class WorldPicture : IDisposable
{
    private readonly SpriteSheet colored;
    private readonly SpriteSheet gray;
    private readonly Glow glowOfGray;
    private readonly string fileName;
    private readonly ScreenSize size;

    /// <param name="data">The game's data.</param>
    /// <param name="fileName">The file that names the picture, for the message when something is wrong.</param>
    /// <param name="picture">The picture.</param>
    /// <param name="pixelsPerTile">How many pixels of it a tile has.</param>
    /// <param name="grayShines">How much of its brightness the gray one keeps in the dark, from 0 to 1.</param>
    /// <param name="graphics">The graphics card.</param>
    /// <exception cref="ShvlchckException">Thrown when the picture is missing.</exception>
    public WorldPicture(GameData data, string fileName, string picture, int pixelsPerTile, float grayShines, GraphicsDevice graphics)
    {
        glowOfGray = new Glow(grayShines);
        this.fileName = fileName;
        Image image = Image.Load(data, picture);
        size = new ScreenSize(image.Width, image.Height);
        colored = new SpriteSheet(graphics.CreateTexture(image, TextureFilter.Pixelated), pixelsPerTile);
        gray = new SpriteSheet(graphics.CreateTexture(GrayCopy.Create(image), TextureFilter.Pixelated), pixelsPerTile);
    }

    /// <summary>Gives a part back when it is inside the picture.</summary>
    /// <param name="name">What it is, for the message.</param>
    /// <param name="region">Where it is, in pixels from the upper left corner.</param>
    /// <exception cref="ShvlchckException">Thrown when it is not inside.</exception>
    public PixelRegion Check(string name, PixelRegion region)
    {
        return region.X + region.Width <= size.Width && region.Y + region.Height <= size.Height
            ? region
            : throw DataMistake.In(fileName, [$"A part of '{name}' is outside the picture. Run the art program again, which makes both."]);
    }

    /// <param name="frame">The frame. It already uses the camera.</param>
    /// <param name="region">The part of the picture.</param>
    /// <param name="lowerLeft">Where its lower left corner is, in tiles.</param>
    /// <param name="layer">What it covers. See <see cref="DrawLayer"/>.</param>
    /// <param name="isGray">Whether it shows without its colors.</param>
    /// <param name="opacity">How much it covers what is behind it, from 0 to 1.</param>
    /// <param name="glow">How much it shines when it is not gray.</param>
    /// <param name="brightness">How bright it is before any light falls on it. 1 is as bright as the picture.</param>
    public void Draw(
        Frame frame, PixelRegion region, Vector2 lowerLeft, int layer, bool isGray = false, float opacity = 1f, Glow glow = default, float brightness = 1f)
    {
        Vector2 tiles = new Vector2(region.Width, region.Height) / colored.PixelsPerUnit;
        frame.Draw(new Sprite(isGray ? gray : colored)
        {
            Region = region,
            Position = new Vector3(lowerLeft + (tiles / 2f), 0f),
            Size = tiles,
            Layer = layer,
            Tint = new Color(brightness, brightness, brightness, opacity),
            Glow = isGray ? glowOfGray : glow,
        });
    }

    public void Dispose()
    {
        colored.Texture.Dispose();
        gray.Texture.Dispose();
    }
}

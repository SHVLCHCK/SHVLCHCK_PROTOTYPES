// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Draws trees, sacks, heaps, marks, signs and everything else that is one small picture.</summary>
internal sealed class ThingPainter : IDisposable
{
    private readonly WorldPicture picture;
    private readonly Dictionary<string, ReadyThing> things = [];

    /// <param name="data">The game's data.</param>
    /// <param name="file">Where everything is in the picture.</param>
    /// <param name="grayShines">How much of its brightness something gray keeps in the dark, from 0 to 1.</param>
    /// <param name="graphics">The graphics card.</param>
    /// <exception cref="ShvlchckException">Thrown when the picture has a mistake.</exception>
    public ThingPainter(GameData data, ThingPicturesFile file, float grayShines, GraphicsDevice graphics)
    {
        picture = new WorldPicture(data, ThingPicturesFile.FileName, file.Picture, file.PixelsPerTile, grayShines, graphics);

        foreach ((string name, ThingPicture thing) in file.Things)
        {
            PixelRegion region = picture.Check(name, new PixelRegion(thing.X, thing.Y, thing.Width, thing.Height));
            Vector2 size = new Vector2(thing.Width, thing.Height) / file.PixelsPerTile;
            Vector2 toLowerLeft = new((thing.TilesWide - size.X) / 2f, -(float)thing.Below / file.PixelsPerTile);
            things.Add(name, new ReadyThing(region, toLowerLeft, size));
        }
    }

    /// <summary>Gives the width and the height of a picture in tiles.</summary>
    public Vector2 GetSize(string name)
    {
        return things[name].Size;
    }

    /// <summary>Gives the middle of a picture in tiles.</summary>
    /// <param name="name">What it is.</param>
    /// <param name="corner">The lower left corner of the ground that it covers.</param>
    public Vector2 GetMiddle(string name, Vector2 corner)
    {
        ReadyThing thing = things[name];
        return corner + thing.ToLowerLeft + (thing.Size / 2f);
    }

    /// <param name="frame">The frame. It already uses the camera.</param>
    /// <param name="name">What it is.</param>
    /// <param name="corner">The lower left corner of the ground that it covers, in tiles.</param>
    /// <param name="layer">What it covers. See <see cref="DrawLayer"/>.</param>
    /// <param name="isGray">Whether nobody sees it now.</param>
    /// <param name="opacity">How much it covers what is behind it, from 0 to 1.</param>
    /// <param name="glow">How much it shines when it is not gray.</param>
    public void Draw(Frame frame, string name, Vector2 corner, int layer, bool isGray = false, float opacity = 1f, Glow glow = default)
    {
        ReadyThing thing = things[name];
        picture.Draw(frame, thing.Region, corner + thing.ToLowerLeft, layer, isGray, opacity, glow);
    }

    /// <summary>Draws the pattern of a tile that nobody has seen. No light falls on it.</summary>
    public void DrawUnknown(Frame frame, Vector2 corner, float brightness)
    {
        ReadyThing thing = things["unknown"];
        picture.Draw(frame, thing.Region, corner + thing.ToLowerLeft, DrawLayer.Ground, glow: LightPainter.Marks, brightness: brightness);
    }

    /// <summary>Draws a sign with its middle at a place.</summary>
    public void DrawSign(Frame frame, string name, Vector2 middle, int layer = DrawLayer.Signs, float opacity = 1f, Glow glow = default)
    {
        ReadyThing thing = things[name];
        picture.Draw(frame, thing.Region, middle - (thing.Size / 2f), layer, opacity: opacity, glow: glow);
    }

    public void Dispose()
    {
        picture.Dispose();
    }

    /// <param name="Region">Where it is in the picture.</param>
    /// <param name="ToLowerLeft">The way from the corner of its ground to that of its picture, in tiles.</param>
    /// <param name="Size">The width and the height in tiles.</param>
    private readonly record struct ReadyThing(PixelRegion Region, Vector2 ToLowerLeft, Vector2 Size);
}

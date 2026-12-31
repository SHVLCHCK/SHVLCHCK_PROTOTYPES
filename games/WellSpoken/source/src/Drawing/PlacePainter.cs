// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Games.WellSpoken.Showing;
using Shvlchck.Graphics;
using Shvlchck.Particles;

namespace Shvlchck.Games.WellSpoken.Drawing;

/// <summary>Draws a painted place: its layers, which move against each other a little, its things, its lamps and what flies through its air.</summary>
internal sealed class PlacePainter : IDisposable
{
    /// <summary>Between two layers of a painted place there is room for things and for the air.</summary>
    private const int DrawLayersPerLayer = 3;

    private readonly GameFiles files;
    private readonly PlainShapes shapes;
    private readonly SpriteSheet things;
    private readonly Dictionary<string, IReadOnlyList<ScrollingBackground>> pictures = new(StringComparer.Ordinal);

    /// <exception cref="ShvlchckException">Thrown when a picture is missing or damaged.</exception>
    public PlacePainter(GameData data, GameFiles files, PlainShapes shapes, GraphicsDevice graphics)
    {
        this.files = files;
        this.shapes = shapes;
        things = new SpriteSheet(
            graphics.CreateTexture(Image.Load(data, files.Scenery.ThingsPicture), TextureFilter.Pixelated), pixelsPerUnit: 1f);

        foreach ((string name, PaintedPlace place) in files.Scenery.Pictures)
        {
            pictures.Add(name, [.. place.Layers.Select(layer => new ScrollingBackground(
                [new BackgroundLayer(Image.Load(data, layer.Picture), layer.Speed)], pixelsPerUnit: 1f, graphics))]);
        }
    }

    /// <summary>Frees the pictures on the graphics card.</summary>
    public void Dispose()
    {
        things.Texture.Dispose();

        foreach (ScrollingBackground picture in pictures.Values.SelectMany(layers => layers))
        {
            picture.Dispose();
        }
    }

    /// <summary>Draws the place without its people.</summary>
    /// <param name="frame">Where to draw.</param>
    /// <param name="show">What the place looks like now.</param>
    /// <param name="camera">Where the view is.</param>
    /// <param name="view">The middle of the lower edge of the view.</param>
    /// <param name="blend">How far the picture is from the step before to the last one, from 0 to 1.</param>
    public void Draw(Frame frame, PlaceShow show, Camera camera, Vector2 view, float blend)
    {
        if (show.Place is not StoryPlace place)
        {
            return;
        }

        IReadOnlyList<PaintedLayer> layers = files.Scenery.Pictures[place.Picture].Layers;
        IReadOnlyList<ScrollingBackground> drawn = pictures[place.Picture];

        // In a high window there is more above the picture. In a room that is its ceiling, and not the sky in its window.
        frame.Clear(drawn[FindHighest(drawn)].Air);

        for (int index = 0; index < layers.Count; index++)
        {
            int nearness = layers[index].IsInFront ? DrawLayers.InFront : 0;
            drawn[index].Draw(frame, camera, nearness + (index * DrawLayersPerLayer));
        }

        for (int index = 0; index < show.Things.Count; index++)
        {
            ShownThing thing = show.Things[index];
            DrawThing(frame, show, thing, FindLayerPlace(layers[thing.Painted.Layer].Speed, view), index, blend);
        }

        for (int index = 0; index < show.Air.Count; index++)
        {
            ShownAir air = show.Air[index];
            bool isOutside = air.Stream.IsOutside == true;
            Vector2 offset = isOutside ? view * new Vector2(1f - layers[0].Speed, 1f) : new Vector2(0f, view.Y);
            int layer = isOutside ? DrawLayersPerLayer - 1 : DrawLayers.Air;
            DrawParticles(frame, air.Cloud, offset, air.Stream.Length ?? 1f, layer, blend);
        }

        DrawParticles(frame, show.Pieces, new Vector2(0f, view.Y), length: 1f, DrawLayers.Pieces, blend);
    }

    /// <summary>Finds the nearest layer that covers what is behind it up to its upper edge.</summary>
    private static int FindHighest(IReadOnlyList<ScrollingBackground> layers)
    {
        int highest = layers.Count - 1;

        while (highest > 0 && layers[highest].Air.Alpha < 1f)
        {
            highest--;
        }

        return highest;
    }

    /// <summary>Finds where the middle of the lower edge of a layer is. What moves along with the view seems to be far away.</summary>
    private static Vector2 FindLayerPlace(float speed, Vector2 view)
    {
        return view * (1f - speed);
    }

    private void DrawThing(Frame frame, PlaceShow show, ShownThing thing, Vector2 layerPlace, int number, float blend)
    {
        float presence = Math.Clamp(thing.Presence.Get(blend), 0f, 1f);
        PaintedThing painted = thing.Painted;
        Vector2 lower = layerPlace + new Vector2(thing.X.Get(blend), thing.Y.Get(blend));
        Vector3 middle = new(lower.X, lower.Y + (painted.Height / 2f), 0f);
        frame.Draw(new Sprite(things)
        {
            Region = painted.GetRegion(show.Seconds),
            Position = middle,
            Tint = Color.White with { Alpha = presence },
            Glow = new Glow(thing.Use.Shine ?? 0f, thing.Use.Halo ?? 0f),
            Layer = (painted.Layer * DrawLayersPerLayer) + 1,
        });

        if (thing.Use.Lamp is LampOnThing lamp)
        {
            frame.Draw(new Lamp(lamp.Reach)
            {
                Position = middle,
                Color = lamp.Color,
                Strength = lamp.Strength * presence * show.GetFlicker(lamp.Flicker ?? 0f, number),
            });
        }
    }

    private void DrawParticles(Frame frame, ParticleCloud cloud, Vector2 offset, float length, int layer, float blend)
    {
        for (int index = 0; index < cloud.Count; index++)
        {
            Sprite sprite = cloud.CreateSprite(index, shapes.White, blend);
            frame.Draw(sprite with
            {
                Position = sprite.Position + new Vector3(offset, 0f),
                Size = sprite.Size!.Value * new Vector2(1f, length),
                Layer = layer,
            });
        }
    }
}

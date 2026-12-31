// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Games.WellSpoken.Showing;
using Shvlchck.Graphics;

namespace Shvlchck.Games.WellSpoken.Drawing;

/// <summary>Draws the jars that stand in front of the people, with their wax, the light of their voice, and their two halves in the end.</summary>
internal sealed class JarPainter : IDisposable
{
    /// <summary>Where the wax flies when it comes off, in pixels.</summary>
    private static readonly Vector2 WaxFlight = new(56f, 26f);

    private readonly JarsFile style;
    private readonly IReadOnlyDictionary<string, PaintedJar> jars;
    private readonly SpriteSheet sheet;

    /// <exception cref="ShvlchckException">Thrown when the picture is missing or damaged.</exception>
    public JarPainter(GameData data, GameFiles files, GraphicsDevice graphics)
    {
        style = files.Jars;
        jars = files.Scenery.Jars;
        sheet = new SpriteSheet(
            graphics.CreateTexture(Image.Load(data, files.Scenery.JarsPicture), TextureFilter.Pixelated), pixelsPerUnit: 1f);
    }

    /// <summary>Frees the picture on the graphics card.</summary>
    public void Dispose()
    {
        sheet.Texture.Dispose();
    }

    /// <summary>Draws a jar.</summary>
    /// <param name="frame">Where to draw.</param>
    /// <param name="name">The name of the jar.</param>
    /// <param name="jar">What happens to it.</param>
    /// <param name="foot">The middle of its lower edge.</param>
    /// <param name="presence">How much of it can be seen, from 0 to 1.</param>
    /// <param name="blend">How far the picture is from the step before to the last one, from 0 to 1.</param>
    public void Draw(Frame frame, string name, ShownJar jar, Vector2 foot, float presence, float blend)
    {
        PaintedJar painted = jars[name];
        float glow = Math.Clamp(jar.Glow.Get(blend), 0f, 1f);

        if (jar.IsBroken)
        {
            float apart = jar.Apart.Get(blend);
            Vector2 down = new(0f, -style.Breaking.Down * apart);
            Vector2 aside = new(style.Breaking.Aside * apart, 0f);
            DrawPart(frame, painted, painted.LeftHalf, foot + down - aside, presence);
            DrawPart(frame, painted, painted.RightHalf, foot + down + aside, presence);
        }
        else
        {
            float waxAway = Math.Clamp(jar.WaxAway.Get(blend), 0f, 1f);
            DrawPart(frame, painted, painted.Body, foot, presence);
            DrawPart(frame, painted, painted.Glow, foot, presence * glow, new Glow(1f, style.VoiceLight.Halo * glow));
            DrawPart(frame, painted, painted.Seal, foot + jar.WaxShift + (WaxFlight * waxAway), presence * (1f - waxAway));
        }

        LampOnThing lamp = style.VoiceLight.Lamp;
        frame.Draw(new Lamp(lamp.Reach)
        {
            Position = new Vector3(foot.X, foot.Y + painted.OpeningY, 0f),
            Color = lamp.Color,
            Strength = lamp.Strength * glow * presence,
        });
    }

    private void DrawPart(Frame frame, PaintedJar jar, PixelPlace part, Vector2 foot, float alpha, Glow glow = default)
    {
        if (alpha <= 0f)
        {
            return;
        }

        frame.Draw(new Sprite(sheet)
        {
            Region = jar.GetRegion(part),
            Position = new Vector3(foot.X, foot.Y + (jar.Height / 2f), 0f),
            Tint = Color.White with { Alpha = alpha },
            Glow = glow,
            Layer = DrawLayers.Jars,
        });
    }
}

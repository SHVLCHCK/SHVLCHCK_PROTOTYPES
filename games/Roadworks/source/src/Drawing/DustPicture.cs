// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Graphics;
using Shvlchck.Particles;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Draws dust as soft round spots that grow and fade.</summary>
internal sealed class DustPicture : IDisposable
{
    private const int TextureSize = 48;

    private readonly DustLook look;
    private readonly Texture spot;
    private readonly SpriteSheet sheet;

    public DustPicture(GraphicsDevice graphics, DustLook look)
    {
        this.look = look;
        spot = graphics.CreateTexture(CreateSpot());
        sheet = new SpriteSheet(spot, pixelsPerUnit: TextureSize);
    }

    public void Dispose()
    {
        spot.Dispose();
    }

    public void Draw(Frame frame, ParticleCloud puffs, float blend)
    {
        for (int index = 0; index < puffs.Count; index++)
        {
            // A real cloud grows fast at first and then slowly.
            float grown = MathF.Sqrt(puffs.Particles[index].Share);
            Sprite sprite = puffs.CreateSprite(index, sheet, blend);
            frame.Draw(sprite with { Size = new Vector2(float.Lerp(look.Size, look.EndSize, grown)) });
        }
    }

    /// <summary>A white spot that is solid in its middle and gone at its edge.</summary>
    private static Image CreateSpot()
    {
        Image image = new(TextureSize, TextureSize);

        for (int y = 0; y < TextureSize; y++)
        {
            for (int x = 0; x < TextureSize; x++)
            {
                Vector2 place = (new Vector2(x + 0.5f, y + 0.5f) / TextureSize * 2f) - Vector2.One;
                float solid = MathF.Max(1f - place.LengthSquared(), 0f);
                image.SetPixel(x, y, Color.White with { Alpha = solid * solid });
            }
        }

        return image;
    }
}

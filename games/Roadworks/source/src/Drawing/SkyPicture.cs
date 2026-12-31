// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Art;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>A sky with its clouds, its light and its haze.</summary>
internal sealed class SkyPicture : IDisposable
{
    private const int Seed = 5;

    private readonly Sky sky;
    private readonly Haze haze;
    private readonly Light light;
    private readonly Texture white;

    /// <summary>The clouds, or null when the sky has none.</summary>
    private readonly Mesh? clouds;

    /// <param name="graphics">The graphics card.</param>
    /// <param name="white">A white texture.</param>
    /// <param name="look">What the sky looks like.</param>
    public SkyPicture(GraphicsDevice graphics, Texture white, SkyLook look)
    {
        this.white = white;
        sky = new Sky
        {
            TopColor = look.Top,
            HorizonColor = look.Horizon,
            GroundColor = look.Below,
            HorizonDegrees = look.HorizonDegrees,
        };
        haze = new Haze { StartDistance = look.Haze.Start, HalfDistance = look.Haze.Half, MostHaze = look.Haze.Most };
        light = CreateLight(look.Light);
        clouds = look.Clouds.Count > 0 ? graphics.CreateMesh(CreateClouds(look.Clouds)) : null;
    }

    public void Dispose()
    {
        clouds?.Dispose();
    }

    public void Draw(Frame frame)
    {
        frame.UseSky(sky);
        frame.UseHaze(haze);
        frame.UseLight(light);

        if (clouds is not null)
        {
            // Clouds are so far away that the haze would hide them. Their colors already are those of the sky.
            frame.Draw(new MeshInstance(clouds, white) { IsLit = false, HasHaze = false });
        }
    }

    /// <summary>Builds flat heaps of balls, evenly spread over the sky.</summary>
    public static MeshData CreateClouds(CloudLook look)
    {
        const float NearestShare = 0.25f;
        ShapeBuilder shape = new();
        RandomNumbers random = new(Seed);

        for (int cloud = 0; cloud < look.Count; cloud++)
        {
            // The square root spreads them evenly over the area, and not over the distance.
            float distance = look.Distance * MathF.Sqrt(random.NextFloat(NearestShare * NearestShare, 1f));
            (float sine, float cosine) = MathF.SinCos((cloud + random.NextFloat(0f, 0.8f)) * MathF.Tau / look.Count * 5f);
            Vector3 middle = new(cosine * distance, look.Height * random.NextFloat(0.8f, 1.2f), sine * distance);
            float width = look.Width * random.NextFloat(0.6f, 1.3f);
            int balls = random.NextInteger(4, 7);

            for (int ball = 0; ball < balls; ball++)
            {
                float share = ((ball + 0.5f) / balls) - 0.5f;
                float radius = width * 0.24f * (1.3f - (MathF.Abs(share) * 1.7f)) * random.NextFloat(0.8f, 1.2f);
                Vector3 step = new(-sine * share * width, radius * 0.32f, cosine * share * width);
                shape.AddBall(
                    middle + step + new Vector3(0f, 0f, random.NextFloat(-0.1f, 0.1f) * width),
                    new Vector3(radius, radius * 0.55f, radius),
                    look.Bottom,
                    look.Top,
                    sides: 10);
            }
        }

        return shape.CreateMesh();
    }

    private static Light CreateLight(LightLook look)
    {
        return new Light
        {
            // The file says where the light is, and the engine wants to know where it goes.
            Direction = -new Vector3(look.Right, look.Up, look.Near),
            Color = look.Color,
            Strength = look.Strength,
            AmbientColor = look.AmbientColor,
            AmbientStrength = look.AmbientStrength,
            ShadowDistance = look.ShadowDistance,
        };
    }
}

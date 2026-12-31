// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Particles;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Lets bursts of little squares begin on the ground of an area.</summary>
/// <param name="mostAtOnce">The most squares at once.</param>
/// <param name="pixelsPerTile">How many pixels of the art are one tile.</param>
internal sealed class BurstMaker(int mostAtOnce, int pixelsPerTile)
{
    private const int Seed = 1;

    /// <summary>The slowest and shortest ones have this part of the full values, so that a burst is a cloud and not a ring.</summary>
    private const float LeastShare = 0.4f;

    /// <summary>Its own, because the numbers of the game must stay the same with and without effects.</summary>
    private readonly RandomNumbers random = new(Seed);

    /// <summary>Gets the squares that fly now.</summary>
    public ParticleCloud Cloud { get; } = new(mostAtOnce, ParticleView.FromAbove);

    /// <summary>Starts a burst.</summary>
    /// <param name="burst">What it looks like.</param>
    /// <param name="ground">Where it begins on the ground, in tiles.</param>
    public void Add(Burst burst, Vector2 ground)
    {
        for (int number = 0; number < burst.Count && !Cloud.IsFull; number++)
        {
            Vector2 start = ground + new Vector2(random.NextFloat(-burst.Spread, burst.Spread), 0f);
            float direction = random.NextFloat(0f, MathF.Tau);
            float speed = burst.Speed * random.NextFloat(LeastShare, 1f);

            // The view is slanted, so a circle on the ground looks half as deep as it is wide.
            Vector2 velocity = new(MathF.Cos(direction) * speed, MathF.Sin(direction) * speed * 0.5f);
            float upward = burst.UpwardSpeed * random.NextFloat(LeastShare, 1f);

            Cloud.Add(new Particle(burst.Seconds * random.NextFloat(LeastShare, 1f))
            {
                Position = ParticleCloud.GetPlace(start),
                Velocity = ParticleCloud.GetPlace(velocity, upward),
                Gravity = burst.Gravity,
                Ground = 0f,
                Size = (float)burst.Pixels / pixelsPerTile,
                Color = number % 2 == 1 ? burst.OtherColor ?? burst.Color : burst.Color,
            });
        }
    }
}

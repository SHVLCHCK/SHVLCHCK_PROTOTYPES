// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Particles;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Lets bursts of little squares begin in a level.</summary>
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
    public ParticleCloud Cloud { get; } = new(mostAtOnce, ParticleView.Flat);

    /// <summary>Starts a burst.</summary>
    /// <param name="burst">What it looks like.</param>
    /// <param name="place">Where it begins, in tiles.</param>
    public void Add(Burst burst, Vector2 place)
    {
        for (int number = 0; number < burst.Count && !Cloud.IsFull; number++)
        {
            Vector2 start = place + new Vector2(random.NextFloat(-burst.Spread, burst.Spread), 0f);
            Vector2 velocity = new(
                random.NextFloat(-burst.Speed, burst.Speed), burst.UpwardSpeed * random.NextFloat(LeastShare, 1f));

            Cloud.Add(new Particle(burst.Seconds * random.NextFloat(LeastShare, 1f))
            {
                Position = new Vector3(start, 0f),
                Velocity = new Vector3(velocity, 0f),
                Gravity = burst.Gravity,
                Size = (float)burst.Pixels / pixelsPerTile,
                Color = number % 2 == 1 ? burst.OtherColor ?? burst.Color : burst.Color,
                Fade = ParticleFade.Late,
            });
        }
    }
}

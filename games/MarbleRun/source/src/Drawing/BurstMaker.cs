// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Particles;

namespace Shvlchck.Games.MarbleRun.Drawing;

/// <summary>Lets bursts of little pictures begin in the course.</summary>
/// <param name="mostAtOnce">The most little pictures at once.</param>
internal sealed class BurstMaker(int mostAtOnce)
{
    /// <summary>The slowest ones have this part of the full speed, so that a burst is a cloud and not a ring.</summary>
    private const float SlowestShare = 0.4f;

    private const int Seed = 1;

    /// <summary>Its own, because the numbers of the game must stay the same with and without effects.</summary>
    private readonly RandomNumbers random = new(Seed);

    /// <summary>Gets what flies now.</summary>
    public ParticleCloud Cloud { get; } = new(mostAtOnce, ParticleView.Space);

    /// <summary>Starts a burst.</summary>
    /// <param name="burst">What it looks like.</param>
    /// <param name="place">Where it begins.</param>
    public void Add(Burst burst, Vector3 place)
    {
        for (int number = 0; number < burst.Count && !Cloud.IsFull; number++)
        {
            (float sine, float cosine) = MathF.SinCos(random.NextFloat(0f, MathF.Tau));
            float speed = burst.Speed * random.NextFloat(SlowestShare, 1f);
            float upwardSpeed = burst.UpwardSpeed * random.NextFloat(SlowestShare, 1f);

            Cloud.Add(new Particle(burst.Seconds)
            {
                Position = place,
                Velocity = new Vector3(cosine * speed, upwardSpeed, sine * speed),
                Gravity = burst.Gravity,
                Size = burst.Size,
                EndSize = burst.EndSize,
                Color = burst.Color,
                Fade = ParticleFade.Even,
                Region = burst.Part.Pixels,
            });
        }
    }
}

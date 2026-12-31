// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Particles;

namespace Shvlchck.Games.WellSpoken.Showing;

/// <summary>One thing that flies or falls through the air, such as snow. Its places are in the view, from the middle of its lower edge.</summary>
internal sealed class ShownAir
{
    private const int MostAtOnce = 400;

    private readonly ParticleMaker maker;
    private readonly RandomNumbers random;

    public ShownAir(string name, AirStream stream, int seed)
    {
        Name = name;
        Stream = stream;
        maker = new ParticleMaker(new ParticleCloud(MostAtOnce, ParticleView.Flat), seed);
        random = new RandomNumbers(seed + 1000);
    }

    public string Name { get; }

    public AirStream Stream { get; }

    public ParticleCloud Cloud => maker.Cloud;

    /// <summary>Chooses a place in an area.</summary>
    public static Vector3 ChoosePlace(AirArea area, RandomNumbers random)
    {
        return new Vector3(area.Left + (random.NextFloat() * area.Width), area.Bottom + (random.NextFloat() * area.Height), 0f);
    }

    /// <summary>Moves everything, and lets new ones begin.</summary>
    /// <param name="seconds">The length of the step.</param>
    /// <param name="share">Which part of the usual number begins. 0 lets the air get empty.</param>
    public void Step(float seconds, float share)
    {
        Cloud.Step(seconds);

        for (int left = share > 0f ? maker.CountNew(Stream.Look, seconds, share) : 0; left > 0; left--)
        {
            maker.Add(Stream.Look, ChoosePlace(Stream.From, random), new Vector3(Stream.Wind ?? 0f, 0f, 0f));
        }
    }
}

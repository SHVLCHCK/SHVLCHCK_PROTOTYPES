// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Cars;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Particles;
using Shvlchck.Physics;

namespace Shvlchck.Games.Roadworks.Effects;

/// <summary>Raises dust and smoke behind the wheels of all cars.</summary>
internal sealed class DustCloud
{
    private const int Seed = 1;

    /// <summary>Below this speed, in meters per second, wheels raise nothing.</summary>
    private const float SlowestSpeed = 3f;

    /// <summary>How much more a wheel raises when it slips a lot.</summary>
    private const float SlipStrength = 1.5f;

    /// <summary>How much of its speed a puff loses in one second.</summary>
    private const float Slowing = 2.2f;

    /// <summary>How fast a puff appears, as a share of its time. Without it, puffs would pop up.</summary>
    private const float AppearingShare = 0.08f;

    private readonly DustLook look;
    private readonly SurfaceFinder surfaces;

    /// <summary>Its own, because the numbers of the race must stay the same with and without dust.</summary>
    private readonly RandomNumbers random = new(Seed);

    public DustCloud(DustLook look, RoadsFile roads)
    {
        this.look = look;
        Puffs = new ParticleCloud(look.Most, ParticleView.Space);
        surfaces = new SurfaceFinder(roads);
    }

    /// <summary>Gets all puffs that there are now.</summary>
    public ParticleCloud Puffs { get; }

    /// <summary>Lets the wheels of a car raise dust, or smoke when they slide on a hard road.</summary>
    public void Raise(Car car, float seconds)
    {
        float speed = car.Body.Velocity.Length();

        if (speed < SlowestSpeed)
        {
            return;
        }

        for (int index = 0; index < car.Wheels.Count; index++)
        {
            Wheel wheel = car.Wheels[index];

            if (wheel.Ground is SurfaceMaterial ground)
            {
                (Color color, float amount) = GetDust(ground, wheel.Slip, speed);

                if (!Puffs.IsFull && random.NextFloat() < look.PerSecond * amount * seconds)
                {
                    Add(car, wheel, color);
                }
            }
        }
    }

    private (Color Color, float Amount) GetDust(SurfaceMaterial ground, float slip, float speed)
    {
        float speedShare = MathF.Min(speed / look.FullSpeed, 1f);

        if (surfaces.Find(ground)?.DustColor is Color dust)
        {
            return (dust, MathF.Min(speedShare * (0.35f + (slip * SlipStrength)), 1f));
        }

        return (look.Smoke, slip > look.SmokeSlip ? speedShare : 0f);
    }

    private void Add(Car car, Wheel wheel, Color color)
    {
        Vector3 place = car.Body.GetPlace(wheel.PlaceInCar);
        Vector3 down = car.Body.GetDirection(-Vector3.UnitY);
        Vector3 aside = new(random.NextFloat(-0.6f, 0.6f), random.NextFloat(0f, 0.6f), random.NextFloat(-0.6f, 0.6f));
        Vector3 position = place + (down * 0.3f) + (aside * 0.3f);
        float strength = look.Strength * random.NextFloat(0.6f, 1f);

        Puffs.Add(new Particle(look.Seconds)
        {
            Position = position,
            Velocity = (car.Body.Velocity * look.SpeedShare) + aside,
            Drift = new Vector3(0f, look.Rising, 0f),
            Slowing = Slowing,
            Size = look.Size,
            Color = color with { Alpha = strength },
            Turn = random.NextFloat(0f, MathF.Tau),
            Fade = ParticleFade.Early,
            AppearShare = AppearingShare,
        });
    }
}

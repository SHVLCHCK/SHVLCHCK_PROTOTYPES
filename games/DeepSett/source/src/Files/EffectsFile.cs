// 261226_code
// 261226_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of <c>effects.json</c>: the dust, earth and sparks that fly. Sizes and speeds are in tiles.</summary>
internal sealed record EffectsFile
{
    public const string FileName = "effects.json";

    public static DataFormat<EffectsFile> Format { get; } = new(
        "effects", version: 1, "The little squares that fly when something happens. Distances are in tiles.", DeepSettJson.Default.EffectsFile);

    [DataValue("The most squares at once. More are left out.", Minimum = 0, Maximum = 10000)]
    public required int MostAtOnce { get; init; }

    [DataValue("From which speed her steps raise dust, in tiles each second.", Minimum = 0, Maximum = 100)]
    public required float DustFromTilesPerSecond { get; init; }

    [DataValue("The time from one puff of dust behind the charging badger to the next, in seconds.", Minimum = 0.02, Maximum = 2)]
    public required float SecondsBetweenTrail { get; init; }

    [DataValue("A step while she runs.")]
    public required Burst Step { get; init; }

    [DataValue("She begins to roll.")]
    public required Burst Roll { get; init; }

    [DataValue("The blade goes into the ground.")]
    public required Burst Dig { get; init; }

    [DataValue("The earth flies off the blade.")]
    public required Burst Throw { get; init; }

    [DataValue("The shovel hits something.")]
    public required Burst Hit { get; init; }

    [DataValue("An enemy is beaten.")]
    public required Burst EnemyBeaten { get; init; }

    [DataValue("Something hurts her.")]
    public required Burst Hurt { get; init; }

    [DataValue("Something runs into a wall, or the badger gets stuck.")]
    public required Burst Crash { get; init; }

    [DataValue("Behind the badger while it charges.")]
    public required Burst Trail { get; init; }

    [DataValue("The badger digs in, or bursts up.")]
    public required Burst Upheaval { get; init; }

    [DataValue("She gets an item, or rests at a fire.")]
    public required Burst Sparkle { get; init; }
}

/// <summary>Squares that fly apart from one place and fall.</summary>
internal sealed record Burst
{
    [DataValue("The color.")]
    public required Color Color { get; init; }

    [DataValue("The color of every second square. Without it, all have one color.")]
    public Color? OtherColor { get; init; }

    [DataValue("How many squares.", Minimum = 1, Maximum = 200)]
    public required int Count { get; init; }

    [DataValue("How wide and high a square is, in pixels of the art.", Minimum = 1, Maximum = 16)]
    public required int Pixels { get; init; }

    [DataValue("The longest that a square lasts, in seconds.", Minimum = 0.05, Maximum = 10)]
    public required float Seconds { get; init; }

    [DataValue("How far from the place they begin, to each side.", Minimum = 0, Maximum = 10)]
    public required float Spread { get; init; }

    [DataValue("The fastest that they move over the ground, in tiles each second.", Minimum = 0, Maximum = 50)]
    public required float Speed { get; init; }

    [DataValue("The fastest that they fly up, in tiles each second.", Minimum = 0, Maximum = 50)]
    public required float UpwardSpeed { get; init; }

    [DataValue("How fast they get faster downward, in tiles each second.", Minimum = 0, Maximum = 100)]
    public required float Gravity { get; init; }
}

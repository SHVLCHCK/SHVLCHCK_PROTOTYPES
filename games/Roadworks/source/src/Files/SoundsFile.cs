// 261227_code
// 261227_documentation
using Shvlchck.Audio;
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>sounds/sounds.json</c>: what is heard, how loud and how high.</summary>
internal sealed record SoundsFile
{
    public const string FileName = "sounds/sounds.json";

    public static DataFormat<SoundsFile> Format { get; } = new(
        "sounds", version: 1, "The sounds of the game.", RoadworksJson.Default.SoundsFile);

    [DataValue("The engine of the player's car.")]
    public required EngineSounds Engine { get; init; }

    [DataValue("The engines of the other cars.")]
    public required OtherEngineSounds OtherCars { get; init; }

    [DataValue("The tires of the player's car.")]
    public required TireSounds Tires { get; init; }

    [DataValue("What the player's car hits.")]
    public required HitSettings Hits { get; init; }

    [DataValue("A sound for each thing that happens.")]
    public required EventSounds Events { get; init; }

    [DataValue("How loud the cars are behind the results of a race, as a part of their volume.", Minimum = 0, Maximum = 1)]
    public required float ResultsShare { get; init; }

    /// <summary>Finds the mistakes that the schema cannot express.</summary>
    /// <exception cref="ShvlchckException">Thrown when two numbers are the wrong way around.</exception>
    public static SoundsFile Read(GameData data)
    {
        SoundsFile file = data.Read(FileName, Format);
        ThrowIfNotAbove(file.Tires.FullSpeed, file.Tires.SlowestSpeed, "'tires.fullSpeed'", "'tires.slowestSpeed'");
        ThrowIfNotAbove(file.Tires.FullSlip, file.Tires.SmallestSlip, "'tires.fullSlip'", "'tires.smallestSlip'");
        ThrowIfNotAbove(file.Hits.StrongestHit, file.Hits.WeakestHit, "'hits.strongestHit'", "'hits.weakestHit'");
        return file;
    }

    private static void ThrowIfNotAbove(float larger, float smaller, string largerName, string smallerName)
    {
        if (larger <= smaller)
        {
            throw DataMistake.In(FileName, $"{largerName} is {larger}, but it must be more than {smallerName}, which is {smaller}.");
        }
    }
}

/// <summary>How an engine follows the speed, the gear and the throttle.</summary>
internal sealed record EngineSounds
{
    [DataValue("The sound that is always there. It repeats, so its end has to fit to its beginning.")]
    public required SoundEntry Running { get; init; }

    [DataValue("The sound that joins it while the engine pulls. It repeats too.")]
    public required SoundEntry Pulling { get; init; }

    [DataValue("How high both sound when the engine would stand still. 1 is as in the files, and 0.5 is one octave lower.", Minimum = 0.125, Maximum = 8)]
    public required float LowestPitch { get; init; }

    [DataValue(
        "How high both sound at the top speed of a gear. Above 1, very bright sounds get false tones, so files for high pitches need "
            + "low tones.",
        Minimum = 0.125,
        Maximum = 8)]
    public required float HighestPitch { get; init; }

    [DataValue("How fast the engine turns when the car stands, from 0 to 1. 1 is the top speed of a gear.", Minimum = 0, Maximum = 1)]
    public required float IdleRevs { get; init; }

    [DataValue("How fast it turns at least with the full throttle, so that it does not begin at the bottom when the car drives off.", Minimum = 0, Maximum = 1)]
    public required float LaunchRevs { get; init; }

    [DataValue("How fast it turns with the full throttle when nothing holds it: in the countdown and in the air.", Minimum = 0, Maximum = 1)]
    public required float FreeRevs { get; init; }

    [DataValue("How long it needs for most of the way to another speed, in seconds. It makes a new gear sound soft.", Minimum = 0, Maximum = 5)]
    public required float SecondsToTurn { get; init; }

    [DataValue("How long the pulling sound needs for most of the way to its volume.", Minimum = 0, Maximum = 5)]
    public required float SecondsToPull { get; init; }

    [DataValue("How loud the engine is when it would stand still, as a part of its volume at the top speed of a gear.", Minimum = 0, Maximum = 1)]
    public required float SlowShare { get; init; }
}

/// <summary>The engines of the other cars. They turn like the player's.</summary>
internal sealed record OtherEngineSounds
{
    [DataValue("Their sound, beside the player. It repeats.")]
    public required SoundEntry Sound { get; init; }

    [DataValue("From this distance on, a car is silent, in meters.", Minimum = 1, Maximum = 10000)]
    public required float FarthestDistance { get; init; }

    [DataValue("How far to the side a car beside the player is heard. 0 is always in the middle, and 1 is only on that side.", Minimum = 0, Maximum = 1)]
    public required float SideWidth { get; init; }

    [DataValue(
        "How much higher each car sounds than the one before, as a part of its pitch. Without it, several cars sound like one.",
        Minimum = 0,
        Maximum = 1)]
    public required float PitchStep { get; init; }

    [DataValue(
        "How fast sound travels, in meters per second. The real value is 340. With less, a car that drives past changes its pitch "
            + "more.",
        Minimum = 100,
        Maximum = 100000)]
    public required float SoundSpeed { get; init; }
}

/// <summary>The sounds between the tires and the ground.</summary>
internal sealed record TireSounds
{
    [DataValue("Tires that slide on a hard road. It repeats.")]
    public required SoundEntry Sliding { get; init; }

    [DataValue("Tires on loose ground, which is every ground with a 'dustColor' in roads.json. It repeats.")]
    public required SoundEntry Loose { get; init; }

    [DataValue("At this speed and below, both are silent, in meters per second.", Minimum = 0, Maximum = 1000)]
    public required float SlowestSpeed { get; init; }

    [DataValue("At this speed and above, they are as loud and as high as they get.", Minimum = 0, Maximum = 1000)]
    public required float FullSpeed { get; init; }

    [DataValue("With this much slip and below, a hard road is silent. Slip is the speed to the side as a part of the speed ahead.", Minimum = 0, Maximum = 10)]
    public required float SmallestSlip { get; init; }

    [DataValue("With this much slip and above, sliding is as loud as it gets.", Minimum = 0, Maximum = 10)]
    public required float FullSlip { get; init; }

    [DataValue("How loud loose ground is without any slip, as a part of its volume.", Minimum = 0, Maximum = 1)]
    public required float RollingShare { get; init; }

    [DataValue("How high they sound at the slowest speed.", Minimum = 0.125, Maximum = 8)]
    public required float LowestPitch { get; init; }

    [DataValue("How high they sound at the full speed.", Minimum = 0.125, Maximum = 8)]
    public required float HighestPitch { get; init; }

    [DataValue("How long they take from silent to their full volume or back, in seconds.", Minimum = 0, Maximum = 5)]
    public required float FadeSeconds { get; init; }
}

/// <summary>The sounds of hits. The harder a hit is, the louder and deeper it sounds.</summary>
internal sealed record HitSettings
{
    [DataValue("A hit that changes the car's speed by less than this is silent, in meters per second.", Minimum = 0, Maximum = 1000)]
    public required float WeakestHit { get; init; }

    [DataValue("A hit that changes the car's speed by this much or more has the full volume.", Minimum = 0, Maximum = 1000)]
    public required float StrongestHit { get; init; }

    [DataValue("How loud the weakest hit is, as a part of the full volume.", Minimum = 0, Maximum = 1)]
    public required float QuietestShare { get; init; }

    [DataValue("How high the weakest hit sounds.", Minimum = 0.125, Maximum = 8)]
    public required float WeakestPitch { get; init; }

    [DataValue("How high the strongest hit sounds. Less than the weakest one makes hard hits deeper.", Minimum = 0.125, Maximum = 8)]
    public required float StrongestPitch { get; init; }

    [DataValue("How long after a hit the next one of the same kind can be heard, in seconds.", Minimum = 0, Maximum = 5)]
    public required float SecondsBetween { get; init; }

    [DataValue("How far to the side a hit on that side of the car is heard. 0 is always in the middle, and 1 is only on that side.", Minimum = 0, Maximum = 1)]
    public required float SideWidth { get; init; }

    [DataValue("The player's car and another car hit each other.")]
    public required SoundEntry Car { get; init; }

    [DataValue("The car hits a wall, a fence, a tree or a house.")]
    public required SoundEntry Wall { get; init; }

    [DataValue("The body of the car hits the ground, such as after a jump.")]
    public required SoundEntry Ground { get; init; }
}

/// <summary>A sound for each thing that happens.</summary>
internal sealed record EventSounds
{
    [DataValue("A number of the countdown.")]
    public required SoundEntry Countdown { get; init; }

    [DataValue("The start.")]
    public required SoundEntry Go { get; init; }

    [DataValue("The player finishes a lap.")]
    public required SoundEntry Lap { get; init; }

    [DataValue("The player finishes the best lap on this track.")]
    public required SoundEntry BestLap { get; init; }

    [DataValue("The player is at the finish of a race, but not first.")]
    public required SoundEntry Finish { get; init; }

    [DataValue("The player wins a race.")]
    public required SoundEntry Win { get; init; }

    [DataValue("Another line of a menu is selected, or a setting changes.")]
    public required SoundEntry MenuMove { get; init; }

    [DataValue("A line of a menu is chosen, or the player goes back or pauses.")]
    public required SoundEntry MenuSelect { get; init; }
}

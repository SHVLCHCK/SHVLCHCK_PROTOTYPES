// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>What a driver looks like.</summary>
internal sealed record DriverLook
{
    [DataValue("How much larger the driver is than usual. 1 changes nothing.", Minimum = 0.5, Maximum = 1.5)]
    public required float Size { get; init; }

    [DataValue("The shirt.")]
    public required Color Shirt { get; init; }

    [DataValue("The straps over the shirt.")]
    public required Color Straps { get; init; }

    [DataValue("The trousers.")]
    public required Color Trousers { get; init; }

    [DataValue("The boots.")]
    public required Color Boots { get; init; }

    [DataValue("The gloves.")]
    public required Color Gloves { get; init; }

    [DataValue("The skin.")]
    public required Color Skin { get; init; }

    [DataValue("The hair. A helmet hides it.")]
    public required Color Hair { get; init; }

    [DataValue("The band that holds the ponytail.")]
    public required Color HairBand { get; init; }

    [DataValue("Whether the driver wears a helmet in the color of the car. Without one, a ponytail flies in the wind.")]
    public required bool HasHelmet { get; init; }

    [DataValue("The visor of the helmet.")]
    public required Color Visor { get; init; }

    [DataValue("Whether a shovel is strapped to the bars behind the driver.")]
    public required bool HasShovel { get; init; }

    [DataValue("The blade of the shovel.")]
    public required Color ShovelBlade { get; init; }

    [DataValue("Its handle.")]
    public required Color ShovelHandle { get; init; }
}

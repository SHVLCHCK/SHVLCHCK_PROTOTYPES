// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>What the houses made of one surface look like. Which color a house gets depends on where it stands.</summary>
internal sealed record HouseStyle
{
    [DataValue("The colors of the walls. Each house gets one of them.")]
    public required IReadOnlyList<Color> Walls { get; init; }

    [DataValue("The colors of the roofs.")]
    public required IReadOnlyList<Color> Roofs { get; init; }

    [DataValue("The colors of the doors and the shutters.")]
    public required IReadOnlyList<Color> Doors { get; init; }

    [DataValue("The color of the lowest part of the walls.")]
    public required Color Base { get; init; }

    [DataValue("The color of the frames around windows and doors.")]
    public required Color Frames { get; init; }

    [DataValue("The color of the windows.")]
    public required Color Glass { get; init; }

    [DataValue("The color of wooden beams in the walls. Left out, there are none.")]
    public Color? Beams { get; init; }

    [DataValue("The colors of the awnings over shop windows. Left out, there are no shops.")]
    public IReadOnlyList<Color>? Awnings { get; init; }

    [DataValue("How high a floor is.", Minimum = 2, Maximum = 10)]
    public required float FloorHeight { get; init; }

    [DataValue("How far apart the middles of two windows are.", Minimum = 1.5, Maximum = 20)]
    public required float WindowGap { get; init; }

    [DataValue("How wide a window is.", Minimum = 0.4, Maximum = 5)]
    public required float WindowWidth { get; init; }

    [DataValue("How high a window is.", Minimum = 0.4, Maximum = 8)]
    public required float WindowHeight { get; init; }

    [DataValue("How steep the roof is: how far it rises for each meter.", Minimum = 0.1, Maximum = 4)]
    public required float RoofSteepness { get; init; }

    [DataValue("The most that a roof rises, however wide the house is.", Minimum = 0.5, Maximum = 40)]
    public required float MostRoofHeight { get; init; }

    [DataValue("How far the roof goes over the walls.", Minimum = 0, Maximum = 3)]
    public required float RoofOverhang { get; init; }
}

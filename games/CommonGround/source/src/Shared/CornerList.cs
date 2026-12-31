// 261231_code
// 261230_documentation
using Shvlchck.Games.CommonGround.Cellar;
using Shvlchck.Games.CommonGround.Green;
using Shvlchck.Games.CommonGround.Hillside;
using Shvlchck.Games.CommonGround.Lane;
using Shvlchck.Games.CommonGround.Yard;

namespace Shvlchck.Games.CommonGround.Shared;

/// <param name="Name">The word that starts the game right there.</param>
/// <param name="Action">The line of the title screen that leads there.</param>
/// <param name="Create">Makes the corner as it is at the beginning.</param>
internal sealed record CornerEntry(string Name, MenuAction Action, Func<CornerTools, ICorner> Create);

/// <summary>All corners of the game. A new one needs one line here, a line in <c>menus.json</c> and its folder.</summary>
internal static class CornerList
{
    public static IReadOnlyList<CornerEntry> All { get; } =
    [
        new("green", MenuAction.Green, tools => new GreenCorner(tools)),
        new("hillside", MenuAction.Hillside, tools => new HillsideCorner(tools)),
        new("yard", MenuAction.Yard, tools => new YardCorner(tools)),
        new("lane", MenuAction.Lane, tools => new LaneCorner(tools)),
        new("cellar", MenuAction.Cellar, tools => new CellarCorner(tools)),
    ];

    /// <summary>Finds the corner with a name, or gives null.</summary>
    public static CornerEntry? Find(string name)
    {
        return All.FirstOrDefault(corner => corner.Name == name);
    }

    /// <summary>Finds the corner to which a line of a menu leads, or gives null.</summary>
    public static CornerEntry? Find(MenuAction action)
    {
        return All.FirstOrDefault(corner => corner.Action == action);
    }
}

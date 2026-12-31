// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Animating;

/// <summary>The names of the movements in the files of the folder <c>animations</c>. Each one is there for the four sides.</summary>
internal static class MovementNames
{
    public const string Stand = "stand";
    public const string Walk = "walk";
    public const string Strike = "strike";
    public const string Special = "special";
    public const string Hit = "hit";
    public const string Leave = "leave";
    public const string Dazed = "dazed";

    /// <summary>The run of somebody who strikes with it.</summary>
    public const string Charge = "charge";

    /// <summary>The badger is about to charge.</summary>
    public const string Aim = "aim";

    public const string Stuck = "stuck";
    public const string ClimbOut = "climb-out";
    public const string DigIn = "dig-in";
    public const string BurstUp = "burst-up";

    /// <summary>What a thrown thing does.</summary>
    public const string Fly = "fly";

    /// <summary>The moment of a movement at which somebody is struck or helped.</summary>
    public const string HitMoment = "hit";

    /// <summary>The moment of a special at which the shovel enters the ground.</summary>
    public const string SpecialMoment = "special";

    /// <summary>The moment of a special at which the earth leaves the shovel.</summary>
    public const string ThrowMoment = "throw";

    /// <summary>The names are put together only once, because every figure needs one in each step.</summary>
    private static readonly Dictionary<(string Movement, GridDirection Side), string> Names = [];

    private static readonly Lock NamesLock = new();

    /// <summary>Gives the name of a movement to a side, such as <c>walk-left</c>.</summary>
    public static string Get(string movement, GridDirection side)
    {
        lock (NamesLock)
        {
            if (!Names.TryGetValue((movement, side), out string? name))
            {
                name = $"{movement}-{GetSideName(side)}";
                Names.Add((movement, side), name);
            }

            return name;
        }
    }

    private static string GetSideName(GridDirection side)
    {
        return side switch
        {
            GridDirection.Right => "right",
            GridDirection.Left => "left",
            GridDirection.Up => "up",
            GridDirection.Down => "down",
            _ => throw new ArgumentOutOfRangeException(nameof(side), side, "There are four sides."),
        };
    }
}

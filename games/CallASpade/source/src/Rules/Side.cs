// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Rules;

/// <summary>The two who play, named after where they sit at the table.</summary>
internal enum Side
{
    /// <summary>In front of the table, where the player sits.</summary>
    Near,

    /// <summary>Behind the table.</summary>
    Far,
}

internal static class SideExtensions
{
    public const int Count = 2;

    public static Side GetOther(this Side side)
    {
        return side == Side.Near ? Side.Far : Side.Near;
    }
}

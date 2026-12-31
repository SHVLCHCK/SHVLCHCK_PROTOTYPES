// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Finds the pictures that together are the arrow of a way.</summary>
internal static class WayPictures
{
    private static readonly string[] Starts = ["way-start-right", "way-start-left", "way-start-up", "way-start-down"];

    /// <summary>The name says from which side the arrow comes, so the one that points to the right comes from the left.</summary>
    private static readonly string[] Ends = ["way-end-right", "way-end-left", "way-end-up", "way-end-down"];

    /// <summary>All pictures, so that a missing one is found before a battle.</summary>
    public static IEnumerable<string> All =>
        [.. Starts, .. Ends, "way-right-left", "way-up-down", "way-up-right", "way-up-left", "way-down-right", "way-down-left"];

    /// <summary>Finds the picture for one place of a way.</summary>
    /// <param name="before">The place before it, or null at the beginning.</param>
    /// <param name="place">The place.</param>
    /// <param name="after">The place after it, or null at the end.</param>
    /// <returns>The name of the picture, or null for a way of one place, which needs no arrow.</returns>
    public static string? Find(GridPlace? before, GridPlace place, GridPlace? after)
    {
        GridDirection? back = before is GridPlace from ? FindSide(place, from) : null;
        GridDirection? ahead = after is GridPlace to ? FindSide(place, to) : null;

        return (back, ahead) switch
        {
            (null, null) => null,
            (null, GridDirection side) => Starts[(int)side],
            (GridDirection side, null) => Ends[(int)side],
            (GridDirection one, GridDirection other) => FindBetween(one, other),
        };
    }

    private static string FindBetween(GridDirection one, GridDirection other)
    {
        bool isUp = one == GridDirection.Up || other == GridDirection.Up;
        bool isDown = one == GridDirection.Down || other == GridDirection.Down;
        bool isRight = one == GridDirection.Right || other == GridDirection.Right;

        return isUp && isDown ? "way-up-down"
            : isUp ? isRight ? "way-up-right" : "way-up-left"
            : isDown ? isRight ? "way-down-right" : "way-down-left"
            : "way-right-left";
    }

    private static GridDirection FindSide(GridPlace from, GridPlace to)
    {
        return to.Column > from.Column ? GridDirection.Right
            : to.Column < from.Column ? GridDirection.Left
            : to.Row > from.Row ? GridDirection.Up
            : GridDirection.Down;
    }
}

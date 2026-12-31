// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>Decides where a side goes to look for the others when it sees none of them.</summary>
internal static class SearchGoal
{
    /// <summary>
    /// Finds the place. It is where somebody was last seen, or else the middle of what nobody has looked at for the longest time.
    /// </summary>
    /// <param name="start">What the side can imagine of the battle.</param>
    /// <param name="side">The side that looks for the others.</param>
    /// <param name="notes">What it remembers.</param>
    /// <returns>A tile that somebody of the side can get to, or null when there is none or nothing has to be looked for.</returns>
    public static GridPlace? Find(Battle start, Side side, SideNotes notes)
    {
        int first = FindFirst(start, side);

        if (first == Battle.Nobody || SeesSomebody(start, side))
        {
            return null;
        }

        BattleMap map = start.Setup.Map;
        GridPlace from = start.GetPiece(first).Place;
        GridWays ways = new(map.Columns, map.Rows);
        ways.Find(new EmptyGround(start), from, WayTable.NoWay);

        GridPlace[] lastPlaces = [.. notes.LastPlaces.Where(ways.IsReached)];
        return lastPlaces.Length > 0
            ? lastPlaces.MinBy(ways.GetSteps)
            : FindLeastKnown(ways.Reached, notes, start.Round);
    }

    private static int FindFirst(Battle battle, Side side)
    {
        for (int piece = 0; piece < battle.PieceCount; piece++)
        {
            if (battle.GetSide(piece) == side && battle.GetPiece(piece).IsHere)
            {
                return piece;
            }
        }

        return Battle.Nobody;
    }

    private static bool SeesSomebody(Battle battle, Side side)
    {
        return Enumerable.Range(0, battle.PieceCount).Any(piece => battle.GetSide(piece) != side && battle.GetPiece(piece).IsHere);
    }

    private static GridPlace? FindLeastKnown(ReadOnlySpan<GridPlace> places, SideNotes notes, int round)
    {
        long columns = 0;
        long rows = 0;
        long ages = 0;

        foreach (GridPlace place in places)
        {
            // Tiles that were not seen for a long time count much more than others, so that the middle is not where everybody stands.
            long age = round - notes.GetLastSeenInRound(place);
            long weight = age * age;
            columns += weight * place.Column;
            rows += weight * place.Row;
            ages += weight;
        }

        if (ages == 0)
        {
            return null;
        }

        GridPlace middle = new((int)(columns / ages), (int)(rows / ages));
        GridPlace? nearest = null;

        foreach (GridPlace place in places)
        {
            if (notes.GetLastSeenInRound(place) < round && (nearest is not GridPlace best || place.GetStepsTo(middle) < best.GetStepsTo(middle)))
            {
                nearest = place;
            }
        }

        return nearest;
    }
}

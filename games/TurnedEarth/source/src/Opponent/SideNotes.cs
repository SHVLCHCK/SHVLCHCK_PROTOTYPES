// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>
/// What a side has to remember to look for somebody: when it last saw each tile, and where it last saw each of the others. It is
/// written only from the views of this side, so nothing hidden gets into it.
/// </summary>
internal sealed class SideNotes
{
    private readonly int[] lastSeenInRound;
    private readonly int columns;

    /// <summary>Where each of the others was last seen, by their number.</summary>
    private readonly SortedDictionary<int, GridPlace> lastPlaces = [];

    public SideNotes(SideView view)
    {
        columns = view.Columns;
        lastSeenInRound = new int[view.Columns * view.Rows];
        Update(view);
    }

    /// <summary>
    /// Where the others were last seen who are not in sight now, as long as nobody has looked there again. They come in the order of
    /// their numbers.
    /// </summary>
    public IEnumerable<GridPlace> LastPlaces => lastPlaces.Values;

    /// <summary>The round in which each tile was last seen, for saving.</summary>
    public IReadOnlyList<int> LastSeenInRounds => lastSeenInRound;

    /// <summary>Where each of the others was last seen, by their numbers, for saving.</summary>
    public IReadOnlyDictionary<int, GridPlace> LastPlacesByNumber => lastPlaces;

    /// <summary>Takes over what was saved, instead of what it has written down.</summary>
    /// <exception cref="ArgumentException">Thrown when it was saved for another map.</exception>
    public void Restore(IReadOnlyList<int> rounds, IEnumerable<KeyValuePair<int, GridPlace>> places)
    {
        if (rounds.Count != lastSeenInRound.Length)
        {
            throw new ArgumentException("The notes were saved for another map.", nameof(rounds));
        }

        for (int tile = 0; tile < rounds.Count; tile++)
        {
            lastSeenInRound[tile] = rounds[tile];
        }

        lastPlaces.Clear();

        foreach ((int number, GridPlace place) in places)
        {
            lastPlaces[number] = place;
        }
    }

    /// <summary>Gives the round in which the side last saw a tile, or 0 when it never has.</summary>
    public int GetLastSeenInRound(GridPlace tile)
    {
        return lastSeenInRound[(tile.Row * columns) + tile.Column];
    }

    /// <summary>Writes down what the side sees now.</summary>
    public void Update(SideView view)
    {
        for (int tile = 0; tile < lastSeenInRound.Length; tile++)
        {
            GridPlace place = new(tile % columns, tile / columns);

            if (view.GetTile(place).Sight == TileSight.Seen)
            {
                lastSeenInRound[tile] = view.Round;
            }
        }

        foreach (int number in lastPlaces.Where(last => view.GetTile(last.Value).Sight == TileSight.Seen).Select(last => last.Key).ToArray())
        {
            lastPlaces.Remove(number);
        }

        foreach (SeenPiece piece in view.Pieces)
        {
            if (piece.Side != view.Side && piece.State.IsHere)
            {
                lastPlaces[piece.Number] = piece.State.Place;
            }
        }
    }
}

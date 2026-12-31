// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>The numbers that count for everybody.</summary>
/// <param name="HeartsForPushAgainst">How many more hearts somebody loses who is pushed against something.</param>
/// <param name="HeartsForDaze">How many more hearts each blow takes away from somebody who is dazed.</param>
/// <param name="TurnsDazed">How many turns somebody misses who is dazed.</param>
/// <param name="TurnsHeld">For how many turns a ditch holds somebody who was pushed into it.</param>
/// <param name="HeapSteps">How many steps it takes to climb a heap.</param>
internal sealed record BattleNumbers(int HeartsForPushAgainst, int HeartsForDaze, int TurnsDazed, int TurnsHeld, int HeapSteps);

/// <summary>Everything about a battle that stays the same while it goes on. All copies of a battle share one.</summary>
/// <param name="Map">The ground.</param>
/// <param name="Pieces">Everybody who takes part. In a battle, somebody is the number of their place in this list.</param>
/// <param name="Numbers">The numbers that count for everybody.</param>
internal sealed record BattleSetup(BattleMap Map, IReadOnlyList<BattlePiece> Pieces, BattleNumbers Numbers)
{
    /// <summary>The first round in which somebody can come out of a hole.</summary>
    private const int FirstRoundOutOfAHole = 2;

    /// <summary>The tiles with a hole that somebody can come out of.</summary>
    public IReadOnlyList<GridPlace> Holes { get; init; } = [];

    /// <summary>What the battle is about, or null when only losing everybody ends it, as in a test.</summary>
    public BattleGoal? Goal { get; init; }

    /// <summary>Everybody, in the order of their numbers.</summary>
    public IReadOnlyList<BattlePiece> Pieces
    {
        get;
        init
        {
            field = value;
            Badger = FindBadger(value);
        }
    } = Pieces;

    /// <summary>The number of the badger in <see cref="Pieces"/>, or <see cref="Battle.Nobody"/> in a battle without it.</summary>
    public int Badger { get; private init; } = FindBadger(Pieces);

    /// <summary>True when each side knows only what somebody of it sees or has seen. Otherwise everything is visible to both.</summary>
    public bool HasHiddenAreas { get; init; }

    /// <summary>
    /// The side that can have more people than are in <see cref="Pieces"/>, or null. Only a battle that somebody imagines has one,
    /// because they cannot know who is still hidden. Such a side never loses.
    /// </summary>
    public Side? SideWithHiddenPeople { get; init; }

    /// <summary>Lists what makes a battle impossible, in words for whoever wrote its file.</summary>
    /// <returns>The mistakes. The list is empty when there are none.</returns>
    public IReadOnlyList<string> FindMistakes()
    {
        List<string> mistakes = [];

        foreach (Side side in Enum.GetValues<Side>())
        {
            if (!Pieces.Any(piece => piece.Side == side))
            {
                mistakes.Add($"The {side.ToString().ToLowerInvariant()} have nobody on the map. Put at least one of them on it.");
            }
        }

        foreach (GridPlace hole in Holes.Where(Map.IsClosed))
        {
            mistakes.Add($"Nobody can come out of the hole on {DescribeTile(hole)}, because nobody can stand there.");
        }

        foreach ((int index, BattlePiece piece) in Pieces.Index())
        {
            if (FindClosedTile(piece.StartArea) is GridPlace closed)
            {
                mistakes.Add($"{piece.Name} needs {DescribeSize(piece)}, but nobody can stand on {DescribeTile(closed)}.");
            }

            if (piece.ComesLater)
            {
                if (!Holes.Contains(piece.Start))
                {
                    mistakes.Add($"{piece.Name} comes out of a hole on {DescribeTile(piece.Start)}, but there is none.");
                }

                if (piece.ComesInRound < FirstRoundOutOfAHole)
                {
                    mistakes.Add($"{piece.Name} cannot come out in round {piece.ComesInRound}, because a hole shows it one round before. "
                        + $"The first round for that is {FirstRoundOutOfAHole}.");
                }

                continue;
            }

            foreach (BattlePiece other in Pieces.Take(index).Where(other => !other.ComesLater && SharesTile(piece.StartArea, other.StartArea)))
            {
                mistakes.Add($"{piece.Name} and {other.Name} share a tile. Move one of them.");
            }
        }

        foreach (PieceKind kind in Pieces.Select(piece => piece.Kind).Distinct())
        {
            mistakes.AddRange(FindMistakesInKind(kind));
        }

        mistakes.AddRange(FindMistakesWithBadger());

        return mistakes;
    }

    /// <summary>
    /// Says whether a battle can go on when this takes the place of what it began with: the same people on a map that is open and
    /// closed in the same places, with the same holes. Only their numbers may differ.
    /// </summary>
    public bool CanTakeOver(BattleSetup old)
    {
        return Map.Columns == old.Map.Columns
            && Map.Rows == old.Map.Rows
            && HasHiddenAreas == old.HasHiddenAreas
            && Holes.SequenceEqual(old.Holes)
            && HasSameGoal(old)
            && AllTiles().All(tile => Map.IsClosed(tile) == old.Map.IsClosed(tile))
            && Pieces.Select(DescribeStart).SequenceEqual(old.Pieces.Select(DescribeStart));
    }

    private bool HasSameGoal(BattleSetup old)
    {
        return (Goal, old.Goal) is (null, null)
            || (Goal is not null && old.Goal is not null && Goal.Kind == old.Goal.Kind && Goal.Grain.SequenceEqual(old.Goal.Grain));
    }

    private static (string Kind, int Size, Side Side, GridPlace Start, int? ComesInRound, int? CalledInStage) DescribeStart(BattlePiece piece)
    {
        return (piece.Kind.Key, piece.Kind.Size, piece.Side, piece.Start, piece.ComesInRound, piece.CalledInStage);
    }

    private static int FindBadger(IReadOnlyList<BattlePiece> pieces)
    {
        for (int piece = 0; piece < pieces.Count; piece++)
        {
            if (pieces[piece].Kind.Badger is not null)
            {
                return piece;
            }
        }

        return Battle.Nobody;
    }

    private static bool SharesTile(GridArea first, GridArea second)
    {
        return Enumerable.Range(0, first.TileCount).Any(index => second.Contains(first.GetTile(index)));
    }

    private static string DescribeSize(BattlePiece piece)
    {
        return piece.Kind.Size == 1 ? "a tile" : $"{piece.Kind.Size} by {piece.Kind.Size} tiles";
    }

    private IEnumerable<string> FindMistakesWithBadger()
    {
        BattlePiece[] badgers = [.. Pieces.Where(piece => piece.Kind.Badger is not null)];

        if (badgers.Length > 1)
        {
            yield return $"There are {badgers.Length} badgers, but a battle has room for only one.";
        }

        if (badgers.Any(badger => badger.ComesLater))
        {
            yield return "The badger has to be on the map from the start. It does not come out of a hole.";
        }

        if (badgers.Any(badger => badger.Side != Side.Raiders))
        {
            yield return "The badger always belongs to the raiders.";
        }
    }

    private IEnumerable<string> FindMistakesInKind(PieceKind kind)
    {
        // Earth makes a way slower and never closes it. So whoever can go at all must be able to climb a heap.
        if (kind.Steps > 0 && kind.Steps < Numbers.HeapSteps)
        {
            yield return $"{kind.Name} has {kind.Steps} steps, but climbing a heap takes {Numbers.HeapSteps}, so heaps would shut them in.";
        }

        // Whoever does not see the tiles around them could never go anywhere.
        if (kind.Sight is < 1 or > GridSight.MostDistance)
        {
            yield return $"{kind.Name} has to see between 1 and {GridSight.MostDistance} tiles far, not {kind.Sight}.";
        }

        if (kind.Blow.Way == BlowWay.Throw && kind.Blow.Reach > kind.Sight)
        {
            yield return $"{kind.Name} throws {kind.Blow.Reach} tiles far, but sees only {kind.Sight}.";
        }
    }

    private string DescribeTile(GridPlace tile)
    {
        // Whoever writes a map counts its lines from the top.
        return Map.Contains(tile)
            ? $"line {Map.Rows - tile.Row}, character {tile.Column + 1} of 'rows'"
            : "a tile outside the map";
    }

    private GridPlace? FindClosedTile(GridArea area)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            if (Map.IsClosed(area.GetTile(index)))
            {
                return area.GetTile(index);
            }
        }

        return null;
    }

    private IEnumerable<GridPlace> AllTiles()
    {
        return from row in Enumerable.Range(0, Map.Rows)
               from column in Enumerable.Range(0, Map.Columns)
               select new GridPlace(column, row);
    }
}

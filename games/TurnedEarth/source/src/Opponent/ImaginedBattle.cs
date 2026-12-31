// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>
/// A battle as a side can imagine it, for trying things out. It is made from a <see cref="SideView"/> alone. Where the side has never
/// been, it takes easy ground for granted, and nobody stands where it sees nobody.
/// </summary>
internal sealed class ImaginedBattle
{
    private static readonly GroundKind UnknownGround = new("unknown", "Unknown", Steps: 1);

    /// <summary>The number in the real battle for each piece, or <see cref="Battle.Nobody"/> when the side does not know it.</summary>
    private readonly List<int> numbers = [];

    public ImaginedBattle(SideView view)
    {
        List<BattlePiece> pieces = [];
        List<PieceState> states = [];
        AddKnownPieces(view, pieces, states);
        AddArrivalsOfOthers(view, pieces, states);
        BattleSetup setup = new(CreateMap(view), pieces, view.Numbers)
        {
            Holes = [.. AllTiles(view).Where(tile => view.GetTile(tile).Hole != HoleKind.None)],
            HasHiddenAreas = view.HasHiddenAreas,
            Goal = view.Goal,

            // Where everything is visible, nobody can be hidden but in a hole, and a hole shows nobody before the round comes.
            SideWithHiddenPeople = view.Side.GetOther(),
        };

        Start = Battle.Imagine(setup, view, states);
    }

    /// <summary>The situation now.</summary>
    public Battle Start { get; }

    /// <summary>Gives the command for the real battle that means the same as one for this battle.</summary>
    public BattleCommand ToReal(BattleCommand command)
    {
        return command with { Piece = GetRealNumber(command.Piece), Target = GetRealNumber(command.Target) };
    }

    /// <summary>Gives the number that somebody has in the real battle.</summary>
    public int GetRealNumber(int piece)
    {
        return piece == Battle.Nobody ? Battle.Nobody : numbers[piece];
    }

    /// <summary>Says whether somebody of the real battle is known here.</summary>
    public bool Knows(int realNumber)
    {
        return numbers.Contains(realNumber);
    }

    private static BattleMap CreateMap(SideView view)
    {
        return new BattleMap(view.Columns, [.. AllTiles(view).Select(tile => view.GetTile(tile).Ground ?? UnknownGround)]);
    }

    private static IEnumerable<GridPlace> AllTiles(SideView view)
    {
        return from row in Enumerable.Range(0, view.Rows)
               from column in Enumerable.Range(0, view.Columns)
               select new GridPlace(column, row);
    }

    private void AddKnownPieces(SideView view, List<BattlePiece> pieces, List<PieceState> states)
    {
        foreach (SeenPiece piece in view.Pieces)
        {
            if (piece.State.IsOut)
            {
                continue;
            }

            int? comesInRound = piece.State.IsWaiting ? piece.State.ComesInRound : null;
            pieces.Add(new BattlePiece(piece.Name, piece.Kind, piece.Side, piece.State.Place, comesInRound));
            states.Add(piece.State);
            numbers.Add(piece.Number);
        }
    }

    private void AddArrivalsOfOthers(SideView view, List<BattlePiece> pieces, List<PieceState> states)
    {
        foreach (SeenArrival arrival in view.Arrivals)
        {
            if (arrival.Side == view.Side)
            {
                continue;
            }

            pieces.Add(new BattlePiece(arrival.Name, arrival.Kind, arrival.Side, arrival.Hole, view.Round + 1));
            states.Add(new PieceState
            {
                Place = arrival.Hole,
                PlaceBefore = arrival.Hole,
                Hearts = arrival.Kind.Hearts,
                IsWaiting = true,
                ComesInRound = view.Round + 1,
                UsesLeft = arrival.Kind.Special?.Uses ?? 0,
            });
            numbers.Add(Battle.Nobody);
        }
    }
}

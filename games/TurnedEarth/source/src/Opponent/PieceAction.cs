// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>Everything that one of a side does in a turn: go somewhere or stay, and then one last thing.</summary>
/// <param name="Way">The command to go, or null for whoever stays where they are.</param>
/// <param name="Last">What they do there. After it they are finished.</param>
internal readonly record struct PieceAction(BattleCommand? Way, BattleCommand Last)
{
    public int Piece => Last.Piece;

    public static PieceAction From(int piece, GridPlace standsAt, GridPlace place, BattleCommand last)
    {
        return new PieceAction(place == standsAt ? null : BattleCommand.Go(piece, place), last);
    }
}

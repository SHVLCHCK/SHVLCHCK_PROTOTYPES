// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>Explains a battle to the <see cref="TurnPlanner{TSituation, TMove}"/>. A move is everything that one piece does.</summary>
/// <param name="start">The imagined situation in which the turn begins.</param>
/// <param name="judge">Says how good a situation is.</param>
/// <param name="habit">What the side whose turn it is allows itself, or null for everything. It always imagines answers without one.</param>
internal sealed class BattleTurnGame(Battle start, BattleJudge judge, Habit? habit = null) : ITurnGame<Battle, PieceAction>
{
    private readonly BattleRules rules = new(start.Setup);
    private readonly List<GridPlace> places = [];

    public Battle CreateSituation()
    {
        return start.Copy();
    }

    public void Copy(Battle from, Battle to)
    {
        to.CopyFrom(from);
    }

    public int GetTurn(Battle situation)
    {
        return (situation.Round * 2) + (int)situation.Turn;
    }

    public int GetSide(Battle situation)
    {
        return (int)situation.Turn;
    }

    public int Judge(Battle situation, int side)
    {
        return judge.Judge(situation, (Side)side).Total;
    }

    public ulong GetKey(Battle situation)
    {
        return SituationKey.Find(situation);
    }

    public void ListMoves(Battle situation, bool isAnswer, List<PieceAction> moves)
    {
        if (situation.Winner is not null)
        {
            return;
        }

        if (situation.HasToCarryOut)
        {
            moves.Add(new PieceAction(null, BattleCommand.CarryOut(situation.Setup.Badger)));
            return;
        }

        for (int piece = 0; piece < situation.PieceCount; piece++)
        {
            if (BattleRules.CheckPiece(situation, piece) != Refusal.None)
            {
                continue;
            }

            if (piece == situation.Setup.Badger)
            {
                // What it announces next is chosen by BadgerMind. Nobody imagines it, because nobody can know it.
                moves.Add(new PieceAction(null, BattleCommand.Finish(piece)));
                continue;
            }

            rules.ListPlaces(situation, piece, places);
            GridPlace standsAt = situation.GetPiece(piece).Place;
            AddMovesFrom(situation, piece, standsAt, isAnswer, moves);

            foreach (GridPlace place in places)
            {
                AddMovesFrom(situation, piece, place, isAnswer, moves);
            }
        }

        if (habit is not null && !isAnswer)
        {
            moves.RemoveAll(move => !habit(situation, move));
        }
    }

    /// <summary>
    /// Does a move from the list. Whether somebody can strike from a place turns out only there, because they see something else from
    /// there, so the last command is checked now.
    /// </summary>
    public bool TryMove(Battle situation, PieceAction move)
    {
        if (move.Way is BattleCommand way)
        {
            BattleRules.DoAllowed(situation, way);
        }

        if (move.Last.Kind != CommandKind.Finish && rules.Check(situation, move.Last) != Refusal.None)
        {
            return false;
        }

        BattleRules.DoAllowed(situation, move.Last);
        return true;
    }

    /// <summary>Says whether a blow could get from one area to another, if nothing were in between.</summary>
    private static bool CouldReach(PieceKind kind, GridArea area, GridArea target)
    {
        return kind.Blow.Way switch
        {
            BlowWay.Throw => area.Place.GetStepsTo(target.Place) <= kind.Blow.Reach + (2 * (area.Size + target.Size - 2)),
            BlowWay.Charge => area.FindStraightWayTo(target) is { } way && way.Gap < kind.Blow.Reach,
            _ => area.FindSideOf(target) is not null,
        };
    }

    private static bool NeedsFood(Battle battle, int piece, int friend)
    {
        return Specials.CheckReady(battle, piece, SpecialKind.Feed) == Refusal.None
            && battle.GetPiece(friend).Hearts < battle.GetKind(friend).Hearts;
    }

    private static void AddMovesFrom(Battle battle, int piece, GridPlace place, bool isAnswer, List<PieceAction> moves)
    {
        PieceKind kind = battle.GetKind(piece);
        GridPlace standsAt = battle.GetPiece(piece).Place;
        GridArea area = new(place, kind.Size);
        moves.Add(PieceAction.From(piece, standsAt, place, BattleCommand.Finish(piece)));

        for (int other = 0; other < battle.PieceCount; other++)
        {
            if (other == piece || !battle.GetPiece(other).IsHere)
            {
                continue;
            }

            GridArea otherArea = battle.GetArea(other);

            if (battle.GetSide(other) != battle.GetSide(piece))
            {
                if (!battle.GetPiece(piece).CameUnseen && !Blows.IsShruggedOff(battle, other) && CouldReach(kind, area, otherArea))
                {
                    moves.Add(PieceAction.From(piece, standsAt, place, BattleCommand.Strike(piece, other)));
                }
            }
            else if (kind.Special?.Kind == SpecialKind.Feed && NeedsFood(battle, piece, other) && area.FindSideOf(otherArea) is not null)
            {
                moves.Add(PieceAction.From(piece, standsAt, place, BattleCommand.Feed(piece, other)));
            }
            else if (kind.Special?.Kind == SpecialKind.Whistle && Specials.CheckWhistle(battle, piece, other) == Refusal.None)
            {
                moves.Add(PieceAction.From(piece, standsAt, place, BattleCommand.Whistle(piece, other)));
            }
        }

        if (kind.Special?.Kind != SpecialKind.Dig || Specials.CheckReady(battle, piece, SpecialKind.Dig) != Refusal.None)
        {
            return;
        }

        AddDigsForBadger(battle, piece, standsAt, area, isAnswer, moves);

        // Digging has so many possibilities that imagining all of it as an answer would leave no time for anything else.
        if (!isAnswer)
        {
            AddDigs(battle, piece, standsAt, area, moves);
        }
    }

    /// <summary>Lists the ditches that would catch the badger, on the tiles that it has announced.</summary>
    /// <remarks>
    /// They are also in an imagined answer, each with only one tile for the earth. So the raiders see which of their plans keep the
    /// heroine from digging there.
    /// </remarks>
    private static void AddDigsForBadger(
        Battle battle, int piece, GridPlace standsAt, GridArea area, bool isAnswer, List<PieceAction> moves)
    {
        if (battle.Announced.Deed == AnnouncedDeed.None || battle.GetSide(piece) == battle.GetSide(battle.Setup.Badger))
        {
            return;
        }

        for (int index = 0; index < area.BesideCount; index++)
        {
            GridPlace tile = area.GetBeside(index);

            if (!battle.Announced.Contains(tile) || battle.GetEarth(tile) != Earth.Level || !battle.Setup.Map.GetGround(tile).IsSoft)
            {
                continue;
            }

            for (int otherIndex = 0; otherIndex < area.BesideCount; otherIndex++)
            {
                GridPlace other = area.GetBeside(otherIndex);

                if (other == tile || !CouldBeCovered(battle, piece, other))
                {
                    continue;
                }

                moves.Add(PieceAction.From(piece, standsAt, area.Place, BattleCommand.Dig(piece, tile, other)));

                if (isAnswer)
                {
                    break;
                }
            }
        }
    }

    private static bool CouldBeCovered(Battle battle, int digger, GridPlace tile)
    {
        return !battle.Setup.Map.IsClosed(tile)
            && battle.GetEarth(tile) != Earth.Heap
            && (battle.FindPieceAt(tile) == Battle.Nobody || battle.FindPieceAt(tile) == digger);
    }

    /// <summary>Lists what is worth digging: a tile between an enemy and a friend, or a hole to close.</summary>
    private static void AddDigs(Battle battle, int piece, GridPlace standsAt, GridArea area, List<PieceAction> moves)
    {
        for (int index = 0; index < area.BesideCount; index++)
        {
            GridPlace tile = area.GetBeside(index);

            if (!battle.Setup.Map.Contains(tile))
            {
                continue;
            }

            bool isInTheWay = IsBetweenTheSides(battle, piece, tile);
            bool hasHole = battle.HasOpenHole(tile);

            if (!isInTheWay && !hasHole)
            {
                continue;
            }

            for (int otherIndex = 0; otherIndex < area.BesideCount; otherIndex++)
            {
                GridPlace other = area.GetBeside(otherIndex);

                if (other == tile || !battle.Setup.Map.Contains(other))
                {
                    continue;
                }

                if (isInTheWay)
                {
                    moves.Add(PieceAction.From(piece, standsAt, area.Place, BattleCommand.Dig(piece, tile, other)));
                }

                if (!IsBetweenTheSides(battle, piece, other))
                {
                    moves.Add(PieceAction.From(piece, standsAt, area.Place, BattleCommand.Dig(piece, other, tile)));
                }
            }
        }
    }

    /// <summary>Says whether somebody of the others would run over a tile to charge at a friend, or to whoever digs.</summary>
    private static bool IsBetweenTheSides(Battle battle, int piece, GridPlace tile)
    {
        for (int other = 0; other < battle.PieceCount; other++)
        {
            // The badger comes only where it has announced, and those ditches are listed already.
            if (battle.GetSide(other) == battle.GetSide(piece) || !battle.GetPiece(other).IsHere || other == battle.Setup.Badger)
            {
                continue;
            }

            GridPlace from = battle.GetPiece(other).Place;

            for (int friend = 0; friend < battle.PieceCount; friend++)
            {
                if (battle.GetSide(friend) != battle.GetSide(piece) || !battle.GetPiece(friend).IsHere)
                {
                    continue;
                }

                GridPlace to = battle.GetPiece(friend).Place;

                if (tile.GetStepsTo(from) + tile.GetStepsTo(to) == from.GetStepsTo(to) && tile.GetStepsTo(to) <= 2)
                {
                    return true;
                }
            }
        }

        return false;
    }
}

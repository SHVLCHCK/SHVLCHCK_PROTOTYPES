// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>The rules of everything that somebody can do instead of striking: digging, honey cakes and the whistle.</summary>
internal static class Specials
{
    /// <summary>Says whether somebody can do a special at all now, whatever they do it with.</summary>
    public static Refusal CheckReady(Battle battle, int piece, SpecialKind kind)
    {
        PieceState state = battle.GetPiece(piece);

        if (battle.GetKind(piece).Special is not Special special || special.Kind != kind)
        {
            return Refusal.CannotDoThat;
        }

        return state.IsHeld ? Refusal.IsHeld
            : kind == SpecialKind.Feed && state.UsesLeft == 0 ? Refusal.NothingIsLeft
            : kind == SpecialKind.Whistle && battle.Round < state.ReadyInRound ? Refusal.NeedsRest
            : Refusal.None;
    }

    /// <summary>Says whether somebody can dig up a tile, without asking where the earth goes.</summary>
    public static Refusal CheckDigUp(Battle battle, int piece, GridPlace tile)
    {
        Refusal refusal = CheckTileBeside(battle, piece, tile);

        if (refusal != Refusal.None)
        {
            return refusal;
        }

        bool canBeDugUp = battle.GetEarth(tile) switch
        {
            Earth.Heap => true,
            Earth.Level => battle.Setup.Map.GetGround(tile).IsSoft && !battle.Setup.Map.IsClosed(tile) && !battle.HasOpenHole(tile),
            _ => false,
        };

        return !canBeDugUp ? Refusal.CannotBeDugUp : CheckIsFree(battle, tile);
    }

    /// <summary>Says whether somebody can dig up a tile and throw the earth on another one.</summary>
    public static Refusal CheckDig(Battle battle, int piece, GridPlace tile, GridPlace onto)
    {
        Refusal refusal = CheckDigUp(battle, piece, tile);

        if (refusal == Refusal.None)
        {
            refusal = tile == onto ? Refusal.TileIsNotBeside : CheckTileBeside(battle, piece, onto);
        }

        return refusal != Refusal.None ? refusal
            : battle.Setup.Map.IsClosed(onto) || battle.GetEarth(onto) == Earth.Heap ? Refusal.CannotBeCovered
            : CheckIsFree(battle, onto);
    }

    /// <summary>Says exactly what digging will do. <see cref="CheckDig"/> must allow it.</summary>
    public static DigResult ForeseeDig(Battle battle, GridPlace tile, GridPlace onto)
    {
        Earth covered = battle.GetEarth(onto) + 1;
        return new DigResult(battle.GetEarth(tile) - 1, covered, ClosesHole: covered == Earth.Heap && battle.HasOpenHole(onto));
    }

    /// <summary>Says whether somebody can give hearts back to somebody else.</summary>
    public static Refusal CheckFeed(Battle battle, int piece, int target)
    {
        Refusal refusal = CheckReady(battle, piece, SpecialKind.Feed);

        if (refusal == Refusal.None)
        {
            refusal = CheckFriend(battle, piece, target);
        }

        return refusal != Refusal.None ? refusal
            : battle.GetArea(piece).FindSideOf(battle.GetArea(target)) is null ? Refusal.TargetIsNotBeside
            : battle.GetPiece(target).Hearts >= battle.GetKind(target).Hearts ? Refusal.TargetHasAllHearts
            : Refusal.None;
    }

    /// <summary>Says how many hearts somebody gets back from somebody else. <see cref="CheckFeed"/> must allow it.</summary>
    public static int ForeseeFeed(Battle battle, int piece, int target)
    {
        return Math.Min(battle.GetKind(piece).Special!.Hearts, battle.GetKind(target).Hearts - battle.GetPiece(target).Hearts);
    }

    /// <summary>Says whether somebody can give somebody else another turn.</summary>
    public static Refusal CheckWhistle(Battle battle, int piece, int target)
    {
        Refusal refusal = CheckReady(battle, piece, SpecialKind.Whistle);

        if (refusal == Refusal.None)
        {
            refusal = CheckFriend(battle, piece, target);
        }

        // Another turn would let the badger change what it has announced.
        return refusal != Refusal.None ? refusal
            : battle.GetKind(target).Badger is not null ? Refusal.CannotDoThat
            : battle.GetPiece(target).IsDazed ? Refusal.IsDazed
            : !battle.GetPiece(target).IsFinished ? Refusal.TargetIsNotFinished
            : Refusal.None;
    }

    public static void DoDig(Battle battle, GridPlace tile, GridPlace onto)
    {
        DigResult result = ForeseeDig(battle, tile, onto);
        battle.SetEarth(tile, result.Dug);
        battle.SetEarth(onto, result.Covered);
    }

    public static void DoFeed(Battle battle, int piece, int target)
    {
        PieceState fed = battle.GetPiece(target);
        battle.Change(target, fed with { Hearts = fed.Hearts + ForeseeFeed(battle, piece, target) });
        PieceState state = battle.GetPiece(piece);
        battle.Change(piece, state with { UsesLeft = state.UsesLeft - 1 });
    }

    public static void DoWhistle(Battle battle, int piece, int target)
    {
        PieceState friend = battle.GetPiece(target);
        battle.Change(target, friend with { PlaceBefore = friend.Place, HasGone = false, CanGoBack = false, IsFinished = false });
        battle.Change(piece, battle.GetPiece(piece) with { ReadyInRound = battle.Round + battle.GetKind(piece).Special!.Rounds });
    }

    private static Refusal CheckTileBeside(Battle battle, int piece, GridPlace tile)
    {
        // Everybody sees the tiles beside them, so nothing about them is hidden from whoever digs.
        return battle.Setup.Map.Contains(tile) && battle.GetArea(piece).FindSideOf(new GridArea(tile, Size: 1)) is not null
            ? Refusal.None
            : Refusal.TileIsNotBeside;
    }

    private static Refusal CheckIsFree(Battle battle, GridPlace tile)
    {
        return battle.FindPieceAt(tile) == Battle.Nobody ? Refusal.None : Refusal.PlaceIsTaken;
    }

    private static Refusal CheckFriend(Battle battle, int piece, int target)
    {
        return target < 0 || target >= battle.PieceCount ? Refusal.NobodyThere
            : battle.GetSide(target) != battle.GetSide(piece) || target == piece ? Refusal.TargetIsNotFriend
            : battle.GetPiece(target).IsOut ? Refusal.TargetIsOut
            : battle.GetPiece(target).IsWaiting ? Refusal.IsNotHereYet
            : Refusal.None;
    }
}

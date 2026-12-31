// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Commanding;

/// <summary>
/// Says what a side sees of a command. Somebody can come out of the dark in the middle of a way and go back into it, so what a side
/// sees afterwards is not enough.
/// </summary>
internal static class Witness
{
    /// <summary>Describes a command that is about to be done.</summary>
    /// <param name="battle">The situation before it.</param>
    /// <param name="rules">The rules, for finding the way.</param>
    /// <param name="command">The command. It must be allowed.</param>
    /// <param name="side">The side that watches.</param>
    public static DoneCommand Describe(Battle battle, BattleRules rules, BattleCommand command, Side side)
    {
        BlowResult? blow = command.Kind == CommandKind.Strike
            ? Blows.Foresee(battle, command.Piece, battle.GetPiece(command.Piece).Place, command.Target)
            : null;
        bool canEndOfTurnMatter = battle.Setup.Badger != Battle.Nobody || battle.Setup.Goal is { Kind: GoalKind.KeepTheGrain };
        DoneEndOfTurn endOfTurn = canEndOfTurnMatter ? DescribeEndOfTurn(battle, rules, command, side) : DoneEndOfTurn.Nothing;

        if (command.Piece == Battle.Nobody)
        {
            return new DoneCommand(command, [], blow) { EndOfTurn = endOfTurn, IsSeen = battle.Turn == side || endOfTurn.IsAnything };
        }

        if (command.Piece == battle.Setup.Badger)
        {
            DoneCommand deed = DescribeBadger(battle, command, side);
            return deed with { EndOfTurn = endOfTurn, IsSeen = deed.IsSeen || endOfTurn.IsAnything };
        }

        DoneCommand done = new(command, FindWay(battle, rules, command, blow), blow) { EndOfTurn = endOfTurn };

        bool[] hiddenOnWay = [.. done.Way.Select(place => !SeesArea(battle, side, new GridArea(place, battle.GetKind(command.Piece).Size)))];
        bool isOwn = battle.GetSide(command.Piece) == side;
        bool isActorSeen = isOwn || battle.SeesPiece(side, command.Piece) || hiddenOnWay.Contains(false);
        bool isTargetSeen = command.Target != Battle.Nobody && (battle.GetSide(command.Target) == side || battle.SeesPiece(side, command.Target));

        return done with
        {
            HiddenOnWay = isOwn || !hiddenOnWay.Contains(true) ? [] : hiddenOnWay,
            Actor = isActorSeen ? SideView.Describe(battle, command.Piece, side) : null,
            Target = isTargetSeen ? SideView.Describe(battle, command.Target, side) : null,
            IsSeen = isOwn
                || (isActorSeen && command.Kind != CommandKind.Finish)
                || endOfTurn.IsAnything
                || IsNoticed(battle, side, command),
        };
    }

    /// <summary>Describes what the badger does. Both sides always know where it is, so nothing of its way is hidden.</summary>
    private static DoneCommand DescribeBadger(Battle battle, BattleCommand command, Side side)
    {
        SeenPiece badger = SideView.Describe(battle, command.Piece, side);
        Battle after = battle.Copy();

        if (command.Kind != CommandKind.CarryOut)
        {
            BattleRules.DoLastThing(after, command);
            bool isAnything = command.Kind != CommandKind.Finish || badger.Side == side;
            return new DoneCommand(command, [], null) { Actor = badger, Announced = after.Announced, IsSeen = isAnything };
        }

        List<BadgerHit> hits = [];
        BadgerDeed deed = Badgers.CarryOut(after, hits);
        return new DoneCommand(command, deed.Announced.Deed == AnnouncedDeed.Charge ? ListPlaces(badger.State.Place, deed.EndsAt.Place) : [], null)
        {
            Actor = badger,
            Deed = deed,
            Hits = [.. hits.Select(hit => new DoneHit(hit, DescribeIfSeen(battle, hit.Piece, side)))],
        };
    }

    /// <summary>Finds out what the end of the turn brings, by comparing the battle just before it with the one after it.</summary>
    private static DoneEndOfTurn DescribeEndOfTurn(Battle battle, BattleRules rules, BattleCommand command, Side side)
    {
        Battle before = battle.Copy();
        BattleRules.DoLastThing(before, command);
        Battle after = battle.Copy();
        rules.Do(after, command);

        if (after.Turn == battle.Turn && after.Round == battle.Round)
        {
            return DoneEndOfTurn.Nothing;
        }

        // Somebody who goes and ends the turn with that stands somewhere else already, but they still are who they were.
        (SeenPiece, int)[] inCloud =
        [
            .. from piece in Enumerable.Range(0, before.PieceCount)
               let lost = before.GetPiece(piece).Hearts - after.GetPiece(piece).Hearts
               where lost > 0
               let seen = DescribeIfSeen(before, piece, side)
               where seen is not null
               select (seen.Value, lost),
        ];
        int badger = battle.Setup.Badger;
        bool climbsOut = badger != Battle.Nobody
            && before.GetPiece(badger).IsStuck
            && !after.GetPiece(badger).IsStuck
            && !after.GetPiece(badger).IsOut;
        return new DoneEndOfTurn(climbsOut ? SideView.Describe(before, badger, side) : null, climbsOut && after.Cloud != before.Cloud, inCloud)
        {
            SacksTaken = before.GrainLeft - after.GrainLeft,
            SacksLeft = after.GrainLeft,
        };
    }

    private static SeenPiece? DescribeIfSeen(Battle battle, int piece, Side side)
    {
        return battle.GetSide(piece) == side || battle.SeesPiece(side, piece) ? SideView.Describe(battle, piece, side) : null;
    }

    /// <summary>Lists each place of a way straight ahead, with the first and the last one.</summary>
    private static List<GridPlace> ListPlaces(GridPlace from, GridPlace to)
    {
        GridPlace step = new(Math.Sign(to.Column - from.Column), Math.Sign(to.Row - from.Row));
        List<GridPlace> places = [from];

        while (places[^1] != to)
        {
            places.Add(new GridPlace(places[^1].Column + step.Column, places[^1].Row + step.Row));
        }

        return places;
    }

    private static List<GridPlace> FindWay(Battle battle, BattleRules rules, BattleCommand command, BlowResult? blow)
    {
        List<GridPlace> way = [];

        if (command.Kind == CommandKind.Go)
        {
            rules.FindWay(battle, command.Piece, command.Place, way);
        }
        else if (command.Kind == CommandKind.TakeBack)
        {
            way.Add(battle.GetPiece(command.Piece).Place);
            way.Add(battle.GetPiece(command.Piece).PlaceBefore);
        }
        else if (blow?.StrikerGoesTo is GridPlace end)
        {
            // A charge goes straight ahead.
            return ListPlaces(battle.GetPiece(command.Piece).Place, end);
        }

        return way;
    }

    /// <summary>
    /// Says whether a side notices what somebody does whom it does not see: somebody of it is struck, the ground changes, it sees farther
    /// or less far, or a hole is closed in which somebody of it waits.
    /// </summary>
    private static bool IsNoticed(Battle battle, Side side, BattleCommand command)
    {
        // Somebody who stays and does nothing more is nothing to see, and neither is a way in the dark.
        if (command.Kind is CommandKind.Finish or CommandKind.Go or CommandKind.TakeBack)
        {
            return false;
        }

        // The whole command could also end the round, and that is something else to notice.
        Battle after = battle.Copy();
        BattleRules.DoLastThing(after, command);
        after.LookAround();
        return !new SideView(battle, side).IsSameAs(new SideView(after, side));
    }

    private static bool SeesArea(Battle battle, Side side, GridArea area)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            if (battle.Sees(side, area.GetTile(index)))
            {
                return true;
            }
        }

        return false;
    }
}

// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>
/// The rules of striking: right beside, thrown and charged, with everything that comes from it, such as being pushed or dazed.
/// </summary>
/// <remarks>
/// Whatever a blow depends on is seen by the side of whoever strikes. Otherwise it is refused. So the answer never tells them more
/// than they know, and it is exact.
/// </remarks>
internal static class Blows
{
    /// <summary>Says whether somebody could strike somebody else from a place, without asking whether they can get there.</summary>
    public static Refusal Check(Battle battle, int striker, GridPlace from, int target)
    {
        if (target < 0 || target >= battle.PieceCount)
        {
            return Refusal.NobodyThere;
        }

        if (battle.GetKind(striker).Badger is not null)
        {
            return Refusal.CannotDoThat;
        }

        Side side = battle.GetSide(striker);

        if (battle.GetSide(target) == side)
        {
            return Refusal.TargetIsFriend;
        }

        // Whoever is out or still in a hole is not seen either. The answer does not say which of these it is.
        if (!battle.SeesPiece(side, target))
        {
            return Refusal.TargetIsNotSeen;
        }

        if (battle.GetPiece(striker).CameUnseen)
        {
            return Refusal.CameUnseen;
        }

        Refusal refusal = CheckWay(battle, striker, from, target);
        return refusal != Refusal.None ? refusal : CheckPush(battle, striker, from, target);
    }

    /// <summary>Says exactly what a blow will do.</summary>
    /// <param name="battle">The situation. It does not change.</param>
    /// <param name="striker">Who strikes.</param>
    /// <param name="from">Where they strike from. It can be a place where they are going first.</param>
    /// <param name="target">Who is struck. <see cref="Check"/> must allow it.</param>
    public static BlowResult Foresee(Battle battle, int striker, GridPlace from, int target)
    {
        Blow blow = battle.GetKind(striker).Blow;
        GridArea strikerArea = new(from, battle.GetKind(striker).Size);
        GridArea targetArea = battle.GetArea(target);
        GridDirection? direction = strikerArea.FindStraightWayTo(targetArea)?.Direction;
        GridPlace? strikerGoesTo = null;

        if (blow.Way == BlowWay.Charge)
        {
            Charge charge = Run(battle, striker, strikerArea, target);
            strikerGoesTo = charge.EndsAt == from ? null : charge.EndsAt;

            if (charge.StoppedBy != ChargeStop.Nothing)
            {
                return new BlowResult { StrikerGoesTo = strikerGoesTo, StoppedBy = charge.StoppedBy };
            }
        }

        PieceState state = battle.GetPiece(target);
        bool isBadger = battle.GetKind(target).Badger is not null;

        if (IsShruggedOff(battle, target))
        {
            return new BlowResult { StrikerGoesTo = strikerGoesTo, IsShruggedOff = true };
        }

        int heartsLeft = state.Hearts;
        int heartsFromBlow = TakeFrom(ref heartsLeft, blow.Hearts);
        int heartsTogether = TakeFrom(ref heartsLeft, IsAnotherBeside(battle, striker, targetArea) ? blow.MoreHeartsTogether : 0);
        int heartsFromDaze = TakeFrom(ref heartsLeft, state.IsDazed ? battle.Setup.Numbers.HeartsForDaze : 0);
        BlowResult result = new()
        {
            HeartsFromBlow = heartsFromBlow,
            HeartsTogether = heartsTogether,
            HeartsFromDaze = heartsFromDaze,
            IsOut = heartsLeft == 0,
            StepsTaken = heartsLeft == 0 || isBadger ? 0 : blow.StepsTaken,
            StrikerGoesTo = strikerGoesTo,
        };

        if (!blow.Pushes || isBadger || heartsLeft == 0 || direction is null || StandsInOrOnEarth(battle, targetArea))
        {
            return result;
        }

        GridArea pushed = targetArea.Next(direction.Value);

        if (HasRoom(battle, target, striker, pushed))
        {
            return result with { PushedTo = pushed.Place, IsHeld = HasEarth(battle, pushed, Earth.Ditch) };
        }

        int heartsFromPush = TakeFrom(ref heartsLeft, battle.Setup.Numbers.HeartsForPushAgainst);
        return result with
        {
            IsPushedAgainst = true,
            HeartsFromPush = heartsFromPush,
            IsOut = heartsLeft == 0,
            StepsTaken = heartsLeft == 0 ? 0 : blow.StepsTaken,
        };
    }

    /// <summary>Says whether every blow does nothing to somebody. That is so for the badger while it is not stuck.</summary>
    public static bool IsShruggedOff(Battle battle, int target)
    {
        return battle.GetKind(target).Badger is not null && !battle.GetPiece(target).IsStuck;
    }

    /// <summary>Does what <see cref="Foresee"/> says.</summary>
    public static void Do(Battle battle, int striker, int target)
    {
        GridPlace from = battle.GetPiece(striker).Place;
        BlowResult result = Foresee(battle, striker, from, target);

        if (result.StoppedBy == ChargeStop.Heap)
        {
            Flatten(battle, new GridArea(result.StrikerGoesTo ?? from, battle.GetKind(striker).Size), battle.GetArea(target));
        }

        if (result.StrikerGoesTo is GridPlace strikerGoesTo)
        {
            battle.MoveTo(striker, strikerGoesTo);
        }

        if (result.StoppedBy != ChargeStop.Nothing)
        {
            // The turn that goes on now counts too, and they still have to miss the next one.
            battle.Change(striker, battle.GetPiece(striker) with { TurnsDazed = battle.Setup.Numbers.TurnsDazed + 1 });
            return;
        }

        battle.TakeHearts(target, result.Hearts);

        if (result.PushedTo is GridPlace pushedTo)
        {
            battle.MoveTo(target, pushedTo);
        }

        PieceState state = battle.GetPiece(target);
        battle.Change(target, state with
        {
            TurnsHeld = result.IsHeld ? battle.Setup.Numbers.TurnsHeld : state.TurnsHeld,
            StepsTaken = Math.Max(state.StepsTaken, result.StepsTaken),
        });
    }

    private static Refusal CheckWay(Battle battle, int striker, GridPlace from, int target)
    {
        Blow blow = battle.GetKind(striker).Blow;
        GridArea strikerArea = new(from, battle.GetKind(striker).Size);
        GridArea targetArea = battle.GetArea(target);

        return blow.Way switch
        {
            BlowWay.Beside => strikerArea.FindSideOf(targetArea) is null ? Refusal.TargetIsNotBeside : Refusal.None,
            BlowWay.Throw => CheckThrow(battle, battle.GetSide(striker), blow.Reach, strikerArea, targetArea),
            BlowWay.Charge => CheckCharge(battle, striker, blow.Reach, strikerArea, target),
            _ => throw new ArgumentOutOfRangeException(nameof(striker), blow.Way, "There is no such way to strike."),
        };
    }

    private static Refusal CheckThrow(Battle battle, Side side, int reach, GridArea strikerArea, GridArea targetArea)
    {
        Refusal refusal = Refusal.TargetIsTooFar;
        ThrowCover cover = new(battle, side);

        for (int fromIndex = 0; fromIndex < strikerArea.TileCount; fromIndex++)
        {
            for (int toIndex = 0; toIndex < targetArea.TileCount; toIndex++)
            {
                GridPlace from = strikerArea.GetTile(fromIndex);
                GridPlace to = targetArea.GetTile(toIndex);

                if (from.GetStepsTo(to) > reach)
                {
                    continue;
                }

                if (GridLine.IsClear(cover, from, to))
                {
                    return Refusal.None;
                }

                refusal = Refusal.SomethingIsInTheWay;
            }
        }

        return refusal;
    }

    private static Refusal CheckCharge(Battle battle, int striker, int reach, GridArea strikerArea, int target)
    {
        if (strikerArea.FindStraightWayTo(battle.GetArea(target)) is not (GridDirection, int) way)
        {
            return Refusal.TargetIsNotStraightAhead;
        }

        if (way.Gap >= reach)
        {
            return Refusal.TargetIsTooFar;
        }

        return way.Gap > 0 && HasEarth(battle, strikerArea, Earth.Ditch)
            ? Refusal.StandsInDitch
            : Run(battle, striker, strikerArea, target).Refusal;
    }

    /// <summary>Runs straight at somebody, until right beside them or until something is in the way.</summary>
    private static Charge Run(Battle battle, int striker, GridArea area, int target)
    {
        if (area.FindStraightWayTo(battle.GetArea(target)) is not (GridDirection, int) way)
        {
            throw new ArgumentException("Nobody can charge at somebody who is not straight ahead. Ask Check first.", nameof(target));
        }

        for (int step = 0; step < way.Gap; step++)
        {
            Refusal refusal = CheckRunInto(battle, striker, area, way.Direction);

            if (refusal != Refusal.None)
            {
                return new Charge(area.Place, ChargeStop.Nothing, refusal);
            }

            ChargeStop stop = FindStop(battle, area, way.Direction);

            if (stop != ChargeStop.Nothing)
            {
                // Only a ditch lets them in.
                return new Charge(stop == ChargeStop.Ditch ? area.Next(way.Direction).Place : area.Place, stop, Refusal.None);
            }

            area = area.Next(way.Direction);
        }

        return new Charge(area.Place, ChargeStop.Nothing, Refusal.None);
    }

    /// <summary>
    /// Refuses a step of a charge into the dark or into somebody. Only the tiles that they enter count: somebody large already
    /// stands on the others.
    /// </summary>
    private static Refusal CheckRunInto(Battle battle, int striker, GridArea area, GridDirection direction)
    {
        for (int index = 0; index < area.Size; index++)
        {
            GridPlace tile = area.GetBeside(direction, index);

            if (!IsKnown(battle, battle.GetSide(striker), tile))
            {
                return Refusal.LeadsIntoTheDark;
            }

            int other = battle.FindPieceAt(tile);

            if (other != Battle.Nobody && other != striker)
            {
                return Refusal.SomethingIsInTheWay;
            }
        }

        return Refusal.None;
    }

    /// <summary>Finds what stops a charge on any of the tiles that they enter with their next step. A wall counts before a heap, and a heap before a ditch.</summary>
    private static ChargeStop FindStop(Battle battle, GridArea area, GridDirection direction)
    {
        ChargeStop stop = ChargeStop.Nothing;

        for (int index = 0; index < area.Size; index++)
        {
            GridPlace tile = area.GetBeside(direction, index);

            if (battle.Setup.Map.IsClosed(tile))
            {
                return ChargeStop.Wall;
            }

            if (battle.GetEarth(tile) == Earth.Heap)
            {
                stop = ChargeStop.Heap;
            }
            else if (battle.GetEarth(tile) == Earth.Ditch && stop == ChargeStop.Nothing)
            {
                stop = ChargeStop.Ditch;
            }
        }

        return stop;
    }

    /// <summary>Refuses to push somebody to where the side of whoever strikes cannot see what is there.</summary>
    private static Refusal CheckPush(Battle battle, int striker, GridPlace from, int target)
    {
        GridArea strikerArea = new(from, battle.GetKind(striker).Size);
        GridArea targetArea = battle.GetArea(target);

        if (!battle.GetKind(striker).Blow.Pushes || strikerArea.FindStraightWayTo(targetArea) is not (GridDirection, int) way)
        {
            return Refusal.None;
        }

        BlowResult result = Foresee(battle, striker, from, target);

        if (result.PushedTo is null && !result.IsPushedAgainst)
        {
            return Refusal.None;
        }

        GridArea pushed = targetArea.Next(way.Direction);

        for (int index = 0; index < pushed.TileCount; index++)
        {
            GridPlace tile = pushed.GetTile(index);

            if (!targetArea.Contains(tile) && !IsKnown(battle, battle.GetSide(striker), tile))
            {
                return Refusal.LeadsIntoTheDark;
            }
        }

        return Refusal.None;
    }

    /// <summary>
    /// Says whether a side knows everything about a tile that matters for a blow. It does when it sees the tile. It also does when
    /// the tile is closed and the side has seen it before, because walls stay where they are.
    /// </summary>
    private static bool IsKnown(Battle battle, Side side, GridPlace tile)
    {
        if (!battle.Setup.Map.Contains(tile))
        {
            return true;
        }

        TileMemory memory = battle.GetMemory(side, tile);
        return memory.IsSeen || (memory.WasSeen && battle.Setup.Map.IsClosed(tile));
    }

    /// <summary>Says whether another one of the same kind and side as whoever strikes is beside whoever is struck.</summary>
    private static bool IsAnotherBeside(Battle battle, int striker, GridArea targetArea)
    {
        for (int index = 0; index < targetArea.BesideCount; index++)
        {
            int other = battle.FindPieceAt(targetArea.GetBeside(index));

            if (other != Battle.Nobody
                && other != striker
                && battle.GetSide(other) == battle.GetSide(striker)
                && battle.GetKind(other).Key == battle.GetKind(striker).Key)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Says whether somebody who is pushed has room. Whoever strikes is never in the way, because they push away from themselves.</summary>
    private static bool HasRoom(Battle battle, int pushed, int striker, GridArea area)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            GridPlace tile = area.GetTile(index);
            int other = battle.FindPieceAt(tile);

            if (battle.Setup.Map.IsClosed(tile)
                || battle.GetEarth(tile) == Earth.Heap
                || (other != Battle.Nobody && other != pushed && other != striker))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Says whether somebody stands in a ditch or on a heap. Both hold them so well that nobody can push them.</summary>
    private static bool StandsInOrOnEarth(Battle battle, GridArea area)
    {
        return HasEarth(battle, area, Earth.Ditch) || HasEarth(battle, area, Earth.Heap);
    }

    private static bool HasEarth(Battle battle, GridArea area, Earth earth)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            if (battle.GetEarth(area.GetTile(index)) == earth)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Makes the heaps level that somebody has run against.</summary>
    private static void Flatten(Battle battle, GridArea strikerArea, GridArea targetArea)
    {
        GridDirection direction = strikerArea.FindStraightWayTo(targetArea)!.Value.Direction;

        for (int index = 0; index < strikerArea.Size; index++)
        {
            GridPlace tile = strikerArea.GetBeside(direction, index);

            if (battle.GetEarth(tile) == Earth.Heap)
            {
                battle.SetEarth(tile, Earth.Level);
            }
        }
    }

    private static int TakeFrom(ref int heartsLeft, int hearts)
    {
        int taken = Math.Min(heartsLeft, hearts);
        heartsLeft -= taken;
        return taken;
    }

    /// <summary>How a charge ends.</summary>
    /// <param name="EndsAt">Where whoever charges ends up.</param>
    /// <param name="StoppedBy">What stopped them.</param>
    /// <param name="Refusal">Why the charge is not allowed.</param>
    private readonly record struct Charge(GridPlace EndsAt, ChargeStop StoppedBy, Refusal Refusal);

    /// <summary>What is in the way of a throw, as a side knows it. Where it sees nothing, nobody throws through.</summary>
    private readonly struct ThrowCover(Battle battle, Side side) : IGridCover
    {
        public bool Contains(GridPlace tile)
        {
            return battle.Setup.Map.Contains(tile);
        }

        public bool Hides(GridPlace tile)
        {
            return !battle.Sees(side, tile) || new BattleCover(battle).Hides(tile);
        }
    }
}

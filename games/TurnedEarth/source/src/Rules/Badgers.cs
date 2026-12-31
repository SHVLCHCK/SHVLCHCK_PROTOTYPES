// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>
/// The rules of the badger: what it can announce, and what comes of it one round later. It always does exactly what it announced,
/// whatever has changed meanwhile.
/// </summary>
/// <remarks>
/// It announces only what its side can know: a charge ends before the first tile that nobody of its side has ever seen, and it
/// bursts up only where they have been.
/// </remarks>
internal static class Badgers
{
    private const int DirectionCount = 4;

    /// <summary>With more tiles than this, the search for a free tile needs room of its own.</summary>
    private const int TilesOfAUsualMap = 1024;

    /// <summary>Says whether somebody can carry out now what they have announced.</summary>
    public static Refusal CheckCarryOut(Battle battle, int piece)
    {
        return piece != battle.Setup.Badger ? Refusal.CannotDoThat
            : !battle.HasToCarryOut ? Refusal.NothingIsAnnounced
            : Refusal.None;
    }

    /// <summary>Says whether somebody can announce a charge.</summary>
    /// <param name="battle">The situation.</param>
    /// <param name="piece">Who announces it.</param>
    /// <param name="endsAt">Where the charge ends if nothing stops it. It always goes as far as it can.</param>
    public static Refusal CheckAnnounceCharge(Battle battle, int piece, GridPlace endsAt)
    {
        if (piece != battle.Setup.Badger)
        {
            return Refusal.CannotDoThat;
        }

        return CheckCharge(battle, FindChargeTo(battle, endsAt));
    }

    /// <summary>Says whether somebody can dig themselves in, to burst up somewhere else.</summary>
    /// <param name="battle">The situation.</param>
    /// <param name="piece">Who digs.</param>
    /// <param name="place">Where they burst up.</param>
    public static Refusal CheckDigIn(Battle battle, int piece, GridPlace place)
    {
        if (piece != battle.Setup.Badger)
        {
            return Refusal.CannotDoThat;
        }

        GridArea area = battle.GetArea(piece);
        int steps = area.Place.GetStepsTo(place);
        return steps == 0 ? Refusal.StandsThere
            : steps > GetStage(battle).BurrowSteps || !CanBurstUpOn(battle, new GridArea(place, area.Size)) ? Refusal.CannotComeUpThere
            : CheckRepeat(battle, CreateBurst(battle, place));
    }

    /// <summary>Adds a command for everything that the badger can announce now, always in the same order.</summary>
    public static void AddAnnouncements(Battle battle, List<BattleCommand> commands)
    {
        int badger = battle.Setup.Badger;

        for (int direction = 0; direction < DirectionCount; direction++)
        {
            Announcement charge = FindCharge(battle, (GridDirection)direction);

            if (CheckCharge(battle, charge) == Refusal.None)
            {
                commands.Add(BattleCommand.AnnounceCharge(badger, charge.EndsAt.Place));
            }
        }

        GridPlace standsAt = battle.GetPiece(badger).Place;
        int reach = GetStage(battle).BurrowSteps;

        for (int row = standsAt.Row - reach; row <= standsAt.Row + reach; row++)
        {
            for (int column = standsAt.Column - reach; column <= standsAt.Column + reach; column++)
            {
                if (CheckDigIn(battle, badger, new GridPlace(column, row)) == Refusal.None)
                {
                    commands.Add(BattleCommand.DigIn(badger, new GridPlace(column, row)));
                }
            }
        }
    }

    /// <summary>Gives the charge that ends at a place, or nothing when there is none.</summary>
    public static Announcement FindChargeTo(Battle battle, GridPlace endsAt)
    {
        for (int direction = 0; direction < DirectionCount; direction++)
        {
            Announcement charge = FindCharge(battle, (GridDirection)direction);

            if (charge.Steps > 0 && charge.EndsAt.Place == endsAt)
            {
                return charge;
            }
        }

        return Announcement.Nothing;
    }

    /// <summary>Gives what the badger announces when it digs itself in.</summary>
    /// <param name="battle">The situation.</param>
    /// <param name="place">Where it bursts up.</param>
    public static Announcement CreateBurst(Battle battle, GridPlace place)
    {
        GridArea area = new(place, battle.GetKind(battle.Setup.Badger).Size);
        return new Announcement(AnnouncedDeed.Burst, battle.Round + 1, area, default, Steps: 0);
    }

    /// <summary>Does what the badger had announced for this round.</summary>
    /// <param name="battle">The situation.</param>
    /// <param name="hits">Gets everybody who was in its way. Without a list, nobody is told.</param>
    public static BadgerDeed CarryOut(Battle battle, List<BadgerHit>? hits = null)
    {
        Announcement announced = battle.Announced;
        battle.TakeUpAnnouncement();
        return announced.Deed == AnnouncedDeed.Charge ? Charge(battle, announced, hits) : BurstUp(battle, announced, hits);
    }

    private static BadgerStage GetStage(Battle battle)
    {
        int badger = battle.Setup.Badger;
        BadgerKind kind = battle.GetKind(badger).Badger!;
        return kind.Stages[kind.FindStage(battle.GetPiece(badger).Hearts)];
    }

    /// <summary>Allows only a charge that somebody can stop, because there is ground to dig in its way.</summary>
    private static Refusal CheckCharge(Battle battle, Announcement charge)
    {
        for (int index = 0; index < charge.TileCount; index++)
        {
            if (CanBeDug(battle, charge.GetTile(index)))
            {
                return CheckRepeat(battle, charge);
            }
        }

        return Refusal.CannotChargeThere;
    }

    private static bool CanBeDug(Battle battle, GridPlace tile)
    {
        return battle.Setup.Map.GetGround(tile).IsSoft && !battle.IsHole(tile);
    }

    private static Refusal CheckRepeat(Battle battle, Announcement next)
    {
        return next.IsSameDeedAs(battle.LastDeed) ? Refusal.DidItJustBefore : Refusal.None;
    }

    private static Announcement FindCharge(Battle battle, GridDirection direction)
    {
        GridArea from = battle.GetArea(battle.Setup.Badger);
        GridArea runner = from;
        int most = GetStage(battle).ChargeSteps;
        int steps = 0;

        while (steps < most && IsOpenAhead(battle, runner, direction))
        {
            runner = runner.Next(direction);
            steps++;
        }

        return new Announcement(AnnouncedDeed.Charge, battle.Round + 1, from, direction, steps);
    }

    private static bool IsOpenAhead(Battle battle, GridArea area, GridDirection direction)
    {
        for (int index = 0; index < area.Size; index++)
        {
            if (!IsKnownAndOpen(battle, area.GetBeside(direction, index)))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsKnownAndOpen(Battle battle, GridPlace tile)
    {
        return !battle.Setup.Map.IsClosed(tile) && battle.GetMemory(battle.GetSide(battle.Setup.Badger), tile).WasSeen;
    }

    /// <summary>
    /// Says whether the badger could burst up on an area. All of it has to be ground that can be dug, so that somebody can always dig
    /// a ditch there.
    /// </summary>
    private static bool CanBurstUpOn(Battle battle, GridArea area)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            GridPlace tile = area.GetTile(index);

            if (!IsKnownAndOpen(battle, tile) || !CanBeDug(battle, tile))
            {
                return false;
            }
        }

        return true;
    }

    private static BadgerDeed Charge(Battle battle, Announcement announced, List<BadgerHit>? hits)
    {
        GridArea area = announced.From;
        bool hasHitSomebody = false;
        bool isStuck = false;
        bool isStopped = false;

        for (int step = 0; step < announced.Steps && !isStuck; step++)
        {
            GridArea next = area.Next(announced.Direction);

            if (IsAnybodyOn(battle, next))
            {
                // Only the first one in its way is hit, or two who stand side by side.
                isStopped = hasHitSomebody || !HitEverybodyAhead(battle, next, announced.Direction, hits);
                hasHitSomebody = true;

                if (isStopped)
                {
                    break;
                }
            }

            area = next;
            isStuck = HasDitch(battle, area);
        }

        FlattenHeaps(battle, announced, area);

        if (area != announced.From)
        {
            battle.MoveTo(battle.Setup.Badger, area.Place);
        }

        return Arrive(battle, announced, isStuck, isStopped);
    }

    private static BadgerDeed BurstUp(Battle battle, Announcement announced, List<BadgerHit>? hits)
    {
        int hearts = battle.GetKind(battle.Setup.Badger).Badger!.HeartsForBurst;

        for (int index = 0; index < announced.TileCount; index++)
        {
            int piece = battle.FindPieceAt(announced.GetTile(index));

            if (piece != Battle.Nobody)
            {
                // It comes up whatever happens, so whoever finds no free tile in reach is out.
                GridPlace? landing = FindNearestFreePlace(battle, piece, announced.From);
                Hit(battle, piece, landing is null ? battle.GetPiece(piece).Hearts : hearts, landing, hits);
            }
        }

        FlattenHeaps(battle, announced, announced.From);
        battle.ComeUp(battle.Setup.Badger, announced.From.Place);
        return Arrive(battle, announced, HasDitch(battle, announced.From), isStopped: false);
    }

    private static BadgerDeed Arrive(Battle battle, Announcement announced, bool isStuck, bool isStopped)
    {
        int badger = battle.Setup.Badger;

        if (isStuck)
        {
            // The turn that goes on now counts too, and it still has to miss the next one.
            battle.Change(badger, battle.GetPiece(badger) with { TurnsStuck = battle.GetKind(badger).Badger!.TurnsStuck + 1 });
        }

        return new BadgerDeed(announced, battle.GetArea(badger), isStuck, isStopped);
    }

    /// <summary>Takes hearts from somebody and pushes them aside.</summary>
    /// <param name="battle">The situation.</param>
    /// <param name="piece">Who is hit.</param>
    /// <param name="hearts">How many hearts they lose.</param>
    /// <param name="landing">Where they are pushed to, or null when they stay.</param>
    /// <param name="hits">Gets what happened.</param>
    private static void Hit(Battle battle, int piece, int hearts, GridPlace? landing, List<BadgerHit>? hits)
    {
        int lost = Math.Min(hearts, battle.GetPiece(piece).Hearts);
        battle.TakeHearts(piece, lost);
        bool isOut = battle.GetPiece(piece).IsOut;
        bool isHeld = false;

        if (!isOut && landing is GridPlace place)
        {
            battle.MoveTo(piece, place);
            isHeld = HasDitch(battle, battle.GetArea(piece));
            battle.Change(piece, battle.GetPiece(piece) with { TurnsHeld = isHeld ? battle.Setup.Numbers.TurnsHeld : 0 });
        }

        hits?.Add(new BadgerHit(piece, lost, isOut, isOut ? null : landing, isHeld));
    }

    /// <summary>Hits everybody on the tiles that the badger enters with its next step.</summary>
    /// <returns>True when all of them are gone from there.</returns>
    private static bool HitEverybodyAhead(Battle battle, GridArea next, GridDirection direction, List<BadgerHit>? hits)
    {
        int hearts = battle.GetKind(battle.Setup.Badger).Badger!.HeartsForCharge;
        int lastHit = Battle.Nobody;

        for (int index = 0; index < next.TileCount; index++)
        {
            int piece = battle.FindPieceAt(next.GetTile(index));

            // Somebody large who could not be pushed aside is found on each of their tiles.
            if (piece != Battle.Nobody && piece != battle.Setup.Badger && piece != lastHit)
            {
                Hit(battle, piece, hearts, FindPlaceAside(battle, piece, next, direction), hits);
                lastHit = piece;
            }
        }

        return !IsAnybodyOn(battle, next);
    }

    /// <summary>
    /// Finds where somebody stands who is pushed out of the way of a charge: beside the way, on the nearer side, or else on the other one.
    /// </summary>
    /// <returns>The place, or null when there is no room on either side.</returns>
    private static GridPlace? FindPlaceAside(Battle battle, int piece, GridArea next, GridDirection direction)
    {
        GridArea area = battle.GetArea(piece);
        bool goesSideways = direction is GridDirection.Left or GridDirection.Right;
        GridPlace before = goesSideways
            ? area.Place with { Row = next.Place.Row - area.Size }
            : area.Place with { Column = next.Place.Column - area.Size };
        GridPlace after = goesSideways
            ? area.Place with { Row = next.Place.Row + next.Size }
            : area.Place with { Column = next.Place.Column + next.Size };
        bool isBeforeNearer = area.Place.GetStepsTo(before) <= area.Place.GetStepsTo(after);
        GridPlace nearer = isBeforeNearer ? before : after;
        GridPlace farther = isBeforeNearer ? after : before;

        return CanLandOn(battle, piece, area with { Place = nearer }) ? nearer
            : CanLandOn(battle, piece, area with { Place = farther }) ? farther
            : null;
    }

    /// <summary>
    /// Finds the nearest place where somebody can stand who has to make room. It looks only where they could get to on open ground, so
    /// nobody ends up behind a wall.
    /// </summary>
    /// <returns>The place, or null when there is none in reach.</returns>
    private static GridPlace? FindNearestFreePlace(Battle battle, int piece, GridArea taken)
    {
        BattleMap map = battle.Setup.Map;
        int tileCount = map.Columns * map.Rows;
        Span<int> places = tileCount <= TilesOfAUsualMap ? stackalloc int[tileCount] : new int[tileCount];
        Span<bool> isFound = tileCount <= TilesOfAUsualMap ? stackalloc bool[tileCount] : new bool[tileCount];
        isFound.Clear();
        GridArea area = battle.GetArea(piece);
        places[0] = map.GetIndex(area.Place);
        isFound[places[0]] = true;
        int count = 1;

        for (int index = 0; index < count; index++)
        {
            GridPlace place = new(places[index] % map.Columns, places[index] / map.Columns);

            if (!SharesTile(area with { Place = place }, taken) && CanLandOn(battle, piece, area with { Place = place }))
            {
                return place;
            }

            for (int direction = 0; direction < DirectionCount; direction++)
            {
                GridArea next = new(place.Next((GridDirection)direction), area.Size);

                if (IsOpen(map, next) && !isFound[map.GetIndex(next.Place)])
                {
                    isFound[map.GetIndex(next.Place)] = true;
                    places[count] = map.GetIndex(next.Place);
                    count++;
                }
            }
        }

        return null;
    }

    private static bool IsOpen(BattleMap map, GridArea area)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            if (map.IsClosed(area.GetTile(index)))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Says whether somebody can be pushed to an area. As with every push, a heap is in the way and a ditch is not.</summary>
    private static bool CanLandOn(Battle battle, int piece, GridArea area)
    {
        if (!IsOpen(battle.Setup.Map, area))
        {
            return false;
        }

        for (int index = 0; index < area.TileCount; index++)
        {
            int other = battle.FindPieceAt(area.GetTile(index));

            if ((other != Battle.Nobody && other != piece) || battle.GetEarth(area.GetTile(index)) == Earth.Heap)
            {
                return false;
            }
        }

        return true;
    }

    private static bool SharesTile(GridArea first, GridArea second)
    {
        for (int index = 0; index < first.TileCount; index++)
        {
            if (second.Contains(first.GetTile(index)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Says whether somebody else than the badger stands on an area.</summary>
    private static bool IsAnybodyOn(Battle battle, GridArea area)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            int piece = battle.FindPieceAt(area.GetTile(index));

            if (piece != Battle.Nobody && piece != battle.Setup.Badger)
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasDitch(Battle battle, GridArea area)
    {
        for (int index = 0; index < area.TileCount; index++)
        {
            if (battle.GetEarth(area.GetTile(index)) == Earth.Ditch)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Makes every heap level that the badger has come over.</summary>
    /// <param name="battle">The situation.</param>
    /// <param name="announced">What it does.</param>
    /// <param name="endsAt">Where it ends up. Tiles of a charge beyond this stay as they are.</param>
    private static void FlattenHeaps(Battle battle, Announcement announced, GridArea endsAt)
    {
        int count = announced.Deed == AnnouncedDeed.Charge
            ? announced.From.Place.GetStepsTo(endsAt.Place) * announced.From.Size
            : announced.TileCount;

        for (int index = 0; index < count; index++)
        {
            GridPlace tile = announced.GetTile(index);

            if (battle.GetEarth(tile) == Earth.Heap)
            {
                battle.SetEarth(tile, Earth.Level);
            }
        }
    }
}

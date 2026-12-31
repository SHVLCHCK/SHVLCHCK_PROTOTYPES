// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>
/// Says how good a situation is for a side, with a few simple questions that a person would ask too. How important each one is comes
/// from <c>planning.json</c>.
/// </summary>
internal sealed class BattleJudge
{
    private readonly PieceWeights[] weights;
    private readonly JudgeSettings settings;
    private readonly WayTable ways;
    private readonly StrikeTable strikes;

    /// <summary>Where a side goes that knows nobody of the others, or null.</summary>
    private readonly GridPlace? goal;

    /// <summary>For each piece the tiles that they can strike in their next turn, or null when they cannot strike.</summary>
    private readonly ulong[]?[] strikeTiles;

    /// <summary>How much of its caution the own side still has in this round, in percent.</summary>
    private readonly int cautionLeft;

    /// <summary>How much the blow of each piece counts, in percent.</summary>
    private readonly int[] strikePercents;

    /// <param name="start">The situation in which the turn begins.</param>
    /// <param name="settings">The importance of everything.</param>
    /// <param name="goal">Where a side goes that knows nobody of the others, or null.</param>
    public BattleJudge(Battle start, JudgeSettings settings, GridPlace? goal)
    {
        this.settings = settings;
        this.goal = goal;
        weights = [.. start.Setup.Pieces.Select(piece => settings.Pieces[piece.Kind.Key])];
        cautionLeft = settings.GetCautionLeft(start.Round);
        ways = new WayTable(start);
        strikes = new StrikeTable(start.Setup);
        strikeTiles = new ulong[]?[start.PieceCount];
        strikePercents = new int[start.PieceCount];
    }

    /// <summary>Gives a number for what digging has made of the ground. It is 0 while everything is level.</summary>
    public static ulong GetEarthKey(Battle battle)
    {
        ulong key = 0;

        for (int tile = battle.FindNextDugTile(0); tile >= 0; tile = battle.FindNextDugTile(tile + 1))
        {
            key = SituationKey.Mix(key, ((ulong)tile << 2) + (ulong)(battle.GetEarth(tile) + 1) + 1);
        }

        return key;
    }

    /// <summary>Answers all questions about a situation.</summary>
    public Judgment Judge(Battle battle, Side side)
    {
        FindStrikes(battle);
        int standing = 0;
        int hearts = 0;
        int missedTurns = 0;
        int ownDanger = 0;
        int theirDanger = 0;
        int wayToGoal = 0;
        int together = 0;

        for (int piece = 0; piece < battle.PieceCount; piece++)
        {
            PieceState state = battle.GetPiece(piece);

            if (state.IsOut)
            {
                continue;
            }

            bool isOwn = battle.GetSide(piece) == side;
            int sign = isOwn ? 1 : -1;
            int percent = isOwn ? 100 : -settings.AttackPercent;
            standing += weights[piece].Standing * percent / 100;
            hearts += weights[piece].Heart * state.Hearts * percent / 100;

            if (state.IsWaiting)
            {
                continue;
            }

            missedTurns -= sign * CountMissedTurns(battle, piece);
            int danger = FindDanger(battle, piece);

            if (!isOwn)
            {
                theirDanger += danger;
                continue;
            }

            ownDanger -= danger * cautionLeft / 100;
            wayToGoal -= weights[piece].StepToGoal * Math.Min(CountStepsToGoal(battle, piece), settings.FarthestSteps);
            together += HasFriendNear(battle, piece) ? weights[piece].FriendNear : 0;
        }

        return new Judgment(
            standing, hearts, missedTurns, ownDanger, theirDanger, wayToGoal, together, JudgeBadger(battle, side), JudgeGoal(battle, side));
    }

    /// <summary>
    /// Says how far the battle's goal is: who has won, how much grain is gone or about to go, which holes are closed, and how far the
    /// raiders are from the grain and whoever digs from the next hole.
    /// </summary>
    private int JudgeGoal(Battle battle, Side side)
    {
        if (battle.Setup.Goal is not BattleGoal goal)
        {
            return 0;
        }

        GoalWeights worth = settings.Goal;

        if (battle.Winner is Side winner)
        {
            return winner == side ? worth.Won : -worth.Won;
        }

        if (goal.Kind != GoalKind.KeepTheGrain)
        {
            return 0;
        }

        int sacksTaken = goal.Sacks - battle.GrainLeft;
        int steps = 0;

        for (int piece = 0; piece < battle.PieceCount; piece++)
        {
            if (!battle.GetPiece(piece).IsHere)
            {
                continue;
            }

            if (battle.GetSide(piece) == Side.Raiders)
            {
                sacksTaken += battle.TakesGrain(piece) ? 1 : 0;
                steps += side == Side.Raiders ? CountStepsBeside(battle, piece, goal.Grain) * worth.StepToGrain : 0;
            }
            else if (side == Side.Villagers && battle.GetKind(piece).Special?.Kind == SpecialKind.Dig)
            {
                steps += CountStepsToOpenHole(battle, piece) * worth.StepToHole;
            }
        }

        int forVillagers = (battle.CountClosedHoles() * worth.HoleClosed) - (sacksTaken * worth.Sack);
        return (side == Side.Villagers ? forVillagers : -forVillagers) - steps;
    }

    private int CountStepsToOpenHole(Battle battle, int piece)
    {
        int fewest = WayTable.NoWay;

        for (int index = 0; index < battle.Setup.Holes.Count; index++)
        {
            GridPlace hole = battle.Setup.Holes[index];

            if (battle.HasOpenHole(hole))
            {
                fewest = Math.Min(fewest, CountStepsBeside(battle, piece, hole));
            }
        }

        return fewest == WayTable.NoWay ? 0 : Math.Min(fewest, settings.FarthestSteps);
    }

    private int CountStepsBeside(Battle battle, int piece, IReadOnlyList<GridPlace> tiles)
    {
        int fewest = WayTable.NoWay;

        for (int index = 0; index < tiles.Count; index++)
        {
            fewest = Math.Min(fewest, CountStepsBeside(battle, piece, tiles[index]));
        }

        return Math.Min(fewest, settings.FarthestSteps);
    }

    /// <summary>Counts the steps to the nearest of the tiles beside one.</summary>
    private int CountStepsBeside(Battle battle, int piece, GridPlace tile)
    {
        GridArea target = new(tile, Size: 1);
        GridPlace place = battle.GetPiece(piece).Place;
        int fewest = WayTable.NoWay;

        for (int index = 0; index < target.BesideCount; index++)
        {
            GridPlace beside = target.GetBeside(index);

            if (!battle.Setup.Map.IsClosed(beside))
            {
                fewest = Math.Min(fewest, ways.GetSteps(place, beside, battle.GetKind(piece).Size));
            }
        }

        return fewest;
    }

    /// <summary>
    /// Says who can strike next. While somebody of a side has finished already, its turn is under way, and the others are next.
    /// </summary>
    private static Side FindNextSide(Battle battle)
    {
        for (int piece = 0; piece < battle.PieceCount; piece++)
        {
            if (battle.GetSide(piece) == battle.Turn && battle.GetPiece(piece).IsFinished)
            {
                return battle.Turn.GetOther();
            }
        }

        return battle.Turn;
    }

    /// <summary>Says whether a ditch is waiting on one of the tiles that the badger has announced.</summary>
    private static bool LeadsIntoDitch(Battle battle)
    {
        for (int index = 0; index < battle.Announced.TileCount; index++)
        {
            if (battle.GetEarth(battle.Announced.GetTile(index)) == Earth.Ditch)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Says whether somebody can still go away before the badger does what it has announced.</summary>
    private static bool CanStillGoAway(Battle battle, int piece)
    {
        if (battle.HasToCarryOut)
        {
            return false;
        }

        return battle.GetSide(piece) == battle.Turn ? !battle.GetPiece(piece).IsFinished : battle.Turn == Side.Raiders;
    }

    /// <summary>Counts how many of a number of turns are left in the next turn of somebody.</summary>
    private static int CountTurnsLeft(Battle battle, int piece, int turns)
    {
        // For whoever is finished, this turn counts as over.
        return battle.GetPiece(piece).IsFinished && battle.GetSide(piece) == battle.Turn ? Math.Max(turns - 1, 0) : turns;
    }

    private int CountMissedTurns(Battle battle, int piece)
    {
        PieceState state = battle.GetPiece(piece);
        int price = weights[piece].MissedTurn;
        int lost = CountTurnsLeft(battle, piece, state.TurnsDazed) * price;
        lost += CountTurnsLeft(battle, piece, state.TurnsHeld) * price / 2;
        lost += CountTurnsLeft(battle, piece, state.TurnsStuck) * price;

        // Fewer steps count as a part of not being able to go.
        int steps = Math.Max(battle.GetKind(piece).Steps, 1);
        return lost + (Math.Min(state.StepsTaken, steps) * price / 2 / steps);
    }

    private void FindStrikes(Battle battle)
    {
        ulong earthKey = GetEarthKey(battle);
        Side next = FindNextSide(battle);

        for (int piece = 0; piece < battle.PieceCount; piece++)
        {
            PieceState state = battle.GetPiece(piece);

            // What the badger will do next is a question of its own.
            if (!state.IsHere || battle.GetKind(piece).Badger is not null || CountTurnsLeft(battle, piece, state.TurnsDazed) > 0)
            {
                strikeTiles[piece] = null;
                continue;
            }

            Side side = battle.GetSide(piece);
            bool isHeld = CountTurnsLeft(battle, piece, state.TurnsHeld) > 0;
            int steps = isHeld ? 0 : Math.Max(battle.GetKind(piece).Steps - state.StepsTaken, 0);
            strikeTiles[piece] = strikes.Find(battle, earthKey, piece, steps);

            // Raiders whom nobody sees cannot strike in their next turn, but in the one after it.
            bool comesUnseen = side == Side.Raiders && !battle.SeesPiece(Side.Villagers, piece);
            strikePercents[piece] = side == next && !comesUnseen ? 100 : settings.LaterPercent;
        }
    }

    /// <summary>
    /// Says what will come of the badger: who loses hearts where it has announced to come or in its cloud, and whether it gets stuck.
    /// </summary>
    private int JudgeBadger(Battle battle, Side side)
    {
        int badger = battle.Setup.Badger;

        if (badger == Battle.Nobody)
        {
            return 0;
        }

        BadgerKind kind = battle.GetKind(badger).Badger!;
        int heartsForDeed = battle.Announced.Deed == AnnouncedDeed.Charge ? kind.HeartsForCharge : kind.HeartsForBurst;
        int worth = 0;

        for (int piece = 0; piece < battle.PieceCount; piece++)
        {
            if (piece == badger || !battle.GetPiece(piece).IsHere)
            {
                continue;
            }

            GridArea area = battle.GetArea(piece);
            int lost = (battle.Announced.Touches(area) ? heartsForDeed : 0) + (battle.IsInCloud(area) ? kind.Cloud.Hearts : 0);

            if (lost > 0)
            {
                int price = FindPrice(battle, piece, lost) * (CanStillGoAway(battle, piece) ? settings.LaterPercent : 100) / 100;
                worth += battle.GetSide(piece) == side ? -price : price * settings.AttackPercent / 100;
            }
        }

        if (LeadsIntoDitch(battle))
        {
            int price = weights[badger].MissedTurn * (kind.TurnsStuck + 1);
            worth += battle.GetSide(badger) == side ? -price : price;
        }

        return worth;
    }

    /// <summary>Says what it costs when somebody loses hearts.</summary>
    private int FindPrice(Battle battle, int piece, int hearts)
    {
        int left = battle.GetPiece(piece).Hearts;
        return (Math.Min(hearts, left) * weights[piece].Heart) + (hearts >= left ? weights[piece].Standing : 0);
    }

    /// <summary>
    /// Says whether no blow will count against the badger in the next turn of the villagers, because it is not stuck or climbs out before.
    /// </summary>
    private static bool ShrugsOffNextBlows(Battle battle, PieceState badger)
    {
        bool isTheirTurn = battle.Turn == Side.Villagers && FindNextSide(battle) == Side.Villagers;
        return badger.TurnsStuck == 0 || (badger.TurnsStuck == 1 && !isTheirTurn);
    }

    /// <summary>Says how much of somebody the others could take in their next turn, as far as this piece cares about it.</summary>
    private int FindDanger(Battle battle, int piece)
    {
        if (piece == battle.Setup.Badger && ShrugsOffNextBlows(battle, battle.GetPiece(piece)))
        {
            return 0;
        }

        GridArea area = battle.GetArea(piece);
        Side side = battle.GetSide(piece);
        int heartsLeft = battle.GetPiece(piece).Hearts;
        int danger = 0;

        for (int other = 0; other < battle.PieceCount && heartsLeft > 0; other++)
        {
            if (strikeTiles[other] is not ulong[] tiles || battle.GetSide(other) == side || !strikes.Contains(tiles, area))
            {
                continue;
            }

            int lost = Math.Min(battle.GetKind(other).Blow.Hearts, heartsLeft);
            heartsLeft -= lost;
            danger += ((lost * weights[piece].Heart) + (heartsLeft == 0 ? weights[piece].Standing : 0)) * strikePercents[other] / 100;
        }

        return danger * weights[piece].CautionPercent / 100;
    }

    /// <summary>Counts the steps that are missing until somebody can strike in one turn.</summary>
    private int CountStepsToGoal(Battle battle, int piece)
    {
        GridPlace place = battle.GetPiece(piece).Place;
        PieceKind kind = battle.GetKind(piece);
        int fewest = WayTable.NoWay;
        bool knowsSomebody = false;

        for (int other = 0; other < battle.PieceCount; other++)
        {
            if (battle.GetSide(other) == battle.GetSide(piece) || !IsSomewhere(battle.GetPiece(other)))
            {
                continue;
            }

            // Below the ground the badger is on its way to where it bursts up.
            GridArea otherArea = battle.GetPiece(other).IsUnderground ? battle.Announced.From : battle.GetArea(other);

            if (strikeTiles[piece] is ulong[] tiles && strikes.Contains(tiles, otherArea))
            {
                return 0;
            }

            knowsSomebody = true;
            fewest = Math.Min(fewest, ways.GetSteps(place, otherArea.Place, kind.Size) - kind.Blow.Reach);
        }

        // Whoever is too far away to strike has at least one step to go.
        return knowsSomebody ? Math.Max(fewest, 1)
            : goal is GridPlace searched ? ways.GetSteps(place, searched, kind.Size)
            : 0;
    }

    private static bool IsSomewhere(PieceState state)
    {
        return state.IsHere || (state.IsUnderground && !state.IsOut);
    }

    private bool HasFriendNear(Battle battle, int piece)
    {
        GridPlace place = battle.GetPiece(piece).Place;

        for (int friend = 0; friend < battle.PieceCount; friend++)
        {
            if (friend != piece
                && battle.GetSide(friend) == battle.GetSide(piece)
                && battle.GetPiece(friend).IsHere
                && battle.GetPiece(friend).Place.GetStepsTo(place) <= settings.NearSteps)
            {
                return true;
            }
        }

        return false;
    }
}

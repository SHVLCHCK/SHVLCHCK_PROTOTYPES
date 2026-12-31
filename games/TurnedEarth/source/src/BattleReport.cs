// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Drawing;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth;

/// <summary>Describes a battle for someone who cannot see the picture: who stands where, whose turn it is and what is possible.</summary>
/// <remarks>
/// It tells everything, also what the player cannot see. What the picture shows is in <c>isSeen</c> of everybody and in
/// <c>seenMap</c>. That is what the villagers know while the computer leads the raiders, and else what the side knows whose turn it is.
/// </remarks>
internal static class BattleReport
{
    /// <summary>The signs for everybody on the maps, by their number in the battle.</summary>
    private const string PieceSigns = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

    public static void Add(GameState state, BattleDesk desk, HudTexts texts)
    {
        Commander commander = desk.Commander;
        Battle battle = commander.Battle;
        List<BattleCommand> commands = [];
        new BattleRules(battle.Setup).ListCommands(battle, commands);

        state.Add("round", battle.Round);
        state.Add("turn", battle.Turn);
        state.Add("winner", battle.Winner?.ToString().ToLowerInvariant());
        state.Add("end", battle.End);
        AddGoal(state, desk);
        state.AddList("pieces", Enumerable.Range(0, battle.PieceCount), (group, piece) => AddPiece(group, commander, piece, commands, texts.States));
        state.AddList("holes", battle.Setup.Holes, (group, hole) => AddHole(group, battle, hole));
        AddBadger(state, battle, texts);
        state.Add("pointsAt", desk.Pointer.Tile?.ToString());
        state.Add("chosen", GetName(battle, commander.Chosen));
        state.Add("usesSpecial", commander.IsUsingSpecial);
        state.Add("specialTiles", string.Join(' ', commander.SpecialTiles));
        state.Add("isDangerShown", commander.IsDangerShown);
        state.Add("watched", GetName(battle, commander.Watched));
        state.Add("waitsForSecondPress", commander.Proposal is not null);
        state.Add("nextPress", desk.DescribeNow(texts));
        state.AddList("map", DrawMap(battle, tile => DrawTile(battle, tile)), (group, row) => group.Add("row", row));
        state.AddList("seenMap", DrawMap(battle, tile => DrawSeenTile(commander.View, tile)), (group, row) => group.Add("row", row));
        state.AddList("dangerMap", DrawMap(battle, tile => commander.IsInDanger(tile) ? 'x' : '.'), (group, row) => group.Add("row", row));
        state.Add("viewCenter", desk.View.Center);
        state.Add("isHistoryShown", desk.IsHistoryShown);
        state.AddList(
            "happened", WatchingText.ListHappened(commander.Happened, texts), (group, line) => group.Add("text", line));
        AddComputer(state.AddGroup("computer"), desk);
    }

    /// <summary>Tells what the battle is about. A battle without a goal has nothing of this.</summary>
    private static void AddGoal(GameState state, BattleDesk desk)
    {
        Battle battle = desk.Commander.Battle;

        if (battle.Setup.Goal is not BattleGoal goal)
        {
            return;
        }

        GameState group = state.AddGroup("goal");
        group.Add("title", desk.Title);
        group.Add("kind", goal.Kind);
        group.Add("lastRound", goal.LastRound);
        group.Add("holesOpen", goal.HoleCount - desk.Commander.View.ClosedHoles);
        group.Add("sacks", battle.GrainLeft);
    }

    /// <summary>Tells how the computer thinks. Its best plans come with the reasons for the score of each.</summary>
    private static void AddComputer(GameState group, BattleDesk desk)
    {
        Battle battle = desk.Commander.Battle;
        group.Add("isPlaying", desk.Computer is not null);
        group.Add("hasTurn", desk.IsWatching);
        group.Add("isThinking", desk.IsComputerThinking);
        group.Add("level", desk.Level);
        group.Add("situations", desk.Computer?.Situations ?? 0);
        group.Add("planCount", desk.Computer?.PlanCount ?? 0);
        group.AddList("bestPlans", desk.Computer?.Explanation ?? [], (entry, plan) =>
        {
            entry.Add("score", plan.Score);
            entry.Add("isChosen", plan.IsChosen);
            entry.Add("commands", PlanText.DescribeCommands(battle, plan.Commands));
            entry.Add("answer", PlanText.DescribeCommands(battle, plan.Answer));
            entry.Add("reasons", PlanText.DescribeReasons(plan.Reasons));
        });
    }

    private static void AddPiece(GameState group, Commander commander, int piece, List<BattleCommand> commands, HudStates texts)
    {
        Battle battle = commander.Battle;
        PieceState pieceState = battle.GetPiece(piece);
        BattleCommand[] own = [.. commands.Where(command => command.Piece == piece)];
        group.Add("name", battle.Setup.Pieces[piece].Name);
        group.Add("sign", GetSign(piece).ToString());
        group.Add("side", battle.GetSide(piece));
        group.Add("place", pieceState.Place.ToString());
        group.Add("size", battle.GetKind(piece).Size);
        group.Add("hearts", pieceState.Hearts);
        group.Add("isOut", pieceState.IsOut);
        group.Add("waitsInHole", pieceState.IsWaiting);
        group.Add("isSeen", battle.SeesPiece(commander.View.Side, piece));
        group.Add("hasGone", pieceState.HasGone);
        group.Add("isFinished", pieceState.IsFinished);
        group.Add("states", string.Join(", ", StateText.ListStates(pieceState, texts)));
        group.Add("canGoTo", string.Join(' ', own.Where(command => command.Kind == CommandKind.Go).Select(command => command.Place)));
        group.Add("canStrike", ListTargets(battle, own, CommandKind.Strike));
        group.Add("canDig", string.Join(", ", own
            .Where(command => command.Kind == CommandKind.Dig)
            .Select(command => $"{command.Place} onto {command.Onto}")));
        group.Add("canFeed", ListTargets(battle, own, CommandKind.Feed));
        group.Add("canWhistleFor", ListTargets(battle, own, CommandKind.Whistle));
        group.Add("canTakeBack", own.Any(command => command.Kind == CommandKind.TakeBack));
    }

    private static string ListTargets(Battle battle, BattleCommand[] commands, CommandKind kind)
    {
        return string.Join(", ", commands.Where(command => command.Kind == kind).Select(command => GetName(battle, command.Target)));
    }

    /// <summary>Tells everything about the badger. A battle without it has nothing of this.</summary>
    private static void AddBadger(GameState state, Battle battle, HudTexts texts)
    {
        int badger = battle.Setup.Badger;

        if (badger == Battle.Nobody)
        {
            return;
        }

        PieceState badgerState = battle.GetPiece(badger);
        Announcement announced = battle.Announced;
        GameState group = state.AddGroup("badger");
        group.Add("announces", announced.Deed);
        group.Add("announcedTiles", ListTiles(Enumerable.Range(0, announced.TileCount).Select(announced.GetTile)));
        group.Add("doesItInRound", announced.Round);
        group.Add("isStuck", badgerState.IsStuck);
        group.Add("isUnderground", badgerState.IsUnderground);
        group.Add("stage", battle.GetKind(badger).Badger!.FindStage(badgerState.Hearts) + 1);
        group.Add("cloudTiles", ListTiles(
            from index in Enumerable.Range(0, battle.Setup.Map.Columns * battle.Setup.Map.Rows)
            let tile = new GridPlace(index % battle.Setup.Map.Columns, index / battle.Setup.Map.Columns)
            where battle.IsInCloud(new GridArea(tile, Size: 1))
            select tile));
        group.Add("about", string.Join(", ", StateText.ListAboutBadger(badgerState, announced, texts)));
    }

    private static string ListTiles(IEnumerable<GridPlace> tiles)
    {
        return string.Join(' ', tiles);
    }

    private static void AddHole(GameState group, Battle battle, GridPlace hole)
    {
        int next = battle.FindNextOutOf(hole, battle.Round + 1);
        group.Add("place", hole.ToString());
        group.Add("isOpen", battle.HasOpenHole(hole));
        group.Add("comesNextRound", GetName(battle, next));
    }

    private static string? GetName(Battle battle, int piece)
    {
        return piece == Battle.Nobody ? null : battle.Setup.Pieces[piece].Name;
    }

    /// <summary>Draws the map as text, from the top to the bottom.</summary>
    private static IEnumerable<string> DrawMap(Battle battle, Func<GridPlace, char> drawTile)
    {
        BattleMap map = battle.Setup.Map;
        return Enumerable.Range(0, map.Rows).Reverse().Select(row => string.Concat(
            Enumerable.Range(0, map.Columns).Select(column => drawTile(new GridPlace(column, row)))));
    }

    private static char DrawTile(Battle battle, GridPlace tile)
    {
        int piece = battle.FindPieceAt(tile);
        return piece != Battle.Nobody ? GetSign(piece)
            : battle.Setup.Map.IsClosed(tile) ? '#'
            : DrawEarth(battle.GetEarth(tile), battle.HasOpenHole(tile));
    }

    private static char DrawSeenTile(SideView view, GridPlace place)
    {
        SeenTile tile = view.GetTile(place);
        return view.FindPieceAt(place) is SeenPiece piece ? GetSign(piece.Number)
            : tile.Sight == TileSight.Hidden ? '?'
            : tile.Ground is { Steps: < 0 } ? '#'
            : DrawEarth(tile.Earth, tile.Hole == HoleKind.Open);
    }

    /// <summary>Gives the sign of open ground: a ditch, a heap, an open hole or nothing special.</summary>
    private static char DrawEarth(Earth earth, bool isOpenHole)
    {
        return earth switch
        {
            Earth.Ditch => '-',
            Earth.Heap => '^',
            _ => isOpenHole ? '*' : '.',
        };
    }

    private static char GetSign(int piece)
    {
        return piece < PieceSigns.Length ? PieceSigns[piece] : '+';
    }
}

// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>
/// The rules of a battle: which commands are allowed, what each one will do, and doing it. Everything uses whole numbers, and there
/// is no chance.
/// </summary>
/// <remarks>
/// It keeps room to work in, so that it makes no garbage. One of them serves any number of copies of a battle, but only one thread.
/// <para>
/// No answer depends on something that the side whose turn it is cannot see. What it asks for is refused instead, so that nobody
/// learns by trying what is hidden from them. <see cref="Blows"/>, <see cref="Specials"/> and <see cref="Badgers"/> have the rules of
/// these three.
/// </para>
/// </remarks>
internal sealed class BattleRules
{
    private readonly GridWays ways;

    public BattleRules(BattleSetup setup)
    {
        ways = new GridWays(setup.Map.Columns, setup.Map.Rows);
    }

    /// <summary>Says whether a command is allowed.</summary>
    /// <returns>The reason why not, or <see cref="Refusal.None"/>.</returns>
    public Refusal Check(Battle battle, BattleCommand command)
    {
        if (battle.Winner is not null)
        {
            return Refusal.BattleIsOver;
        }

        if (command.Kind == CommandKind.EndTurn)
        {
            return battle.HasToCarryOut ? Refusal.BadgerIsFirst : Refusal.None;
        }

        Refusal refusal = CheckPiece(battle, command.Piece);

        if (refusal != Refusal.None)
        {
            return refusal;
        }

        // Nothing that the badger could do comes before what it has announced.
        if (battle.HasToCarryOut && command.Kind != CommandKind.CarryOut)
        {
            return Refusal.BadgerIsFirst;
        }

        return command.Kind switch
        {
            CommandKind.Go => CheckGo(battle, command.Piece, command.Place),
            CommandKind.Strike => Blows.Check(battle, command.Piece, battle.GetPiece(command.Piece).Place, command.Target),
            CommandKind.Dig => CheckDig(battle, command.Piece, command.Place, command.Onto),
            CommandKind.Feed => Specials.CheckFeed(battle, command.Piece, command.Target),
            CommandKind.Whistle => Specials.CheckWhistle(battle, command.Piece, command.Target),
            CommandKind.CarryOut => Badgers.CheckCarryOut(battle, command.Piece),
            CommandKind.AnnounceCharge => Badgers.CheckAnnounceCharge(battle, command.Piece, command.Place),
            CommandKind.DigIn => Badgers.CheckDigIn(battle, command.Piece, command.Place),
            CommandKind.Finish => Refusal.None,
            CommandKind.TakeBack => CheckTakeBack(battle, command.Piece),
            _ => throw new ArgumentOutOfRangeException(nameof(command), command.Kind, "There is no such kind of command."),
        };
    }

    /// <summary>Does what a command says. When everybody of a side has finished, the other side begins its turn by itself.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the command is not allowed. Nothing has changed then.</exception>
    public void Do(Battle battle, BattleCommand command)
    {
        Refusal refusal = Check(battle, command);

        if (refusal != Refusal.None)
        {
            throw new InvalidOperationException($"The rules do not allow {command}, because of {refusal}. Ask Check first.");
        }

        DoAllowed(battle, command);
    }

    /// <summary>
    /// Does what a command says, without checking it. The check of a way takes most of the time, so somebody who tries thousands of
    /// commands uses this.
    /// </summary>
    /// <param name="battle">The situation.</param>
    /// <param name="command">A command from <see cref="ListCommands"/>, or one that <see cref="Check"/> allows now.</param>
    public static void DoAllowed(Battle battle, BattleCommand command)
    {
        switch (command.Kind)
        {
            case CommandKind.Go:
                battle.Go(command.Piece, command.Place);
                break;

            case CommandKind.TakeBack:
                battle.TakeBack(command.Piece);
                break;

            case CommandKind.EndTurn:
                PassTurn(battle);
                break;

            case CommandKind.CarryOut:
                Badgers.CarryOut(battle);
                battle.LookAround();
                PassTurnWhenFinished(battle);
                break;

            default:
                DoLastThing(battle, command);
                battle.Finish(command.Piece);
                battle.LookAround();
                PassTurnWhenFinished(battle);
                break;
        }

        battle.LookAround();
    }

    /// <summary>Lists every command that is allowed now, always in the same order.</summary>
    /// <param name="battle">The situation.</param>
    /// <param name="commands">The list. What was in it is gone.</param>
    public void ListCommands(Battle battle, List<BattleCommand> commands)
    {
        commands.Clear();

        if (battle.Winner is not null)
        {
            return;
        }

        for (int piece = 0; piece < battle.PieceCount; piece++)
        {
            if (CheckPiece(battle, piece) == Refusal.None)
            {
                AddCommandsOf(battle, piece, commands);
            }
        }

        if (!battle.HasToCarryOut)
        {
            commands.Add(BattleCommand.EndTurn);
        }
    }

    /// <summary>Lists where somebody can go now, the nearest first. It is empty when they cannot go.</summary>
    /// <param name="battle">The situation.</param>
    /// <param name="piece">Who goes.</param>
    /// <param name="places">The list. What was in it is gone.</param>
    public void ListPlaces(Battle battle, int piece, List<GridPlace> places)
    {
        places.Clear();

        if (battle.Winner is not null
            || CheckPiece(battle, piece) != Refusal.None
            || !CanGo(battle.GetPiece(piece))
            || battle.GetKind(piece).Badger is not null)
        {
            return;
        }

        FindWays(battle, piece);

        foreach (GridPlace place in ways.Reached)
        {
            if (place != battle.GetPiece(piece).Place && IsFree(battle, piece, place))
            {
                places.Add(place);
            }
        }
    }

    /// <summary>Finds the way that somebody takes to a place, and how many steps it takes.</summary>
    /// <param name="battle">The situation.</param>
    /// <param name="piece">Who goes.</param>
    /// <param name="place">Where to go. It must be one of <see cref="ListPlaces"/>.</param>
    /// <param name="way">The list for the way, with the first and the last place. What was in it is gone.</param>
    /// <returns>The number of steps.</returns>
    public int FindWay(Battle battle, int piece, GridPlace place, List<GridPlace> way)
    {
        FindWays(battle, piece);
        ways.CopyWay(place, way);
        return ways.GetSteps(place);
    }

    /// <summary>Says whether somebody can do anything now, whatever it is.</summary>
    public static Refusal CheckPiece(Battle battle, int piece)
    {
        if (piece < 0 || piece >= battle.PieceCount)
        {
            return Refusal.NobodyThere;
        }

        PieceState state = battle.GetPiece(piece);
        return battle.GetSide(piece) != battle.Turn ? Refusal.NotTheirTurn
            : state.IsOut ? Refusal.IsOut
            : state.IsWaiting ? Refusal.IsNotHereYet
            : state.IsDazed ? Refusal.IsDazed
            : state.IsStuck ? Refusal.IsStuck
            : battle.HasToCarryOut && piece != battle.Setup.Badger ? Refusal.BadgerIsFirst
            : state.IsFinished ? Refusal.IsFinished
            : Refusal.None;
    }

    private static Refusal CheckTakeBack(Battle battle, int piece)
    {
        PieceState state = battle.GetPiece(piece);
        return !state.HasGone ? Refusal.HasNotGone
            : !state.CanGoBack ? Refusal.CannotGoBack
            : !IsFree(battle, piece, state.PlaceBefore) ? Refusal.PlaceIsTaken
            : Refusal.None;
    }

    private static Refusal CheckDig(Battle battle, int piece, GridPlace tile, GridPlace onto)
    {
        Refusal refusal = Specials.CheckReady(battle, piece, SpecialKind.Dig);
        return refusal != Refusal.None ? refusal : Specials.CheckDig(battle, piece, tile, onto);
    }

    /// <summary>
    /// Does only what a command other than going does to people and to the ground. The one who does it is not finished afterwards, and
    /// the turn never passes.
    /// </summary>
    /// <param name="battle">The situation.</param>
    /// <param name="command">A command that is allowed now.</param>
    public static void DoLastThing(Battle battle, BattleCommand command)
    {
        switch (command.Kind)
        {
            case CommandKind.Strike:
                Blows.Do(battle, command.Piece, command.Target);
                break;

            case CommandKind.Dig:
                Specials.DoDig(battle, command.Place, command.Onto);
                break;

            case CommandKind.Feed:
                Specials.DoFeed(battle, command.Piece, command.Target);
                break;

            case CommandKind.Whistle:
                Specials.DoWhistle(battle, command.Piece, command.Target);
                break;

            case CommandKind.CarryOut:
                Badgers.CarryOut(battle);
                break;

            case CommandKind.AnnounceCharge:
                battle.Announce(Badgers.FindChargeTo(battle, command.Place));
                break;

            case CommandKind.DigIn:
                battle.Announce(Badgers.CreateBurst(battle, command.Place));
                break;
        }
    }

    private static void PassTurnWhenFinished(Battle battle)
    {
        if (battle.Winner is null && !CanAnybodyAct(battle))
        {
            PassTurn(battle);
        }
    }

    /// <summary>Lets the other side begin its turn. When nobody of it can do anything, its turn is over at once.</summary>
    private static void PassTurn(Battle battle)
    {
        do
        {
            battle.PassTurn();
        }
        while (battle.Winner is null && !CanAnybodyAct(battle));
    }

    private static bool CanAnybodyAct(Battle battle)
    {
        for (int piece = 0; piece < battle.PieceCount; piece++)
        {
            if (CheckPiece(battle, piece) == Refusal.None)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Says whether nobody else stands where somebody would stand. It does not look at the ground.</summary>
    private static bool IsFree(Battle battle, int piece, GridPlace place)
    {
        GridArea area = new(place, battle.GetKind(piece).Size);

        for (int index = 0; index < area.TileCount; index++)
        {
            int other = battle.FindPieceAt(area.GetTile(index));

            if (other != Battle.Nobody && other != piece)
            {
                return false;
            }
        }

        return true;
    }

    private Refusal CheckGo(Battle battle, int piece, GridPlace place)
    {
        PieceState state = battle.GetPiece(piece);

        if (battle.GetKind(piece).Badger is not null)
        {
            return Refusal.CannotDoThat;
        }

        if (state.HasGone || state.IsHeld)
        {
            return state.HasGone ? Refusal.HasGone : Refusal.IsHeld;
        }

        if (state.Place == place)
        {
            return Refusal.StandsThere;
        }

        FindWays(battle, piece);
        return !ways.IsReached(place) ? Refusal.OutOfReach
            : !IsFree(battle, piece, place) ? Refusal.PlaceIsTaken
            : Refusal.None;
    }

    private void AddCommandsOf(Battle battle, int piece, List<BattleCommand> commands)
    {
        if (battle.GetKind(piece).Badger is not null)
        {
            AddCommandsOfBadger(battle, piece, commands);
            return;
        }

        PieceState state = battle.GetPiece(piece);

        if (CanGo(state))
        {
            FindWays(battle, piece);

            foreach (GridPlace place in ways.Reached)
            {
                if (place != state.Place && IsFree(battle, piece, place))
                {
                    commands.Add(BattleCommand.Go(piece, place));
                }
            }
        }

        for (int target = 0; target < battle.PieceCount; target++)
        {
            if (Blows.Check(battle, piece, state.Place, target) == Refusal.None)
            {
                commands.Add(BattleCommand.Strike(piece, target));
            }
        }

        AddSpecialsOf(battle, piece, commands);

        commands.Add(BattleCommand.Finish(piece));

        if (CheckTakeBack(battle, piece) == Refusal.None)
        {
            commands.Add(BattleCommand.TakeBack(piece));
        }
    }

    private static void AddCommandsOfBadger(Battle battle, int badger, List<BattleCommand> commands)
    {
        if (battle.HasToCarryOut)
        {
            commands.Add(BattleCommand.CarryOut(badger));
            return;
        }

        Badgers.AddAnnouncements(battle, commands);
        commands.Add(BattleCommand.Finish(badger));
    }

    private static void AddSpecialsOf(Battle battle, int piece, List<BattleCommand> commands)
    {
        if (battle.GetKind(piece).Special is not Special special || Specials.CheckReady(battle, piece, special.Kind) != Refusal.None)
        {
            return;
        }

        if (special.Kind == SpecialKind.Dig)
        {
            AddDigsOf(battle, piece, commands);
            return;
        }

        for (int target = 0; target < battle.PieceCount; target++)
        {
            if (special.Kind == SpecialKind.Feed && Specials.CheckFeed(battle, piece, target) == Refusal.None)
            {
                commands.Add(BattleCommand.Feed(piece, target));
            }

            if (special.Kind == SpecialKind.Whistle && Specials.CheckWhistle(battle, piece, target) == Refusal.None)
            {
                commands.Add(BattleCommand.Whistle(piece, target));
            }
        }
    }

    private static void AddDigsOf(Battle battle, int piece, List<BattleCommand> commands)
    {
        GridArea area = battle.GetArea(piece);

        for (int tileIndex = 0; tileIndex < area.BesideCount; tileIndex++)
        {
            for (int ontoIndex = 0; ontoIndex < area.BesideCount; ontoIndex++)
            {
                BattleCommand dig = BattleCommand.Dig(piece, area.GetBeside(tileIndex), area.GetBeside(ontoIndex));

                if (Specials.CheckDig(battle, piece, dig.Place, dig.Onto) == Refusal.None)
                {
                    commands.Add(dig);
                }
            }
        }
    }

    private static bool CanGo(PieceState state)
    {
        return !state.HasGone && !state.IsHeld;
    }

    private void FindWays(Battle battle, int piece)
    {
        int steps = Math.Max(battle.GetKind(piece).Steps - battle.GetPiece(piece).StepsTaken, 0);
        GroundForSide ground = new(battle, battle.GetSide(piece));
        ways.Find(ground, battle.GetArea(piece), steps);
    }

    /// <summary>
    /// The ground as somebody of one side finds it. They can go through friends, but not through the others, and only where their
    /// side sees now what is there.
    /// </summary>
    private readonly struct GroundForSide(Battle battle, Side side) : IGridGround
    {
        public int GetSteps(GridPlace tile)
        {
            int piece = battle.FindPieceAt(tile);

            if (!battle.Sees(side, tile) || (piece != Battle.Nobody && battle.GetSide(piece) != side))
            {
                return GridWays.Closed;
            }

            int steps = battle.Setup.Map.GetGround(tile).Steps;
            return steps >= 0 && battle.GetEarth(tile) == Earth.Heap ? Math.Max(steps, battle.Setup.Numbers.HeapSteps) : steps;
        }

        public bool EndsWay(GridPlace tile)
        {
            return battle.GetEarth(tile) == Earth.Ditch;
        }
    }
}

// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Animating;
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Drawing;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth;

/// <summary>
/// A battle with everything that the player needs to lead it: a tile to point at, a view of the map, and somebody who takes the
/// commands. This is where the actions of <c>input.json</c> get their meaning.
/// </summary>
/// <remarks>The player leads the villagers, and the computer the raiders. With a development key one person leads both sides.</remarks>
internal sealed class BattleDesk
{
    /// <summary>The side that the computer leads.</summary>
    private const Side ComputerSide = Side.Raiders;

    private readonly GameFiles files;
    private readonly HudLayout layout;
    private RandomNumbers random;
    private readonly float figureTilesPerSecond;
    private readonly float secondsToShowSide;
    private readonly RecordedLeader? recordedLeader;

    /// <summary>While this is above 0, the view goes to somebody of the side whose turn has begun, and shows them in the middle.</summary>
    private float secondsLeftToShowSide;
    private GridPlace shownTile;

    /// <summary>The turn of the computer. It is there whenever <see cref="Computer"/> is.</summary>
    private WatchedTurn? watchedTurn;

    /// <summary>Begins a new battle. The view shows the first of the villagers.</summary>
    /// <param name="files">What it is played with.</param>
    /// <param name="random">The random numbers of the game.</param>
    /// <param name="isComputerPlaying">False when a person leads both sides.</param>
    public BattleDesk(GameFiles files, RandomNumbers random, bool isComputerPlaying = true)
        : this(files, random, isComputerPlaying, new Battle(files.Battle), files.Battle.Pieces[0].Start, GetMiddle(files.Battle.Pieces[0].Start))
    {
    }

    /// <summary>Goes on with a battle that was saved at the start of a round. The computer leads the raiders.</summary>
    /// <param name="files">What it is played with.</param>
    /// <param name="random">The random numbers of the computer from this round on.</param>
    /// <param name="battle">The battle as it was saved.</param>
    public BattleDesk(GameFiles files, RandomNumbers random, Battle battle)
        : this(files, random, isComputerPlaying: true, battle, FindFirstPlace(files, battle), GetMiddle(FindFirstPlace(files, battle)))
    {
    }

    /// <summary>Shows a battle that was played before, as the villagers see it.</summary>
    /// <param name="files">What it is shown with. The battle in it must be the one that was played.</param>
    /// <param name="random">The random numbers of the game.</param>
    /// <param name="recorded">What both sides did.</param>
    public BattleDesk(GameFiles files, RandomNumbers random, RecordedBattle recorded)
        : this(files, random, isComputerPlaying: false)
    {
        recordedLeader = new RecordedLeader(recorded);
        watchedTurn = new WatchedTurn(recordedLeader, Commander, files.Watching);
        Commander.WatchOnly(ComputerSide.GetOther());
    }

    private BattleDesk(GameFiles files, RandomNumbers random, bool isComputerPlaying, Battle battle, GridPlace pointedTile, Vector2 viewCenter)
    {
        BattleMap map = files.Battle.Map;
        this.files = files;
        this.random = random;
        layout = new HudLayout(files.Hud);
        figureTilesPerSecond = files.Look.Figure.TilesPerSecond;
        secondsToShowSide = files.Camera.SecondsToShowSide;
        Commander = new Commander(battle, files.Pointing.Confirm);
        Pointer = new GridPointer(files.Pointing.Keys, map.Columns, map.Rows, pointedTile);
        View = new MapCamera(files.Camera.View, map.Columns, map.Rows, viewCenter);
        Figures = new FigurePlaces(battle);
        Acts = new FigureActs(battle, Figures, files.Figures, files.Look.Figure);

        if (isComputerPlaying)
        {
            LetComputerPlay();
        }
    }

    public Commander Commander { get; }

    /// <summary>The name of the battle.</summary>
    public string Title => files.Title;

    /// <summary>What the player reads about the goal, or null in a battle without one.</summary>
    public GoalEntry? Goal => files.Goal;

    /// <summary>Who leads the raiders, or null when a person leads both sides.</summary>
    public ComputerPlayer? Computer { get; private set; }

    /// <summary>How well the computer plays. A change counts from its next turn on.</summary>
    public ComputerLevel Level { get; set; }

    /// <summary>True while the player watches the turn of the computer and can command nobody.</summary>
    public bool IsWatching => watchedTurn is { IsGoingOn: true };

    /// <summary>True while the computer thinks about its turn.</summary>
    public bool IsComputerThinking => watchedTurn is { IsThinking: true };

    /// <summary>True when a battle that was played before has been shown to its end.</summary>
    public bool IsRecordingOver => recordedLeader is { IsOver: true } && !IsWatching;

    /// <summary>True while the list of what happened in the turn of the computer is shown.</summary>
    public bool IsHistoryShown { get; private set; }

    /// <summary>True while the best plans of the computer are shown. Only whoever makes the game can switch it on.</summary>
    public bool ArePlansShown { get; set; }

    public GridPointer Pointer { get; }

    public MapCamera View { get; }

    /// <summary>Where everybody is in the picture.</summary>
    public FigurePlaces Figures { get; }

    /// <summary>What everybody does in the picture.</summary>
    public FigureActs Acts { get; }

    /// <summary>True while a movement of the last command still goes on.</summary>
    public bool IsAnybodyMoving => Figures.IsAnybodyGoing || Acts.IsAnybodyActing;

    /// <summary>The button below the mouse, or null.</summary>
    public HudAction? PointedButton { get; private set; }

    /// <summary>Goes on with the same battle after the data files were read again, or begins it anew.</summary>
    /// <param name="newFiles">The new numbers.</param>
    /// <returns>The new desk, which shows the same part of the map.</returns>
    public BattleDesk ContinueWith(GameFiles newFiles)
    {
        bool isComputerPlaying = Computer is not null;

        if (!newFiles.Battle.CanTakeOver(Commander.Battle.Setup))
        {
            return new BattleDesk(newFiles, random, isComputerPlaying) { Level = Level, ArePlansShown = ArePlansShown };
        }

        // A mouse beside the map points at nothing. Then the keys begin in the middle of the picture.
        GridPlace pointedTile = Pointer.Tile ?? new GridPlace((int)View.Center.X, (int)View.Center.Y);
        Battle battle = Commander.Battle.ContinueWith(newFiles.Battle);
        return new BattleDesk(newFiles, random, isComputerPlaying, battle, pointedTile, View.Center) { Level = Level, ArePlansShown = ArePlansShown };
    }

    /// <summary>Uses random numbers that begin anew from a seed, so that a saved battle goes on as it would have.</summary>
    public void SeedComputer(int seed)
    {
        random = new RandomNumbers(seed);
        Computer?.UseRandom(random);
    }

    /// <summary>Lets one person lead both sides, or gives the raiders back to the computer. Its turn then begins with thinking.</summary>
    public void SwitchWhoLeads()
    {
        if (Commander.IsOnlyWatching)
        {
            return;
        }

        if (Computer is null)
        {
            LetComputerPlay();
            return;
        }

        Computer = null;
        watchedTurn = null;
        IsHistoryShown = false;
        Commander.SetViewer(null);
    }

    /// <summary>Gives somebody as they are drawn, or null when they are in the dark, out, or not in the battle yet.</summary>
    public SeenPiece? FindShown(int number)
    {
        SeenPiece? seen = Commander.View.FindPiece(number);
        return seen is { State.IsHere: true } ? seen
            : Acts.FindWhoeverGoes(number) ?? (seen is null ? Figures.FindOnTheWay(number) : null);
    }

    /// <summary>Ends every movement in the picture at once.</summary>
    public void FinishMovements()
    {
        Figures.Step(Commander.Battle, [], float.PositiveInfinity);
        Acts.Step(Commander.View, [], float.PositiveInfinity);
    }

    /// <summary>Says what a press would do, or what the computer does while it has its turn.</summary>
    public string DescribeNow(HudTexts texts)
    {
        if (watchedTurn is not { IsGoingOn: true })
        {
            return OfferText.Describe(Commander, texts);
        }

        return watchedTurn.Shown is DoneCommand shown
            ? $"{WatchingText.Describe(shown, texts)}\n{texts.Watching.FasterHint}"
            : texts.Watching.Thinking;
    }

    /// <summary>Plays one step.</summary>
    public void Step(InputState input, float seconds)
    {
        ScreenSize screen = input.ScreenSize;
        PointedButton = input.MousePosition is Vector2 mouse ? layout.FindButton(mouse, screen) : null;
        bool isClicked = input.WasPressed("click");

        Pointer.Step(
            new GridPointerInput
            {
                StepsRight = CountDirection(input, "point-right", "point-left"),
                StepsUp = CountDirection(input, "point-up", "point-down"),
                MousePlace = input.MousePosition is Vector2 place && PointedButton is null ? View.FindPlace(place, screen) : null,
                IsMouseUsed = input.HasMouseMoved || isClicked,
            },
            seconds);

        HudAction? clickedButton = isClicked ? PointedButton : null;

        if (input.WasPressed("history") || clickedButton == HudAction.History)
        {
            IsHistoryShown = !IsHistoryShown && Computer is not null;
        }

        if (watchedTurn is { IsGoingOn: false } && !Commander.IsLed && Commander.Battle.Winner is null && !IsRecordingOver)
        {
            watchedTurn.Begin(files.Planning.GetPlannerSettings(Level));
            IsHistoryShown = false;
        }

        if (watchedTurn is { IsGoingOn: true })
        {
            Watch(watchedTurn, input, clickedButton, seconds);
        }
        else
        {
            Lead(ReadCommand(input, clickedButton, isClicked && PointedButton is null), seconds);
        }

        View.Step(ReadViewInput(input), seconds);
    }

    /// <summary>Lets the computer go on with its turn, while the player can look around but command nobody.</summary>
    private void Watch(WatchedTurn turn, InputState input, HudAction? clickedButton, float seconds)
    {
        Commander.Step(new CommanderInput
        {
            Tile = Pointer.Tile,
            IsDangerPressed = input.WasPressed("danger") || clickedButton == HudAction.Danger,
        });
        turn.Step(
            seconds,
            Figures.IsAnybodyGoing || Acts.IsAnythingWaiting,
            isFaster: input.IsDown("choose") || (input.IsDown("click") && PointedButton is null),
            isSkipPressed: input.WasPressed("end-turn") || clickedButton == HudAction.EndTurn);
        Figures.Step(Commander.Battle, Commander.Done, turn.TilesPerSecond * seconds);
        Acts.Step(Commander.View, Commander.Done, turn.TilesPerSecond / files.Watching.TilesPerSecond * seconds);

        if (turn.PlaceToShow is GridPlace place)
        {
            shownTile = place;
            secondsLeftToShowSide = secondsToShowSide;
        }

        if (!turn.IsGoingOn)
        {
            // A person whose turn begins looks at what happened first, and then at their own people.
            OpenHistory();
            ShowSide();
        }
    }

    private void OpenHistory()
    {
        IsHistoryShown = files.Watching.OpensHistory && Computer is not null && Commander.Happened.Count > 0;
    }

    private void Lead(in CommanderInput command, float seconds)
    {
        (Side turn, int round) = (Commander.Battle.Turn, Commander.Battle.Round);
        Commander.Step(command);
        secondsLeftToShowSide -= seconds;

        if (Commander.Battle.Turn != turn && Commander.IsLed)
        {
            ShowSide();
        }

        // The list covers a part of the map, so it goes away as soon as the player begins to do something.
        if (command.IsChoosePressed || command.StepsToNext != 0 || Commander.Done.Count > 0)
        {
            IsHistoryShown = false;
        }

        if (Commander.Done.Count > 0)
        {
            Computer?.Watch(Commander.GetView(ComputerSide));
        }

        if (Commander.Battle.Round != round && Commander.IsLed)
        {
            // The raiders could do nothing in their turn, such as a badger that is stuck and alone, so there was nothing to watch.
            OpenHistory();
        }

        if (command.StepsToNext != 0 && Commander.Chosen != Battle.Nobody)
        {
            Pointer.JumpTo(Commander.Battle.GetPiece(Commander.Chosen).Place);
        }

        Figures.Step(Commander.Battle, Commander.Done, figureTilesPerSecond * seconds);
        Acts.Step(Commander.View, Commander.Done, seconds);
    }

    private void LetComputerPlay()
    {
        Computer = new ComputerPlayer(
            Commander.GetView(ComputerSide), files.Planning.ToJudgeSettings(), files.Planning.SituationsPerStep, random);
        watchedTurn = new WatchedTurn(Computer, Commander, files.Watching);
        Commander.SetViewer(ComputerSide.GetOther());
    }

    /// <summary>Points at the first one who can do something. The other side was somewhere else, and may see nothing where it was.</summary>
    private void ShowSide()
    {
        foreach (SeenPiece piece in Commander.View.Pieces)
        {
            if (BattleRules.CheckPiece(Commander.Battle, piece.Number) == Refusal.None)
            {
                Pointer.JumpTo(piece.State.Place);
                shownTile = piece.State.Place;
                secondsLeftToShowSide = secondsToShowSide;
                return;
            }
        }
    }

    /// <summary>Gives where to begin to look: somebody of the villagers who is still there.</summary>
    private static GridPlace FindFirstPlace(GameFiles files, Battle battle)
    {
        for (int piece = 0; piece < battle.PieceCount; piece++)
        {
            if (battle.GetSide(piece) == Side.Villagers && battle.GetPiece(piece).IsHere)
            {
                return battle.GetPiece(piece).Place;
            }
        }

        return files.Battle.Pieces[0].Start;
    }

    private static Vector2 GetMiddle(GridPlace tile)
    {
        return new Vector2(tile.Column + 0.5f, tile.Row + 0.5f);
    }

    private static int CountDirection(InputState input, string forward, string backward)
    {
        return (input.IsDown(forward) ? 1 : 0) - (input.IsDown(backward) ? 1 : 0);
    }

    private CommanderInput ReadCommand(InputState input, HudAction? clickedButton, bool isMapClicked)
    {
        return new CommanderInput
        {
            Tile = Pointer.Tile,
            IsChoosePressed = input.WasPressed("choose") || isMapClicked,
            IsBackPressed = input.WasPressed("back") || (clickedButton == HudAction.TakeBack && Commander.CanTakeBack),
            IsFinishPressed = input.WasPressed("finish") || clickedButton == HudAction.Finish,
            IsEndTurnPressed = input.WasPressed("end-turn") || clickedButton == HudAction.EndTurn,
            IsSpecialPressed = input.WasPressed("special") || clickedButton == HudAction.Special,
            IsDangerPressed = input.WasPressed("danger") || clickedButton == HudAction.Danger,
            StepsToNext = (input.WasPressed("next") ? 1 : 0) - (input.WasPressed("previous") ? 1 : 0),
        };
    }

    private MapCameraInput ReadViewInput(InputState input)
    {
        bool isShowingSide = secondsLeftToShowSide > 0f;

        return new MapCameraInput
        {
            Steering = new Vector2(
                input.GetStrength("view-right") - input.GetStrength("view-left"),
                input.GetStrength("view-up") - input.GetStrength("view-down")),

            // While the keys lead, the mouse may lie anywhere, also at the edge of the window.
            Mouse = Pointer.IsLedByMouse && PointedButton is null && !isShowingSide ? input.MousePosition : null,
            TileToShow = !Pointer.IsLedByMouse ? Pointer.Tile : isShowingSide ? shownTile : null,
            IsTileInMiddle = isShowingSide,
            ScreenSize = input.ScreenSize,
        };
    }
}

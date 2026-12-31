// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>hud.json</c>: the texts and buttons over a battle.</summary>
internal sealed record HudFile
{
    public const string FileName = "hud.json";

    public static DataFormat<HudFile> Format { get; } = new(
        "hud", version: 6, "The texts and buttons on the screen while a battle goes on.", TurnedEarthJson.Default.HudFile);

    [DataValue("The font.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue("The width of the picture that all places and sizes are for. It fits itself into every window.", Minimum = 100, Maximum = 10000)]
    public required float DesignWidth { get; init; }

    [DataValue("The height of that picture.", Minimum = 100, Maximum = 10000)]
    public required float DesignHeight { get; init; }

    [DataValue("The color behind the texts and buttons.")]
    public required Color PanelColor { get; init; }

    [DataValue("The space between the edge of a panel and its text.", Minimum = 0, Maximum = 200)]
    public required float PanelMargin { get; init; }

    [DataValue("The panel that says whose turn it is. {side} is the side, and {round} the round.")]
    public required HudPanel Turn { get; init; }

    [DataValue(
        "The panel about whoever the player points at. {name}, {hearts}, {mostHearts}, {steps}, {sight}, {strike}, {special} and {states} are "
            + "replaced. {states} is one line for everything that is wrong with them.")]
    public required HudPanel Somebody { get; init; }

    [DataValue("The panel about the tile that the player points at. {ground} is its ground, and {more} one line for everything else.")]
    public required HudPanel Tile { get; init; }

    [DataValue("The panel that says what a press will do. {text} is one of the texts below.")]
    public required HudPanel Offer { get; init; }

    [DataValue("The list of what happened in the turn of the computer. {lines} is one line for everything that the player saw.")]
    public required HudPanel History { get; init; }

    [DataValue("A panel for whoever makes the game. It shows the best plans of the computer in {plans}. No player ever sees it.")]
    public required HudPanel Plans { get; init; }

    [DataValue("The panel for whoever changes the data files. {text} is what it has to say.")]
    public required HudPanel Notice { get; init; }

    [DataValue("The buttons.")]
    public required HudButtons Buttons { get; init; }

    [DataValue("What the texts say.")]
    public required HudTexts Texts { get; init; }
}

/// <summary>A panel with a text.</summary>
internal sealed record HudPanel
{
    [DataValue("The left edge.", Minimum = 0, Maximum = 10000)]
    public required float X { get; init; }

    [DataValue("The top edge.", Minimum = 0, Maximum = 10000)]
    public required float Y { get; init; }

    [DataValue("The width. A longer text goes on in the next line, and the panel becomes higher.", Minimum = 10, Maximum = 10000)]
    public required float Width { get; init; }

    [DataValue("True when the panel grows up from its place, and not down. Then 'y' is its lower edge.")]
    public required bool GrowsUp { get; init; }

    [DataValue("The text.")]
    public required string Text { get; init; }

    [DataValue("The size and color of the text.")]
    public required TextStyle Style { get; init; }
}

/// <summary>The buttons for the mouse. Each has a key and a gamepad button too.</summary>
internal sealed record HudButtons
{
    [DataValue("Takes back the way of the chosen one.")]
    public required HudButton TakeBack { get; init; }

    [DataValue("Lets the chosen one do nothing more in this turn.")]
    public required HudButton Finish { get; init; }

    [DataValue("Begins and stops the special of the chosen one. {special} is its name.")]
    public required HudButton Special { get; init; }

    [DataValue("Shows and hides every tile that the others in sight can strike in their next turn.")]
    public required HudButton Danger { get; init; }

    [DataValue("Ends the turn of the whole side. In the turn of the computer it shows at once how that ends, and says 'skip' of the texts.")]
    public required HudButton EndTurn { get; init; }

    [DataValue("Shows and hides the list of what happened in the turn of the computer.")]
    public required HudButton History { get; init; }

    [DataValue("The size and color of their texts.")]
    public required TextStyle Style { get; init; }

    [DataValue("The color of a button.")]
    public required Color Color { get; init; }

    [DataValue("The color of the button below the mouse.")]
    public required Color PointedColor { get; init; }

    [DataValue("How much of the colors is left for a button that does nothing now.", Minimum = 0, Maximum = 1)]
    public required float IdleShare { get; init; }
}

/// <summary>One button.</summary>
internal sealed record HudButton
{
    [DataValue("What it says.")]
    public required string Text { get; init; }

    [DataValue("The left edge.", Minimum = 0, Maximum = 10000)]
    public required float X { get; init; }

    [DataValue("The top edge.", Minimum = 0, Maximum = 10000)]
    public required float Y { get; init; }

    [DataValue("The width.", Minimum = 1, Maximum = 10000)]
    public required float Width { get; init; }

    [DataValue("The height.", Minimum = 1, Maximum = 10000)]
    public required float Height { get; init; }
}

/// <summary>What the panels say. Names in braces are replaced.</summary>
internal sealed record HudTexts
{
    [DataValue("The name of the villagers' side.")]
    public required string Villagers { get; init; }

    [DataValue("The name of the raiders' side.")]
    public required string Raiders { get; init; }

    [DataValue(
        "The panel that says whose turn it is, in a battle with a goal. {title} is the name of the battle, {side} the side, {round} the "
            + "round, {last} the last round, and {goal} the text of the goal.")]
    public required string GoalPanel { get; init; }

    [DataValue("Nobody is chosen, and there is nothing to choose at this tile.")]
    public required string ChooseSomebody { get; init; }

    [DataValue("Somebody is chosen, and there is nothing for them to do at this tile. {who} is their name.")]
    public required string ChooseTile { get; init; }

    [DataValue("The chosen one has gone, and nobody is near enough to strike. {who} is their name.")]
    public required string NothingLeft { get; init; }

    [DataValue("A press chooses somebody. {who} is their name.")]
    public required string Choose { get; init; }

    [DataValue("A press shows what somebody of the others can strike in their next turn. {whom} is their name.")]
    public required string Watch { get; init; }

    [DataValue("This is shown for {whom}, and a press hides it again.")]
    public required string StopWatching { get; init; }

    [DataValue("A press lets somebody go. {who} is their name, {steps} the steps it takes, and {mostSteps} the steps they have.")]
    public required string Go { get; init; }

    [DataValue("The way uncovers something, so that it cannot be taken back.")]
    public required string Uncovers { get; init; }

    [DataValue("Somebody goes before they strike. {who} is their name, and {steps} the steps it takes.")]
    public required string GoFirst { get; init; }

    [DataValue("A press strikes. {who} strikes {whom} with a {strike}, which takes {hearts} of {left} hearts.")]
    public required string Strike { get; init; }

    [DataValue("A charge begins farther away. {who} runs to {whom} first.")]
    public required string Runs { get; init; }

    [DataValue("A ditch stops the charge. {who} is whoever charges, and {whom} whom they do not reach.")]
    public required string StoppedByDitch { get; init; }

    [DataValue("A heap stops the charge, and is flat afterwards.")]
    public required string StoppedByHeap { get; init; }

    [DataValue("A wall, water or a tree stops the charge.")]
    public required string StoppedByWall { get; init; }

    [DataValue("Another one of the same kind is beside whoever is struck. {more} of the hearts are for that.")]
    public required string Together { get; init; }

    [DataValue("Whoever is struck is dazed. {whom} is their name, and {more} of the hearts are for that.")]
    public required string WasDazed { get; init; }

    [DataValue("Whoever is struck has fewer steps in their next turn. {whom} is their name, and {steps} how many fewer.")]
    public required string Slowed { get; init; }

    [DataValue("Whoever is struck is out. {whom} is their name.")]
    public required string Out { get; init; }

    [DataValue("Whoever is struck is pushed one tile. {whom} is their name.")]
    public required string Pushed { get; init; }

    [DataValue("Whoever is struck is pushed into a ditch. {whom} is their name.")]
    public required string PushedIntoDitch { get; init; }

    [DataValue("Whoever is struck is pushed against something. {whom} is their name, and {more} of the hearts are for that.")]
    public required string PushedAgainst { get; init; }

    [DataValue("The chosen one can dig, and the player has to choose the tile. {who} is their name.")]
    public required string ChooseDig { get; init; }

    [DataValue("The tile to dig up is chosen, and the player has to choose where the earth goes. {who} is the name of whoever digs.")]
    public required string ChooseOnto { get; init; }

    [DataValue("The player has to choose a friend for a special. {who} is the chosen one, and {special} the special.")]
    public required string ChooseFriend { get; init; }

    [DataValue("There is nothing to use the special on. {who} is the chosen one, and {special} the special.")]
    public required string NothingForSpecial { get; init; }

    [DataValue("A press chooses the tile to dig up.")]
    public required string DigHere { get; init; }

    [DataValue("A press digs. {who} digs up a tile that becomes {dug}, and throws the earth on one that becomes {covered}.")]
    public required string Dig { get; init; }

    [DataValue("What digging makes of a tile: a ditch.")]
    public required string Ditch { get; init; }

    [DataValue("What digging makes of a tile: level ground.")]
    public required string Level { get; init; }

    [DataValue("What digging makes of a tile: a heap.")]
    public required string Heap { get; init; }

    [DataValue("The earth closes a hole.")]
    public required string ClosesHole { get; init; }

    [DataValue("A press gives hearts back. {who} gives {whom} {hearts} hearts with the {special}.")]
    public required string Feed { get; init; }

    [DataValue("A press gives another turn. {who} gives it to {whom}.")]
    public required string Whistle { get; init; }

    [DataValue("The proposal waits for a second press.")]
    public required string Confirm { get; init; }

    [DataValue("The end of the turn waits for a second press. {count} is how many could still do something.")]
    public required string ConfirmEndOfTurn { get; init; }

    [DataValue("What the panels say about tiles and about what is wrong with somebody.")]
    public required HudStates States { get; init; }

    [DataValue("What the panels say about the turn of the computer.")]
    public required WatchingTexts Watching { get; init; }

    [DataValue("What the panels say about the badger.")]
    public required BadgerTexts Badger { get; init; }

    [DataValue("The key that reads the data files again has worked.")]
    public required string DataWasReadAgain { get; init; }

    [DataValue("The data files were read again, and the battle began anew, because its map or its people have changed.")]
    public required string BattleBeganAgain { get; init; }

    [DataValue("How long these two stay on the screen.", Minimum = 0.1, Maximum = 60)]
    public required float NoticeSeconds { get; init; }
}

/// <summary>What the panels say about the turn of the computer.</summary>
internal sealed record WatchingTexts
{
    [DataValue("The computer thinks, and the player has seen nothing yet.")]
    public required string Thinking { get; init; }

    [DataValue("Somebody goes, and is still in sight afterwards. {who} is their name.")]
    public required string Goes { get; init; }

    [DataValue("Somebody comes out of the dark. {who} is their name.")]
    public required string ComesIntoSight { get; init; }

    [DataValue("Somebody goes into the dark. {who} is their name.")]
    public required string GoesOutOfSight { get; init; }

    [DataValue("Somebody is seen only in the middle of their way. {who} is their name.")]
    public required string PassesBy { get; init; }

    [DataValue("Somebody whom nobody sees strikes. {whom} is whoever loses {hearts} of {left} hearts.")]
    public required string StrikesFromTheDark { get; init; }

    [DataValue("Somebody digs. {who} is their name.")]
    public required string Digs { get; init; }

    [DataValue("The ground changes, and the player does not see who does it.")]
    public required string GroundChanges { get; init; }

    [DataValue("Somebody helps a friend. {who} is their name, {whom} the name of the friend, and {special} how they help.")]
    public required string Helps { get; init; }

    [DataValue("Somebody helps a friend whom the player does not see. {who} is their name, and {special} how they help.")]
    public required string HelpsSomebody { get; init; }

    [DataValue("Somebody whom the player does not see helps {whom}.")]
    public required string IsHelped { get; init; }

    [DataValue("The player saw nothing of the whole turn.")]
    public required string NothingSeen { get; init; }

    [DataValue("The text on the button that shows at once how the turn ends.")]
    public required string Skip { get; init; }

    [DataValue("How the player makes everything go faster.")]
    public required string FasterHint { get; init; }

    [DataValue("Raiders took sacks of grain at the end of their turn. {sacks} is how many, and {left} how many are left.")]
    public required string GrainTaken { get; init; }
}

/// <summary>What the panels say about the badger.</summary>
internal sealed record BadgerTexts
{
    [DataValue(
        "The panel about the badger, instead of the one about everybody else. {name}, {hearts}, {mostHearts}, {sight} and {states} are "
            + "replaced. {states} is one line for everything about it now.")]
    public required string Panel { get; init; }

    [DataValue("The badger is not stuck, so no blow hurts it.")]
    public required string ThickSkin { get; init; }

    [DataValue("The badger has announced a charge. {steps} is how many tiles far it goes at most.")]
    public required string WillCharge { get; init; }

    [DataValue("The badger is below the ground, and has announced where it bursts up.")]
    public required string WillBurstUp { get; init; }

    [DataValue("The player points at the badger. A press shows its danger alone. {whom} is its name.")]
    public required string Watch { get; init; }

    [DataValue("The blow does nothing, because the badger is not stuck. {who} is whoever strikes, and {whom} the badger.")]
    public required string ShrugsOff { get; init; }

    [DataValue("Somebody would end their way where the badger has announced to come. {who} is their name.")]
    public required string GoesInItsWay { get; init; }

    [DataValue("Somebody would end their way in the stink cloud. {who} is their name, and {hearts} what they lose at the end of the turn.")]
    public required string GoesIntoCloud { get; init; }

    [DataValue("The badger announces a charge, or whoever leads both sides can let it do so. {who} is its name, and {steps} how far it goes.")]
    public required string AnnouncesCharge { get; init; }

    [DataValue("The badger digs itself in, or whoever leads both sides can let it do so. {who} is its name.")]
    public required string DigsIn { get; init; }

    [DataValue("The badger charges as it has announced. {who} is its name.")]
    public required string Charges { get; init; }

    [DataValue("The badger bursts up as it has announced. {who} is its name.")]
    public required string BurstsUp { get; init; }

    [DataValue("Somebody was in its way. {whom} loses {hearts} of {left} hearts.")]
    public required string Hits { get; init; }

    [DataValue("Somebody stops its charge, because there is no room to push them aside, or because it has hit somebody before. {who} is its name.")]
    public required string IsStopped { get; init; }

    [DataValue("The badger comes to a ditch and is stuck. {who} is its name.")]
    public required string GetsStuck { get; init; }

    [DataValue("The badger climbs out of the ditch. {who} is its name.")]
    public required string ClimbsOut { get; init; }

    [DataValue("It leaves a stink cloud when it climbs out.")]
    public required string LeavesCloud { get; init; }

    [DataValue("Somebody ends their turn in the stink cloud. {whom} loses {hearts} of {left} hearts.")]
    public required string StandsInCloud { get; init; }
}

/// <summary>What the panels say about tiles, and about what is wrong with somebody.</summary>
internal sealed record HudStates
{
    [DataValue("The panel about the tile says this for sacks of grain.")]
    public required string Grain { get; init; }

    [DataValue("What {special} is when somebody has none, or when nobody is chosen.")]
    public required string NoSpecial { get; init; }

    [DataValue("A special that can be used only a few times. {special} is its name, and {uses} how often it can still be used.")]
    public required string SpecialWithUses { get; init; }

    [DataValue("A special that needs rest. {special} is its name, and {round} the round in which it can be used again.")]
    public required string SpecialLater { get; init; }

    [DataValue("Somebody is dazed.")]
    public required string Dazed { get; init; }

    [DataValue("A ditch holds somebody.")]
    public required string Held { get; init; }

    [DataValue("A ditch holds the badger.")]
    public required string Stuck { get; init; }

    [DataValue("Somebody has fewer steps. {steps} is how many fewer.")]
    public required string Slowed { get; init; }

    [DataValue("Nobody of the others saw them when their turn began, so they cannot strike.")]
    public required string CameUnseen { get; init; }

    [DataValue("Nobody of the side has ever seen the tile.")]
    public required string Hidden { get; init; }

    [DataValue("Somebody has seen the tile, but nobody sees it now.")]
    public required string Remembered { get; init; }

    [DataValue("The tile is a ditch.")]
    public required string InDitch { get; init; }

    [DataValue("The tile is a heap. {steps} is how many steps it takes to climb it.")]
    public required string OnHeap { get; init; }

    [DataValue("The tile has a hole that raiders can come out of.")]
    public required string OpenHole { get; init; }

    [DataValue("The tile has a hole that is closed.")]
    public required string ClosedHole { get; init; }

    [DataValue("Somebody comes out of the hole in the next round. {name} is their name.")]
    public required string ComesNext { get; init; }

    [DataValue("The others can strike somebody on this tile in their next turn.")]
    public required string InDanger { get; init; }

    [DataValue("The badger has announced to charge over this tile.")]
    public required string BadgerCharges { get; init; }

    [DataValue("The badger has announced to burst up on this tile.")]
    public required string BadgerBurstsUp { get; init; }

    [DataValue("The stink cloud is on this tile. {hearts} is how many hearts it takes, and {round} the last round in which it is there.")]
    public required string InCloud { get; init; }
}

// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>hud.json</c>: the texts and buttons over the table.</summary>
internal sealed record HudFile
{
    public const string FileName = "hud.json";

    public static DataFormat<HudFile> Format { get; } = new(
        "hud", version: 1, "The texts and buttons over the table.", CallASpadeJson.Default.HudFile);

    [DataValue("The font.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue("The width of the picture that all places and sizes are for. It fits itself into every window.", Minimum = 100, Maximum = 10000)]
    public required float DesignWidth { get; init; }

    [DataValue("The height of that picture.", Minimum = 100, Maximum = 10000)]
    public required float DesignHeight { get; init; }

    [DataValue("The color behind the texts.")]
    public required Color PanelColor { get; init; }

    [DataValue("The color behind the texts about the player whose turn it is.")]
    public required Color TurnColor { get; init; }

    [DataValue("The space between the edge of a panel and its text.", Minimum = 0, Maximum = 200)]
    public required float PanelMargin { get; init; }

    [DataValue("The panel of the player in front. {side} is the name, {honey} the honey, and {turn} one of the texts below or nothing.")]
    public required HudPanel Near { get; init; }

    [DataValue("The panel of the player at the back, with the same names in braces.")]
    public required HudPanel Far { get; init; }

    [DataValue("The panel about the piles. {cards} is how many cards can still be drawn, and {treasures} how many treasures still come.")]
    public required HudPanel Piles { get; init; }

    [DataValue("The panel that explains the card that the player points at, or says what happened last. {text} is one of the texts below.")]
    public required HudPanel News { get; init; }

    [DataValue("The panel with the plans of the computer. Only a development key shows it.")]
    public required PlansLook Plans { get; init; }

    [DataValue("The panel for whoever changes the data files. {text} is what it has to say.")]
    public required HudPanel Notice { get; init; }

    [DataValue("The sentence that teaches a rule in the first game. {text} is replaced by it.")]
    public required LessonPanel Lesson { get; init; }

    [DataValue("What stands at a hole while a card is above it.")]
    public required PreviewLook Preview { get; init; }

    [DataValue("The row of numbers that asks how deep the claw digs.")]
    public required DepthRow Depths { get; init; }

    [DataValue("The buttons.")]
    public required HudButtons Buttons { get; init; }

    [DataValue("What the texts say.")]
    public required HudTexts Texts { get; init; }
}

/// <summary>The panel that tells a rule. It is always right above the news and as wide, so that the two never cover each other or a card.</summary>
internal sealed record LessonPanel
{
    [DataValue("How far it is above the news.", Minimum = 0, Maximum = 1000)]
    public required float SpaceBelow { get; init; }

    [DataValue("The text.")]
    public required string Text { get; init; }

    [DataValue("How the text looks.")]
    public required TextStyle Style { get; init; }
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

/// <summary>The panel with the plans of the computer.</summary>
internal sealed record PlansLook
{
    [DataValue("The panel. {text} is all plans, or that there is none.")]
    public required HudPanel Panel { get; init; }

    [DataValue(
        "The plan that the computer plays. {cards} are its cards, {score} is how good it is, and {honey}, {reach} and {end} are how much of it "
            + "comes from honey, from treasures that one card could reach, and from the end of the game, and {character} from what only this guest cares about.")]
    public required string Chosen { get; init; }

    [DataValue("A plan that it does not play, with the same names in braces.")]
    public required string NotChosen { get; init; }

    [DataValue("The answer that it expects. {cards} is the most frequent one, in {count} of its {guesses} guesses.")]
    public required string Answer { get; init; }

    [DataValue("What stands between two cards of a turn.")]
    public required string And { get; init; }

    [DataValue("The computer has made no plan yet.")]
    public required string None { get; init; }
}

/// <summary>What stands at a hole while a card is above it.</summary>
internal sealed record PreviewLook
{
    [DataValue("Where the upper edge of the text is on the table, from the back to the front.", Minimum = -50, Maximum = 50)]
    public required float TableZ { get; init; }

    [DataValue("The width. A longer text goes on in the next line.", Minimum = 10, Maximum = 10000)]
    public required float Width { get; init; }

    [DataValue("The size and color of the text.")]
    public required TextStyle Style { get; init; }

    [DataValue("The color behind a text about digging and all other changes.")]
    public required Color Plain { get; init; }

    [DataValue("The color behind the text when whoever plays gets the treasure.")]
    public required Color Takes { get; init; }

    [DataValue("The color behind the text when the hole caves in.")]
    public required Color CavesIn { get; init; }

    [DataValue("The color behind the text when the hole does not accept the card.")]
    public required Color Refused { get; init; }
}

/// <summary>The row of numbers that asks how deep the claw digs.</summary>
internal sealed record DepthRow
{
    [DataValue("The middle of the row.", Minimum = 0, Maximum = 10000)]
    public required float CenterX { get; init; }

    [DataValue("The top edge of the numbers.", Minimum = 0, Maximum = 10000)]
    public required float Y { get; init; }

    [DataValue("The width and height of the field around each number.", Minimum = 10, Maximum = 1000)]
    public required float Size { get; init; }

    [DataValue("The space between two numbers.", Minimum = 0, Maximum = 1000)]
    public required float Space { get; init; }

    [DataValue("The size and color of the numbers.")]
    public required TextStyle Style { get; init; }

    [DataValue("How much of the colors is left for the numbers that are not chosen.", Minimum = 0, Maximum = 1)]
    public required float IdleShare { get; init; }
}

/// <summary>The buttons for the mouse. Each has a key and a gamepad button too.</summary>
internal sealed record HudButtons
{
    [DataValue("Hides the hand that waits, or shows it again.")]
    public required HudButton Hide { get; init; }

    [DataValue("Shows the cards that are still out.")]
    public required HudButton Cards { get; init; }

    [DataValue("Pauses the game.")]
    public required HudButton Menu { get; init; }

    [DataValue("The size and color of their texts.")]
    public required TextStyle Style { get; init; }

    [DataValue("The color of a button.")]
    public required Color Color { get; init; }

    [DataValue("The color of the button below the mouse.")]
    public required Color PointedColor { get; init; }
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
    [DataValue("The name of the player in front, when one person plays both sides.")]
    public required string Near { get; init; }

    [DataValue("The name of the player at the back, when one person plays both sides.")]
    public required string Far { get; init; }

    [DataValue("The name of the player, against the computer.")]
    public required string You { get; init; }

    [DataValue("The name of the computer.")]
    public required string Computer { get; init; }

    [DataValue("The name of the button while the waiting hand is hidden.")]
    public required string ShowHand { get; init; }

    [DataValue("It is somebody's turn.")]
    public required string Turn { get; init; }

    [DataValue("The computer thinks about its turn.")]
    public required string Thinks { get; init; }

    [DataValue("The computer plays its cards.")]
    public required string Plays { get; init; }

    [DataValue("Somebody has to play one more card.")]
    public required string OnceMore { get; init; }

    [DataValue("A card that digs. {tool} is the name of its tool, and {number} is how deep.")]
    public required string Digging { get; init; }

    [DataValue("The name of the shovel.")]
    public required string Shovel { get; init; }

    [DataValue("The name of the pick.")]
    public required string Pick { get; init; }

    [DataValue("The name of the hoe.")]
    public required string Hoe { get; init; }

    [DataValue("The heap. {number} is how much deeper the treasure is.")]
    public required string Heap { get; init; }

    [DataValue("The honey cake. {number} is how much more honey the treasure is worth.")]
    public required string HoneyCake { get; init; }

    [DataValue("The bees.")]
    public required string Bees { get; init; }

    [DataValue("The hammer. {number} is how deep it digs in every hole.")]
    public required string Hammer { get; init; }

    [DataValue("The spectacles.")]
    public required string Spectacles { get; init; }

    [DataValue("The claw. It digs from {least} to {most} deep.")]
    public required string Claw { get; init; }

    [DataValue("The short names of the cards, for telling what was played.")]
    public required CardNames CardNames { get; init; }

    [DataValue("A card and its hole. {card} is one of the short names, and {hole} the number of the hole, from 1 at the left.")]
    public required string InHole { get; init; }

    [DataValue("The hole will be {dug} of {depth} deep.")]
    public required string Digs { get; init; }

    [DataValue("Whoever plays gets the treasure with {honey} honey.")]
    public required string Takes { get; init; }

    [DataValue("The computer gets the treasure with {honey} honey.")]
    public required string ComputerTakes { get; init; }

    [DataValue("The hole caves in, and {other} gets the treasure with {honey} honey.")]
    public required string CavesIn { get; init; }

    [DataValue("The treasure will be at {depth}.")]
    public required string ThrowsBack { get; init; }

    [DataValue("The treasure will be worth {honey} honey.")]
    public required string Sweetens { get; init; }

    [DataValue("The hole will be closed for the other one.")]
    public required string Closes { get; init; }

    [DataValue("The spectacles show the other hand.")]
    public required string Shows { get; init; }

    [DataValue("The spectacles show the hand of the player to the computer.")]
    public required string ComputerSees { get; init; }

    [DataValue("The claw asks how deep it digs once it is let go.")]
    public required string AsksDepth { get; init; }

    [DataValue("Another card follows.")]
    public required string OneMoreCard { get; init; }

    [DataValue("The game is over afterwards.")]
    public required string LastCard { get; init; }

    [DataValue("The hole does not accept a card, because bees close it.")]
    public required string ClosedByBees { get; init; }

    [DataValue("The hole does not accept a card, because no treasure is left for it.")]
    public required string NoTreasure { get; init; }

    [DataValue("A game that was interrupted goes on.")]
    public required string GoesOn { get; init; }

    [DataValue("Nothing has happened yet.")]
    public required string Begin { get; init; }

    [DataValue("{side} has found {treasure}, worth {honey} honey.")]
    public required string HasTaken { get; init; }

    [DataValue("A hole caved in, and {other} has got {treasure}, worth {honey} honey.")]
    public required string HasCavedIn { get; init; }

    [DataValue("{side} played a card and got nothing. {card} is its short name with its hole.")]
    public required string HasPlayed { get; init; }

    [DataValue("{side} could play nothing and was skipped.")]
    public required string WasSkipped { get; init; }

    [DataValue("How many of the last cards of a turn the news tell about, when somebody plays several.", Minimum = 1, Maximum = 20)]
    public required int MostNews { get; init; }

    [DataValue("The key that reads the data files again has worked.")]
    public required string DataWasReadAgain { get; init; }

    [DataValue("The data files were read again, and a new game began, because its cards or treasures have changed.")]
    public required string DuelBeganAgain { get; init; }

    [DataValue("How long these two stay on the screen.", Minimum = 0.1, Maximum = 60)]
    public required float NoticeSeconds { get; init; }
}

/// <summary>The short names of the cards.</summary>
internal sealed record CardNames
{
    [DataValue("A card that digs. {tool} is the name of its tool, and {number} is how deep.")]
    public required string Digging { get; init; }

    [DataValue("The heap.")]
    public required string Heap { get; init; }

    [DataValue("The honey cake.")]
    public required string HoneyCake { get; init; }

    [DataValue("The bees.")]
    public required string Bees { get; init; }

    [DataValue("The hammer.")]
    public required string Hammer { get; init; }

    [DataValue("The spectacles.")]
    public required string Spectacles { get; init; }

    [DataValue("The claw. {number} is how deep somebody has chosen.")]
    public required string Claw { get; init; }
}

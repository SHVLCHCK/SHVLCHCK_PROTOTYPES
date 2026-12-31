// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of a file in <c>battles</c>: a map, who stands where at first, and who comes later.</summary>
internal sealed record BattleFile
{
    public static DataFormat<BattleFile> Format { get; } = new(
        "battle", version: 2, "The map of a battle, who stands where at first, and who comes later.", TurnedEarthJson.Default.BattleFile);

    [DataValue("The name of the battle.")]
    public required string Title { get; init; }

    [DataValue(
        "True when each side sees only what is near its own people, and remembers what it has seen before. False shows everything to both.")]
    public required bool HidesAreas { get; init; }

    [DataValue("What each character of the drawing in 'rows' is. A name here is one character.")]
    public required IReadOnlyDictionary<string, BattleTileEntry> Legend { get; init; }

    [DataValue(
        "The map as a drawing made of text, with one text for each row of tiles, from the top to the bottom. Each character is a tile "
            + "that 'legend' explains. All rows need the same number of characters. To move somebody, move their character.")]
    public required IReadOnlyList<string> Rows { get; init; }

    [DataValue("Who comes out of the holes, and when. Leave it out when nobody does.")]
    public IReadOnlyList<ArrivalEntry>? Arrivals { get; init; }

    [DataValue("What the battle is about. Without it, it goes on until one side has nobody left, which is for tests.")]
    public GoalEntry? Goal { get; init; }

    [DataValue("A mound that moves away under the grass when the villagers have won. Leave it out when there is none.")]
    public MoundEntry? MoundLeaves { get; init; }
}

/// <summary>What a battle is about.</summary>
internal sealed record GoalEntry
{
    [DataValue(
        "driveOffRaiders: the villagers win when no raider is left. keepTheGrain: they win when every hole is closed, or when grain is "
            + "still there after the last round.")]
    public required GoalKind Kind { get; init; }

    [DataValue("The battle is over after this round.", Minimum = 1, Maximum = 1000)]
    public required int LastRound { get; init; }

    [DataValue("The name of somebody in pieces.json. When they are out, the battle is lost. Leave it out for nobody.")]
    public string? Protects { get; init; }

    [DataValue("How many sacks of grain there are, for keepTheGrain.", Minimum = 1, Maximum = 1000)]
    public int? Sacks { get; init; }

    [DataValue(
        "What the player reads about the goal. {holes} is how many holes are still open, and {sacks} how many sacks of grain are left.")]
    public required string Text { get; init; }

    [DataValue("A sentence more for the screen after the villagers have won. Leave it out for none.")]
    public string? WonText { get; init; }
}

/// <summary>The way that a mound moves, counted like the drawing of 'rows'.</summary>
internal sealed record MoundEntry
{
    [DataValue("The line of 'rows' where it begins, counted from 1.", Minimum = 1, Maximum = 1000)]
    public required int FromLine { get; init; }

    [DataValue("The character of that line where it begins, counted from 1.", Minimum = 1, Maximum = 1000)]
    public required int FromCharacter { get; init; }

    [DataValue("The line of 'rows' where it goes.", Minimum = 1, Maximum = 1000)]
    public required int ToLine { get; init; }

    [DataValue("The character of that line where it goes.", Minimum = 1, Maximum = 1000)]
    public required int ToCharacter { get; init; }

    [DataValue("How long it takes, in seconds.", Minimum = 0.1f, Maximum = 30)]
    public required float Seconds { get; init; }
}

/// <summary>What a character in the drawing of a battle means.</summary>
internal sealed record BattleTileEntry
{
    [DataValue("The ground of the tile. It is a name from ground.json.")]
    public required string Ground { get; init; }

    [DataValue(
        "Who stands on the tile at first. It is a name from pieces.json. For somebody larger than one tile, this is the lower left one. "
            + "Leave it out when nobody stands there.")]
    public string? Piece { get; init; }

    [DataValue("Whose side they are on. It is needed when 'piece' is there.")]
    public Side? Side { get; init; }

    [DataValue(
        "The name of a hole on the tile, for 'arrivals'. Any name is fine, but only one tile of the map can have it. "
            + "Leave it out when there is no hole.")]
    public string? Hole { get; init; }

    [DataValue("The levels of the computer on which they are there, such as hard. Leave it out for all levels.")]
    public IReadOnlyList<ComputerLevel>? Levels { get; init; }
}

/// <summary>Somebody who comes out of a hole during a battle.</summary>
internal sealed record ArrivalEntry
{
    [DataValue("The name of the hole. It is the 'hole' of a character in 'legend'.")]
    public required string Hole { get; init; }

    [DataValue(
        "The round at whose beginning they come out. The hole shows them one round before. When somebody stands on the hole, they come as "
            + "soon as it is free. One hole lets out one in a round.",
        Minimum = 2,
        Maximum = 1000)]
    public required int Round { get; init; }

    [DataValue("Who it is. It is a name from pieces.json.")]
    public required string Piece { get; init; }

    [DataValue("Whose side they are on.")]
    public required Side Side { get; init; }

    [DataValue("The levels of the computer on which they come, such as hard. Leave it out for all levels.")]
    public IReadOnlyList<ComputerLevel>? Levels { get; init; }
}

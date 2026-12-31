// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The battle that is waiting to go on, in the player's own folder.</summary>
internal sealed record BattleSaveFile
{
    public const string FileName = "saved-battle.json";

    public static DataFormat<BattleSaveFile> Format { get; } = new(
        "turned-earth-battle", version: 1, "The battle that the player can continue.", TurnedEarthJson.Default.BattleSaveFile);

    [DataValue("The file of the battle, or an empty text when nothing is waiting.")]
    public required string Battle { get; init; }

    [DataValue("The level of the computer that decided who is in the battle.")]
    public required ComputerLevel BuiltLevel { get; init; }

    [DataValue("The rules that the player has been shown, so that each is shown once.")]
    public required IReadOnlyList<string> ShownRules { get; init; }

    [DataValue("The battle at the start of a round. Without it, the battle begins from the start.")]
    public SavedRound? Round { get; init; }
}

/// <summary>A battle at the start of a round.</summary>
internal sealed record SavedRound
{
    [DataValue("The number of columns of the map.", Minimum = 1, Maximum = 10000)]
    public required int Columns { get; init; }

    [DataValue("The number of rows of the map.", Minimum = 1, Maximum = 10000)]
    public required int Rows { get; init; }

    [DataValue("The round.", Minimum = 1, Maximum = 100000)]
    public required int Number { get; init; }

    [DataValue("Whose turn it is.")]
    public required Side Turn { get; init; }

    [DataValue("How many sacks of grain are left.", Minimum = 0, Maximum = 100000)]
    public required int GrainLeft { get; init; }

    [DataValue("What the badger will do next.")]
    public required SavedAnnouncement Announced { get; init; }

    [DataValue("What the badger did last.")]
    public required SavedAnnouncement LastDeed { get; init; }

    [DataValue("The stink cloud.")]
    public required SavedCloud Cloud { get; init; }

    [DataValue("Everybody, in the order of their numbers.")]
    public required IReadOnlyList<SavedPiece> Pieces { get; init; }

    [DataValue("What digging has made of each tile, row by row from the bottom. 0 is level ground.")]
    public required IReadOnlyList<int> Earth { get; init; }

    [DataValue("The numbers of the tiles with a closed hole.")]
    public required IReadOnlyList<int> ClosedHoles { get; init; }

    [DataValue("What the villagers see and remember of each tile.")]
    public required IReadOnlyList<int> VillagerMemory { get; init; }

    [DataValue("What the raiders see and remember of each tile.")]
    public required IReadOnlyList<int> RaiderMemory { get; init; }

    [DataValue("The round in which the computer last saw each tile.")]
    public required IReadOnlyList<int> NotedRounds { get; init; }

    [DataValue("Where the computer last saw each of the others.")]
    public required IReadOnlyList<SavedSighting> Sightings { get; init; }

    [DataValue("The seed of the random numbers of the computer from this round on.")]
    public required int Seed { get; init; }
}

/// <summary>Something that the badger does.</summary>
internal sealed record SavedAnnouncement
{
    [DataValue("What it is.")]
    public required AnnouncedDeed Deed { get; init; }

    [DataValue("The round in which it happens.", Minimum = 0, Maximum = 100000)]
    public required int Round { get; init; }

    [DataValue("The column where it begins.", Minimum = -10000, Maximum = 10000)]
    public required int Column { get; init; }

    [DataValue("The row where it begins.", Minimum = -10000, Maximum = 10000)]
    public required int Row { get; init; }

    [DataValue("Its size in tiles.", Minimum = 0, Maximum = 100)]
    public required int Size { get; init; }

    [DataValue("Which way it goes.", Minimum = 0, Maximum = 3)]
    public required int Direction { get; init; }

    [DataValue("How far it goes.", Minimum = 0, Maximum = 1000)]
    public required int Steps { get; init; }
}

/// <summary>A stink cloud.</summary>
internal sealed record SavedCloud
{
    [DataValue("The column of its lower left tile.", Minimum = -10000, Maximum = 10000)]
    public required int Column { get; init; }

    [DataValue("The row of its lower left tile.", Minimum = -10000, Maximum = 10000)]
    public required int Row { get; init; }

    [DataValue("Its size in tiles.", Minimum = 0, Maximum = 100)]
    public required int Size { get; init; }

    [DataValue("The last round in which it is there.", Minimum = 0, Maximum = 100000)]
    public required int LastRound { get; init; }
}

/// <summary>What has changed about somebody. The names are those of the battle.</summary>
internal sealed record SavedPiece
{
    [DataValue("The name of their kind in pieces.json, to notice a battle that was changed.")]
    public required string Kind { get; init; }

    [DataValue("The column where they stand.", Minimum = -10000, Maximum = 10000)]
    public required int Column { get; init; }

    [DataValue("The row where they stand.", Minimum = -10000, Maximum = 10000)]
    public required int Row { get; init; }

    [DataValue("The column before they went.", Minimum = -10000, Maximum = 10000)]
    public required int ColumnBefore { get; init; }

    [DataValue("The row before they went.", Minimum = -10000, Maximum = 10000)]
    public required int RowBefore { get; init; }

    [DataValue("Their hearts.", Minimum = 0, Maximum = 1000)]
    public required int Hearts { get; init; }

    [DataValue("Still in their hole.")]
    public required bool IsWaiting { get; init; }

    [DataValue("The round in which they come out.")]
    public required int ComesInRound { get; init; }

    [DataValue("Below the ground.")]
    public required bool IsUnderground { get; init; }

    [DataValue("Has gone in this turn.")]
    public required bool HasGone { get; init; }

    [DataValue("Can take the way back.")]
    public required bool CanGoBack { get; init; }

    [DataValue("Can do nothing more in this turn.")]
    public required bool IsFinished { get; init; }

    [DataValue("Came without being seen.")]
    public required bool CameUnseen { get; init; }

    [DataValue("Turns held by a ditch.", Minimum = 0, Maximum = 1000)]
    public required int TurnsHeld { get; init; }

    [DataValue("Turns dazed.", Minimum = 0, Maximum = 1000)]
    public required int TurnsDazed { get; init; }

    [DataValue("Turns stuck.", Minimum = 0, Maximum = 1000)]
    public required int TurnsStuck { get; init; }

    [DataValue("Steps fewer.", Minimum = 0, Maximum = 1000)]
    public required int StepsTaken { get; init; }

    [DataValue("Uses of the special left.", Minimum = 0, Maximum = 1000)]
    public required int UsesLeft { get; init; }

    [DataValue("The round from which the special is ready again.", Minimum = 0, Maximum = 100000)]
    public required int ReadyInRound { get; init; }
}

/// <summary>Where the computer saw somebody.</summary>
internal sealed record SavedSighting
{
    [DataValue("Their number.", Minimum = 0, Maximum = 10000)]
    public required int Piece { get; init; }

    [DataValue("The column.", Minimum = -10000, Maximum = 10000)]
    public required int Column { get; init; }

    [DataValue("The row.", Minimum = -10000, Maximum = 10000)]
    public required int Row { get; init; }
}

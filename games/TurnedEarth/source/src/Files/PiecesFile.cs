// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>pieces.json</c>: what everybody can do.</summary>
internal sealed record PiecesFile
{
    public const string FileName = "pieces.json";

    public static DataFormat<PiecesFile> Format { get; } = new(
        "pieces", version: 2, "What the people and animals of the battles can do.", TurnedEarthJson.Default.PiecesFile);

    [DataValue(
        "How many more hearts somebody loses who is pushed against a wall, water, a tree, a heap, the edge of the map or somebody else.",
        Minimum = 0,
        Maximum = 100)]
    public required int HeartsForPushAgainst { get; init; }

    [DataValue("How many more hearts each blow takes away from somebody who is dazed.", Minimum = 0, Maximum = 100)]
    public required int HeartsForDaze { get; init; }

    [DataValue("How many turns somebody misses who charges into something and is dazed.", Minimum = 1, Maximum = 100)]
    public required int TurnsDazed { get; init; }

    [DataValue("For how many of their turns somebody cannot go anywhere who was pushed into a ditch.", Minimum = 0, Maximum = 100)]
    public required int TurnsHeld { get; init; }

    [DataValue("Everybody by name. The maps of the battles use these names, and look.json has the pictures for each of them.")]
    public required IReadOnlyDictionary<string, PieceEntry> Pieces { get; init; }

    /// <summary>Lists what the schema cannot find: numbers that are missing for what somebody does.</summary>
    public IEnumerable<string> FindMistakes()
    {
        foreach ((string key, PieceEntry piece) in Pieces)
        {
            if (piece.Strike.Way != BlowWay.Beside && piece.Strike.Reach is null)
            {
                yield return $"The strike of '{key}' needs 'reach', which says how many tiles far it goes.";
            }

            if (piece.Special is { Kind: SpecialKind.Feed } food && (food.Hearts is null || food.Uses is null))
            {
                yield return $"The special of '{key}' needs 'hearts' and 'uses', because it is 'feed'.";
            }

            if (piece.Special is { Kind: SpecialKind.Whistle, Rounds: null })
            {
                yield return $"The special of '{key}' needs 'rounds', because it is 'whistle'.";
            }
        }
    }
}

/// <summary>What everybody of one kind can do.</summary>
internal sealed record PieceEntry
{
    [DataValue("The name that the player reads.")]
    public required string Name { get; init; }

    [DataValue("How many tiles it is wide and high.", Minimum = 1, Maximum = 4)]
    public required int Size { get; init; }

    [DataValue("How many hearts it begins a battle with.", Minimum = 1, Maximum = 100)]
    public required int Hearts { get; init; }

    [DataValue("How many steps it can go in one turn.", Minimum = 0, Maximum = 100)]
    public required int Steps { get; init; }

    [DataValue("How many tiles far it sees. Walls, trees and heaps hide what is behind them.", Minimum = 1, Maximum = GridSight.MostDistance)]
    public required int Sight { get; init; }

    [DataValue("How it strikes.")]
    public required BlowEntry Strike { get; init; }

    [DataValue("What else it can do instead of striking. Leave it out when there is nothing.")]
    public SpecialEntry? Special { get; init; }

    public PieceKind ToKind(string key)
    {
        return new PieceKind(key, Name, Size, Hearts, Steps, Sight, Strike.ToBlow(), Special?.ToSpecial());
    }
}

/// <summary>A blow.</summary>
internal sealed record BlowEntry
{
    [DataValue("What it strikes with, as the player reads it.")]
    public required string Name { get; init; }

    [DataValue(
        "How the blow gets to whoever is struck. 'beside' reaches somebody right beside. 'throw' flies in a straight line, and walls, trees "
            + "and heaps stop it. With 'charge', whoever strikes runs straight ahead first, and a ditch, a heap or a wall stops them.")]
    public required BlowWay Way { get; init; }

    [DataValue(
        "How many tiles away somebody can be who is thrown at or charged at. Right beside is 1. It is needed for 'throw' and 'charge'.",
        Minimum = 1,
        Maximum = 100)]
    public int? Reach { get; init; }

    [DataValue("How many hearts the blow takes away.", Minimum = 0, Maximum = 100)]
    public required int Hearts { get; init; }

    [DataValue(
        "How many more hearts it takes away when another one of the same name and side is beside whoever is struck. "
            + "Leave it out for none.",
        Minimum = 0,
        Maximum = 100)]
    public int? MoreHeartsTogether { get; init; }

    [DataValue("How many steps fewer whoever is struck has in their next turn. Leave it out for none.", Minimum = 0, Maximum = 100)]
    public int? StepsTaken { get; init; }

    [DataValue("True when the blow pushes whoever is struck one tile back.")]
    public required bool Pushes { get; init; }

    public Blow ToBlow()
    {
        return new Blow(Name, Hearts, Pushes)
        {
            Way = Way,
            Reach = Reach ?? 1,
            MoreHeartsTogether = MoreHeartsTogether ?? 0,
            StepsTaken = StepsTaken ?? 0,
        };
    }
}

/// <summary>What somebody can do instead of striking.</summary>
internal sealed record SpecialEntry
{
    [DataValue(
        "What it does. 'dig' digs up a tile beside and throws the earth on another one. 'feed' gives hearts back to a friend beside. "
            + "'whistle' gives another turn to a friend who is finished.")]
    public required SpecialKind Kind { get; init; }

    [DataValue("What the player reads, also on the button. A short name fits best.")]
    public required string Name { get; init; }

    [DataValue("How many hearts 'feed' gives back. Only 'feed' needs it.", Minimum = 1, Maximum = 100)]
    public int? Hearts { get; init; }

    [DataValue("How often 'feed' can be used in a battle. Only 'feed' needs it.", Minimum = 1, Maximum = 100)]
    public int? Uses { get; init; }

    [DataValue("How many rounds later 'whistle' can be used again. 2 is every second round. Only 'whistle' needs it.", Minimum = 1, Maximum = 100)]
    public int? Rounds { get; init; }

    public Special ToSpecial()
    {
        return new Special(Kind, Name) { Hearts = Hearts ?? 0, Uses = Uses ?? 0, Rounds = Rounds ?? 0 };
    }
}

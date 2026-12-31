// 261227_code
// 261227_documentation
using System.Collections.Concurrent;
using Shvlchck.Animation;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Animating;

/// <summary>The movements of everybody, of what they throw, of the mounds and of the stink cloud.</summary>
internal sealed class FigureSheets
{
    /// <summary>The mound that shows where the badger bursts up.</summary>
    public const string Mound = "mound";

    /// <summary>The mound that moves away after a battle.</summary>
    public const string GreatMound = "great-mound";

    /// <summary>One tile of the stink cloud.</summary>
    public const string Cloud = "cloud";

    /// <summary>The movement of a mound.</summary>
    public const string MoundMoves = "move";

    /// <summary>The movement of the stink cloud.</summary>
    public const string CloudDrifts = "drift";

    private static readonly string[] OfEverybody =
        [MovementNames.Stand, MovementNames.Strike, MovementNames.Hit, MovementNames.Leave, MovementNames.Walk];

    private static readonly string[] OfTheBadger =
    [
        MovementNames.Stand, MovementNames.Hit, MovementNames.Leave, MovementNames.Aim, MovementNames.Charge, MovementNames.Stuck,
        MovementNames.ClimbOut, MovementNames.DigIn, MovementNames.BurstUp,
    ];

    private readonly IReadOnlyDictionary<string, AnimationSheet> sheets;
    private readonly IReadOnlyDictionary<string, PieceLook> looks;

    private FigureSheets(IReadOnlyDictionary<string, PieceLook> looks, IReadOnlyDictionary<string, AnimationSheet> sheets)
    {
        this.sheets = sheets;
        this.looks = looks;
    }

    /// <summary>Every file with movements, by its name without the folder.</summary>
    public IReadOnlyDictionary<string, AnimationSheet> All => sheets;

    /// <summary>Reads all movements that the game needs.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="look">Which files belong to whom.</param>
    /// <param name="pieces">Everybody but the badger.</param>
    /// <exception cref="ShvlchckException">Thrown when a movement is missing.</exception>
    public static FigureSheets Read(GameData data, LookFile look, PiecesFile pieces)
    {
        // Several figures can share a file, which then needs the movements of all of them.
        Dictionary<string, HashSet<string>> needed = [];

        foreach ((string key, PieceEntry piece) in pieces.Pieces)
        {
            PieceLook entry = look.Pieces[key];
            AddNeeded(needed, entry.Movements, [.. OfEverybody, .. piece.Special is null ? Array.Empty<string>() : [MovementNames.Special]]);

            if (entry.Throws is string thrown)
            {
                AddNeeded(needed, thrown, [MovementNames.Fly]);
            }
        }

        AddNeeded(needed, look.Pieces[BadgerFile.Key].Movements, OfTheBadger);
        AddNeeded(needed, Mound, [MoundMoves]);
        AddNeeded(needed, GreatMound, [MoundMoves]);
        AddNeeded(needed, Cloud, [CloudDrifts]);

        // The pictures are large. Several at once are much faster than one after the other.
        ConcurrentDictionary<string, AnimationSheet> sheets = new();
        Parallel.ForEach(needed, file => sheets[file.Key] = AnimationSheet.Load(data, $"animations/{file.Key}.json", [.. file.Value]));
        return new FigureSheets(look.Pieces, sheets);
    }

    /// <summary>Gives the movements of a kind of piece. A kind that has none, as in a test, moves like the first one that has some.</summary>
    public AnimationSheet Get(PieceKind kind)
    {
        return sheets[GetFileName(kind)];
    }

    /// <summary>Gives the name of the file for a kind of piece.</summary>
    public string GetFileName(PieceKind kind)
    {
        return looks.TryGetValue(kind.Key, out PieceLook? look) ? look.Movements : looks.Values.First().Movements;
    }

    /// <summary>Gives the name of the file for what a kind of piece throws, or null.</summary>
    public string? FindThrown(PieceKind kind)
    {
        return looks.TryGetValue(kind.Key, out PieceLook? look) ? look.Throws : null;
    }

    private static void AddNeeded(Dictionary<string, HashSet<string>> needed, string name, IReadOnlyList<string> movements)
    {
        if (!needed.TryGetValue(name, out HashSet<string>? names))
        {
            names = [];
            needed.Add(name, names);
        }

        names.UnionWith(
            from movement in movements
            from side in Enum.GetValues<GridDirection>()
            select MovementNames.Get(movement, side));
    }
}

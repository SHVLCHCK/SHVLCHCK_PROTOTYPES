// 261230_code
// 261230_documentation
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Animating;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>Everything that the game reads from its data files, so that a key can read all of it again.</summary>
internal sealed record GameFiles(
    BattleSetup Battle,
    PointingFile Pointing,
    CameraFile Camera,
    LookFile Look,
    HudFile Hud,
    MenusFile Menus,
    PlanningFile Planning,
    WatchingFile Watching)
{
    /// <summary>What <c>battles.json</c> says, with the order of the battles.</summary>
    public required BattlesFile Battles { get; init; }

    /// <summary>The file of the battle in <see cref="Battle"/>.</summary>
    public required string BattleName { get; init; }

    /// <summary>The name of the battle for the player.</summary>
    public required string Title { get; init; }

    /// <summary>What is said before and after the battles.</summary>
    public required StoryFile Story { get; init; }

    /// <summary>The conversations that <see cref="Story"/> names, by their file.</summary>
    public required IReadOnlyDictionary<string, ConversationFile> Conversations { get; init; }

    /// <summary>The sounds.</summary>
    public required SoundsFile Sounds { get; init; }

    /// <summary>The movements of everybody.</summary>
    public required FigureSheets Figures { get; init; }

    /// <summary>The light of all places.</summary>
    public required LightingFile Lighting { get; init; }

    /// <summary>What flies, drifts and shakes.</summary>
    public required EffectsFile Effects { get; init; }

    /// <summary>The mound that moves away when the villagers have won, or null.</summary>
    public MoundEntry? Mound { get; init; }

    /// <summary>The sentence about the goal and after a victory, or null.</summary>
    public GoalEntry? Goal { get; init; }

    /// <summary>Reads all files.</summary>
    /// <param name="data">The data of the game.</param>
    /// <param name="battleName">The file of the battle, or null for the first one in <c>battles.json</c>.</param>
    /// <param name="level">The level of the computer, which decides who is there, or null for the one in <c>planning.json</c>.</param>
    /// <param name="before">What was read for the battle before, whose look, light, effects, story, sounds and movements stay, or null to read them too. Pictures take time.</param>
    /// <exception cref="ShvlchckException">Thrown when a file is missing or has a mistake.</exception>
    public static GameFiles Read(GameData data, string? battleName = null, ComputerLevel? level = null, GameFiles? before = null)
    {
        PiecesFile pieces = data.Read(PiecesFile.FileName, PiecesFile.Format);
        ThrowIfWrong(PiecesFile.FileName, pieces.FindMistakes());
        BadgerFile badger = data.Read(BadgerFile.FileName, BadgerFile.Format);
        ThrowIfWrong(BadgerFile.FileName, badger.FindMistakes(pieces));
        (string Key, string File)[] everybody =
            [.. pieces.Pieces.Keys.Select(key => (key, PiecesFile.FileName)), (BadgerFile.Key, BadgerFile.FileName)];
        GroundFile grounds = data.Read(GroundFile.FileName, GroundFile.Format);
        LookFile look = before?.Look ?? data.Read(LookFile.FileName, LookFile.Format);
        ThrowIfWrong(LookFile.FileName, FindMissing(everybody, look.Pieces.ContainsKey));
        LookChecks lookChecks = new(
            look, data.Read(GroundPicturesFile.FileName, GroundPicturesFile.Format), data.Read(ThingPicturesFile.FileName, ThingPicturesFile.Format));
        ThrowIfWrong(LookFile.FileName, lookChecks.FindMistakes(grounds));
        LightingFile lighting = before?.Lighting ?? data.Read(LightingFile.FileName, LightingFile.Format);
        ThrowIfWrong(LightingFile.FileName, lighting.FindMistakes(look));
        EffectsFile effects = before?.Effects ?? data.Read(EffectsFile.FileName, EffectsFile.Format);
        ThrowIfWrong(EffectsFile.FileName, effects.FindMistakes(look, grounds, [.. everybody.Select(piece => piece.Key)]));
        PlanningFile planning = data.Read(PlanningFile.FileName, PlanningFile.Format);
        ThrowIfWeightsAreMissing(planning, everybody);

        BattlesFile battles = data.Read(BattlesFile.FileName, BattlesFile.Format);
        ThrowIfWrong(BattlesFile.FileName, battles.Battles.Count == 0 ? ["'battles' needs at least one battle."] : []);

        // A mistake in a later battle stops the game at the start and the check command, not the player who gets there.
        foreach (string name in battles.Battles)
        {
            BattleFile file = data.Read(name, BattleFile.Format);

            foreach (ComputerLevel each in Enum.GetValues<ComputerLevel>())
            {
                _ = BattleReader.Read(name, file, pieces, badger, grounds, each);
            }
        }

        StoryFile story = before?.Story ?? data.Read(StoryFile.FileName, StoryFile.Format);
        ThrowIfWrong(StoryFile.FileName, story.FindMistakes(battles.Battles));
        IReadOnlyDictionary<string, ConversationFile> conversations =
            before?.Conversations ?? ConversationFile.LoadAll(data, story.ListConversations(), story.Box);
        SoundsFile sounds = before?.Sounds ?? data.Read(SoundsFile.FileName, SoundsFile.Format);
        ThrowIfWrong(SoundsFile.FileName, sounds.FindMistakes([.. everybody.Select(piece => piece.Key)]));
        battleName ??= battles.Battles[0];
        BattleFile battle = data.Read(battleName, BattleFile.Format);

        BattleSetup setup = BattleReader.Read(battleName, battle, pieces, badger, grounds, level ?? planning.Level);
        ThrowIfWrong(LookFile.FileName, lookChecks.FindMistakes(battleName, setup.Map));
        return new GameFiles(
            setup,
            data.Read(PointingFile.FileName, PointingFile.Format),
            data.Read(CameraFile.FileName, CameraFile.Format),
            look,
            data.Read(HudFile.FileName, HudFile.Format),
            data.Read(MenusFile.FileName, MenusFile.Format),
            planning,
            data.Read(WatchingFile.FileName, WatchingFile.Format))
        {
            Battles = battles,
            Story = story,
            Conversations = conversations,
            Sounds = sounds,
            BattleName = battleName,
            Title = battle.Title,
            Figures = before?.Figures ?? FigureSheets.Read(data, look, pieces),
            Lighting = lighting,
            Effects = effects,
            Mound = battle.MoundLeaves,
            Goal = battle.Goal,
        };
    }

    private static void ThrowIfWrong(string fileName, IEnumerable<string> found)
    {
        List<string> mistakes = [.. found];

        if (mistakes.Count > 0)
        {
            throw DataMistake.In(fileName, mistakes);
        }
    }

    private static void ThrowIfWeightsAreMissing(PlanningFile planning, (string Key, string File)[] everybody)
    {
        ThrowIfWrong(PlanningFile.FileName, FindMissing(everybody, planning.Pieces.ContainsKey));
    }

    private static IEnumerable<string> FindMissing((string Key, string File)[] everybody, Func<string, bool> hasEntry)
    {
        return everybody.Where(piece => !hasEntry(piece.Key)).Select(piece => $"'pieces' has no entry for '{piece.Key}' of {piece.File}.");
    }
}

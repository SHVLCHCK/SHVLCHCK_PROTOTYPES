// 261227_code
// 261227_documentation
using Shvlchck.Conversations;
using Shvlchck.Core;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>story.json</c>: what is said before and after each battle, and the sentences about the rules.</summary>
internal sealed record StoryFile
{
    public const string FileName = "story.json";

    public static DataFormat<StoryFile> Format { get; } = new(
        "story", version: 1, "What is said before and after the battles, and the sentences about the rules.", TurnedEarthJson.Default.StoryFile);

    [DataValue("The sizes and colors of the box in which people speak.")]
    public required ConversationStyle Box { get; init; }

    [DataValue("The button that skips a whole conversation.")]
    public required HudButton Skip { get; init; }

    [DataValue("What is said for each battle, by the file of the battle.")]
    public required IReadOnlyDictionary<string, BattleStory> Battles { get; init; }

    [DataValue("The sentence shown the first time each rule is used in the first battle, by the name of the rule.")]
    public required IReadOnlyDictionary<string, string> Rules { get; init; }

    [DataValue("For how many seconds such a sentence shows.", Minimum = 1, Maximum = 60)]
    public required float RuleSeconds { get; init; }

    /// <summary>Gives the files of all conversations.</summary>
    public IEnumerable<string> ListConversations()
    {
        return Battles.Values.SelectMany(battle => new[] { battle.Before, battle.After }).OfType<string>();
    }

    /// <summary>Finds what does not fit to the rest of the game.</summary>
    /// <param name="battleNames">The battles of <c>battles.json</c>.</param>
    public IEnumerable<string> FindMistakes(IReadOnlyList<string> battleNames)
    {
        foreach (string name in Battles.Keys.Where(name => !battleNames.Contains(name)))
        {
            yield return $"'battles' has '{name}', which is no battle of {BattlesFile.FileName}. The battles are {string.Join(", ", battleNames)}.";
        }

        foreach (string rule in Rules.Keys.Where(rule => !RuleSentences.Names.Contains(rule)))
        {
            yield return $"'rules' has '{rule}', which is no rule. The rules are {string.Join(", ", RuleSentences.Names)}.";
        }

        foreach (string rule in RuleSentences.Names.Where(rule => !Rules.ContainsKey(rule)))
        {
            yield return $"'rules' has no sentence for '{rule}'.";
        }
    }
}

/// <summary>What is said for one battle.</summary>
internal sealed record BattleStory
{
    [DataValue("The conversation before the battle. Leave it out for none.", FileExtension = ".json")]
    public string? Before { get; init; }

    [DataValue("The conversation after the battle is won. Leave it out for none.", FileExtension = ".json")]
    public string? After { get; init; }
}

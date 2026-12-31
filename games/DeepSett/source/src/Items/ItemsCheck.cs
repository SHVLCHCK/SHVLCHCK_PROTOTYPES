// 261226_code
// 261226_documentation
using System.Text;
using System.Text.RegularExpressions;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.DeepSett.Items;

/// <summary>
/// Finds mistakes in the items, the quests and the words of the inventory that no schema can find, such as a key that nobody can get, or
/// a quest that waits for something that never happens.
/// </summary>
/// <param name="data">The game's data.</param>
/// <param name="font">The font of the inventory.</param>
/// <param name="screen">The sizes and words of the inventory.</param>
/// <param name="items">Everything that she can carry.</param>
internal sealed partial class ItemsCheck(GameData data, Font font, InventoryFile screen, ItemsFile items)
{
    /// <summary>The most lines that the words about an item have, so that they stay inside the box.</summary>
    private const int MostLinesAboutAnItem = 2;

    /// <summary>The most lines that one step of a quest has.</summary>
    private const int MostLinesOfAQuestStep = 3;

    /// <summary>The room at the right end of a line for how many she has, such as "x99".</summary>
    private const string RoomForCount = "x999";

    /// <summary>Looks at the items themselves and at what conversations do with them.</summary>
    /// <param name="factsOfConversations">The facts that conversations set.</param>
    /// <returns>What is wrong and how to correct it. It is empty when everything is right.</returns>
    public IReadOnlyList<string> FindMistakesOfItems(IReadOnlySet<string> factsOfConversations)
    {
        byte[] contents = data.ReadBytes(ItemsFile.FileName);
        return
        [
            .. items.Items.SelectMany(item => FindMistakes(contents, item.Key, item.Value)),
            .. FindWrongFacts(contents, ItemsFile.GiftsPath, items.Gifts, factsOfConversations),
            .. FindWrongFacts(contents, ItemsFile.TakenPath, items.Taken, factsOfConversations),
        ];
    }

    /// <summary>Looks at the quests.</summary>
    /// <param name="quests">The file.</param>
    /// <param name="facts">Every fact that can ever be set.</param>
    /// <returns>What is wrong and how to correct it. It is empty when everything is right.</returns>
    public IReadOnlyList<string> FindMistakesOfQuests(QuestsFile quests, IReadOnlySet<string> facts)
    {
        byte[] contents = data.ReadBytes(QuestsFile.FileName);
        return
        [
            .. quests.Main is null ? [] : FindMistakes(contents, QuestsFile.MainPath, quests.Main, facts),
            .. quests.Side is null ? [] : FindMistakes(contents, QuestsFile.SidePath, quests.Side, facts),
        ];
    }

    /// <summary>Looks at the words of the screen itself.</summary>
    public IReadOnlyList<string> FindMistakesOfScreen()
    {
        InventoryTexts texts = screen.Texts;
        string[] words =
        [
            texts.ItemsHeading, texts.QuestsHeading, texts.Empty, texts.ItemsHelp, texts.QuestsHelp, texts.MainQuest, texts.SideQuest,
            texts.NoQuest, texts.Ate, texts.NotHungry,
        ];
        return [.. words.Select(FindMissingLetter).OfType<string>(), .. FindTooWideHelp(texts.ItemsHelp), .. FindTooWideHelp(texts.QuestsHelp)];
    }

    private IEnumerable<string> FindTooWideHelp(string help)
    {
        if (FindMissingLetter(help) is null && MeasureWidth(help, screen.Small) > GetContentWidth())
        {
            yield return $"The help '{help}' is wider than the panel. Make it shorter.";
        }
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex PossibleName();

    private IEnumerable<string> FindMistakes(byte[] contents, string id, ItemEntry item)
    {
        FilePlace place = JsonPlaceFinder.FindName(contents, ItemsFile.ItemsPath, id);

        if (!PossibleName().IsMatch(id))
        {
            yield return $"{place}: An item cannot have the name '{id}'. Use lowercase letters and digits, with hyphens between words.";
            yield break;
        }

        if (item.Kind == ItemKind.Food != item.Heals is not null)
        {
            yield return $"{place}: The item '{id}' needs 'heals' when its kind is 'food', and must not have it otherwise.";
        }

        float nameWidth = screen.Width - (2f * screen.Margin) - (3f * screen.List.BarWidth) - MeasureWidth(RoomForCount, screen.List.Text);

        if (FindTooLong(item.Name, screen.List.Text, nameWidth, mostLines: 1) is string ofName)
        {
            yield return $"{JsonPlaceFinder.FindValue(contents, $"{ItemsFile.ItemsPath}.{id}.name")}: {ofName}";
        }

        if (FindTooLong(item.About, screen.Words, GetContentWidth(), MostLinesAboutAnItem) is string ofAbout)
        {
            yield return $"{JsonPlaceFinder.FindValue(contents, $"{ItemsFile.ItemsPath}.{id}.about")}: {ofAbout}";
        }
    }

    private IEnumerable<string> FindWrongFacts(
        byte[] contents, string group, IReadOnlyDictionary<string, string>? itemsByFact, IReadOnlySet<string> factsOfConversations)
    {
        foreach ((string fact, string item) in itemsByFact ?? new Dictionary<string, string>())
        {
            FilePlace place = JsonPlaceFinder.FindName(contents, group, fact);

            if (!factsOfConversations.Contains(fact))
            {
                yield return $"{place}: No conversation ever sets the fact '{fact}', so this never happens. Let a part of a conversation set "
                    + "it with 'sets'.";
            }

            if (!items.Items.ContainsKey(item))
            {
                yield return $"{place}: There is no item '{item}'. The items are {string.Join(", ", items.Items.Keys)}.";
            }
        }
    }

    private IEnumerable<string> FindMistakes(byte[] contents, string path, QuestEntry quest, IReadOnlySet<string> facts)
    {
        if (quest.Steps.Count == 0)
        {
            yield return $"{JsonPlaceFinder.FindValue(contents, path)}: A quest needs at least one step.";
        }

        foreach ((string fact, int index) in (quest.StartsWith ?? []).Select((fact, index) => (fact, index)))
        {
            if (!facts.Contains(fact))
            {
                yield return $"{JsonPlaceFinder.FindValue(contents, $"{path}.startsWith[{index}]")}: {DescribeUnknownFact(fact)}";
            }
        }

        foreach ((QuestStep step, int number) in quest.Steps.Select((step, number) => (step, number)))
        {
            string stepPath = $"{path}.steps[{number}]";

            if (step.DoneWith.Count == 0)
            {
                yield return $"{JsonPlaceFinder.FindValue(contents, $"{stepPath}.doneWith")}: A step needs at least one fact, or it is done "
                    + "before it began.";
            }

            foreach ((string fact, int index) in step.DoneWith.Select((fact, index) => (fact, index)))
            {
                if (!facts.Contains(fact))
                {
                    yield return $"{JsonPlaceFinder.FindValue(contents, $"{stepPath}.doneWith[{index}]")}: {DescribeUnknownFact(fact)}";
                }
            }

            if (FindTooLong(step.Says, screen.Words, GetContentWidth(), MostLinesOfAQuestStep) is string ofSays)
            {
                yield return $"{JsonPlaceFinder.FindValue(contents, $"{stepPath}.says")}: {ofSays}";
            }
        }

        if (FindTooLong(quest.Finished, screen.Words, GetContentWidth(), MostLinesOfAQuestStep) is string ofFinished)
        {
            yield return $"{JsonPlaceFinder.FindValue(contents, $"{path}.finished")}: {ofFinished}";
        }

        if (FindMissingLetter(quest.Name) is string ofName)
        {
            yield return $"{JsonPlaceFinder.FindValue(contents, $"{path}.name")}: {ofName}";
        }
    }

    private static string DescribeUnknownFact(string fact)
    {
        return $"Nothing ever sets the fact '{fact}', so the quest would get stuck. Correct its name, let a conversation set it, or put "
            + "the item that it is about where she can get it.";
    }

    private float GetContentWidth()
    {
        return screen.Width - (2f * screen.Margin);
    }

    private float MeasureWidth(string words, TextStyle style)
    {
        return new Text(font, words) { LineHeight = style.LineHeight }.Measure().X;
    }

    private string? FindTooLong(string words, TextStyle style, float width, int mostLines)
    {
        if (FindMissingLetter(words) is string missing)
        {
            return missing;
        }

        Text text = new(font, words) { LineHeight = style.LineHeight, WrapWidth = width };
        return text.SplitIntoLines().Count <= mostLines ? null : $"\"{words}\" needs more than {mostLines} lines. Make it shorter.";
    }

    private string? FindMissingLetter(string words)
    {
        string[] missing = [.. words.EnumerateRunes().Select(letter => letter.ToString()).Where(letter => !font.CanDraw(letter)).Distinct()];
        return missing.Length == 0
            ? null
            : $"The font {screen.Font} cannot draw {string.Join(", ", missing.Select(letter => $"'{letter}'"))}. Use another character.";
    }
}

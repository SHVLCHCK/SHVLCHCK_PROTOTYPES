// 261226_code
// 261226_documentation
using Shvlchck.Conversations;
using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of <c>talk.json</c>: who says what, how near the hero must be, and how the box with the words looks.</summary>
internal sealed record TalkFile
{
    public const string FileName = "talk.json";

    public static DataFormat<TalkFile> Format { get; } = new(
        "talk", version: 1, "Who can be talked to, and how it looks when they talk.", DeepSettJson.Default.TalkFile);

    [DataValue("How far from a villager she can talk, in tiles between the edge of their tile and the box at her feet.", Minimum = 0.05, Maximum = 5)]
    public required float StartsWithinTiles { get; init; }

    [DataValue("What each villager says, by the mark of the tile.", FileExtension = ".json")]
    public required IReadOnlyDictionary<string, string> Conversations { get; init; }

    [DataValue("The box with the words, and how fast they appear.")]
    public required ConversationStyle Box { get; init; }

    /// <summary>Reads the file and checks it.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="villagers">The marks of all villagers.</param>
    /// <exception cref="ShvlchckException">Thrown when the file has a mistake.</exception>
    public static TalkFile Read(GameData data, IReadOnlyCollection<string> villagers)
    {
        TalkFile file = data.Read(FileName, Format);
        string[] mistakes =
        [
            .. villagers.Where(villager => !file.Conversations.ContainsKey(villager)).Select(villager =>
                $"The villager '{villager}' has nothing to say. Add \"{villager}\": \"conversations/{villager}.json\" to 'conversations'."),
            .. file.Conversations.Keys.Where(villager => !villagers.Contains(villager)).Select(villager =>
                $"There is no villager '{villager}' in {LookFile.FileName}. The villagers are {string.Join(", ", villagers.Order(StringComparer.Ordinal))}."),
        ];
        return mistakes.Length == 0 ? file : throw DataMistake.In(FileName, mistakes);
    }

    /// <summary>Reads what everybody says, and checks all of it, because a player would come to a mistake much later.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="otherFacts">The facts that the code of the game sets.</param>
    /// <param name="hintFiles">The conversation files of the honeyguide, which the areas name.</param>
    /// <returns>The conversations of the villagers and of the honeyguide, by their file name.</returns>
    /// <exception cref="ShvlchckException">Thrown when a conversation has a mistake. The message says where, and how to correct it.</exception>
    public IReadOnlyDictionary<string, ConversationFile> ReadConversations(
        GameData data,
        IEnumerable<string> otherFacts,
        IEnumerable<string> hintFiles)
    {
        return ConversationFile.LoadAll(data, Conversations.Values.Concat(hintFiles), Box, otherFacts);
    }
}

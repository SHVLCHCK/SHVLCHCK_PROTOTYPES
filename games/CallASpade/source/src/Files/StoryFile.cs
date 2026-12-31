// 261227_code
// 261227_documentation
using Shvlchck.Conversations;
using Shvlchck.Core;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>story.json</c>: who speaks at the door, before and after each game of the evening, and at its end.</summary>
internal sealed record StoryFile
{
    public const string FileName = "story.json";

    public static DataFormat<StoryFile> Format { get; } = new(
        "story", version: 1, "What is said at the door, before and after the games, and at the end.", CallASpadeJson.Default.StoryFile);

    [DataValue("The sizes and colors of the box in which people speak.")]
    public required ConversationStyle Box { get; init; }

    [DataValue("The button that skips a whole conversation.")]
    public required HudButton Skip { get; init; }

    [DataValue("What is said when the evening begins, and when the player asks for the story.", FileExtension = ".json")]
    public required string Door { get; init; }

    [DataValue("The closing scene, after the last guest is beaten.", FileExtension = ".json")]
    public required string Ending { get; init; }

    [DataValue(
        "The conversation of each guest, by their name in guests.json. It can ask for the facts 'won' and 'lost', which are set after a "
            + "game. Without either it is what is said before.")]
    public required IReadOnlyDictionary<string, string> Guests { get; init; }

    [DataValue("Which guest is seen behind the table while somebody speaks, by the name that the conversations write.")]
    public required IReadOnlyDictionary<string, string> Speakers { get; init; }

    /// <summary>Gives the files of all conversations.</summary>
    public IEnumerable<string> ListConversations()
    {
        return [Door, Ending, .. Guests.Values];
    }

    /// <summary>Finds what does not fit to the guests.</summary>
    /// <param name="guestNames">The names in <c>guests.json</c>.</param>
    public IEnumerable<string> FindMistakes(IReadOnlyList<string> guestNames)
    {
        foreach (string name in guestNames.Where(name => !Guests.ContainsKey(name)))
        {
            yield return $"'guests' has no conversation for '{name}'.";
        }

        foreach (string name in Guests.Keys.Where(name => !guestNames.Contains(name)))
        {
            yield return $"'guests' has '{name}', who is no guest. The guests are {string.Join(", ", guestNames)}.";
        }

        foreach ((string speaker, string name) in Speakers)
        {
            if (!guestNames.Contains(name))
            {
                yield return $"'speakers' gives '{speaker}' the face of '{name}', who is no guest.";
            }
        }
    }
}

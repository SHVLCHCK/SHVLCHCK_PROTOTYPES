// 261230_code
// 261230_documentation
using Shvlchck.Core;
using Shvlchck.SavedGames;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>What the frame of the game gives to a corner with a story.</summary>
/// <param name="Saved">The saved game of the story.</param>
/// <param name="FindQuestSentenceMistake">Says what is wrong with a sentence on the page with the quests, or null.</param>
internal sealed record StoryTools(Story Saved, Func<string, string?> FindQuestSentenceMistake);

/// <summary>
/// The one saved game of the lane, and which corners were won. The frame tells it which places were won, and the lane does the rest. The
/// corners know nothing about it.
/// </summary>
internal sealed class Story(PlayerFiles files)
{
    private readonly SingleSave saved = new(files, titleBefore: "The lane");

    public GameMemory Memory => saved.Memory;

    /// <summary>Where the heroine was last, or null when she has not been anywhere yet.</summary>
    public SavedPlace? Place => saved.Place;

    public PlayerFileProblem Problem => saved.Problem;

    /// <summary>Gives the fact that says that a corner was won.</summary>
    public static string GetWonFact(string corner)
    {
        return "won-" + corner;
    }

    /// <summary>Remembers where she is, with everything else.</summary>
    public void Keep(SavedPlace place)
    {
        saved.Save(place);
    }

    /// <summary>Remembers that a corner was won, once.</summary>
    public void Win(string corner)
    {
        if (!Memory.HasFact(GetWonFact(corner)))
        {
            Memory.AddFact(GetWonFact(corner));
            saved.Save();
        }
    }

    public void StartAgain()
    {
        saved.StartAgain();
    }
}

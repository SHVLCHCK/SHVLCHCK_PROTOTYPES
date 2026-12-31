// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.SavedGames;

namespace Shvlchck.Games.CallASpade.Saving;

/// <summary>A game that was interrupted. Only what was done is kept, never a card: playing it again gives the same situation.</summary>
/// <param name="Match">Who plays against whom.</param>
/// <param name="Seed">The number from which the cards were shuffled.</param>
/// <param name="ComputerSeed">The number from which the guesses of the computer follow.</param>
/// <param name="Beginner">Who had the first turn.</param>
/// <param name="Level">How well the computer thinks.</param>
/// <param name="Fingerprint">A number of the cards and treasures, which tells when the data files have changed.</param>
/// <param name="Commands">Every card that was played, with its hole.</param>
/// <param name="SeenLessons">The sentences that the player has read.</param>
internal sealed record SavedDuel(
    MatchSetup Match,
    int Seed,
    int ComputerSeed,
    Side Beginner,
    ComputerLevel Level,
    int Fingerprint,
    IReadOnlyList<DuelCommand> Commands,
    IReadOnlyList<Lesson> SeenLessons);

/// <summary>
/// What the game remembers between two starts: who was beaten, the games that were won and lost, the jars that are gone, a game that is not
/// over, and whether movements are calm. A damaged file or a file that does not fit any more never stops the game.
/// </summary>
internal sealed class EveningBook
{
    private const int Slot = 0;

    private readonly SaveSlots slots;
    private readonly HashSet<string> beaten = new(StringComparer.Ordinal);

    public EveningBook(PlayerFiles files, TextWriter? warnings = null)
    {
        slots = new SaveSlots(files, count: 1, warnings);
        Read(slots.GetGame(Slot) is SavedGame saved ? new GameMemory(saved) : new GameMemory());
    }

    public int Won { get; private set; }

    public int Lost { get; private set; }

    /// <summary>How many honey jars the shelf has lost in this evening.</summary>
    public int JarsLost { get; private set; }

    /// <summary>True once a game with the prepared cards is over.</summary>
    public bool IsLessonDone { get; private set; }

    /// <summary>True when the player chose short and calm movements.</summary>
    public bool IsCalm { get; private set; }

    /// <summary>True when the guest says nothing during a game.</summary>
    public bool IsQuiet { get; private set; }

    /// <summary>True once the story at the door was told in this evening.</summary>
    public bool IsStoryHeard { get; private set; }

    /// <summary>The game that is not over, or null.</summary>
    public SavedDuel? Running { get; private set; }

    public PlayerFileProblem Problem => slots.Problem;

    /// <summary>Says whether a guest was beaten in the evening.</summary>
    public bool IsBeaten(Guest guest)
    {
        return beaten.Contains(guest.Card.ToString());
    }

    /// <summary>Finds the place of the first guest who is not beaten yet, or null when the evening is over.</summary>
    public int? FindNextGuest(IReadOnlyList<Guest> guests)
    {
        return Enumerable.Range(0, guests.Count).Where(guest => !IsBeaten(guests[guest])).Select(guest => (int?)guest).FirstOrDefault();
    }

    /// <summary>Counts how many guests of the evening were beaten.</summary>
    public int CountBeaten(IReadOnlyList<Guest> guests)
    {
        return guests.Count(IsBeaten);
    }

    /// <summary>Counts the honey jars that are still on the shelf.</summary>
    /// <param name="atFirst">How many there are at the beginning of an evening.</param>
    public int CountJars(int atFirst)
    {
        return Math.Max(0, atFirst - JarsLost);
    }

    /// <summary>Remembers whether movements are short and calm.</summary>
    public void ChooseCalm(bool isCalm)
    {
        IsCalm = isCalm;
        Write();
    }

    /// <summary>Remembers whether the guests are quiet during a game.</summary>
    public void ChooseQuiet(bool isQuiet)
    {
        IsQuiet = isQuiet;
        Write();
    }

    /// <summary>Remembers that the story at the door was told.</summary>
    public void HearStory()
    {
        IsStoryHeard = true;
        Write();
    }

    /// <summary>Keeps a game that is not over, in place of the one before.</summary>
    public void Keep(SavedDuel duel)
    {
        Running = duel;
        Write();
    }

    /// <summary>Forgets the game that is not over, such as one that cannot be continued.</summary>
    public void Forget()
    {
        Running = null;
        Write();
    }

    /// <summary>Counts a game that is over.</summary>
    /// <param name="match">Who played.</param>
    /// <param name="opponent">The guest at the back of the table.</param>
    /// <param name="isWon">True when the player has won.</param>
    public void Finish(MatchSetup match, Guest opponent, bool isWon)
    {
        Running = null;
        Won += isWon ? 1 : 0;
        Lost += isWon ? 0 : 1;
        IsLessonDone |= match.IsLesson;

        JarsLost += !isWon && match.IsEvening && opponent.TakesJar ? 1 : 0;

        if (isWon && match.IsEvening)
        {
            beaten.Add(opponent.Card.ToString());
        }

        Write();
    }

    /// <summary>Lets the evening begin again. The shelf is full again, and the games that were won and lost stay counted.</summary>
    public void BeginEveningAgain()
    {
        beaten.Clear();
        JarsLost = 0;
        IsStoryHeard = false;
        Running = null;
        Write();
    }

    /// <summary>
    /// Gets a number of a freshly dealt duel: every card and treasure, and where they lie. It changes when a file changes what is dealt.
    /// </summary>
    public static int Fingerprint(Duel dealt)
    {
        DuelSetup setup = dealt.Setup;
        uint number = 2_166_136_261;

        foreach (byte card in (byte[])[.. dealt.GetHand(Side.Near), .. dealt.GetHand(Side.Far), .. dealt.GetDeck()])
        {
            Card face = setup.Cards[card];
            Mix((int)face.Kind);
            Mix(face.Number);
            Mix((int)face.Tool);
        }

        foreach (Treasure treasure in setup.Treasures)
        {
            Mix(treasure.Depth);
            Mix(treasure.Worth);
        }

        for (int hole = 0; hole < Duel.HoleCount; hole++)
        {
            Mix(dealt.GetHole(hole).Treasure);
        }

        Mix(setup.Numbers.HeapDepth);
        Mix(setup.Numbers.CakeHoney);
        Mix(setup.Numbers.HammerDepth);
        Mix(setup.Numbers.ClawLeast);
        Mix(setup.Numbers.ClawMost);
        return (int)(number % 1_000_000_000);

        void Mix(int part)
        {
            number = (number ^ (uint)part) * 16_777_619;
        }
    }

    private static string MoveName(int index)
    {
        return $"move-{index}";
    }

    private static int Encode(DuelCommand command)
    {
        return (command.Card * 10_000) + ((command.Hole + 1) * 100) + command.Digs;
    }

    private static DuelCommand Decode(int number)
    {
        return new DuelCommand(number / 10_000, (number / 100 % 100) - 1, number % 100);
    }

    private void Read(GameMemory memory)
    {
        Won = memory.GetNumber("won") ?? 0;
        Lost = memory.GetNumber("lost") ?? 0;

        // A damaged number must not put more jars on the shelf than there are.
        JarsLost = Math.Max(0, memory.GetNumber("jars-lost") ?? 0);
        IsLessonDone = memory.HasFact("lesson-done");
        IsCalm = memory.HasFact("calm");
        IsQuiet = memory.HasFact("quiet");
        IsStoryHeard = memory.HasFact("story-heard");
        beaten.UnionWith(memory.Facts.Where(fact => fact.StartsWith("beaten-", StringComparison.Ordinal)).Select(fact => fact[7..]));
        Running = memory.HasFact("running") ? ReadRunning(memory) : null;
    }

    /// <summary>Gives the game that is not over, or null when a number is missing.</summary>
    private static SavedDuel? ReadRunning(GameMemory memory)
    {
        if (memory.GetNumber("opponent") is not int opponent
            || memory.GetNumber("cards") is not int cards
            || memory.GetNumber("seed") is not int seed
            || memory.GetNumber("computer-seed") is not int computerSeed
            || memory.GetNumber("beginner") is not int beginner
            || memory.GetNumber("level") is not int level
            || memory.GetNumber("moves") is not int count
            || memory.GetNumber("fingerprint") is not int fingerprint
            || !Enum.IsDefined((Side)beginner)
            || !Enum.IsDefined((ComputerLevel)level)
            || count is < 0 or > DuelSetup.MostThings)
        {
            return null;
        }

        List<DuelCommand> commands = [];

        for (int index = 0; index < count; index++)
        {
            if (memory.GetNumber(MoveName(index)) is not int move)
            {
                return null;
            }

            commands.Add(Decode(move));
        }

        MatchSetup match = new(opponent, cards, memory.GetNumber("lender"), memory.HasFact("evening"), memory.HasFact("lesson"));
        List<Lesson> lessons = [.. Enum.GetValues<Lesson>().Where(lesson => memory.HasFact($"seen-{lesson}"))];
        return new SavedDuel(match, seed, computerSeed, (Side)beginner, (ComputerLevel)level, fingerprint, commands, lessons);
    }

    private void Write()
    {
        GameMemory memory = new();
        memory.SetNumber("won", Won);
        memory.SetNumber("lost", Lost);
        memory.SetNumber("jars-lost", JarsLost);

        if (IsLessonDone)
        {
            memory.AddFact("lesson-done");
        }

        if (IsCalm)
        {
            memory.AddFact("calm");
        }

        if (IsQuiet)
        {
            memory.AddFact("quiet");
        }

        if (IsStoryHeard)
        {
            memory.AddFact("story-heard");
        }

        foreach (string guest in beaten)
        {
            memory.AddFact($"beaten-{guest}");
        }

        if (Running is SavedDuel duel)
        {
            WriteRunning(memory, duel);
        }

        slots.Save(Slot, memory, new SavedPlace("Call a Spade", "table", 0f, 0f, "none"));
    }

    private static void WriteRunning(GameMemory memory, SavedDuel duel)
    {
        memory.AddFact("running");
        memory.SetNumber("opponent", duel.Match.Opponent);
        memory.SetNumber("cards", duel.Match.Cards);
        memory.SetNumber("seed", duel.Seed);
        memory.SetNumber("computer-seed", duel.ComputerSeed);
        memory.SetNumber("beginner", (int)duel.Beginner);
        memory.SetNumber("level", (int)duel.Level);
        memory.SetNumber("moves", duel.Commands.Count);
        memory.SetNumber("fingerprint", duel.Fingerprint);

        if (duel.Match.Lender is int lender)
        {
            memory.SetNumber("lender", lender);
        }

        if (duel.Match.IsEvening)
        {
            memory.AddFact("evening");
        }

        if (duel.Match.IsLesson)
        {
            memory.AddFact("lesson");
        }

        for (int index = 0; index < duel.Commands.Count; index++)
        {
            memory.SetNumber(MoveName(index), Encode(duel.Commands[index]));
        }

        foreach (Lesson lesson in duel.SeenLessons)
        {
            memory.AddFact($"seen-{lesson}");
        }
    }
}

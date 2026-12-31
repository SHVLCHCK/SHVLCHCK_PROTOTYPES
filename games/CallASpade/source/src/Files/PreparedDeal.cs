// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>Deals the game that teaches the rules, in the order of <c>lesson.json</c>. The player in front begins it.</summary>
internal static class PreparedDeal
{
    /// <exception cref="ShvlchckException">Thrown when the file names a card or treasure that the game does not have.</exception>
    public static Duel Deal(DuelSetup setup, LessonFile lesson)
    {
        if (lesson.YourHand.Count > setup.HandSize || lesson.TheirHand.Count > setup.HandSize)
        {
            throw DataMistake.In(LessonFile.FileName, [$"'yourHand' and 'theirHand' can have {setup.HandSize} cards each at the most."]);
        }

        List<byte> named = [];

        foreach (string name in (string[])[.. lesson.YourHand, .. lesson.TheirHand, .. lesson.NextCards])
        {
            Card wanted = ReadCard(name);
            int number = Enumerable.Range(0, setup.Cards.Count)
                .Where(index => setup.Cards[index] == wanted && !named.Contains((byte)index))
                .DefaultIfEmpty(-1)
                .First();
            named.Add(number >= 0 ? (byte)number : throw Missing($"The deck has no card \"{name}\" left."));
        }

        List<byte> treasures = [];

        foreach (string name in lesson.Treasures)
        {
            int number = Enumerable.Range(0, setup.Treasures.Count)
                .Where(index => setup.Treasures[index].Name == name && !treasures.Contains((byte)index))
                .DefaultIfEmpty(-1)
                .First();
            treasures.Add(number >= 0 ? (byte)number : throw Missing($"There is no treasure \"{name}\" left."));
        }

        RandomNumbers random = new(lesson.Seed);
        List<byte> cards = FillHands(setup, lesson, named, random);
        AddOthers(treasures, setup.Treasures.Count, random);
        return Duel.DealPrepared(setup, cards.ToArray(), treasures.ToArray(), Side.Near);
    }

    private static ShvlchckException Missing(string mistake)
    {
        return DataMistake.In(LessonFile.FileName, [mistake]);
    }

    /// <summary>Reads a card such as "shovel 4", "heap" or "honeyCake".</summary>
    private static Card ReadCard(string name)
    {
        string[] parts = name.Split(' ');

        if (parts.Length == 2 && Enum.TryParse(parts[0], ignoreCase: true, out Tool tool) && int.TryParse(parts[1], out int depth))
        {
            return new Card(CardKind.Digging, depth, tool);
        }

        return parts.Length == 1 && Enum.TryParse(name, ignoreCase: true, out CardKind kind) && kind != CardKind.Digging
            ? new Card(kind)
            : throw Missing($"\"{name}\" is no card. Write a tool and a number, such as \"shovel 4\", or \"heap\" or \"honeyCake\".");
    }

    /// <summary>Puts the named cards in the order in which they are drawn, and fills a hand with fewer of them by chance.</summary>
    private static List<byte> FillHands(DuelSetup setup, LessonFile lesson, List<byte> named, RandomNumbers random)
    {
        List<byte> others = [.. Enumerable.Range(0, setup.Cards.Count).Select(number => (byte)number).Where(number => !named.Contains(number))];
        random.Shuffle(others);
        int yours = lesson.YourHand.Count;
        int theirs = lesson.TheirHand.Count;
        int yourGap = setup.HandSize - yours;
        int theirGap = setup.HandSize - theirs;

        return
        [
            .. named.Take(yours),
            .. others.Take(yourGap),
            .. named.Skip(yours).Take(theirs),
            .. others.Skip(yourGap).Take(theirGap),
            .. named.Skip(yours + theirs),
            .. others.Skip(yourGap + theirGap),
        ];
    }

    private static void AddOthers(List<byte> chosen, int count, RandomNumbers random)
    {
        List<byte> others = [.. Enumerable.Range(0, count).Select(number => (byte)number).Where(number => !chosen.Contains(number))];
        random.Shuffle(others);
        chosen.AddRange(others);
    }
}
// 261227_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade;

/// <summary>A rule that the first game teaches, in the order in which they are shown when several are needed at once.</summary>
internal enum Lesson
{
    Turn,
    Exact,
    TooDeep,
    SameTool,
    Heap,
    HoneyCake,
    Drawing,
    NextTreasure,
    LastCards,
}

/// <summary>Chooses the one rule that the player needs now for the first time. It looks only at what the player may know.</summary>
internal sealed class Lessons(LessonSentences sentences)
{
    /// <summary>With this many cards left to draw, the player should know how the game ends.</summary>
    private const int FewCards = 6;

    private readonly SortedSet<Lesson> seen = [];

    /// <summary>The number of played cards when the sentence that is shown was chosen.</summary>
    private int chosenAt = -1;

    /// <summary>The rule that is shown now, or null.</summary>
    public Lesson? Current { get; private set; }

    /// <summary>The rules that the player has read.</summary>
    public IReadOnlyList<Lesson> Seen => [.. seen];

    /// <summary>The sentence of the rule that is shown, or null.</summary>
    public string? Sentence => Current is Lesson lesson ? GetSentence(lesson) : null;

    /// <summary>Notes rules that the player has read already, such as before a game was interrupted.</summary>
    public void Remember(IEnumerable<Lesson> lessons)
    {
        seen.UnionWith(lessons);
    }

    /// <summary>Chooses a rule when the player has something new to decide.</summary>
    public void Update(SideView view)
    {
        if (view.Turn != view.Side || view.IsOver)
        {
            Current = null;
            chosenAt = -1;
            return;
        }

        if (chosenAt == view.GetPlayed().Length)
        {
            return;
        }

        chosenAt = view.GetPlayed().Length;
        Current = null;

        foreach (Lesson lesson in Enum.GetValues<Lesson>())
        {
            if (!seen.Contains(lesson) && IsNeeded(lesson, view))
            {
                seen.Add(lesson);
                Current = lesson;
                return;
            }
        }
    }

    private static bool IsNeeded(Lesson lesson, SideView view)
    {
        return lesson switch
        {
            Lesson.Turn => true,
            Lesson.Exact => CanDig(view, (depth, hole) => depth == hole.Left),
            Lesson.TooDeep => CanDig(view, (depth, hole) => depth > hole.Left),
            Lesson.SameTool => HasSameTool(view),
            Lesson.Heap => Holds(view, CardKind.Heap) || WasPlayed(view, CardKind.Heap),
            Lesson.HoneyCake => Holds(view, CardKind.HoneyCake) || WasPlayed(view, CardKind.HoneyCake),
            Lesson.Drawing => view.GetPlayed().Length > 1,
            Lesson.NextTreasure => view.GetHoney(Side.Near) + view.GetHoney(Side.Far) > 0,
            _ => view.DeckCount <= FewCards,
        };
    }

    private static bool Holds(SideView view, CardKind kind)
    {
        foreach (byte card in view.GetHand())
        {
            if (view.Setup.Cards[card].Kind == kind)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Says whether somebody has played such a card, so that it has to be explained even when it left the hand unexplained.</summary>
    private static bool WasPlayed(SideView view, CardKind kind)
    {
        foreach (byte card in view.GetPlayed())
        {
            if (view.Setup.Cards[card].Kind == kind)
            {
                return true;
            }
        }

        return false;
    }

    private static bool CanDig(SideView view, Func<int, Hole, bool> isMeant)
    {
        foreach (byte card in view.GetHand())
        {
            Card face = view.Setup.Cards[card];

            for (int hole = 0; face.Kind == CardKind.Digging && hole < Duel.HoleCount; hole++)
            {
                if (view.IsOpen(hole) && isMeant(face.Number, view.GetHole(hole)))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool HasSameTool(SideView view)
    {
        foreach (byte card in view.GetHand())
        {
            Tool tool = view.Setup.Cards[card].Tool;

            for (int hole = 0; tool != Tool.None && hole < Duel.HoleCount; hole++)
            {
                if (view.IsOpen(hole) && view.GetHole(hole).LastTool == tool)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private string GetSentence(Lesson lesson)
    {
        return lesson switch
        {
            Lesson.Turn => sentences.Turn,
            Lesson.Exact => sentences.Exact,
            Lesson.TooDeep => sentences.TooDeep,
            Lesson.SameTool => sentences.SameTool,
            Lesson.Heap => sentences.Heap,
            Lesson.HoneyCake => sentences.HoneyCake,
            Lesson.Drawing => sentences.Drawing,
            Lesson.NextTreasure => sentences.NextTreasure,
            _ => sentences.LastCards,
        };
    }
}

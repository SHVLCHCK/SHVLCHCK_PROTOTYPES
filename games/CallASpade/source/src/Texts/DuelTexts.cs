// 261227_code
// 261227_documentation
using System.Globalization;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Texts;

/// <summary>Puts what happens in a duel into words.</summary>
/// <param name="texts">The texts of the file.</param>
/// <param name="isComputerPlaying">True when the player plays against the computer, and not both sides.</param>
/// <param name="opponentName">The name of the guest whom the computer plays for, or null for the plain name.</param>
internal sealed class DuelTexts(HudTexts texts, bool isComputerPlaying, string? opponentName = null)
{
    /// <summary>Replaces names in braces.</summary>
    /// <param name="template">The text with the names.</param>
    /// <param name="values">Each name and what stands for it.</param>
    public static string Fill(string template, params ReadOnlySpan<(string Name, object Value)> values)
    {
        string text = template;

        foreach ((string name, object value) in values)
        {
            text = text.Replace($"{{{name}}}", Convert.ToString(value, CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        return text;
    }

    public string GetName(Side side)
    {
        return (side, isComputerPlaying) switch
        {
            (ComputerPlayer.ItsSide, true) => opponentName ?? texts.Computer,
            (_, true) => texts.You,
            (Side.Near, false) => texts.Near,
            _ => texts.Far,
        };
    }

    /// <summary>Names a card and its hole, such as for telling what somebody has played.</summary>
    public string DescribeCommand(DuelSetup setup, DuelCommand command)
    {
        string card = GetCardName(setup.Cards[command.Card], command.Digs);
        return command.Hole == Duel.EveryHole ? card : Fill(texts.InHole, ("card", card), ("hole", command.Hole + 1));
    }

    /// <summary>Explains what a card does.</summary>
    public string DescribeCard(Card card, CardNumbers numbers)
    {
        return card.Kind switch
        {
            CardKind.Digging => Fill(texts.Digging, ("tool", GetToolName(card.Tool)), ("number", card.Number)),
            CardKind.Heap => Fill(texts.Heap, ("number", numbers.HeapDepth)),
            CardKind.HoneyCake => Fill(texts.HoneyCake, ("number", numbers.CakeHoney)),
            CardKind.Bees => texts.Bees,
            CardKind.Hammer => Fill(texts.Hammer, ("number", numbers.HammerDepth)),
            CardKind.Spectacles => texts.Spectacles,
            CardKind.Claw => Fill(texts.Claw, ("least", numbers.ClawLeast), ("most", numbers.ClawMost)),
            _ => throw new ArgumentOutOfRangeException(nameof(card), card, "There is no text for this card."),
        };
    }

    /// <summary>Says what a card will do to a hole.</summary>
    /// <param name="outcome">What the card will do.</param>
    /// <param name="hole">The hole.</param>
    /// <param name="isTarget">True for the hole that the card is above. What concerns the whole turn stands only there.</param>
    /// <returns>One or more lines, or null when there is nothing to say.</returns>
    public string? DescribePreview(in PlayOutcome outcome, int hole, bool isTarget)
    {
        HoleChange change = outcome.Holes[hole];
        string other = GetName(outcome.Side.GetOther());
        bool isComputer = isComputerPlaying && outcome.Side == ComputerPlayer.ItsSide;
        string? text = change.Kind switch
        {
            HoleChangeKind.Digs => Fill(texts.Digs, ("dug", change.Dug), ("depth", change.Depth)),
            HoleChangeKind.Takes => Fill(isComputer ? texts.ComputerTakes : texts.Takes, ("honey", change.Worth)),
            HoleChangeKind.CavesIn => Fill(texts.CavesIn, ("other", other), ("honey", change.Worth)),
            HoleChangeKind.ThrowsBack => Fill(texts.ThrowsBack, ("depth", change.Depth)),
            HoleChangeKind.Sweetens => Fill(texts.Sweetens, ("honey", change.Worth)),
            HoleChangeKind.Closes => texts.Closes,
            _ => null,
        };

        if (!isTarget)
        {
            return text;
        }

        // Only the spectacles change nothing in any hole.
        text ??= isComputer ? texts.ComputerSees : texts.Shows;
        return outcome.EndsDuel ? $"{text}\n{texts.LastCard}"
            : outcome.PlaysOnceMore ? $"{text}\n{texts.OneMoreCard}"
            : text;
    }

    /// <summary>Says why a hole accepts no card.</summary>
    public string DescribeRefusal(Hole hole)
    {
        return hole.HasTreasure ? texts.ClosedByBees : texts.NoTreasure;
    }

    /// <summary>Tells what a card has done.</summary>
    /// <param name="before">The situation before it was played.</param>
    /// <param name="outcome">What it did.</param>
    public string DescribePlayed(Duel before, in PlayOutcome outcome)
    {
        List<string> sentences = [];

        for (int hole = 0; hole < Duel.HoleCount; hole++)
        {
            HoleChange change = outcome.Holes[hole];

            if (change.EmptiesHole)
            {
                sentences.Add(Fill(
                    change.Kind == HoleChangeKind.Takes ? texts.HasTaken : texts.HasCavedIn,
                    ("side", GetName(outcome.Side)),
                    ("other", GetName(outcome.Side.GetOther())),
                    ("treasure", before.Setup.Treasures[before.GetHole(hole).Treasure].Name),
                    ("honey", change.Worth)));
            }
        }

        if (sentences.Count == 0)
        {
            sentences.Add(Fill(
                texts.HasPlayed,
                ("side", GetName(outcome.Side)),
                ("card", DescribeCommand(before.Setup, outcome.Command))));
        }

        return string.Join('\n', sentences);
    }

    /// <summary>Tells who was skipped after a card.</summary>
    /// <param name="player">Who played the card.</param>
    /// <param name="skippedTurns">How many turns were skipped.</param>
    public IEnumerable<string> DescribeSkipped(Side player, int skippedTurns)
    {
        return Enumerable.Range(0, skippedTurns)
            .Select(turn => Fill(texts.WasSkipped, ("side", GetName(turn % 2 == 0 ? player.GetOther() : player))));
    }

    /// <summary>Names a kind of card that digs nothing by itself, such as for a list of cards.</summary>
    public string GetKindName(CardKind kind)
    {
        return GetCardName(new Card(kind), digs: 0).Replace(" 0", string.Empty, StringComparison.Ordinal);
    }

    private string GetCardName(Card card, int digs)
    {
        CardNames names = texts.CardNames;
        return card.Kind switch
        {
            CardKind.Digging => Fill(names.Digging, ("tool", GetToolName(card.Tool)), ("number", card.Number)),
            CardKind.Heap => names.Heap,
            CardKind.HoneyCake => names.HoneyCake,
            CardKind.Bees => names.Bees,
            CardKind.Hammer => names.Hammer,
            CardKind.Spectacles => names.Spectacles,
            CardKind.Claw => Fill(names.Claw, ("number", digs)),
            _ => throw new ArgumentOutOfRangeException(nameof(card), card, "There is no name for this card."),
        };
    }

    public string GetToolName(Tool tool)
    {
        return tool switch
        {
            Tool.Shovel => texts.Shovel,
            Tool.Pick => texts.Pick,
            _ => texts.Hoe,
        };
    }
}

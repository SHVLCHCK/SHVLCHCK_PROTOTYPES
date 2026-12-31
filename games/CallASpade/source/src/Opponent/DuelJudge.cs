// 261227_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Opponent;

/// <summary>What is important to a computer player.</summary>
/// <param name="Honey">What one honey is worth.</param>
/// <param name="ReachPercent">
/// How much of a treasure counts that one card could reach, in percent. 0 does not think about it at all.
/// </param>
/// <param name="Won">What it is worth to win.</param>
internal sealed record JudgeWeights(int Honey, int ReachPercent, int Won)
{
    /// <summary>How much digging a hole deeper counts, in percent of its treasure.</summary>
    public int DigPercent { get; init; }

    /// <summary>What a special card or a heap in the own hand is worth, in percent of one honey.</summary>
    public int KeepPercent { get; init; }

    /// <summary>How much more deep treasures count, in percent.</summary>
    public int DeepPercent { get; init; }
}

/// <summary>Says how good a situation is. It looks at the table, the honey and its own hand, and never at another hand or the deck.</summary>
internal sealed class DuelJudge
{
    /// <summary>From this depth on a treasure is a deep one.</summary>
    private const int DeepDepth = 11;

    private readonly JudgeWeights weights;

    /// <summary>The deepest that one card can dig.</summary>
    private readonly int deepestCard;

    public DuelJudge(DuelSetup setup, JudgeWeights weights)
    {
        this.weights = weights;
        deepestCard = setup.Cards.Max(card => card.NeedsDepth ? setup.Numbers.ClawMost : card.Number);
    }

    public Judgment Judge(Duel duel, Side side)
    {
        int honey = weights.Honey * (duel.GetHoney(side) - duel.GetHoney(side.GetOther()));

        if (duel.Winner is Side winner)
        {
            return new Judgment(honey, Reach: 0, winner == side ? weights.Won : -weights.Won, JudgeDeepOwned(duel, side));
        }

        int reach = duel.Turn == side ? JudgeReach(duel) : -JudgeReach(duel);
        return new Judgment(honey, reach, End: 0, JudgeDeepOwned(duel, side) + JudgeDug(duel) + JudgeKept(duel, side));
    }

    /// <summary>Counts what whoever plays next could take with one card.</summary>
    private int JudgeReach(Duel duel)
    {
        int honeyInReach = 0;

        for (int number = 0; number < Duel.HoleCount; number++)
        {
            Hole hole = duel.GetHole(number);

            if (duel.IsOpen(number) && hole.Left <= deepestCard)
            {
                honeyInReach += hole.Worth * (100 + (hole.Depth >= DeepDepth ? weights.DeepPercent : 0));
            }
        }

        return honeyInReach * weights.Honey / 100 * weights.ReachPercent / 100;
    }

    /// <summary>A greedy guest counts the deep treasures that somebody has got once more.</summary>
    private int JudgeDeepOwned(Duel duel, Side side)
    {
        if (weights.DeepPercent == 0)
        {
            return 0;
        }

        int deep = 0;

        for (int treasure = 0; treasure < duel.Setup.Treasures.Count; treasure++)
        {
            if (duel.GetOwner(treasure) is Side owner && duel.Setup.Treasures[treasure].Depth >= DeepDepth)
            {
                deep += owner == side ? duel.Setup.Treasures[treasure].Worth : -duel.Setup.Treasures[treasure].Worth;
            }
        }

        return deep * weights.Honey * weights.DeepPercent / 100;
    }

    /// <summary>A guest who likes to prepare holes counts how far each one is dug.</summary>
    private int JudgeDug(Duel duel)
    {
        if (weights.DigPercent == 0)
        {
            return 0;
        }

        int dug = 0;

        for (int number = 0; number < Duel.HoleCount; number++)
        {
            Hole hole = duel.GetHole(number);

            if (hole.HasTreasure)
            {
                dug += hole.Worth * weights.Honey * Math.Min(hole.Dug, hole.Depth) / hole.Depth;
            }
        }

        return dug * weights.DigPercent / 100;
    }

    /// <summary>A patient guest likes to keep its special cards and heaps.</summary>
    private int JudgeKept(Duel duel, Side side)
    {
        if (weights.KeepPercent == 0)
        {
            return 0;
        }

        int kept = 0;

        foreach (byte card in duel.GetHand(side))
        {
            if (duel.Setup.Cards[card].Kind != CardKind.Digging)
            {
                kept++;
            }
        }

        return kept * weights.Honey * weights.KeepPercent / 100;
    }
}

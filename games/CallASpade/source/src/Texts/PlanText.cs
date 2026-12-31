// 261227_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Texts;

/// <summary>Puts the plans of the computer into words, for whoever develops the game.</summary>
internal sealed class PlanText(PlansLook look, DuelTexts texts, DuelSetup setup)
{
    /// <summary>Describes plans with their reasons, the best one first.</summary>
    public string Describe(IReadOnlyList<PlanReason> plans)
    {
        return plans.Count == 0 ? look.None : string.Join('\n', plans.Select(Describe));
    }

    /// <summary>Names the cards of a turn and their holes.</summary>
    public string DescribeCommands(IReadOnlyList<DuelCommand> commands)
    {
        return string.Join(look.And, commands.Select(command => texts.DescribeCommand(setup, command)));
    }

    /// <summary>Finds the answer that comes in the most guesses.</summary>
    /// <returns>Its cards, and in how many guesses it is the best one, or null when the plan has no answers.</returns>
    public (string Commands, int Count)? FindUsualAnswer(PlanReason plan)
    {
        return plan.Answers.Count == 0
            ? null
            : plan.Answers
                .GroupBy(DescribeCommands)
                .Select(group => ((string Commands, int Count)?)(group.Key, group.Count()))
                .MaxBy(answer => answer!.Value.Count);
    }

    private string Describe(PlanReason plan)
    {
        string text = DuelTexts.Fill(
            plan.IsChosen ? look.Chosen : look.NotChosen,
            ("cards", DescribeCommands(plan.Commands)),
            ("score", plan.Score),
            ("honey", plan.Reasons.Honey),
            ("reach", plan.Reasons.Reach),
            ("end", plan.Reasons.End),
            ("character", plan.Reasons.Character));

        return FindUsualAnswer(plan) is (string commands, int count)
            ? $"{text}\n{DuelTexts.Fill(look.Answer, ("cards", commands), ("count", count), ("guesses", plan.Answers.Count))}"
            : text;
    }
}

// 261227_code
// 261227_documentation
using System.Globalization;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>
/// Says in words what the computer planned and why, for whoever makes the game. It tells also what is hidden, so no player may see it.
/// </summary>
internal static class PlanText
{
    /// <summary>Describes the best plans, each with its reasons.</summary>
    public static string Describe(ComputerPlayer computer, Battle battle)
    {
        string head = $"{computer.Situations} situations, planned {computer.PlanCount} times";
        return string.Join("\n", computer.Explanation.Index().Select(entry => DescribePlan(battle, entry.Index + 1, entry.Item)).Prepend(head));
    }

    /// <summary>Describes the commands of a plan in one line.</summary>
    public static string DescribeCommands(Battle battle, IReadOnlyList<BattleCommand> commands)
    {
        IEnumerable<string> parts = commands
            .Where(command => command.Kind is not (CommandKind.Finish or CommandKind.EndTurn))
            .Select(command => DescribeCommand(battle, command));
        string text = string.Join(", ", parts);
        return text.Length > 0 ? text : "nothing";
    }

    /// <summary>Lists what gets better or worse with a plan, the most important first.</summary>
    public static string DescribeReasons(Judgment reasons)
    {
        IEnumerable<string> parts = Enum.GetValues<Question>()
            .Where(question => reasons[question] != 0)
            .OrderByDescending(question => Math.Abs(reasons[question]))
            .Select(question => $"{question} {reasons[question].ToString("+0;-0", CultureInfo.InvariantCulture)}");
        string text = string.Join(", ", parts);
        return text.Length > 0 ? text : "nothing changes";
    }

    private static string DescribePlan(Battle battle, int number, PlanReason plan)
    {
        string answer = plan.Answer.Count > 0 ? $"\n   answer: {DescribeCommands(battle, plan.Answer)}" : "";
        return $"{number}{(plan.IsChosen ? "*" : ".")} {plan.Score}: {DescribeCommands(battle, plan.Commands)}\n"
            + $"   why: {DescribeReasons(plan.Reasons)}{answer}";
    }

    private static string DescribeCommand(Battle battle, BattleCommand command)
    {
        string who = GetName(battle, command.Piece);
        return command.Kind switch
        {
            CommandKind.Go => $"{who} to {command.Place}",
            CommandKind.Dig => $"{who} digs {command.Place} onto {command.Onto}",
            CommandKind.CarryOut => $"{who} does what it announced",
            CommandKind.AnnounceCharge => $"{who} announces a charge to {command.Place}",
            CommandKind.DigIn => $"{who} announces to burst up at {command.Place}",
            _ => $"{who} {command.Kind.ToString().ToLowerInvariant()}s {GetName(battle, command.Target)}",
        };
    }

    private static string GetName(Battle battle, int piece)
    {
        // Somebody who comes out of a hole next has no number that the side could know.
        return piece == Battle.Nobody ? "somebody new" : battle.Setup.Pieces[piece].Name;
    }
}

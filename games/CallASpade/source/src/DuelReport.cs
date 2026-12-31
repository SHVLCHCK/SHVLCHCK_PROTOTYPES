// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Opponent;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Games.CallASpade.Texts;

namespace Shvlchck.Games.CallASpade;

/// <summary>Describes a duel for someone who cannot see the picture. It also tells what is hidden from one of the sides.</summary>
internal static class DuelReport
{
    public static void Add(GameState state, DuelDesk desk, Guest cardGuest)
    {
        Duel duel = desk.Duel;
        state.Add("seed", duel.Seed);
        state.Add("guestCard", cardGuest.Card);
        state.Add("opponent", desk.Opponent.Name);
        state.Add("isEvening", desk.Match.IsEvening);
        state.Add("lesson", desk.Lessons?.Sentence);
        state.Add("turn", duel.Turn);
        state.Add("turnNumber", duel.TurnNumber);
        state.Add("mustPlayOnceMore", duel.MustPlayOnceMore);
        state.Add("winner", duel.Winner?.ToString().ToLowerInvariant());
        state.Add("nearHoney", duel.GetHoney(Side.Near));
        state.Add("farHoney", duel.GetHoney(Side.Far));
        state.Add("nearHand", DescribeHand(duel, Side.Near));
        state.Add("farHand", DescribeHand(duel, Side.Far));
        state.Add("deckCount", duel.DeckCount);
        state.Add("playedCount", duel.PlayedCount);
        state.Add("treasuresToCome", duel.HiddenTreasureCount);
        state.AddList("holes", Enumerable.Range(0, Duel.HoleCount), (group, hole) => AddHole(group, duel, hole));
        AddDrag(state.AddGroup("drag"), desk);
        AddComputer(state.AddGroup("computer"), desk);
        state.Add("hidesWaitingHand", desk.HidesWaitingHand);
        state.Add("news", desk.News);
    }

    private static void AddComputer(GameState group, DuelDesk desk)
    {
        ComputerPlayer computer = desk.Computer;
        PlanText texts = new(desk.PlansLook, desk.Texts, desk.Duel.Setup);
        group.Add("isPlaying", desk.IsComputerPlaying);
        group.Add("level", desk.Level);
        group.Add("seed", computer.Seed);
        group.Add("isThinking", desk.IsComputerThinking);
        group.Add("situations", computer.Situations);
        group.AddList("bestPlans", computer.Explanation, (item, plan) =>
        {
            (string Commands, int Count)? answer = texts.FindUsualAnswer(plan);
            item.Add("cards", texts.DescribeCommands(plan.Commands));
            item.Add("isChosen", plan.IsChosen);
            item.Add("score", plan.Score);
            item.Add("honey", plan.Reasons.Honey);
            item.Add("reach", plan.Reasons.Reach);
            item.Add("end", plan.Reasons.End);
            item.Add("character", plan.Reasons.Character);
            item.Add("usualAnswer", answer?.Commands);
            item.Add("guessesWithIt", answer?.Count ?? 0);
            item.Add("guesses", plan.Answers.Count);
        });
    }

    private static void AddHole(GameState group, Duel duel, int number)
    {
        Hole hole = duel.GetHole(number);
        group.Add("treasure", hole.HasTreasure ? duel.Setup.Treasures[hole.Treasure].Name : null);
        group.Add("dug", hole.Dug);
        group.Add("depth", hole.Depth);
        group.Add("worth", hole.Worth);
        group.Add("lastTool", hole.LastTool);
        group.Add("isOpen", duel.IsOpen(number));
    }

    private static void AddDrag(GameState group, DuelDesk desk)
    {
        group.Add("pointed", Describe(desk.Duel, desk.Drag.Pointed));
        group.Add("carried", Describe(desk.Duel, desk.CarriedCard));
        group.Add("kind", desk.Drag.Kind);
        group.Add("hole", desk.TargetHole?.ToString(System.Globalization.CultureInfo.InvariantCulture));
        group.Add("asksForDepth", desk.Question is not null);
        group.Add("lastEnd", desk.LastEnd);
    }

    private static string DescribeHand(Duel duel, Side side)
    {
        return string.Join(", ", duel.GetHand(side).ToArray().Select(card => Describe(duel, card)));
    }

    private static string? Describe(Duel duel, int? number)
    {
        if (number is not int index)
        {
            return null;
        }

        Card card = duel.Setup.Cards[index];
        return card.Kind == CardKind.Digging ? $"{card.Tool} {card.Number}" : card.Kind.ToString();
    }
}

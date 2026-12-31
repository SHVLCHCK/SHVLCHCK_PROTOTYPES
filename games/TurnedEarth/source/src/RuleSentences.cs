// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth;

/// <summary>Shows one short sentence the first time each rule is used in the first battle. They come one after the other.</summary>
/// <param name="shown">The rules that have been shown, which this adds to.</param>
internal sealed class RuleSentences(IEnumerable<string> shown)
{
    /// <summary>The rules that have a sentence.</summary>
    public static IReadOnlyList<string> Names { get; } = ["go", "strike", "push", "dig", "daze", "slow", "danger", "round"];

    private readonly HashSet<string> known = new(shown, StringComparer.Ordinal);
    private readonly Queue<string> waiting = new();
    private float secondsLeft;

    /// <summary>The rules that have been met, for saving.</summary>
    public IReadOnlyList<string> Met => [.. known.Order(StringComparer.Ordinal)];

    /// <summary>The name of the rule whose sentence shows now, or null.</summary>
    public string? Shown { get; private set; }

    /// <summary>Looks at what happened in one step, and lets the sentence on the screen go after its time.</summary>
    /// <param name="desk">The battle after the step.</param>
    /// <param name="secondsToShow">For how long a sentence shows.</param>
    /// <param name="seconds">The length of the step.</param>
    public void Step(BattleDesk desk, float secondsToShow, float seconds)
    {
        Commander commander = desk.Commander;

        foreach (DoneCommand done in commander.Done)
        {
            Meet(done);
        }

        if (commander.IsDangerShown)
        {
            Meet("danger");
        }

        if (commander.Battle.Round > 1)
        {
            Meet("round");
        }

        secondsLeft -= seconds;

        if (secondsLeft > 0f)
        {
            return;
        }

        Shown = waiting.Count > 0 ? waiting.Dequeue() : null;
        secondsLeft = Shown is null ? 0f : secondsToShow;
    }

    private void Meet(DoneCommand done)
    {
        if (!done.IsSeen)
        {
            return;
        }

        switch (done.Command.Kind)
        {
            case CommandKind.Go:
                Meet("go");
                break;

            case CommandKind.Strike:
                Meet("strike");
                break;

            case CommandKind.Dig:
                Meet("dig");
                break;
        }

        if (done.Blow is BlowResult blow)
        {
            if (blow.PushedTo is not null || blow.IsPushedAgainst)
            {
                Meet("push");
            }

            if (blow.StoppedBy != ChargeStop.Nothing)
            {
                Meet("daze");
            }

            if (blow.StepsTaken > 0)
            {
                Meet("slow");
            }
        }
    }

    private void Meet(string rule)
    {
        if (known.Add(rule))
        {
            waiting.Enqueue(rule);
        }
    }
}

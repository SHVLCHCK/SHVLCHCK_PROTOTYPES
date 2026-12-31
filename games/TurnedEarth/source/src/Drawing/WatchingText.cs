// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Says in words what the player saw of the turn of the computer, and nothing about what they did not see.</summary>
internal static class WatchingText
{
    /// <summary>Lists what happened in the last turn of the computer, one line for each.</summary>
    public static IReadOnlyList<string> ListHappened(IReadOnlyList<DoneCommand> happened, HudTexts texts)
    {
        List<string> lines = [];

        for (int index = 0; index < happened.Count; index++)
        {
            // Who strikes is in the next line, so the way there needs none of its own.
            bool goesToDoSomething = happened[index].Command.Kind == CommandKind.Go
                && index + 1 < happened.Count
                && happened[index + 1].Command.Piece == happened[index].Command.Piece
                && happened[index + 1].Actor is not null;

            if (!goesToDoSomething)
            {
                lines.Add(Describe(happened[index], texts));
            }
        }

        return lines.Count > 0 ? lines : [texts.Watching.NothingSeen];
    }

    /// <summary>Describes a command as the player saw it, and what the end of the turn brought.</summary>
    public static string Describe(DoneCommand done, HudTexts texts)
    {
        IEnumerable<string> sentences = IsOnlyEndOfTurn(done) ? [] : [DescribeCommand(done, texts)];
        return string.Join(' ', sentences.Concat(ListEndOfTurn(done.EndOfTurn, texts)));
    }

    /// <summary>Says whether there is nothing to tell about the command itself, but only about the end of the turn that came with it.</summary>
    private static bool IsOnlyEndOfTurn(DoneCommand done)
    {
        return done.EndOfTurn.IsAnything
            && (done.Command.Kind is CommandKind.EndTurn or CommandKind.Finish || (done.Actor is null && done.Target is null));
    }

    private static IEnumerable<string> ListEndOfTurn(DoneEndOfTurn end, HudTexts texts)
    {
        foreach ((SeenPiece who, int hearts) in end.InCloud)
        {
            yield return OfferText.Fill(texts.Badger.StandsInCloud, ("whom", who.Name), ("hearts", hearts), ("left", who.State.Hearts));

            if (hearts >= who.State.Hearts)
            {
                yield return OfferText.Fill(texts.Out, ("whom", who.Name));
            }
        }

        if (end.WhoClimbsOut is SeenPiece badger)
        {
            yield return OfferText.Fill(texts.Badger.ClimbsOut, ("who", badger.Name));
        }

        if (end.LeavesCloud)
        {
            yield return texts.Badger.LeavesCloud;
        }

        if (end.SacksTaken > 0)
        {
            yield return OfferText.Fill(texts.Watching.GrainTaken, ("sacks", end.SacksTaken), ("left", end.SacksLeft));
        }
    }

    private static string DescribeDeed(DoneCommand done, HudTexts texts)
    {
        BadgerDeed deed = done.Deed!.Value;
        BadgerTexts badger = texts.Badger;
        string name = GetName(done.Actor);
        List<string> sentences =
            [OfferText.Fill(deed.Announced.Deed == AnnouncedDeed.Charge ? badger.Charges : badger.BurstsUp, ("who", name))];

        foreach (DoneHit hit in done.Hits)
        {
            if (hit.Who is not SeenPiece who)
            {
                continue;
            }

            sentences.Add(OfferText.Fill(badger.Hits, ("whom", who.Name), ("hearts", hit.Hit.Hearts), ("left", who.State.Hearts)));

            if (hit.Hit.IsOut || hit.Hit.IsHeld)
            {
                sentences.Add(OfferText.Fill(hit.Hit.IsOut ? texts.Out : texts.PushedIntoDitch, ("whom", who.Name)));
            }
        }

        if (deed.IsStoppedBySomebody)
        {
            sentences.Add(OfferText.Fill(badger.IsStopped, ("who", name)));
        }

        if (deed.IsStuck)
        {
            sentences.Add(OfferText.Fill(badger.GetsStuck, ("who", name)));
        }

        return string.Join(' ', sentences);
    }

    private static string DescribeCommand(DoneCommand done, HudTexts texts)
    {
        return done.Command.Kind switch
        {
            CommandKind.CarryOut => DescribeDeed(done, texts),
            CommandKind.AnnounceCharge or CommandKind.DigIn =>
                OfferText.DescribeAnnouncement(GetName(done.Actor), done.Announced, texts.Badger),
            CommandKind.Go or CommandKind.TakeBack => OfferText.Fill(GetTextOfWay(done, texts.Watching), ("who", GetName(done.Actor))),
            CommandKind.Strike => DescribeStrike(done, texts),
            CommandKind.Dig when done.Actor is SeenPiece digger => OfferText.Fill(texts.Watching.Digs, ("who", digger.Name)),
            CommandKind.Dig => texts.Watching.GroundChanges,
            _ => DescribeHelp(done, texts.Watching),
        };
    }

    private static string GetTextOfWay(DoneCommand done, WatchingTexts texts)
    {
        bool beginsInTheDark = done.IsHidden(0);
        bool endsInTheDark = done.IsHidden(done.Way.Count - 1);
        return beginsInTheDark && endsInTheDark ? texts.PassesBy
            : beginsInTheDark ? texts.ComesIntoSight
            : endsInTheDark ? texts.GoesOutOfSight
            : texts.Goes;
    }

    private static string DescribeStrike(DoneCommand done, HudTexts texts)
    {
        BlowResult blow = done.Blow ?? default;

        if (done.Actor is null && blow.StoppedBy != ChargeStop.Nothing)
        {
            // The charge never got to whoever it was meant for.
            return texts.Watching.GroundChanges;
        }

        if (done.Target is not SeenPiece target)
        {
            return OfferText.Fill(texts.Watching.Goes, ("who", GetName(done.Actor)));
        }

        if (done.Actor is SeenPiece striker)
        {
            return OfferText.DescribeBlow(striker, target, blow, texts);
        }

        string text = OfferText.Fill(
            texts.Watching.StrikesFromTheDark, ("whom", target.Name), ("hearts", blow.Hearts), ("left", target.State.Hearts));
        return blow.IsOut ? $"{text} {OfferText.Fill(texts.Out, ("whom", target.Name))}" : text;
    }

    private static string DescribeHelp(DoneCommand done, WatchingTexts texts)
    {
        if (done.Actor is not SeenPiece helper)
        {
            return OfferText.Fill(texts.IsHelped, ("whom", GetName(done.Target)));
        }

        string text = done.Target is null ? texts.HelpsSomebody : texts.Helps;
        return OfferText.Fill(text, ("who", helper.Name), ("whom", GetName(done.Target)), ("special", helper.Kind.Special?.Name ?? string.Empty));
    }

    private static string GetName(SeenPiece? piece)
    {
        return piece?.Name ?? "?";
    }
}

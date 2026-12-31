// 261227_code
// 261227_documentation
using System.Globalization;
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Says in words what a press will do, exactly as the rules will do it.</summary>
internal static class OfferText
{
    public static string Describe(Commander commander, HudTexts texts)
    {
        Offer offer = commander.Offer;
        string text = offer.Kind switch
        {
            OfferKind.Choose => Fill(texts.Choose, ("who", GetName(commander, offer.Piece))),
            OfferKind.Watch when offer.Target == commander.Battle.Setup.Badger => Fill(texts.Badger.Watch, ("whom", GetName(commander, offer.Target))),
            OfferKind.Watch => Fill(
                offer.Target == commander.Watched ? texts.StopWatching : texts.Watch, ("whom", GetName(commander, offer.Target))),
            OfferKind.Go => DescribeWay(texts.Go, commander, texts),
            OfferKind.Strike => DescribeStrike(commander, texts),
            OfferKind.ChooseDig => texts.DigHere,
            OfferKind.Dig => DescribeDig(commander, texts),
            OfferKind.Feed => DescribeHelp(texts.Feed, commander),
            OfferKind.Whistle => DescribeHelp(texts.Whistle, commander),
            OfferKind.Announce => DescribeAnnouncement(GetName(commander, offer.Piece), offer.Announcement, texts.Badger),
            OfferKind.EndTurn => Fill(texts.ConfirmEndOfTurn, ("count", commander.CountIdle())),
            _ => DescribeNothing(commander, texts),
        };

        return commander.Proposal is Offer proposal && proposal.Kind != OfferKind.EndTurn ? $"{text} {texts.Confirm}" : text;
    }

    /// <summary>Replaces each name in braces by its value.</summary>
    public static string Fill(string text, params ReadOnlySpan<(string Name, object Value)> values)
    {
        foreach ((string name, object value) in values)
        {
            text = text.Replace($"{{{name}}}", Convert.ToString(value, CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        return text;
    }

    private static string DescribeNothing(Commander commander, HudTexts texts)
    {
        if (commander.Chosen == Battle.Nobody)
        {
            return texts.ChooseSomebody;
        }

        if (commander.IsUsingSpecial)
        {
            return DescribeSpecial(commander, texts);
        }

        bool canDoSomething = commander.Places.Count > 0 || commander.Targets.Count > 0;
        return Fill(canDoSomething ? texts.ChooseTile : texts.NothingLeft, ("who", GetName(commander, commander.Chosen)));
    }

    private static string DescribeSpecial(Commander commander, HudTexts texts)
    {
        Special special = commander.View.FindPiece(commander.Chosen)!.Value.Kind.Special!;
        string text = commander.SpecialTiles.Count == 0 ? texts.NothingForSpecial
            : special.Kind != SpecialKind.Dig ? texts.ChooseFriend
            : commander.TileToDigUp is null ? texts.ChooseDig
            : texts.ChooseOnto;
        return Fill(text, ("who", GetName(commander, commander.Chosen)), ("special", special.Name));
    }

    private static string DescribeWay(string text, Commander commander, HudTexts texts)
    {
        Offer offer = commander.Offer;
        SeenPiece piece = commander.View.FindPiece(offer.Piece)!.Value;
        string way = Fill(
            text,
            ("who", piece.Name),
            ("steps", offer.Steps),
            ("mostSteps", Math.Max(piece.Kind.Steps - piece.State.StepsTaken, 0)));
        List<string> sentences = [way];

        if (offer.IsUncovering)
        {
            sentences.Add(texts.Uncovers);
        }

        if (offer.IsInWayOfBadger)
        {
            sentences.Add(Fill(texts.Badger.GoesInItsWay, ("who", piece.Name)));
        }

        if (offer.IsInCloud)
        {
            int hearts = commander.Battle.GetKind(commander.Battle.Setup.Badger).Badger!.Cloud.Hearts;
            sentences.Add(Fill(texts.Badger.GoesIntoCloud, ("who", piece.Name), ("hearts", hearts)));
        }

        return string.Join(' ', sentences);
    }

    /// <summary>Describes what the badger announces.</summary>
    public static string DescribeAnnouncement(string badger, Announcement announcement, BadgerTexts texts)
    {
        return announcement.Deed == AnnouncedDeed.Charge
            ? Fill(texts.AnnouncesCharge, ("who", badger), ("steps", announcement.Steps))
            : Fill(texts.DigsIn, ("who", badger));
    }

    private static string DescribeStrike(Commander commander, HudTexts texts)
    {
        Offer offer = commander.Offer;
        SeenPiece striker = commander.View.FindPiece(offer.Piece)!.Value;
        SeenPiece target = commander.View.FindPiece(offer.Target)!.Value;
        string blow = DescribeBlow(striker, target, offer.Blow, texts);
        return offer.Steps > 0 ? $"{DescribeWay(texts.GoFirst, commander, texts)} {blow}" : blow;
    }

    /// <summary>Describes everything that a blow does.</summary>
    /// <param name="striker">Whoever strikes.</param>
    /// <param name="target">Whoever is struck, as they were before.</param>
    /// <param name="blow">What it does.</param>
    /// <param name="texts">The texts of <c>hud.json</c>.</param>
    public static string DescribeBlow(SeenPiece striker, SeenPiece target, BlowResult blow, HudTexts texts)
    {
        List<string> sentences = [];

        void Add(bool isTrue, string text, int more = 0)
        {
            if (isTrue)
            {
                sentences.Add(Fill(text, ("who", striker.Name), ("whom", target.Name), ("more", more), ("steps", blow.StepsTaken)));
            }
        }

        if (blow.IsShruggedOff)
        {
            return Fill(texts.Badger.ShrugsOff, ("who", striker.Name), ("whom", target.Name));
        }

        if (blow.StoppedBy != ChargeStop.Nothing)
        {
            Add(blow.StoppedBy == ChargeStop.Ditch, texts.StoppedByDitch);
            Add(blow.StoppedBy == ChargeStop.Heap, texts.StoppedByHeap);
            Add(blow.StoppedBy == ChargeStop.Wall, texts.StoppedByWall);
            return string.Join(' ', sentences);
        }

        Add(blow.StrikerGoesTo is not null, texts.Runs);
        sentences.Add(Fill(
            texts.Strike,
            ("who", striker.Name),
            ("whom", target.Name),
            ("strike", striker.Kind.Blow.Name),
            ("hearts", blow.Hearts),
            ("left", target.State.Hearts)));
        Add(blow.HeartsTogether > 0, texts.Together, blow.HeartsTogether);
        Add(blow.HeartsFromDaze > 0, texts.WasDazed, blow.HeartsFromDaze);
        Add(blow.HeartsFromPush > 0, texts.PushedAgainst, blow.HeartsFromPush);
        Add(blow.PushedTo is not null, blow.IsHeld ? texts.PushedIntoDitch : texts.Pushed);
        Add(blow.StepsTaken > 0, texts.Slowed);
        Add(blow.IsOut, texts.Out);
        return string.Join(' ', sentences);
    }

    private static string DescribeDig(Commander commander, HudTexts texts)
    {
        DigResult digging = commander.Offer.Digging;
        string text = Fill(
            texts.Dig,
            ("who", GetName(commander, commander.Offer.Piece)),
            ("dug", GetEarthName(digging.Dug, texts)),
            ("covered", GetEarthName(digging.Covered, texts)));
        return digging.ClosesHole ? $"{text} {texts.ClosesHole}" : text;
    }

    private static string GetEarthName(Earth earth, HudTexts texts)
    {
        return earth switch
        {
            Earth.Ditch => texts.Ditch,
            Earth.Heap => texts.Heap,
            _ => texts.Level,
        };
    }

    private static string DescribeHelp(string text, Commander commander)
    {
        Offer offer = commander.Offer;
        SeenPiece piece = commander.View.FindPiece(offer.Piece)!.Value;
        return Fill(
            text,
            ("who", piece.Name),
            ("whom", GetName(commander, offer.Target)),
            ("hearts", offer.HeartsBack),
            ("special", piece.Kind.Special!.Name));
    }

    private static string GetName(Commander commander, int piece)
    {
        return commander.View.FindPiece(piece)?.Name ?? "";
    }
}

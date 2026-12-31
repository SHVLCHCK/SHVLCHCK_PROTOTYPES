// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Says in words what is special about somebody or about a tile, as far as a side knows.</summary>
internal static class StateText
{
    /// <summary>Lists what is wrong with somebody, one line for each.</summary>
    public static IEnumerable<string> ListStates(PieceState state, HudStates texts)
    {
        if (state.IsDazed)
        {
            yield return texts.Dazed;
        }

        if (state.IsHeld)
        {
            yield return texts.Held;
        }

        if (state.IsStuck)
        {
            yield return texts.Stuck;
        }

        if (state.StepsTaken > 0)
        {
            yield return OfferText.Fill(texts.Slowed, ("steps", state.StepsTaken));
        }

        if (state.CameUnseen)
        {
            yield return texts.CameUnseen;
        }
    }

    /// <summary>Lists everything about the badger now, one line for each.</summary>
    /// <param name="state">The badger.</param>
    /// <param name="announced">What it has announced, or nothing.</param>
    /// <param name="texts">The texts of <c>hud.json</c>.</param>
    public static IEnumerable<string> ListAboutBadger(PieceState state, Announcement announced, HudTexts texts)
    {
        if (!state.IsStuck)
        {
            yield return texts.Badger.ThickSkin;
        }

        foreach (string line in ListStates(state, texts.States))
        {
            yield return line;
        }

        if (announced.Deed == AnnouncedDeed.Charge)
        {
            yield return OfferText.Fill(texts.Badger.WillCharge, ("steps", announced.Steps));
        }
        else if (announced.Deed == AnnouncedDeed.Burst)
        {
            yield return texts.Badger.WillBurstUp;
        }
    }

    /// <summary>Describes the special of somebody, and whether it can be used now.</summary>
    public static string DescribeSpecial(SeenPiece piece, int round, HudStates texts)
    {
        return piece.Kind.Special is not Special special ? texts.NoSpecial
            : special.Kind == SpecialKind.Feed ? OfferText.Fill(texts.SpecialWithUses, ("special", special.Name), ("uses", piece.State.UsesLeft))
            : piece.State.ReadyInRound > round
                ? OfferText.Fill(texts.SpecialLater, ("special", special.Name), ("round", piece.State.ReadyInRound))
            : special.Name;
    }

    /// <summary>Lists everything about a tile but its ground, one line for each.</summary>
    public static IEnumerable<string> ListAboutTile(Commander commander, GridPlace place, HudStates texts)
    {
        SideView view = commander.View;
        SeenTile tile = view.GetTile(place);

        if (tile.Ground is { IsGrain: true })
        {
            yield return texts.Grain;
        }

        if (tile.Earth == Earth.Ditch)
        {
            yield return texts.InDitch;
        }

        if (tile.Earth == Earth.Heap)
        {
            yield return OfferText.Fill(texts.OnHeap, ("steps", Math.Max(view.Numbers.HeapSteps, tile.Ground?.Steps ?? 0)));
        }

        if (tile.Hole != HoleKind.None)
        {
            yield return tile.Hole == HoleKind.Open ? texts.OpenHole : texts.ClosedHole;
        }

        if (view.FindArrivalAt(place) is SeenArrival arrival)
        {
            yield return OfferText.Fill(texts.ComesNext, ("name", arrival.Name));
        }

        if (view.Announced.Contains(place))
        {
            yield return view.Announced.Deed == AnnouncedDeed.Charge ? texts.BadgerCharges : texts.BadgerBurstsUp;
        }

        if (commander.Battle.IsInCloud(new GridArea(place, Size: 1)))
        {
            CloudNumbers cloud = commander.Battle.GetKind(commander.Battle.Setup.Badger).Badger!.Cloud;
            yield return OfferText.Fill(texts.InCloud, ("hearts", cloud.Hearts), ("round", view.Cloud.LastRound));
        }

        if (tile.Sight == TileSight.Remembered)
        {
            yield return texts.Remembered;
        }

        if (tile.Sight != TileSight.Hidden && commander.IsInDanger(place) && !view.Announced.Contains(place))
        {
            yield return texts.InDanger;
        }
    }
}

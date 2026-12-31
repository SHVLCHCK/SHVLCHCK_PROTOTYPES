// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Saving;

/// <summary>
/// Says whether a saved situation is possible in a battle. A damaged one could be read without a problem and then stop the game some
/// turns later, so everything that names a place or somebody is looked at before the battle goes on.
/// </summary>
/// <remarks>
/// What the badger did last is not looked at. It is only compared with what it could do next, so a wrong place in it does no harm.
/// </remarks>
internal static class SavedSituationCheck
{
    /// <summary>Says whether the battle can go on from there.</summary>
    /// <param name="setup">The battle as its file says now.</param>
    /// <param name="saved">What was saved. Its lists have the right lengths.</param>
    public static bool IsPossible(BattleSetup setup, SavedSituation saved)
    {
        return IsAnnouncementPossible(setup, saved.Announced)
            && IsCloudPossible(setup, saved.Cloud)
            && Enumerable.Range(0, saved.Pieces.Length).All(piece => IsPiecePossible(setup, piece, saved))
            && HasEverybodyTheirOwnTiles(setup, saved.Pieces);
    }

    /// <summary>Only the badger announces something, and only on tiles where it can stand.</summary>
    private static bool IsAnnouncementPossible(BattleSetup setup, Announcement announced)
    {
        if (announced.Deed == AnnouncedDeed.None)
        {
            return true;
        }

        return setup.Badger != Battle.Nobody
            && announced.From.Size == setup.Pieces[setup.Badger].Kind.Size
            && IsOpen(setup.Map, announced.From)
            && Enumerable.Range(0, announced.TileCount).All(index => !setup.Map.IsClosed(announced.GetTile(index)));
    }

    /// <summary>Only the badger leaves a cloud. A part of it can lie outside the map.</summary>
    private static bool IsCloudPossible(BattleSetup setup, StinkCloud cloud)
    {
        return setup.Badger != Battle.Nobody || cloud.LastRound == 0;
    }

    private static bool IsPiecePossible(BattleSetup setup, int piece, SavedSituation saved)
    {
        BattlePiece person = setup.Pieces[piece];
        PieceState state = saved.Pieces[piece];
        bool isBadger = piece == setup.Badger;

        // Without its announcement, a badger below the ground would never come up again.
        bool hasToBeUnderground = isBadger && saved.Announced.Deed == AnnouncedDeed.Burst;

        return IsOpen(setup.Map, new GridArea(state.Place, person.Kind.Size))
            && IsOpen(setup.Map, new GridArea(state.PlaceBefore, person.Kind.Size))
            && (!state.IsWaiting || (person.ComesLater && state.Place == person.Start))
            && state.IsUnderground == hasToBeUnderground
            && (!state.IsStuck || isBadger);
    }

    private static bool HasEverybodyTheirOwnTiles(BattleSetup setup, PieceState[] pieces)
    {
        HashSet<GridPlace> taken = [];

        for (int piece = 0; piece < pieces.Length; piece++)
        {
            GridArea area = new(pieces[piece].Place, setup.Pieces[piece].Kind.Size);

            if (pieces[piece].IsHere && !Enumerable.Range(0, area.TileCount).All(index => taken.Add(area.GetTile(index))))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsOpen(BattleMap map, GridArea area)
    {
        return Enumerable.Range(0, area.TileCount).All(index => !map.IsClosed(area.GetTile(index)));
    }
}

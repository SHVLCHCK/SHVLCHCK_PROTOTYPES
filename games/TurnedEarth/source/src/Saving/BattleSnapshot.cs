// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Saving;

/// <summary>Turns a battle and what the computer has noted into the form of the saved file, and back.</summary>
internal static class BattleSnapshot
{
    private const int SeenBit = 1;
    private const int RememberedBit = 2;
    private const int ClosedBit = 4;
    private const int EarthShift = 3;

    /// <summary>Writes down a battle.</summary>
    /// <param name="battle">The battle.</param>
    /// <param name="notes">What the computer has noted.</param>
    /// <param name="seed">The seed of its random numbers from now on.</param>
    public static SavedRound Capture(Battle battle, SideNotes notes, int seed)
    {
        int columns = battle.Setup.Map.Columns;
        int tileCount = columns * battle.Setup.Map.Rows;
        GridPlace Tile(int tile) => new(tile % columns, tile / columns);

        return new SavedRound
        {
            Columns = columns,
            Rows = battle.Setup.Map.Rows,
            Number = battle.Round,
            Turn = battle.Turn,
            GrainLeft = battle.GrainLeft,
            Announced = Capture(battle.Announced),
            LastDeed = Capture(battle.LastDeed),
            Cloud = new SavedCloud
            {
                Column = battle.Cloud.Area.Place.Column,
                Row = battle.Cloud.Area.Place.Row,
                Size = battle.Cloud.Area.Size,
                LastRound = battle.Cloud.LastRound,
            },
            Pieces = [.. Enumerable.Range(0, battle.PieceCount).Select(piece => Capture(battle, piece))],
            Earth = [.. Enumerable.Range(0, tileCount).Select(tile => (int)battle.GetEarth(tile))],
            ClosedHoles = [.. Enumerable.Range(0, tileCount).Where(battle.IsHoleClosed)],
            VillagerMemory = [.. Enumerable.Range(0, tileCount).Select(tile => Pack(battle.GetMemory(Side.Villagers, Tile(tile))))],
            RaiderMemory = [.. Enumerable.Range(0, tileCount).Select(tile => Pack(battle.GetMemory(Side.Raiders, Tile(tile))))],
            NotedRounds = [.. notes.LastSeenInRounds],
            Sightings =
            [
                .. notes.LastPlacesByNumber.Select(last => new SavedSighting { Piece = last.Key, Column = last.Value.Column, Row = last.Value.Row }),
            ],
            Seed = seed,
        };
    }

    /// <summary>Makes a battle from what was saved.</summary>
    /// <param name="setup">The battle as its file says now.</param>
    /// <param name="saved">What was saved.</param>
    /// <returns>The battle, or null when the file was made for another map or other people, or is nonsense.</returns>
    public static Battle? Restore(BattleSetup setup, SavedRound saved)
    {
        if (!Fits(setup, saved))
        {
            return null;
        }

        SavedSituation situation = new(
            saved.Turn,
            saved.Number,
            saved.GrainLeft,
            Restore(saved.Announced),
            Restore(saved.LastDeed),
            new StinkCloud(new GridArea(new GridPlace(saved.Cloud.Column, saved.Cloud.Row), saved.Cloud.Size), saved.Cloud.LastRound),
            [.. saved.Pieces.Select(Restore)],
            [.. saved.Earth.Select(earth => (Earth)earth)],
            [.. Enumerable.Range(0, saved.Earth.Count).Select(saved.ClosedHoles.Contains)],
            [[.. saved.VillagerMemory.Select(Unpack)], [.. saved.RaiderMemory.Select(Unpack)]]);

        if (!SavedSituationCheck.IsPossible(setup, situation))
        {
            return null;
        }

        Battle battle = new(setup);
        battle.Restore(situation);
        return battle;
    }

    /// <summary>
    /// Gives back what the computer had noted. A sighting that is nonsense is left out, because the battle can go on without it.
    /// </summary>
    /// <param name="notes">What the computer has noted.</param>
    /// <param name="saved">What was saved. <see cref="Restore(BattleSetup, SavedRound)"/> has made a battle from it.</param>
    public static void RestoreNotes(SideNotes notes, SavedRound saved)
    {
        notes.Restore(
            saved.NotedRounds,
            saved.Sightings
                .Where(sighting => IsPossible(sighting, saved))
                .Select(sighting => KeyValuePair.Create(sighting.Piece, new GridPlace(sighting.Column, sighting.Row))));
    }

    private static bool Fits(BattleSetup setup, SavedRound saved)
    {
        int columns = setup.Map.Columns;
        int tileCount = columns * setup.Map.Rows;

        return saved.Columns == columns
            && saved.Rows == setup.Map.Rows
            && saved.Earth.Count == tileCount
            && saved.VillagerMemory.Count == tileCount
            && saved.RaiderMemory.Count == tileCount
            && saved.NotedRounds.Count == tileCount
            && saved.Earth.All(earth => Enum.IsDefined((Earth)earth))
            && saved.Pieces.Select(piece => piece.Kind).SequenceEqual(setup.Pieces.Select(piece => piece.Kind.Key));
    }

    private static bool IsPossible(SavedSighting sighting, SavedRound saved)
    {
        return sighting.Piece < saved.Pieces.Count
            && sighting.Column >= 0
            && sighting.Column < saved.Columns
            && sighting.Row >= 0
            && sighting.Row < saved.Rows;
    }

    private static SavedAnnouncement Capture(Announcement announcement)
    {
        return new SavedAnnouncement
        {
            Deed = announcement.Deed,
            Round = announcement.Round,
            Column = announcement.From.Place.Column,
            Row = announcement.From.Place.Row,
            Size = announcement.From.Size,
            Direction = (int)announcement.Direction,
            Steps = announcement.Steps,
        };
    }

    private static Announcement Restore(SavedAnnouncement saved)
    {
        return new Announcement(
            saved.Deed, saved.Round, new GridArea(new GridPlace(saved.Column, saved.Row), saved.Size), (GridDirection)saved.Direction,
            saved.Steps);
    }

    private static SavedPiece Capture(Battle battle, int piece)
    {
        PieceState state = battle.GetPiece(piece);
        return new SavedPiece
        {
            Kind = battle.GetKind(piece).Key,
            Column = state.Place.Column,
            Row = state.Place.Row,
            ColumnBefore = state.PlaceBefore.Column,
            RowBefore = state.PlaceBefore.Row,
            Hearts = state.Hearts,
            IsWaiting = state.IsWaiting,
            ComesInRound = state.ComesInRound,
            IsUnderground = state.IsUnderground,
            HasGone = state.HasGone,
            CanGoBack = state.CanGoBack,
            IsFinished = state.IsFinished,
            CameUnseen = state.CameUnseen,
            TurnsHeld = state.TurnsHeld,
            TurnsDazed = state.TurnsDazed,
            TurnsStuck = state.TurnsStuck,
            StepsTaken = state.StepsTaken,
            UsesLeft = state.UsesLeft,
            ReadyInRound = state.ReadyInRound,
        };
    }

    private static PieceState Restore(SavedPiece saved)
    {
        return new PieceState
        {
            Place = new GridPlace(saved.Column, saved.Row),
            PlaceBefore = new GridPlace(saved.ColumnBefore, saved.RowBefore),
            Hearts = saved.Hearts,
            IsWaiting = saved.IsWaiting,
            ComesInRound = saved.ComesInRound,
            IsUnderground = saved.IsUnderground,
            HasGone = saved.HasGone,
            CanGoBack = saved.CanGoBack,
            IsFinished = saved.IsFinished,
            CameUnseen = saved.CameUnseen,
            TurnsHeld = saved.TurnsHeld,
            TurnsDazed = saved.TurnsDazed,
            TurnsStuck = saved.TurnsStuck,
            StepsTaken = saved.StepsTaken,
            UsesLeft = saved.UsesLeft,
            ReadyInRound = saved.ReadyInRound,
        };
    }

    private static int Pack(TileMemory memory)
    {
        return (memory.IsSeen ? SeenBit : 0) | (memory.WasSeen ? RememberedBit : 0) | (memory.IsHoleClosed ? ClosedBit : 0)
            | ((int)memory.Earth << EarthShift);
    }

    private static TileMemory Unpack(int packed)
    {
        Earth earth = (Earth)(packed >> EarthShift);
        return new TileMemory(
            (packed & SeenBit) != 0, (packed & RememberedBit) != 0, Enum.IsDefined(earth) ? earth : Earth.Level, (packed & ClosedBit) != 0);
    }
}

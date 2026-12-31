// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>What the badger can announce.</summary>
[JsonConverter(typeof(DataEnumConverter<AnnouncedDeed>))]
internal enum AnnouncedDeed : byte
{
    /// <summary>It has announced nothing.</summary>
    None,

    /// <summary>It runs straight ahead.</summary>
    Charge,

    /// <summary>It is below the ground and bursts up in another place.</summary>
    Burst,
}

/// <summary>
/// What the badger will do in its next turn. Both sides know it, and nothing changes it any more. Its tiles are all that it can come to.
/// </summary>
/// <param name="Deed">What it will do.</param>
/// <param name="Round">The round in which it does it.</param>
/// <param name="From">Where a charge begins, or where the badger bursts up.</param>
/// <param name="Direction">Where a charge goes. For everything else it says nothing.</param>
/// <param name="Steps">How many tiles far a charge goes. For everything else it is 0.</param>
internal readonly record struct Announcement(AnnouncedDeed Deed, int Round, GridArea From, GridDirection Direction, int Steps)
{
    public static Announcement Nothing => default;

    /// <summary>How many tiles it has. The tiles on which a charge begins do not count, because the badger stands there already.</summary>
    public int TileCount => Deed switch
    {
        AnnouncedDeed.Charge => From.Size * Steps,
        AnnouncedDeed.Burst => From.TileCount,
        _ => 0,
    };

    /// <summary>Where the badger stands afterwards if nothing stops it.</summary>
    public GridArea EndsAt => From.Move(Direction, Steps);

    /// <summary>Gives one of its tiles. Those of a charge come in the order in which the badger gets to them.</summary>
    /// <param name="index">From 0 to one less than <see cref="TileCount"/>.</param>
    public GridPlace GetTile(int index)
    {
        return Deed == AnnouncedDeed.Charge
            ? From.Move(Direction, index / From.Size).GetBeside(Direction, index % From.Size)
            : From.GetTile(index);
    }

    public bool Contains(GridPlace tile)
    {
        return Touches(new GridArea(tile, Size: 1));
    }

    /// <summary>Says whether one of its tiles is in an area.</summary>
    public bool Touches(GridArea area)
    {
        if (TileCount == 0)
        {
            return false;
        }

        // The tiles make a rectangle. Its corners are the first and the last of them, in one order or the other.
        GridPlace first = GetTile(0);
        GridPlace last = GetTile(TileCount - 1);
        return area.Place.Column <= Math.Max(first.Column, last.Column)
            && area.Place.Column + area.Size > Math.Min(first.Column, last.Column)
            && area.Place.Row <= Math.Max(first.Row, last.Row)
            && area.Place.Row + area.Size > Math.Min(first.Row, last.Row);
    }

    /// <summary>Says whether both are the same deed in the same place, whatever the round and however far.</summary>
    public bool IsSameDeedAs(Announcement other)
    {
        return Deed == other.Deed && From == other.From && Direction == other.Direction;
    }
}

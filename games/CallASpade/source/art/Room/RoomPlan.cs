// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Art.Room;

/// <summary>
/// Where the things in grandmother's room are, in pixels of the art. X goes right from the middle of the table, and Y goes up from its far
/// edge. <c>room.json</c> has the places of the things that move.
/// </summary>
internal static class RoomPlan
{
    /// <summary>The room is much larger than a usual window shows, so that very wide and very high windows see a room too.</summary>
    public const int Width = 1280;
    public const int Height = 440;

    /// <summary>The far edge of the table is this far above the lower edge of the picture.</summary>
    public const int BelowTable = 12;

    public const int HearthX = -204;
    public const int FireWidth = 64;
    public const int FireHeight = 52;

    public const int WindowLeft = 104;
    public const int WindowBottom = 34;
    public const int WindowWidth = 76;
    public const int WindowHeight = 100;

    public const int ShelfLeft = 192;
    public const int ShelfRight = 312;
    public const int ShelfTop = 10;
}

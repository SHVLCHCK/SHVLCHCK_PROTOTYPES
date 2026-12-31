// 261228_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Art.Guests;
using Shvlchck.Games.CallASpade.Art.Room;
using Shvlchck.Graphics;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art;

/// <summary>Everything that this program draws, with the names of its files in the game's data folder.</summary>
internal static class AllArt
{
    /// <summary>The pictures that do not move.</summary>
    public static IReadOnlyList<(string Name, Func<Image> Draw)> Pictures { get; } =
    [
        ("art/cards.png", CardArt.Draw),
        ("art/signs.png", SignArt.Draw),
        ("art/table.png", TableArt.Draw),
        ("art/room.png", DrawRoom),
        ("art/icon.png", IconArt.Draw),
    ];

    /// <summary>The five guests of the evening, in its order.</summary>
    public static IReadOnlyList<GuestFigure> Guests { get; } = [new Baker(), new Beekeeper(), new Smith(), new Grandmother(), new Badger()];

    /// <summary>Draws the pictures with movements.</summary>
    public static IEnumerable<SheetWriter> CreateSheets()
    {
        return [.. Guests.Select(GuestSheet.Create), .. RoomThings.CreateSheets()];
    }

    public static string GetPictureName(SheetWriter sheet)
    {
        return $"art/{sheet.Name}.png";
    }

    public static string GetTextName(SheetWriter sheet)
    {
        return $"animations/{sheet.Name}.json";
    }

    private static Image DrawRoom()
    {
        PixelPicture room = RoomArt.Draw();
        Image image = new(room.Width, room.Height);
        room.CopyTo(image, 0, 0);
        return image;
    }
}

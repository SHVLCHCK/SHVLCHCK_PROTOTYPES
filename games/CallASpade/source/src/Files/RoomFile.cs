// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>room.json</c>: the room behind the table, its fire and light, and the place of the guest.</summary>
/// <remarks>All places are in pixels of the art: X goes right from the middle of the table, and Y goes up from its far edge.</remarks>
internal sealed record RoomFile
{
    public const string FileName = "room.json";

    public static DataFormat<RoomFile> Format { get; } = new(
        "room",
        version: 1,
        "The room behind the table, its fire and light, and the place of the guest. Places are in pixels of the art: X goes right from the middle of the table, and Y goes up from its far edge.",
        CallASpadeJson.Default.RoomFile);

    [DataValue("The picture of the room.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("The pixel of the picture at the middle of the far edge of the table, from the left.", Minimum = 0, Maximum = 16384)]
    public required float OriginX { get; init; }

    [DataValue("The pixel of the picture at the far edge of the table, from the top.", Minimum = 0, Maximum = 16384)]
    public required float OriginY { get; init; }

    [DataValue("How many pixels of the art fit between the bottom and the top of a usual window. In a window with 720 rows, 360 draws each as 2 by 2.", Minimum = 50, Maximum = 2160)]
    public required float PixelsInView { get; init; }

    [DataValue("The fire in the hearth. For players who chose calm movements, it stands still.")]
    public required RoomThing Fire { get; init; }

    [DataValue("The flame of the candle. It stands still like the fire.")]
    public required RoomThing Candle { get; init; }

    [DataValue("The snow behind the window.")]
    public required RoomThing Snow { get; init; }

    [DataValue("The honey jars on the shelf. The player loses one for each game of the evening that is lost against a guest who takes jars.")]
    public required JarRow Jars { get; init; }

    [DataValue("How the light changes with the fire.")]
    public required FireLight Light { get; init; }

    [DataValue("The colors of the evening.")]
    public required EveningColors Evening { get; init; }

    [DataValue("How the guest behind the table moves.")]
    public required GuestManner Guest { get; init; }
}

/// <summary>Something in the room that moves.</summary>
internal sealed record RoomThing
{
    [DataValue("Its pictures.", FileExtension = ".json")]
    public required string Animations { get; init; }

    [DataValue("Its place, from left to right.", Minimum = -2000, Maximum = 2000)]
    public required float X { get; init; }

    [DataValue("Its place, from the edge of the table up.", Minimum = -2000, Maximum = 2000)]
    public required float Y { get; init; }

    [DataValue("How strong the halo around it is, from 0 to 1.", Minimum = 0, Maximum = 1)]
    public required float Halo { get; init; }
}

/// <summary>The honey jars on the shelf.</summary>
internal sealed record JarRow
{
    [DataValue("The picture of one jar.", FileExtension = ".json")]
    public required string Animations { get; init; }

    [DataValue("The first jar, from left to right.", Minimum = -2000, Maximum = 2000)]
    public required float X { get; init; }

    [DataValue("The shelf, from the edge of the table up.", Minimum = -2000, Maximum = 2000)]
    public required float Y { get; init; }

    [DataValue("How far it is from one jar to the next.", Minimum = 1, Maximum = 500)]
    public required float Spacing { get; init; }

    [DataValue("How many jars there are at the beginning of an evening.", Minimum = 0, Maximum = 20)]
    public required int Count { get; init; }

    [DataValue("How strong the halo around a jar is, from 0 to 1.", Minimum = 0, Maximum = 1)]
    public required float Halo { get; init; }
}

/// <summary>How the light changes with the fire. For players who chose calm movements, it does not change at all.</summary>
internal sealed record FireLight
{
    [DataValue("How much of the light of the fire can go away, from 0 for a steady fire to 1.", Minimum = 0, Maximum = 1)]
    public required float Amount { get; init; }

    [DataValue("How often the fire heads for another brightness in one second.", Minimum = 0.1, Maximum = 5)]
    public required float ChangesPerSecond { get; init; }

    [DataValue("How much of the change is seen in the room, from 0 to 1.", Minimum = 0, Maximum = 1)]
    public required float RoomShare { get; init; }

    [DataValue("How much of the change is seen on the table and the cards, from 0 to 1. A little is enough.", Minimum = 0, Maximum = 1)]
    public required float TableShare { get; init; }
}

/// <summary>The colors of the evening, over the room and the table.</summary>
internal sealed record EveningColors
{
    [DataValue("What all colors are multiplied by.")]
    public required Color Tint { get; init; }

    [DataValue("How colorful everything is. 1 changes nothing.", Minimum = 0, Maximum = 2)]
    public required float Colorfulness { get; init; }

    [DataValue("How far bright and dark are from each other. 1 changes nothing.", Minimum = 0, Maximum = 2)]
    public required float Contrast { get; init; }

    [DataValue("How much darker the corners of the picture are, from 0 to 1.", Minimum = 0, Maximum = 1)]
    public required float DarkCorners { get; init; }

    [DataValue("How strong all halos are.", Minimum = 0, Maximum = 5)]
    public required float HaloStrength { get; init; }

    [DataValue("How far a halo reaches, in units of the table.", Minimum = 0.1, Maximum = 20)]
    public required float HaloReach { get; init; }
}

/// <summary>How a guest moves.</summary>
internal sealed record GuestManner
{
    [DataValue("How far the guest is moved up, so that the face is above the cards. The hands stay at the cards.", Minimum = 0, Maximum = 200)]
    public required float Y { get; init; }

    [DataValue("How long a guest is pleased or shocked after a card has hit the ground, in seconds.", Minimum = 0, Maximum = 20)]
    public required float ReactionSeconds { get; init; }
}

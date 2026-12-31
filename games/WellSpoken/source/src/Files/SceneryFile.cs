// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>
/// The contents of <c>scenery.json</c>: the painted pictures of the places, their things and the jars. The art program of this game writes it
/// together with the pictures.
/// </summary>
/// <remarks>All places are in pixels. X goes right from the middle of a picture, and Y goes up from its lower edge.</remarks>
internal sealed record SceneryFile
{
    public const string FileName = "scenery.json";

    public static DataFormat<SceneryFile> Format { get; } = new(
        "scenery",
        version: 1,
        "The painted pictures of the places, their things and the jars. The art program of the game writes this file together with them.",
        WellSpokenJson.Default.SceneryFile);

    [DataValue("The picture with all things.", FileExtension = ".png")]
    public required string ThingsPicture { get; init; }

    [DataValue("The picture with all jars.", FileExtension = ".png")]
    public required string JarsPicture { get; init; }

    [DataValue("The painted places by their names.")]
    public required IReadOnlyDictionary<string, PaintedPlace> Pictures { get; init; }

    [DataValue("The things that a place can have, by their names.")]
    public required IReadOnlyDictionary<string, PaintedThing> Things { get; init; }

    [DataValue("The jars, by their names in cast.json.")]
    public required IReadOnlyDictionary<string, PaintedJar> Jars { get; init; }
}

/// <summary>A place made of pictures that move against each other when the view moves.</summary>
internal sealed record PaintedPlace
{
    [DataValue("The pictures, from the back to the front.")]
    public required IReadOnlyList<PaintedLayer> Layers { get; init; }
}

/// <summary>One picture of a place.</summary>
internal sealed record PaintedLayer
{
    [DataValue("The picture. Its sides fit together, and its left edge is at the middle of the stage.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("How fast it moves when the view moves: near 0 when it is far away, and 1 when it is as near as the jars.", Minimum = 0.01, Maximum = 1)]
    public required float Speed { get; init; }

    [DataValue("Whether it is in front of the people.")]
    public required bool IsInFront { get; init; }
}

/// <summary>A thing at a fixed place, such as the moon.</summary>
internal sealed record PaintedThing
{
    [DataValue("The painted place where it belongs.")]
    public required string Picture { get; init; }

    [DataValue("The number of the layer on which it is, from 0 for the one in the back.", Minimum = 0, Maximum = 20)]
    public required int Layer { get; init; }

    [DataValue("Where its middle is, from the middle of the layer.", Minimum = -4096, Maximum = 4096)]
    public required int X { get; init; }

    [DataValue("Where its lower edge is, from that of the layer.", Minimum = -4096, Maximum = 4096)]
    public required int Y { get; init; }

    [DataValue("Its width.", Minimum = 1, Maximum = 4096)]
    public required int Width { get; init; }

    [DataValue("Its height.", Minimum = 1, Maximum = 4096)]
    public required int Height { get; init; }

    [DataValue("How long each of its pictures shows, in seconds, when it has more than one.", Minimum = 0.02, Maximum = 60)]
    public required float SecondsPerFrame { get; init; }

    [DataValue("Its pictures, which follow each other all the time.")]
    public required IReadOnlyList<PixelPlace> Frames { get; init; }

    /// <summary>Finds the picture that shows at a time.</summary>
    public PixelRegion GetRegion(double seconds)
    {
        return Frames[(int)(seconds / SecondsPerFrame % Frames.Count)].GetRegion(Width, Height);
    }
}

/// <summary>A jar in parts of the same size, which stands in the middle of their lower edge.</summary>
internal sealed record PaintedJar
{
    [DataValue("The width of each part.", Minimum = 1, Maximum = 4096)]
    public required int Width { get; init; }

    [DataValue("The height of each part.", Minimum = 1, Maximum = 4096)]
    public required int Height { get; init; }

    [DataValue("The height of its opening.", Minimum = 1, Maximum = 4096)]
    public required int OpeningY { get; init; }

    [DataValue("The open jar.")]
    public required PixelPlace Body { get; init; }

    [DataValue("The wax or the lid.")]
    public required PixelPlace Seal { get; init; }

    [DataValue("Where the light of the voice comes out.")]
    public required PixelPlace Glow { get; init; }

    [DataValue("The left half after it broke.")]
    public required PixelPlace LeftHalf { get; init; }

    [DataValue("The right half.")]
    public required PixelPlace RightHalf { get; init; }

    public PixelRegion GetRegion(PixelPlace part)
    {
        return part.GetRegion(Width, Height);
    }
}

/// <summary>The upper left corner of a part of a picture.</summary>
internal readonly record struct PixelPlace
{
    [DataValue("The column of pixels.", Minimum = 0, Maximum = 8191)]
    public required int X { get; init; }

    [DataValue("The row of pixels, from the top.", Minimum = 0, Maximum = 8191)]
    public required int Y { get; init; }

    public PixelRegion GetRegion(int width, int height)
    {
        return new PixelRegion(X, Y, width, height);
    }
}

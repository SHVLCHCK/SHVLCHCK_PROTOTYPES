// 261228_code
// 261228_documentation
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>One number that chooses a picture of a part, such as how far the head is turned.</summary>
/// <param name="Value">Its name in the game's figure files.</param>
/// <param name="From">The number of the first picture.</param>
/// <param name="To">The number of the last picture.</param>
/// <param name="Count">How many pictures there are from the first to the last.</param>
internal readonly record struct ArtAxis(string Value, float From, float To, int Count)
{
    public float GetNumber(int step)
    {
        return Count == 1 ? From : float.Lerp(From, To, (float)step / (Count - 1));
    }
}

/// <summary>Draws one picture of a part. It gets one number for each axis.</summary>
internal delegate void DrawPart(PortraitPainter painter, ReadOnlySpan<float> numbers);

/// <summary>A part of a person that has pictures of its own, because it moves or changes on its own.</summary>
/// <param name="Name">Its name.</param>
/// <param name="Follows">With what it moves, by the name in the game's figure files.</param>
/// <param name="Area">Where all its pictures are.</param>
/// <param name="Axes">The numbers that choose its picture. The last one changes fastest from picture to picture.</param>
/// <param name="Draw">Draws one picture.</param>
internal sealed record ArtPart(string Name, string Follows, ArtArea Area, ArtAxis[] Axes, DrawPart Draw)
{
    public int CountPictures()
    {
        return Axes.Aggregate(1, (count, axis) => count * axis.Count);
    }

    /// <summary>Gives the number of each axis for one picture.</summary>
    public float[] FindNumbers(int index)
    {
        float[] numbers = new float[Axes.Length];

        for (int axis = Axes.Length - 1; axis >= 0; axis--)
        {
            numbers[axis] = Axes[axis].GetNumber(index % Axes[axis].Count);
            index /= Axes[axis].Count;
        }

        return numbers;
    }

    public PixelPicture DrawPicture(int index)
    {
        PixelPicture picture = new(Area.Width, Area.Height);
        Draw(new PortraitPainter(picture, -Area.Left, Area.Top), FindNumbers(index));
        return picture;
    }
}

/// <summary>A piece of a person, in pixels. X goes right from their middle, and Y goes up from their lower edge.</summary>
/// <param name="Left">Its left edge.</param>
/// <param name="Top">Its upper edge.</param>
/// <param name="Width">Its width.</param>
/// <param name="Height">Its height.</param>
internal readonly record struct ArtArea(int Left, int Top, int Width, int Height);

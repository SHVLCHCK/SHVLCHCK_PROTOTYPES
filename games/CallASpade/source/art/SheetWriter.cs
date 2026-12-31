// 261228_code
// 261227_documentation
using System.Globalization;
using System.Text;
using Shvlchck.Graphics;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art;

/// <summary>
/// Collects pictures of the same size and movements that show them, for the engine's animation sheets: one image and one text file.
/// </summary>
/// <param name="name">The name of both files.</param>
/// <param name="width">The width of each picture.</param>
/// <param name="height">The height of each picture.</param>
/// <param name="originX">The point of a picture that the game puts somewhere.</param>
/// <param name="originY">The point of a picture that the game puts somewhere.</param>
internal sealed class SheetWriter(string name, int width, int height, int originX, int originY)
{
    /// <summary>The rows of the image are about this many pixels wide, so that it is neither very wide nor very high.</summary>
    private const int UsualRowWidth = 1840;

    private readonly int columns = Math.Max(1, UsualRowWidth / width);
    private readonly List<PixelPicture> pictures = [];
    private readonly List<string> animations = [];

    public string Name => name;

    /// <summary>Adds a picture and gives its number.</summary>
    public int Add(PixelPicture picture)
    {
        pictures.Add(picture);
        return pictures.Count - 1;
    }

    /// <summary>Adds a movement.</summary>
    /// <param name="animation">Its name.</param>
    /// <param name="cells">The numbers of its pictures.</param>
    /// <param name="framesPerSecond">How fast they follow each other.</param>
    /// <param name="next">The movement that comes after it, or null for one that repeats.</param>
    public void AddAnimation(string animation, IReadOnlyList<int> cells, int framesPerSecond, string? next = null)
    {
        string following = next is null ? string.Empty : $"\n      \"next\": {{ \"animation\": \"{next}\", \"frame\": 0 }},";
        animations.Add(
            $"    \"{animation}\": {{\n      \"framesPerSecond\": {framesPerSecond},\n      \"repeats\": {(next is null ? "true" : "false")},{following}\n"
                + $"      \"moments\": [],\n      \"cells\": [{string.Join(", ", cells)}]\n    }}");
    }

    /// <summary>Puts all pictures into one image, in rows.</summary>
    public Image CreateImage()
    {
        int usedColumns = Math.Min(columns, pictures.Count);
        Image image = new(usedColumns * width, (pictures.Count + usedColumns - 1) / usedColumns * height);

        for (int index = 0; index < pictures.Count; index++)
        {
            pictures[index].CopyTo(image, index % usedColumns * width, index / usedColumns * height);
        }

        return image;
    }

    /// <summary>Writes the file with the movements.</summary>
    public string CreateText()
    {
        StringBuilder text = new();
        text.Append("{\n");
        text.Append("  \"$schema\": \"../../../../../../schemas/animations.schema.json\",\n");
        text.Append("  \"formatVersion\": 1,\n");
        text.Append(CultureInfo.InvariantCulture, $"  \"picture\": \"art/{name}.png\",\n");
        text.Append("  \"pixelsPerUnit\": 1,\n");
        text.Append(CultureInfo.InvariantCulture, $"  \"frame\": {{ \"width\": {width}, \"height\": {height}, ");
        text.Append(CultureInfo.InvariantCulture, $"\"originX\": {originX}, \"originY\": {originY} }},\n");
        text.Append("  \"animations\": {\n");
        text.AppendJoin(",\n", animations);
        text.Append("\n  }\n}\n");
        return text.ToString();
    }
}

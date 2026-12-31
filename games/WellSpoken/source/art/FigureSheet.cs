// 261228_code
// 261228_documentation
using System.Globalization;
using System.Text;
using Shvlchck.Graphics;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>All pictures of a person in one image, and the text file that says where each one is and which numbers choose it.</summary>
internal sealed class FigureSheet
{
    private const int ImageWidth = 2048;

    private readonly Person person;
    private readonly DrawnPart[] parts;
    private readonly int[] tops;

    private FigureSheet(Person person, DrawnPart[] parts)
    {
        this.person = person;
        this.parts = parts;
        tops = new int[parts.Length];

        for (int index = 0; index < parts.Length; index++)
        {
            tops[index] = Height;
            Height += (parts[index].Pictures.Count + CountColumns(parts[index]) - 1) / CountColumns(parts[index]) * parts[index].Height;
        }
    }

    public string PictureName => $"art/{person.Name}.png";

    public string TextName => $"figures/{person.Name}.json";

    /// <summary>The height of the image in pixels.</summary>
    public int Height { get; }

    public static FigureSheet Create(Person person)
    {
        return new FigureSheet(person, [.. person.CreateParts().Select(DrawnPart.Create)]);
    }

    /// <summary>Puts the pictures of each part into rows, one part below the other.</summary>
    public Image CreateImage()
    {
        Image image = new(ImageWidth, Height);

        for (int index = 0; index < parts.Length; index++)
        {
            DrawnPart part = parts[index];
            int columns = CountColumns(part);

            for (int cell = 0; cell < part.Pictures.Count; cell++)
            {
                part.Pictures[cell].CopyTo(image, cell % columns * part.Width, tops[index] + (cell / columns * part.Height));
            }
        }

        return image;
    }

    /// <summary>Writes the figure file.</summary>
    public string CreateText()
    {
        StringBuilder text = new();
        text.Append("{\n");
        text.Append("  \"$schema\": \"../../../../../../schemas/figure.schema.json\",\n");
        text.Append("  \"formatVersion\": 1,\n");
        text.Append(CultureInfo.InvariantCulture, $"  \"picture\": \"{PictureName}\",\n");
        text.Append(CultureInfo.InvariantCulture, $"  \"hipsY\": {person.HipsY},\n");
        text.Append(CultureInfo.InvariantCulture, $"  \"shouldersY\": {person.ShouldersY},\n");
        text.Append(CultureInfo.InvariantCulture, $"  \"neckY\": {person.NeckY},\n");
        text.Append(CultureInfo.InvariantCulture, $"  \"eyesY\": {person.EyesY},\n");
        text.Append("  \"values\": [\n");
        text.AppendJoin(",\n", parts.SelectMany(part => part.Part.Axes).Distinct().Select(Describe));
        text.Append("\n  ],\n");
        text.Append("  \"parts\": [\n");
        text.AppendJoin(",\n", parts.Select(Describe));
        text.Append("\n  ]\n}\n");
        return text.ToString();
    }

    private static int CountColumns(DrawnPart part)
    {
        return ImageWidth / part.Width;
    }

    private static string Describe(ArtAxis axis)
    {
        return string.Create(
            CultureInfo.InvariantCulture,
            $"    {{ \"value\": \"{axis.Value}\", \"from\": {axis.From}, \"to\": {axis.To}, \"count\": {axis.Count} }}");
    }

    private string Describe(DrawnPart part, int index)
    {
        IEnumerable<string> values = part.Part.Axes.Select(axis => $"\"{axis.Value}\"");
        return $"    {{\n      \"name\": \"{part.Part.Name}\",\n      \"follows\": \"{part.Part.Follows}\",\n"
            + $"      \"cell\": {{ \"width\": {part.Width}, \"height\": {part.Height}, \"columns\": {CountColumns(part)}, \"firstRow\": {tops[index]} }},\n"
            + $"      \"top\": {part.Top},\n      \"lefts\": [{string.Join(", ", part.Lefts)}],\n"
            + $"      \"values\": [{string.Join(", ", values)}],\n"
            + $"      \"cells\": [{string.Join(", ", part.Cells)}]\n    }}";
    }
}

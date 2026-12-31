// 261231_code
// 261231_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CommonGround.Art;

/// <summary>
/// Draws the plain pictures of the cellar from squares of one color. They only show where a picture belongs, and a game replaces them with its own.
/// </summary>
internal static class PlaceholderArt
{
    /// <summary>Where the pictures belong in the data folder of the game.</summary>
    public const string Folder = "cellar";

    private const string FileName = "cellar/pictures.json";
    private const char Nothing = '.';

    /// <summary>Draws all pictures.</summary>
    /// <param name="gameFolder">The folder of the game.</param>
    /// <returns>The pictures by the names of their files.</returns>
    /// <exception cref="ShvlchckException">Thrown when the file with the squares has a mistake.</exception>
    public static IReadOnlyDictionary<string, Image> Draw(string gameFolder)
    {
        using GameData data = GameData.OpenFolder(Path.Combine(gameFolder, "art"));
        PlaceholdersFile file = data.Read(FileName, PlaceholdersFile.Format);
        return file.Pictures.ToDictionary(picture => picture.Key, picture => Draw(picture.Key, picture.Value, file.Colors));
    }

    private static Image Draw(string name, PlaceholderPicture picture, IReadOnlyDictionary<string, Color> colors)
    {
        int columns = picture.Rows[0].Length;

        if (picture.Rows.Any(row => row.Length != columns || row.Any(cell => cell != Nothing && !colors.ContainsKey(cell.ToString()))))
        {
            throw new ShvlchckException("COMMONGROUND2", $"{FileName}: Every row of '{name}' needs {columns} characters, each a dot or one of 'colors'.");
        }

        int size = picture.PixelsPerCell;
        Image image = new(columns * size, picture.Rows.Count * size);

        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                char cell = picture.Rows[y / size][x / size];
                image.SetPixel(x, y, cell == Nothing ? Color.Black with { Alpha = 0f } : colors[cell.ToString()]);
            }
        }

        return image;
    }
}

/// <summary>The contents of <c>art/cellar/pictures.json</c>.</summary>
internal sealed record PlaceholdersFile
{
    public static DataFormat<PlaceholdersFile> Format { get; } = new(
        "placeholders", version: 1, "Plain pictures made of squares.", PlaceholdersJson.Default.PlaceholdersFile);

    [DataValue("The colors, each with a single character as its name.")]
    public required IReadOnlyDictionary<string, Color> Colors { get; init; }

    [DataValue("The pictures, by the names of their files.")]
    public required IReadOnlyDictionary<string, PlaceholderPicture> Pictures { get; init; }
}

/// <summary>A picture made of squares.</summary>
internal sealed record PlaceholderPicture
{
    [DataValue("How many pixels each square is wide and high.", Minimum = 1, Maximum = 256)]
    public required int PixelsPerCell { get; init; }

    [DataValue("The rows from top to bottom. Each character is a square, and a dot is nothing.")]
    public required IReadOnlyList<string> Rows { get; init; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(PlaceholdersFile))]
internal sealed partial class PlaceholdersJson : JsonSerializerContext;

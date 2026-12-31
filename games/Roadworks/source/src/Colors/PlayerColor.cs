// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;

namespace Shvlchck.Games.Roadworks.Colors;

/// <summary>The color that the player chose for the car, which is still there after a restart.</summary>
internal sealed class PlayerColor
{
    private readonly SafePlayerFiles files;
    private string? id;

    /// <param name="files">Where the choice is kept.</param>
    /// <param name="colors">The colors, in the order of the menu.</param>
    public PlayerColor(SafePlayerFiles files, IReadOnlyList<CarColor> colors)
    {
        this.files = files;
        Colors = colors;
        id = files.Read(PlayerCarFile.FileName, PlayerCarFile.Format)?.Color;
    }

    /// <summary>The colors, in the order of the menu. They change when the data files are read again.</summary>
    public IReadOnlyList<CarColor> Colors { get; set; }

    /// <summary>The place of the chosen color in the list. It is the first one when there was no choice, or the color is gone.</summary>
    public int Index => Colors.Index().FirstOrDefault(color => color.Item.Id == id).Index;

    public CarColor Current => Colors[Index];

    /// <summary>Chooses a color and keeps it.</summary>
    /// <param name="index">Its place in the list.</param>
    public void Choose(int index)
    {
        if (Colors[index].Id != id)
        {
            id = Colors[index].Id;
            files.Write(PlayerCarFile.FileName, new PlayerCarFile { Color = id }, PlayerCarFile.Format);
        }
    }
}

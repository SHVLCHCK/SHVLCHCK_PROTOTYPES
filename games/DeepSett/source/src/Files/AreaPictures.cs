// 261226_code
// 261226_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>Everything that can be in an area, for finding a mark that means nothing.</summary>
/// <param name="Grounds">The grounds and walls of each place.</param>
/// <param name="Things">Houses, trees and so on.</param>
/// <param name="Villagers">The marks of the villagers.</param>
/// <param name="Items">The items that can be found there.</param>
internal sealed record AreaPictures(GroundsFile Grounds, ThingsFile Things, IReadOnlyCollection<string> Villagers, ItemsFile Items)
{
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static AreaPictures Read(GameData data, LookFile look)
    {
        return new AreaPictures(
            data.Read(GroundsFile.FileName, GroundsFile.Format),
            data.Read(ThingsFile.FileName, ThingsFile.Format),
            [.. look.Villagers.Animations.Keys],
            data.Read(ItemsFile.FileName, ItemsFile.Format));
    }
}

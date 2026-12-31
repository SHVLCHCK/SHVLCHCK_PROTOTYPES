// 261230_code
// 261230_documentation
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.PixelArt;
using Shvlchck.PixelArt.Files;
using Shvlchck.PixelArt.Scenery;

namespace Shvlchck.Games.CommonGround.Art;

/// <summary>
/// The pieces of a fence that goes up and down, around corners and to its ends, and a gate that is seen from the side. The other pictures of the
/// ground are the ones of Deep Sett, and these have the same style.
/// </summary>
/// <param name="things">All pieces in one picture.</param>
internal sealed class FenceArt(ThingSheet things)
{
    public const string PictureName = "ground/fences.png";

    public Image Picture => things.Picture;

    /// <summary>Draws the text files in the folder <c>art/world</c> of the game.</summary>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static FenceArt Draw(string gameFolder)
    {
        using GameData textFiles = GameData.OpenFolder(Path.Combine(gameFolder, "art", "world"));
        ColorsFile colors = textFiles.Read(ColorsFile.FileName, ColorsFile.Format);
        ThingsFile things = textFiles.Read(ThingsFile.FileName, ThingsFile.Format);
        return new FenceArt(ThingSheet.Draw(things, colors));
    }

    /// <summary>Writes where each piece is, as <c>ground.json</c> has it.</summary>
    public IEnumerable<(string Name, string Place)> DescribePieces()
    {
        return things.Art.Select(thing => (thing.Key, Describe(things.Places[thing.Key], thing.Value)));
    }

    private static string Describe(SheetPlace place, ThingArt art)
    {
        return $"{{ \"part\": {{ \"x\": {place.X}, \"y\": {place.Y}, \"width\": {art.Width}, \"height\": {art.Height} }}, \"below\": {art.Below} }}";
    }
}

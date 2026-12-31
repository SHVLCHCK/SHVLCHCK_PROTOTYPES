// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Drawing;

/// <summary>The pictures without movements, before they are copied to the graphics card.</summary>
/// <param name="Cards">All cards.</param>
/// <param name="Signs">The numbers and signs on the table.</param>
/// <param name="Table">The boards, the earth and the frame.</param>
/// <param name="Room">The room behind the table.</param>
internal sealed record GamePictures(Image Cards, Image Signs, Image Table, Image Room)
{
    /// <exception cref="ShvlchckException">Thrown when a picture is missing or damaged.</exception>
    public static GamePictures Load(GameData data, GameFiles files)
    {
        return new GamePictures(
            Image.Load(data, files.Look.Cards.Picture),
            Image.Load(data, files.Look.Signs.Picture),
            Image.Load(data, files.Look.Table.Picture),
            Image.Load(data, files.Room.Picture));
    }
}

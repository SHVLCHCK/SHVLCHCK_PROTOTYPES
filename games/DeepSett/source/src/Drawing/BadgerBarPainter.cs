// 261226_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Shows at the lower edge of the screen how many blows the badger still takes, with one part for each stage.</summary>
/// <param name="look">The sizes and colors.</param>
/// <param name="view">How much of an area should be visible, which decides how large a tile is.</param>
/// <param name="rectangles">What draws the parts.</param>
internal sealed class BadgerBarPainter(BadgerBarLook look, ViewLook view, PlainRectangles rectangles)
{
    public void Draw(Frame frame, Badger badger)
    {
        float tileSize = view.GetTileSize(frame.ScreenSize);
        Vector2 size = new(look.Width, look.Height);
        Vector2 upperLeft = new(
            ((frame.ScreenSize.Width / tileSize) - look.Width) / 2f, (frame.ScreenSize.Height / tileSize) - look.Up - look.Height);
        Vector2 gap = new(look.Gap);
        Fill(upperLeft - gap, size + (2f * gap), look.Background);
        float widthOfStage = (look.Width - (look.Gap * (badger.StageCount - 1))) / badger.StageCount;

        // The stages go from the right to the left, so that the bar gets shorter as people expect it.
        for (int stage = 0; stage < badger.StageCount; stage++)
        {
            float widthLeft = widthOfStage * FindShareLeft(badger, stage);
            Vector2 corner = upperLeft + new Vector2((badger.StageCount - 1 - stage) * (widthOfStage + look.Gap), 0f);
            Fill(corner, new Vector2(widthOfStage, look.Height), look.Lost);

            if (widthLeft > 0f)
            {
                Fill(corner, new Vector2(widthLeft, look.Height), look.Left);
            }
        }

        void Fill(Vector2 corner, Vector2 tiles, Color color)
        {
            rectangles.FillOnScreen(frame, corner * tileSize, tiles * tileSize, color, DrawLayer.Shade);
        }
    }

    /// <summary>Says how much of a stage is left, from 0 to 1.</summary>
    private static float FindShareLeft(Badger badger, int stage)
    {
        if (stage != badger.StageIndex)
        {
            return stage < badger.StageIndex ? 0f : 1f;
        }

        return (float)badger.HitsLeft / badger.HitsOfStage;
    }
}

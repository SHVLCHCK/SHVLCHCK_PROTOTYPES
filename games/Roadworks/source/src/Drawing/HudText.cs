// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Writes text with a shadow on the screen, so that it can be read on every background.</summary>
/// <param name="font">The font.</param>
/// <param name="shadowColor">The color of the shadow.</param>
internal sealed class HudText(Font font, Color shadowColor)
{
    /// <summary>How far the shadow is from its text, as a part of the height of a line.</summary>
    private const float ShadowShare = 0.07f;

    /// <param name="frame">The picture.</param>
    /// <param name="content">The text.</param>
    /// <param name="place">Where its top is in pixels, and its left end, its middle or its right end.</param>
    /// <param name="lineHeight">How high a line is in pixels.</param>
    /// <param name="alignment">Which part of the text is at the place.</param>
    /// <param name="color">Its color.</param>
    /// <param name="wrapWidth">How wide it may get before a new line begins, or null for one line.</param>
    public void Draw(
        Frame frame, string content, Vector2 place, float lineHeight, TextAlignment alignment, Color color, float? wrapWidth = null)
    {
        Text text = new(font, content)
        {
            LineHeight = lineHeight,
            Alignment = alignment,
            WrapWidth = wrapWidth,
            Position = new Vector3(place + new Vector2(lineHeight * ShadowShare), 0f),
            Color = shadowColor,
        };
        frame.DrawOnScreen(text);
        frame.DrawOnScreen(text with { Position = new Vector3(place, 0f), Color = color });
    }

    /// <summary>Counts the lines of a text that is wrapped.</summary>
    public int CountLines(string content, float lineHeight, float wrapWidth)
    {
        return new Text(font, content) { LineHeight = lineHeight, WrapWidth = wrapWidth }.SplitIntoLines().Count;
    }
}

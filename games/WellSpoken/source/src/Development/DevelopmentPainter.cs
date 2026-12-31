// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Drawing;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.WellSpoken.Development;

/// <summary>Writes a few lines into the upper left corner, for whoever develops the game. Players never see them.</summary>
internal sealed class DevelopmentPainter(StageFile stage, Font font, PlainShapes shapes)
{
    private const float LineHeight = 26f;
    private const float Margin = 12f;

    private static readonly Color Panel = Color.Black with { Alpha = 0.7f };

    public void Draw(Frame frame, IReadOnlyList<string> lines)
    {
        DesignFit fit = DesignFit.Create(stage.DesignWidth, stage.DesignHeight, frame.ScreenSize);
        shapes.DrawBox(frame, fit, new MenuBox(0f, 0f, stage.DesignWidth, (lines.Count * LineHeight) + (2f * Margin)), Panel);

        for (int index = 0; index < lines.Count; index++)
        {
            frame.DrawOnScreen(new Text(font, lines[index])
            {
                Position = new Vector3(fit.ToScreen(new Vector2(Margin, Margin + (index * LineHeight))), 0f),
                LineHeight = LineHeight * fit.Scale,
                Color = Color.White,
            });
        }
    }
}

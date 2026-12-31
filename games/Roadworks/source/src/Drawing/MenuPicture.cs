// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Racing;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Draws the menus, and what stands beside their lines: the best times, the colors and the list after a race.</summary>
internal sealed class MenuPicture : IDisposable
{
    /// <summary>The height of a colored field, as a part of the height of a line.</summary>
    private const float ColorFieldShare = 0.5f;

    private readonly MenusFile file;
    private readonly SpriteSheet white;
    private readonly MenuPainter painter;

    /// <summary>For the screens on which the cars stay in sight.</summary>
    private readonly MenuPainter lightPainter;

    /// <param name="graphics">The graphics card.</param>
    /// <param name="file">The texts, places and colors.</param>
    /// <param name="font">The font of the menus.</param>
    /// <param name="white">A white picture, for the colored fields.</param>
    public MenuPicture(GraphicsDevice graphics, MenusFile file, Font font, SpriteSheet white)
    {
        this.file = file;
        this.white = white;
        painter = new MenuPainter(file.Style, font, graphics);
        lightPainter = new MenuPainter(file.Style with { Shade = file.LightShade }, font, graphics);
    }

    public void Dispose()
    {
        painter.Dispose();
        lightPainter.Dispose();
    }

    /// <param name="frame">The picture.</param>
    /// <param name="flow">The menu.</param>
    /// <param name="race">The race whose results are shown, or null.</param>
    /// <param name="problem">What went wrong with the player's files.</param>
    public void Draw(Frame frame, GameFlow flow, Race? race, PlayerFileProblem problem)
    {
        if (flow.Menu is not Menu<MenuAction> menu)
        {
            return;
        }

        bool isLight = flow.Screen is GameScreen.Title or GameScreen.Colors or GameScreen.Results;
        MenuPainter current = isLight ? lightPainter : painter;
        current.Draw(frame, menu, flow.GetNote());

        switch (flow.Screen)
        {
            case GameScreen.RaceTracks or GameScreen.TimeTrialTracks:
                DrawBestTimes(frame, flow, menu);
                break;

            case GameScreen.Colors:
                DrawColors(frame, flow.Color.Colors, menu);
                break;

            case GameScreen.Results when race is not null:
                DrawResults(frame, race, menu.Screen.ItemsTop);
                break;
        }

        current.DrawProblem(frame, problem, file.PlayerFiles);
    }

    /// <summary>The menu itself has the best laps at the right end of its lines. The best races are to the left of them.</summary>
    private void DrawBestTimes(Frame frame, GameFlow flow, Menu<MenuAction> menu)
    {
        BestTimeColumns columns = file.BestTimes;
        MenuStyle style = file.Style;
        float lapRight = menu.GetRow(0).Right - style.RowMargin;
        float raceRight = lapRight - columns.Distance;
        float headingTop = menu.Screen.ItemsTop - columns.HeadingStyle.LineHeight;
        painter.Write(frame, columns.RaceHeading, columns.HeadingStyle, raceRight, headingTop, TextAlignment.Right);
        painter.Write(frame, columns.LapHeading, columns.HeadingStyle, lapRight, headingTop, TextAlignment.Right);

        for (int line = 0; flow.GetBestRaceText(line) is string time; line++)
        {
            TextStyle text = line == menu.SelectedIndex ? style.Item with { Color = style.SelectedColor } : style.Item;
            painter.Write(frame, time, text, raceRight, menu.GetRow(line).Center.Y - (text.LineHeight / 2f), TextAlignment.Right);
        }
    }

    private void DrawColors(Frame frame, IReadOnlyList<CarColor> colors, Menu<MenuAction> menu)
    {
        DesignFit fit = DesignFit.Create(file.Style.DesignWidth, file.Style.DesignHeight, frame.ScreenSize);
        Vector2 size = new(file.ColorFieldWidth, file.Style.RowHeight * ColorFieldShare);

        for (int line = 0; line < colors.Count; line++)
        {
            MenuBox row = menu.GetRow(line);
            Vector2 center = new(row.Right - file.Style.RowMargin - (size.X / 2f), row.Center.Y);
            frame.DrawOnScreen(new Sprite(white)
            {
                Position = new Vector3(fit.ToScreen(center), 0f),
                Size = size * fit.Scale,
                Tint = colors[line].Color,
            });
        }
    }

    private void DrawResults(Frame frame, Race race, float menuTop)
    {
        ResultTexts texts = file.ResultList;
        float rowHeight = ResultRow.GetHeight(texts, menuTop, race.Racers.Count);
        float middle = file.Style.DesignWidth / 2f;
        TextStyle text = texts.Text with { LineHeight = MathF.Min(texts.Text.LineHeight, rowHeight) };
        float top = texts.Top;

        foreach (ResultRow row in ResultRow.CreateAll(texts, race))
        {
            TextStyle rowText = row.IsPlayer ? text with { Color = texts.PlayerColor } : text;
            lightPainter.Write(frame, row.Name, rowText, middle - (texts.Width / 2f), top, TextAlignment.Left);
            lightPainter.Write(frame, row.Time, rowText, middle + (texts.Width / 2f), top, TextAlignment.Right);
            top += rowHeight;
        }
    }
}

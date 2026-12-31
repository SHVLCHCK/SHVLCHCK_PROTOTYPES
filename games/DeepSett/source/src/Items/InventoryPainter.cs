// 261226_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.DeepSett.Items;

/// <summary>Draws the inventory screen on top of the game.</summary>
/// <param name="file">The sizes, colors and words.</param>
/// <param name="quests">What the quest page says.</param>
/// <param name="font">The font.</param>
/// <param name="plainSquare">One white pixel, one unit large, which becomes the boxes.</param>
/// <param name="graphics">The graphics card.</param>
internal sealed class InventoryPainter(InventoryFile file, QuestsFile quests, Font font, SpriteSheet plainSquare, GraphicsDevice graphics)
    : IDisposable
{
    private readonly ScrollingListPainter list = new(file.List, font, graphics);

    public void Dispose()
    {
        list.Dispose();
    }

    /// <param name="frame">The picture to draw on.</param>
    /// <param name="screen">The screen.</param>
    /// <param name="hasFact">Says whether a fact is set, for the quest page.</param>
    public void Draw(Frame frame, InventoryScreen screen, Func<string, bool> hasFact)
    {
        DesignFit fit = DesignFit.Create(file.DesignWidth, file.DesignHeight, frame.ScreenSize);
        Fill(frame, new Vector2(frame.ScreenSize.Width, frame.ScreenSize.Height) / 2f, new Vector2(frame.ScreenSize.Width, frame.ScreenSize.Height), file.Shade);

        float left = (file.DesignWidth - file.Width) / 2f;
        float top = (file.DesignHeight - file.Height) / 2f;
        Fill(frame, fit.ToScreen(new Vector2(file.DesignWidth, file.DesignHeight) / 2f), new Vector2(file.Width, file.Height) * fit.Scale, file.Panel);
        DrawHeadings(frame, fit, screen.Page, left, top);

        float contentLeft = left + file.Margin;
        float contentTop = top + file.Margin + (2f * file.Heading.LineHeight);
        float contentWidth = file.Width - (2f * file.Margin);

        if (screen.Page == InventoryPage.Items)
        {
            DrawItems(frame, fit, screen, contentLeft, contentTop, contentWidth);
        }
        else
        {
            DrawQuests(frame, fit, hasFact, contentLeft, contentTop, contentWidth);
        }

        string help = screen.Page == InventoryPage.Items ? file.Texts.ItemsHelp : file.Texts.QuestsHelp;
        float helpTop = top + file.Height - file.Margin - file.Small.LineHeight;
        Write(frame, fit, help, file.Small, file.Small.Color, new Vector2(file.DesignWidth / 2f, helpTop), TextAlignment.Center);
    }

    private void DrawHeadings(Frame frame, in DesignFit fit, InventoryPage page, float left, float top)
    {
        float headingTop = top + file.Margin;
        Color itemsColor = page == InventoryPage.Items ? file.Heading.Color : file.OtherHeadingColor;
        Color questsColor = page == InventoryPage.Quests ? file.Heading.Color : file.OtherHeadingColor;
        Vector2 ofItems = new(left + (file.Width * 0.3f), headingTop);
        Vector2 ofQuests = new(left + (file.Width * 0.7f), headingTop);
        Write(frame, fit, file.Texts.ItemsHeading, file.Heading, itemsColor, ofItems, TextAlignment.Center);
        Write(frame, fit, file.Texts.QuestsHeading, file.Heading, questsColor, ofQuests, TextAlignment.Center);
    }

    private void DrawItems(Frame frame, in DesignFit fit, InventoryScreen screen, float left, float top, float width)
    {
        if (screen.Held.Count == 0)
        {
            Write(frame, fit, file.Texts.Empty, file.Words, file.Words.Color, new Vector2(left, top), TextAlignment.Left);
            return;
        }

        list.Draw(
            frame,
            screen.List,
            fit,
            new Vector2(left, top),
            width,
            index => screen.Held[index].Item.Name,
            index => screen.Held[index].Count > 1 ? $"x{screen.Held[index].Count}" : null);

        float aboutTop = top + (file.List.VisibleLines * file.List.RowHeight) + file.Margin;
        string about = screen.Message ?? screen.Selected!.Value.Item.About;
        Wrap(frame, fit, about, file.Words, new Vector2(left, aboutTop), width);
    }

    private void DrawQuests(Frame frame, in DesignFit fit, Func<string, bool> hasFact, float left, float top, float width)
    {
        float next = DrawQuest(frame, fit, file.Texts.MainQuest, quests.Main, hasFact, new Vector2(left, top), width);
        DrawQuest(frame, fit, file.Texts.SideQuest, quests.Side, hasFact, new Vector2(left, next + file.Margin), width);
    }

    /// <returns>Where the lower edge of the quest is, in the unit of the design.</returns>
    private float DrawQuest(
        Frame frame, in DesignFit fit, string heading, QuestEntry? quest, Func<string, bool> hasFact, Vector2 topLeft, float width)
    {
        string? nextThing = quest is null ? null : QuestPage.FindNextThing(quest, hasFact);
        string title = nextThing is null ? heading : $"{heading}: {quest!.Name}";
        Write(frame, fit, title, file.Small, file.Small.Color, topLeft, TextAlignment.Left);
        Vector2 words = topLeft + new Vector2(0f, file.Small.LineHeight);
        return words.Y + Wrap(frame, fit, nextThing ?? file.Texts.NoQuest, file.Words, words, width);
    }

    /// <summary>Writes a text on as many lines as it needs.</summary>
    /// <returns>How high it is, in the unit of the design.</returns>
    private float Wrap(Frame frame, in DesignFit fit, string content, TextStyle style, Vector2 topLeft, float width)
    {
        Text text = new(font, content)
        {
            Position = new Vector3(fit.ToScreen(topLeft), 0f),
            LineHeight = style.LineHeight * fit.Scale,
            Color = style.Color,
            WrapWidth = width * fit.Scale,
        };
        frame.DrawOnScreen(text);
        return text.Measure().Y / fit.Scale;
    }

    private void Write(
        Frame frame, in DesignFit fit, string content, TextStyle style, Color color, Vector2 top, TextAlignment alignment)
    {
        frame.DrawOnScreen(new Text(font, content)
        {
            Position = new Vector3(fit.ToScreen(top), 0f),
            LineHeight = style.LineHeight * fit.Scale,
            Color = color,
            Alignment = alignment,
        });
    }

    private void Fill(Frame frame, Vector2 center, Vector2 size, Color color)
    {
        frame.DrawOnScreen(new Sprite(plainSquare)
        {
            Position = new Vector3(center, 0f),
            Size = size,
            Tint = color,
        });
    }
}

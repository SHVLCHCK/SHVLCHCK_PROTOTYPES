// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Games.WellSpoken.Reading;
using Shvlchck.Graphics;
using Shvlchck.Menus;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Drawing;

/// <summary>Draws the words, the row of buttons, and the page with everything that was said so far.</summary>
internal sealed class ReadingPainter : IDisposable
{
    private readonly GameFiles files;
    private readonly ReadingFile style;
    private readonly Font font;
    private readonly PlainShapes shapes;
    private readonly ReadingButtonRow buttons;
    private readonly ConversationPainter words;
    private readonly SaidPagePainter said;

    public ReadingPainter(GameFiles files, Font font, PlainShapes shapes, ReadingButtonRow buttons, GraphicsDevice graphics)
    {
        this.files = files;
        this.font = font;
        this.shapes = shapes;
        this.buttons = buttons;
        style = files.Reading;
        words = new ConversationPainter(style.Box, font, graphics);
        said = new SaidPagePainter(style.SaidPage, style.Box, files.Cast.ForScenes, font, graphics);
    }

    /// <summary>Whether another one took its place.</summary>
    public bool IsDisposed { get; private set; }

    /// <summary>Frees what it needs on the graphics card. The font and the shapes stay.</summary>
    public void Dispose()
    {
        IsDisposed = true;
        words.Dispose();
        said.Dispose();
    }

    /// <summary>Draws the box, and the buttons below it.</summary>
    /// <param name="frame">The picture.</param>
    /// <param name="reader">What is read.</param>
    /// <param name="pointed">What the button below the mouse does, or null.</param>
    /// <param name="usesGamepad">Whether the player plays with a gamepad, so that the help names its button.</param>
    public void DrawWords(Frame frame, SceneReader reader, SceneCommand? pointed, bool usesGamepad)
    {
        if (reader.IsBoxVisible)
        {
            Color? nameColor = reader.Speaker is string who ? files.Cast.People[who].NameColor : null;
            words.Draw(frame, reader.Box, nameColor);
        }

        if (reader.Task is HeardJarOpening { Opening: JarOpening opening })
        {
            DrawHelp(frame, files.Jars.Opening, files.Cast.People[opening.Jar].Jar!.Closing ?? files.Jars.Opening.UsualClosing, usesGamepad);
        }

        foreach ((int index, ReadingButton button) in style.Buttons.Items.Index())
        {
            bool isUseful = button.Command switch
            {
                SceneCommand.GoBack => reader.Progress.CanGoBack,
                SceneCommand.Skip => reader.IsSkipping || reader.CanSkip,
                _ => true,
            };
            bool isOn = (button.Command == SceneCommand.Skip && reader.IsSkipping)
                || (button.Command == SceneCommand.ReadBySelf && reader.IsReadingBySelf);
            DrawButton(frame, index, button, isUseful, isOn, isUseful && pointed == button.Command);
        }
    }

    /// <summary>Draws a sentence as it would look in the box, such as below the choices for words.</summary>
    /// <param name="frame">The picture.</param>
    /// <param name="words">The sentence.</param>
    /// <param name="top">Where the top of its panel is, in the unit of the box's design size.</param>
    public void DrawExample(Frame frame, string words, float top)
    {
        ConversationStyle box = style.Box;
        DesignFit fit = CreateFit(frame);
        IReadOnlyList<string> lines = box.SplitIntoLines(font, words);
        float left = (box.DesignWidth - box.Width) / 2f;
        float height = (lines.Count * box.Text.LineHeight) + (2f * box.Margin);
        shapes.DrawBox(frame, fit, new MenuBox(left, top, box.Width, height), box.Panel);

        foreach ((int index, string line) in lines.Index())
        {
            Vector2 place = new(left + box.Margin, top + box.Margin + (index * box.Text.LineHeight));
            Write(frame, fit, line, box.Text, box.Text.Color, place);
        }
    }

    /// <summary>Draws the page over everything else.</summary>
    public void DrawSaid(Frame frame, SaidPage page)
    {
        said.Draw(frame, page);
    }

    private void DrawButton(Frame frame, int index, ReadingButton button, bool isUseful, bool isOn, bool isPointed)
    {
        ReadingButtonsStyle look = style.Buttons;
        DesignFit fit = CreateFit(frame);
        MenuBox place = buttons.GetPlace(index);
        shapes.DrawBox(frame, fit, place, isOn ? look.OnColor : isPointed ? look.PointedColor : look.Color);
        Vector2 top = new(place.Center.X, place.Center.Y - (look.Text.LineHeight / 2f));
        Write(frame, fit, button.Text, look.Text, isUseful ? look.Text.Color : look.UselessTextColor, top, TextAlignment.Center);
    }

    /// <summary>Says how to open a jar, where the box with the words usually is.</summary>
    private void DrawHelp(Frame frame, JarOpeningStyle opening, string closing, bool usesGamepad)
    {
        HelpStyle look = opening.HelpText;
        DesignFit fit = CreateFit(frame);
        float lineHeight = look.LineHeight * style.TextScale;
        string help = (usesGamepad ? opening.GamepadHelp : opening.Help).Replace("{closing}", closing, StringComparison.Ordinal);
        float width = new Text(font, help) { LineHeight = lineHeight }.Measure().X + (2f * look.Margin);
        float left = (style.Box.DesignWidth - width) / 2f;
        shapes.DrawBox(frame, fit, new MenuBox(left, look.Top, width, lineHeight + (2f * look.Margin)), look.Panel);
        Vector2 place = new(style.Box.DesignWidth / 2f, look.Top + look.Margin);
        Write(frame, fit, help, new TextStyle { LineHeight = lineHeight, Color = look.Color }, look.Color, place, TextAlignment.Center);
    }

    private DesignFit CreateFit(Frame frame)
    {
        return DesignFit.Create(style.Box.DesignWidth, style.Box.DesignHeight, frame.ScreenSize);
    }

    private void Write(
        Frame frame, in DesignFit fit, string content, TextStyle look, Color color, Vector2 place, TextAlignment alignment = TextAlignment.Left)
    {
        frame.DrawOnScreen(new Text(font, content)
        {
            Position = new Vector3(fit.ToScreen(place), 0f),
            LineHeight = look.LineHeight * fit.Scale,
            Color = color,
            Alignment = alignment,
        });
    }
}

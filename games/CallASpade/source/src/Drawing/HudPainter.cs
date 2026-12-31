// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Games.CallASpade.Texts;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.CallASpade.Drawing;

/// <summary>Draws the texts and buttons over the table.</summary>
internal sealed class HudPainter(HudFile hud, SpriteSheet white, Font font)
{
    private readonly HudLayout layout = new(hud);

    /// <summary>Draws everything but a notice.</summary>
    public void Draw(Frame frame, DuelDesk desk)
    {
        Duel duel = desk.Duel;
        DrawSide(frame, hud.Near, desk, Side.Near);
        DrawSide(frame, hud.Far, desk, Side.Far);
        DrawPanel(frame, hud.Piles, hud.PanelColor, DuelTexts.Fill(
            hud.Piles.Text, ("cards", duel.DeckCount), ("treasures", duel.HiddenTreasureCount)));
        DrawPanel(frame, hud.News, hud.PanelColor, WriteNews(desk));

        if (desk.Lessons?.Sentence is string sentence)
        {
            DrawPanel(frame, PlaceLesson(desk), hud.TurnColor, WriteLesson(sentence));
        }

        if (desk.ArePlansShown)
        {
            PlanText plans = new(desk.PlansLook, desk.Texts, duel.Setup);
            HudPanel panel = hud.Plans.Panel;
            DrawPanel(frame, panel, hud.PanelColor, DuelTexts.Fill(panel.Text, ("text", plans.Describe(desk.Computer.Explanation))));
        }

        foreach ((HudAction action, HudButton button) in layout.GetButtons(desk.IsComputerPlaying))
        {
            string text = action == HudAction.HideHand && desk.HidesWaitingHand ? hud.Texts.ShowHand : button.Text;
            Color color = action == desk.PointedButton ? hud.Buttons.PointedColor : hud.Buttons.Color;
            DrawField(frame, new Vector2(button.X, button.Y), new Vector2(button.Width, button.Height), color, text, hud.Buttons.Style);
        }

        for (int hole = 0; hole < Duel.HoleCount; hole++)
        {
            DrawPreview(frame, desk, hole);
        }

        if (desk.Question is DepthQuestion question)
        {
            DrawDepths(frame, desk, question);
        }
    }

    /// <summary>Draws the line that the guest says, to the right of their head.</summary>
    /// <param name="frame">The picture.</param>
    /// <param name="style">How the field looks.</param>
    /// <param name="content">What the guest says.</param>
    /// <param name="place">Where its upper left corner is, in pixels.</param>
    public void DrawSpeech(Frame frame, LinesFile style, string content, Vector2 place)
    {
        DesignFit fit = layout.GetFit(frame.ScreenSize);
        Text text = CreateText(fit, content, style.Text, style.Width - (2f * style.Margin));
        Vector2 size = FindSpeechSize(fit, style, text);
        Vector2 corner = fit.FromScreen(place);
        corner = Vector2.Clamp(corner, Vector2.Zero, Vector2.Max(Vector2.Zero, new Vector2(hud.DesignWidth, hud.DesignHeight) - size));
        DrawBox(frame, fit, corner, size, style.Panel);
        frame.DrawOnScreen(text with { Position = new Vector3(fit.ToScreen(corner + new Vector2(style.Margin)), 0f) });
    }

    /// <summary>Finds how large the field of a line is, in the places of <c>hud.json</c>.</summary>
    public Vector2 MeasureSpeech(LinesFile style, string content)
    {
        DesignFit fit = layout.GetFit(new ScreenSize((int)hud.DesignWidth, (int)hud.DesignHeight));
        return FindSpeechSize(fit, style, CreateText(fit, content, style.Text, style.Width - (2f * style.Margin)));
    }

    /// <summary>Draws the button that skips a talk.</summary>
    public void DrawSkip(Frame frame, HudButton button)
    {
        DrawField(frame, new Vector2(button.X, button.Y), new Vector2(button.Width, button.Height), hud.Buttons.Color, button.Text, hud.Buttons.Style);
    }

    private static Vector2 FindSpeechSize(in DesignFit fit, LinesFile style, in Text text)
    {
        return new Vector2(style.Width, (text.Measure().Y / fit.Scale) + (2f * style.Margin));
    }

    /// <summary>Draws a message to whoever changes the data files.</summary>
    public void DrawNotice(Frame frame, string text)
    {
        // The message can have characters of a file that the font does not have.
        string drawable = string.Concat(text.Select(character => character == '\n' || font.CanDraw(character.ToString()) ? character : ' '));
        DrawPanel(frame, hud.Notice, hud.PanelColor, DuelTexts.Fill(hud.Notice.Text, ("text", drawable)));
    }

    /// <summary>Finds the upper edge of the panel with a rule, in the places of <c>hud.json</c>.</summary>
    /// <param name="desk">The duel with its news.</param>
    /// <param name="sentence">The rule.</param>
    public float FindTopOfLesson(DuelDesk desk, string sentence)
    {
        HudPanel panel = PlaceLesson(desk);
        return panel.Y - MeasureHeight(panel, WriteLesson(sentence));
    }

    private static Color Fade(Color color, float share)
    {
        return color with { Alpha = color.Alpha * share };
    }

    private string WriteNews(DuelDesk desk)
    {
        return DuelTexts.Fill(hud.News.Text, ("text", desk.DescribeNow()));
    }

    private string WriteLesson(string sentence)
    {
        return DuelTexts.Fill(hud.Lesson.Text, ("text", sentence));
    }

    /// <summary>The lesson grows up from the upper edge of the news.</summary>
    private HudPanel PlaceLesson(DuelDesk desk)
    {
        float topOfNews = hud.News.Y - MeasureHeight(hud.News, WriteNews(desk));
        return hud.News with { Y = topOfNews - hud.Lesson.SpaceBelow, Style = hud.Lesson.Style };
    }

    private float MeasureHeight(HudPanel panel, string content)
    {
        DesignFit fit = layout.GetFit(new ScreenSize((int)hud.DesignWidth, (int)hud.DesignHeight));
        return (CreateText(fit, content, panel.Style, panel.Width - (2f * hud.PanelMargin)).Measure().Y / fit.Scale) + (2f * hud.PanelMargin);
    }

    private string DescribeTurn(DuelDesk desk, Side side)
    {
        if (desk.Duel.IsOver || side != desk.Duel.Turn)
        {
            return string.Empty;
        }

        if (desk.IsComputersTurn)
        {
            return desk.IsComputerThinking ? hud.Texts.Thinks : hud.Texts.Plays;
        }

        return desk.Duel.MustPlayOnceMore ? hud.Texts.OnceMore : hud.Texts.Turn;
    }

    private void DrawSide(Frame frame, HudPanel panel, DuelDesk desk, Side side)
    {
        string turn = DescribeTurn(desk, side);
        string text = DuelTexts.Fill(
            panel.Text, ("side", desk.Texts.GetName(side)), ("honey", desk.Duel.GetHoney(side)), ("turn", turn));
        DrawPanel(frame, panel, turn.Length > 0 ? hud.TurnColor : hud.PanelColor, text.TrimEnd());
    }

    private void DrawPreview(Frame frame, DuelDesk desk, int hole)
    {
        bool isTarget = hole == desk.TargetHole;
        Hole state = desk.Duel.GetHole(hole);

        if (desk.Preview is PlayOutcome outcome)
        {
            if (desk.Texts.DescribePreview(outcome, hole, isTarget) is string text)
            {
                DrawAtHole(frame, desk.Layout, hole, text, ChooseColor(outcome.Holes[hole].Kind));
            }
        }
        else if (isTarget)
        {
            // Without a preview above a hole, it is closed, or a claw has no number yet.
            bool isOpen = desk.Duel.IsOpen(hole);
            DrawAtHole(
                frame,
                desk.Layout,
                hole,
                isOpen ? hud.Texts.AsksDepth : desk.Texts.DescribeRefusal(state),
                isOpen ? hud.Preview.Plain : hud.Preview.Refused);
        }
    }

    private Color ChooseColor(HoleChangeKind kind)
    {
        return kind switch
        {
            HoleChangeKind.Takes => hud.Preview.Takes,
            HoleChangeKind.CavesIn => hud.Preview.CavesIn,
            _ => hud.Preview.Plain,
        };
    }

    private void DrawAtHole(Frame frame, TableLayout table, int hole, string content, Color color)
    {
        Vector3 place = table.GetHoleCenter(hole) with { Z = hud.Preview.TableZ };

        if (table.Camera.WorldToScreen(place, frame.ScreenSize) is not Vector2 top)
        {
            return;
        }

        DesignFit fit = layout.GetFit(frame.ScreenSize);
        Text text = CreateText(fit, content, hud.Preview.Style, hud.Preview.Width) with { Alignment = TextAlignment.Center };
        Vector2 size = new Vector2(hud.Preview.Width, text.Measure().Y / fit.Scale) + new Vector2(0f, hud.PanelMargin);
        Vector2 corner = fit.FromScreen(top) - new Vector2(size.X / 2f, 0f);
        DrawBox(frame, fit, corner, size, color);
        frame.DrawOnScreen(text with { Position = new Vector3(fit.ToScreen(corner + new Vector2(size.X / 2f, hud.PanelMargin / 2f)), 0f) });
    }

    private void DrawDepths(Frame frame, DuelDesk desk, DepthQuestion question)
    {
        CardNumbers numbers = desk.Duel.Setup.Numbers;
        int count = numbers.ClawMost - numbers.ClawLeast + 1;

        for (int index = 0; index < count; index++)
        {
            int digs = numbers.ClawLeast + index;
            PlayOutcome outcome = DuelRules.Foresee(desk.Duel, new DuelCommand(question.Card, question.Hole, digs));
            float share = digs == question.Digs ? 1f : hud.Depths.IdleShare;
            DrawField(
                frame,
                layout.GetDepthCorner(index, count),
                new Vector2(hud.Depths.Size),
                Fade(ChooseColor(outcome.Holes[question.Hole].Kind), share),
                digs.ToString(System.Globalization.CultureInfo.InvariantCulture),
                hud.Depths.Style with { Color = Fade(hud.Depths.Style.Color, share) });
        }
    }

    private void DrawPanel(Frame frame, HudPanel panel, Color color, string content)
    {
        DesignFit fit = layout.GetFit(frame.ScreenSize);
        Text text = CreateText(fit, content, panel.Style, panel.Width - (2f * hud.PanelMargin));
        Vector2 size = new(panel.Width, (text.Measure().Y / fit.Scale) + (2f * hud.PanelMargin));
        Vector2 corner = new(panel.X, panel.GrowsUp ? panel.Y - size.Y : panel.Y);
        DrawBox(frame, fit, corner, size, color);
        frame.DrawOnScreen(text with { Position = new Vector3(fit.ToScreen(corner + new Vector2(hud.PanelMargin)), 0f) });
    }

    /// <summary>Draws a box with one line of text in its middle.</summary>
    private void DrawField(Frame frame, Vector2 corner, Vector2 size, Color color, string content, TextStyle style)
    {
        DesignFit fit = layout.GetFit(frame.ScreenSize);
        DrawBox(frame, fit, corner, size, color);
        Vector2 textTop = corner + new Vector2(size.X / 2f, (size.Y - style.LineHeight) / 2f);
        frame.DrawOnScreen(new Text(font, content)
        {
            LineHeight = style.LineHeight * fit.Scale,
            Position = new Vector3(fit.ToScreen(textTop), 0f),
            Alignment = TextAlignment.Center,
            Color = style.Color,
        });
    }

    private Text CreateText(DesignFit fit, string content, TextStyle style, float width)
    {
        return new Text(font, content)
        {
            LineHeight = style.LineHeight * fit.Scale,
            WrapWidth = width * fit.Scale,
            Color = style.Color,
        };
    }

    private void DrawBox(Frame frame, DesignFit fit, Vector2 corner, Vector2 size, Color color)
    {
        frame.DrawOnScreen(new Sprite(white)
        {
            Position = new Vector3(fit.ToScreen(corner + (size / 2f)), 0f),
            Size = size * fit.Scale,
            Tint = color,
        });
    }
}

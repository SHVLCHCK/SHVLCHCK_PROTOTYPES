// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Graphics;
using Shvlchck.Grids;
using Shvlchck.Menus;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Draws the texts and buttons over a battle.</summary>
internal sealed class HudPainter(HudFile hud, HudLayout layout, SpriteSheet white, Font font)
{
    /// <summary>Draws everything but a notice.</summary>
    public void Draw(Frame frame, BattleDesk desk)
    {
        Commander commander = desk.Commander;
        SideView view = commander.View;
        DrawPanel(frame, hud.Turn, DescribeTurn(hud, view, desk.Title, desk.Goal));
        DrawPanel(frame, hud.Offer, OfferText.Fill(hud.Offer.Text, ("text", desk.DescribeNow(hud.Texts))));

        if (desk.IsHistoryShown)
        {
            string lines = string.Join('\n', WatchingText.ListHappened(commander.Happened, hud.Texts));
            DrawPanel(frame, hud.History, OfferText.Fill(hud.History.Text, ("lines", lines)));
        }

        if (desk.ArePlansShown && desk.Computer is ComputerPlayer computer)
        {
            DrawPanel(frame, hud.Plans, OfferText.Fill(hud.Plans.Text, ("plans", PlanText.Describe(computer, commander.Battle))));
        }

        if (desk.Pointer.Tile is GridPlace tile)
        {
            DrawPanel(frame, hud.Tile, DescribeTile(commander, tile));

            if (view.FindPieceAt(tile) is SeenPiece piece)
            {
                DrawPanel(frame, hud.Somebody, piece.Kind.Badger is null ? DescribeSomebody(piece, view.Round) : DescribeBadger(piece, view));
            }
        }

        foreach ((HudAction action, HudButton button) in layout.Buttons)
        {
            string text = action == HudAction.EndTurn && desk.IsWatching
                ? hud.Texts.Watching.Skip
                : OfferText.Fill(button.Text, ("special", GetSpecialName(commander)));
            DrawButton(frame, button, text, isPointed: action == desk.PointedButton, isUseful: IsUseful(desk, action));
        }
    }

    /// <summary>Says whose turn it is, and in a battle with a goal what it is and how many rounds are left.</summary>
    public static string DescribeTurn(HudFile hud, SideView view, string title, GoalEntry? goal)
    {
        string side = view.Turn == Side.Villagers ? hud.Texts.Villagers : hud.Texts.Raiders;

        if (goal is null || view.Goal is not BattleGoal rules)
        {
            return OfferText.Fill(hud.Turn.Text, ("side", side), ("round", view.Round));
        }

        string goalText = OfferText.Fill(goal.Text, ("holes", rules.HoleCount - view.ClosedHoles), ("sacks", view.GrainLeft));
        return OfferText.Fill(
            hud.Texts.GoalPanel,
            ("title", title), ("side", side), ("round", Math.Min(view.Round, rules.LastRound)), ("last", rules.LastRound), ("goal", goalText));
    }

    /// <summary>Draws a button that does not belong to the battle, such as the one that skips a conversation.</summary>
    public void DrawExtraButton(Frame frame, HudButton button, Vector2? mouse)
    {
        bool isPointed = mouse is Vector2 pointer && layout.IsOnButton(button, pointer, frame.ScreenSize);
        DrawButton(frame, button, button.Text, isPointed, isUseful: true);
    }

    /// <summary>Draws a message, such as a sentence about a rule or one to whoever changes the data files.</summary>
    public void DrawNotice(Frame frame, string text)
    {
        // The message can have characters of a file that the font does not have.
        string drawable = string.Concat(text.Select(character => character == '\n' || font.CanDraw(character.ToString()) ? character : ' '));
        DrawPanel(frame, hud.Notice, OfferText.Fill(hud.Notice.Text, ("text", drawable)));
    }

    private static bool IsUseful(BattleDesk desk, HudAction action)
    {
        Commander commander = desk.Commander;
        return action switch
        {
            HudAction.TakeBack => commander.CanTakeBack,
            HudAction.Finish => commander.Chosen != Battle.Nobody,
            HudAction.Special => commander.CanUseSpecial,
            HudAction.History => desk.Computer is not null,
            _ => true,
        };
    }

    private string GetSpecialName(Commander commander)
    {
        return commander.View.FindPiece(commander.Chosen)?.Kind.Special?.Name ?? hud.Texts.States.NoSpecial;
    }

    private string DescribeSomebody(SeenPiece piece, int round)
    {
        string text = OfferText.Fill(
            hud.Somebody.Text,
            ("name", piece.Name),
            ("hearts", piece.State.Hearts),
            ("mostHearts", piece.Kind.Hearts),
            ("steps", piece.Kind.Steps),
            ("sight", piece.Kind.Sight),
            ("strike", piece.Kind.Blow.Name),
            ("special", StateText.DescribeSpecial(piece, round, hud.Texts.States)),
            ("states", string.Join('\n', StateText.ListStates(piece.State, hud.Texts.States))));
        return text.TrimEnd();
    }

    private string DescribeBadger(SeenPiece badger, SideView view)
    {
        return OfferText.Fill(
            hud.Texts.Badger.Panel,
            ("name", badger.Name),
            ("hearts", badger.State.Hearts),
            ("mostHearts", badger.Kind.Hearts),
            ("sight", badger.Kind.Sight),
            ("states", string.Join('\n', StateText.ListAboutBadger(badger.State, view.Announced, hud.Texts)))).TrimEnd();
    }

    private string DescribeTile(Commander commander, GridPlace tile)
    {
        string text = OfferText.Fill(
            hud.Tile.Text,
            ("ground", commander.View.GetTile(tile).Ground?.Name ?? hud.Texts.States.Hidden),
            ("more", string.Join('\n', StateText.ListAboutTile(commander, tile, hud.Texts.States))));
        return text.TrimEnd();
    }

    private void DrawPanel(Frame frame, HudPanel panel, string content)
    {
        DesignFit fit = layout.GetFit(frame.ScreenSize);
        Text text = new(font, content)
        {
            LineHeight = panel.Style.LineHeight * fit.Scale,
            WrapWidth = (panel.Width - (2f * hud.PanelMargin)) * fit.Scale,
            Color = panel.Style.Color,
        };
        Vector2 size = new(panel.Width, (text.Measure().Y / fit.Scale) + (2f * hud.PanelMargin));
        Vector2 corner = new(panel.X, panel.GrowsUp ? panel.Y - size.Y : panel.Y);
        DrawBox(frame, fit, corner, size, hud.PanelColor);
        frame.DrawOnScreen(text with { Position = new Vector3(fit.ToScreen(corner + new Vector2(hud.PanelMargin)), 0f) });
    }

    private void DrawButton(Frame frame, HudButton button, string content, bool isPointed, bool isUseful)
    {
        HudButtons buttons = hud.Buttons;
        DesignFit fit = layout.GetFit(frame.ScreenSize);
        float share = isUseful ? 1f : buttons.IdleShare;
        Color color = isPointed && isUseful ? buttons.PointedColor : buttons.Color;
        Vector2 corner = new(button.X, button.Y);
        Vector2 size = new(button.Width, button.Height);
        DrawBox(frame, fit, corner, size, color with { Alpha = color.Alpha * share });

        Vector2 textTop = corner + new Vector2(size.X / 2f, (size.Y - buttons.Style.LineHeight) / 2f);
        frame.DrawOnScreen(new Text(font, content)
        {
            LineHeight = buttons.Style.LineHeight * fit.Scale,
            Position = new Vector3(fit.ToScreen(textTop), 0f),
            Alignment = TextAlignment.Center,
            Color = buttons.Style.Color with { Alpha = buttons.Style.Color.Alpha * share },
        });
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

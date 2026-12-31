// 261229_code
// 261229_documentation
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.Controls;

/// <summary>Shows which actions are held, and which key or button does each of them now.</summary>
internal sealed class TryScreen(TryTexts texts, ControlsScreen actions, MenuStyle style, ChosenControls controls)
{
    private readonly bool[] isHeld = new bool[actions.Actions.Count];

    public void Step(InputState input)
    {
        for (int index = 0; index < isHeld.Length; index++)
        {
            isHeld[index] = input.IsDown(actions.Actions[index].Action);
        }
    }

    public void Draw(Frame frame, MenuPainter painter, Font font)
    {
        float middle = style.DesignWidth / 2f;
        painter.Write(frame, texts.Heading, style.Heading, middle, texts.HeadingTop);
        painter.Write(frame, GetHelp(font), style.Note, middle, texts.HelpTop);

        for (int index = 0; index < isHeld.Length; index++)
        {
            ChangeableAction action = actions.Actions[index];
            float top = texts.ListTop + (index * style.RowHeight);
            TextStyle look = isHeld[index] ? style.Item with { Color = texts.HeldColor } : style.Item;
            painter.Write(frame, action.Text, look, texts.NameLeft, top, TextAlignment.Left);
            painter.Write(frame, controls.GetName(action.Action, font.CanDraw), look, texts.ControlLeft, top, TextAlignment.Left);

            if (isHeld[index])
            {
                painter.Write(frame, texts.Held, look, texts.HeldLeft, top, TextAlignment.Left);
            }
        }
    }

    public void ReportState(GameState state)
    {
        for (int index = 0; index < isHeld.Length; index++)
        {
            state.Add(actions.Actions[index].Action, isHeld[index]);
        }
    }

    /// <summary>Names the keys that are chosen now, as the help line of a game does.</summary>
    private string GetHelp(Font font)
    {
        return texts.Help
            .Replace("{jump}", controls.GetName("jump", font.CanDraw), StringComparison.Ordinal)
            .Replace("{pause}", controls.GetName("pause", font.CanDraw), StringComparison.Ordinal);
    }
}

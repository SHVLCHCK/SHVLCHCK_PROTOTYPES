// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Voices;

/// <summary>Lets the player choose and press buttons with the mouse, the keyboard or a gamepad.</summary>
/// <param name="camera">The camera that shows them, to find the one under the mouse.</param>
/// <param name="buttons">The buttons. The first one is chosen at the start.</param>
internal sealed class ButtonChooser(Camera camera, IReadOnlyList<DeskButton> buttons)
{
    /// <summary>The button that the keyboard and the gamepad press.</summary>
    public DeskButton Chosen { get; private set; } = buttons[0];

    public IReadOnlyList<DeskButton> Buttons { get; private set; } = buttons;

    /// <summary>Changes the buttons. The one nearest to the chosen one is chosen then.</summary>
    public void Use(IReadOnlyList<DeskButton> newButtons)
    {
        Buttons = newButtons;
        Chosen = newButtons.MinBy(button => Vector2.DistanceSquared(button.Center, Chosen.Center))!;
    }

    public void Step(InputState input)
    {
        MoveIfPressed(input, "choose-up", Vector2.UnitY);
        MoveIfPressed(input, "choose-down", -Vector2.UnitY);
        MoveIfPressed(input, "choose-left", -Vector2.UnitX);
        MoveIfPressed(input, "choose-right", Vector2.UnitX);

        if (input.WasPressed("click") && FindUnderMouse(input) is DeskButton button)
        {
            Chosen = button;
            button.Press();
        }
        else if (input.WasPressed("press-button"))
        {
            Chosen.Press();
        }
    }

    private void MoveIfPressed(InputState input, string action, Vector2 direction)
    {
        if (input.WasPressed(action))
        {
            Chosen = FindNext(direction) ?? Chosen;
        }
    }

    /// <summary>
    /// Finds the next button in a direction. Up and down stay in the column, and a way to the side goes to the button that is most
    /// beside the chosen one.
    /// </summary>
    private DeskButton? FindNext(Vector2 direction)
    {
        Vector2 across = new(direction.Y, direction.X);
        return Buttons
            .Where(button => GetGap(button, direction) >= 0f)
            .Where(button => direction.X != 0f || MathF.Abs(button.Center.X - Chosen.Center.X) < (button.Size.X + Chosen.Size.X) / 2f)
            .MinBy(button => GetGap(button, direction) + (3f * MathF.Abs(Vector2.Dot(button.Center - Chosen.Center, across))));
    }

    /// <summary>Gets the space between the chosen button and another one in a direction. It is negative when they are beside each other.</summary>
    private float GetGap(DeskButton button, Vector2 direction)
    {
        float halves = Vector2.Dot((button.Size + Chosen.Size) / 2f, Vector2.Abs(direction));
        return Vector2.Dot(button.Center - Chosen.Center, direction) - halves;
    }

    private DeskButton? FindUnderMouse(InputState input)
    {
        return input.MousePosition is Vector2 mouse && camera.ScreenToWorld(mouse, input.ScreenSize) is Vector3 place
            ? Buttons.FirstOrDefault(button => button.Contains(new Vector2(place.X, place.Y)))
            : null;
    }
}

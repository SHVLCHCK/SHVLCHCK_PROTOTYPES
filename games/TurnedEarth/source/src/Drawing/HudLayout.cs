// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Menus;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>What a button over the battle does.</summary>
internal enum HudAction
{
    TakeBack,
    Finish,
    Special,
    Danger,
    EndTurn,
    History,
}

/// <summary>Knows where the buttons over the battle are, for drawing them and for the mouse.</summary>
internal sealed class HudLayout(HudFile hud)
{
    /// <summary>The buttons in the order in which they are drawn.</summary>
    public IReadOnlyList<(HudAction Action, HudButton Button)> Buttons { get; } =
    [
        (HudAction.TakeBack, hud.Buttons.TakeBack),
        (HudAction.Finish, hud.Buttons.Finish),
        (HudAction.Special, hud.Buttons.Special),
        (HudAction.Danger, hud.Buttons.Danger),
        (HudAction.EndTurn, hud.Buttons.EndTurn),
        (HudAction.History, hud.Buttons.History),
    ];

    /// <summary>Finds how the places in the file fit into a window.</summary>
    public DesignFit GetFit(ScreenSize screen)
    {
        return DesignFit.Create(hud.DesignWidth, hud.DesignHeight, screen);
    }

    /// <summary>Finds the button below the mouse.</summary>
    /// <param name="mouse">Where the mouse is, in pixels from the top left.</param>
    /// <param name="screen">The size of the picture.</param>
    /// <returns>What the button does, or null when there is none.</returns>
    public HudAction? FindButton(Vector2 mouse, ScreenSize screen)
    {
        foreach ((HudAction action, HudButton button) in Buttons)
        {
            if (IsOnButton(button, mouse, screen))
            {
                return action;
            }
        }

        return null;
    }

    /// <summary>Says whether the mouse is on a button.</summary>
    /// <param name="button">The button.</param>
    /// <param name="mouse">Where the mouse is, in pixels from the top left.</param>
    /// <param name="screen">The size of the picture.</param>
    public bool IsOnButton(HudButton button, Vector2 mouse, ScreenSize screen)
    {
        Vector2 place = GetFit(screen).FromScreen(mouse);
        return place.X >= button.X && place.X < button.X + button.Width && place.Y >= button.Y && place.Y < button.Y + button.Height;
    }
}

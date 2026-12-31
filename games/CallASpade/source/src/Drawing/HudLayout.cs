// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Menus;

namespace Shvlchck.Games.CallASpade.Drawing;

/// <summary>What a button over the table does.</summary>
internal enum HudAction
{
    HideHand,
    Cards,
    Menu,
}

/// <summary>Knows where the buttons over the table are, for drawing them and for the mouse.</summary>
internal sealed class HudLayout(HudFile hud)
{
    /// <summary>All buttons, for one person who plays both sides, in the order in which they are drawn.</summary>
    private readonly (HudAction Action, HudButton Button)[] buttons =
    [
        (HudAction.HideHand, hud.Buttons.Hide),
        (HudAction.Cards, hud.Buttons.Cards),
        (HudAction.Menu, hud.Buttons.Menu),
    ];

    /// <summary>The hand of the computer is always hidden, so it needs no button for that.</summary>
    private readonly (HudAction Action, HudButton Button)[] buttonsAgainstComputer =
    [
        (HudAction.Cards, hud.Buttons.Cards),
        (HudAction.Menu, hud.Buttons.Menu),
    ];

    /// <summary>Lists the buttons that are on the screen.</summary>
    public IReadOnlyList<(HudAction Action, HudButton Button)> GetButtons(bool isComputerPlaying)
    {
        return isComputerPlaying ? buttonsAgainstComputer : buttons;
    }

    /// <summary>Finds how the places in the file fit into a window.</summary>
    public DesignFit GetFit(ScreenSize screen)
    {
        return DesignFit.Create(hud.DesignWidth, hud.DesignHeight, screen);
    }

    /// <summary>Finds the button below the mouse.</summary>
    /// <param name="mouse">Where the mouse is, in pixels.</param>
    /// <param name="screen">The size of the picture.</param>
    /// <param name="isComputerPlaying">True when the player plays against the computer.</param>
    /// <returns>What the button does, or null when there is none.</returns>
    public HudAction? FindButton(Vector2 mouse, ScreenSize screen, bool isComputerPlaying)
    {
        Vector2 place = GetFit(screen).FromScreen(mouse);

        foreach ((HudAction action, HudButton button) in GetButtons(isComputerPlaying))
        {
            if (IsInside(place, new Vector2(button.X, button.Y), new Vector2(button.Width, button.Height)))
            {
                return action;
            }
        }

        return null;
    }

    /// <summary>Says whether the mouse is on a button that is not one of the table, such as the one that skips a talk.</summary>
    public bool IsOnButton(HudButton button, Vector2 mouse, ScreenSize screen)
    {
        return IsInside(GetFit(screen).FromScreen(mouse), new Vector2(button.X, button.Y), new Vector2(button.Width, button.Height));
    }

    /// <summary>Finds the upper left corner of a number in the row that asks how deep the claw digs.</summary>
    /// <param name="index">The place of the number, from 0.</param>
    /// <param name="count">How many numbers there are.</param>
    public Vector2 GetDepthCorner(int index, int count)
    {
        DepthRow row = hud.Depths;
        float width = (count * row.Size) + ((count - 1) * row.Space);
        return new Vector2(row.CenterX - (width / 2f) + (index * (row.Size + row.Space)), row.Y);
    }

    /// <summary>Finds the number below the mouse in that row.</summary>
    /// <returns>Its place, from 0, or null.</returns>
    public int? FindDepth(Vector2 mouse, ScreenSize screen, int count)
    {
        Vector2 place = GetFit(screen).FromScreen(mouse);

        for (int index = 0; index < count; index++)
        {
            if (IsInside(place, GetDepthCorner(index, count), new Vector2(hud.Depths.Size)))
            {
                return index;
            }
        }

        return null;
    }

    private static bool IsInside(Vector2 place, Vector2 corner, Vector2 size)
    {
        return place.X >= corner.X && place.X < corner.X + size.X && place.Y >= corner.Y && place.Y < corner.Y + size.Y;
    }
}

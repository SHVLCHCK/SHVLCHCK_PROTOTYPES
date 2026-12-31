// 261228_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Menus;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Reading;

/// <summary>Knows where the buttons for the mouse are.</summary>
internal sealed class ReadingButtonRow(ReadingFile file)
{
    /// <summary>Gives the place of a button, in the unit of the box's design size.</summary>
    /// <param name="index">Its number from the left, from 0.</param>
    public MenuBox GetPlace(int index)
    {
        ReadingButtonsStyle style = file.Buttons;
        return new MenuBox(style.X + (index * (style.Width + style.Space)), style.Y, style.Width, style.Height);
    }

    /// <summary>Finds what the button below the mouse does, or null when there is none.</summary>
    public SceneCommand? Find(Vector2? pointer, ScreenSize screen)
    {
        if (pointer is not Vector2 pixel)
        {
            return null;
        }

        Vector2 place = DesignFit.Create(file.Box.DesignWidth, file.Box.DesignHeight, screen).FromScreen(pixel);

        for (int index = 0; index < file.Buttons.Items.Count; index++)
        {
            MenuBox button = GetPlace(index);

            if (place.X >= button.Left && place.X < button.Right && place.Y >= button.Top && place.Y < button.Bottom)
            {
                return file.Buttons.Items[index].Command;
            }
        }

        return null;
    }
}

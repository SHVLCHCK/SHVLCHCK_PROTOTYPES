// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.WellSpoken.Showing;

/// <summary>Finds what is at a place of the window. The whole design picture is always in sight, and most windows show more around it.</summary>
/// <remarks>The unit is one pixel of the pictures. The middle of the lower edge of the window is at 0, and Y goes up.</remarks>
internal sealed class StageView(StageFile stage)
{
    private readonly Camera camera = CreateCamera(stage);

    /// <summary>Makes a camera that shows the whole design picture in every window.</summary>
    public static Camera CreateCamera(StageFile stage)
    {
        return new Camera { ViewHeight = stage.HeightInPixels, MinimumViewWidth = stage.WidthInPixels };
    }

    /// <summary>Finds the place on the stage that is under a place of the window.</summary>
    public Vector2 FindPixel(Vector2 place, ScreenSize screen)
    {
        camera.Target = new Vector3(0f, camera.GetViewSize(screen).Y / 2f, 0f);
        Vector3 found = camera.ScreenToWorld(place, screen) ?? Vector3.Zero;
        return new Vector2(found.X, found.Y);
    }
}

// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Figures;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Games.WellSpoken.Showing;
using Shvlchck.Graphics;

namespace Shvlchck.Games.WellSpoken.Drawing;

/// <summary>Draws the place, everybody who is there, and the light on all of them.</summary>
/// <remarks>
/// The stage is a flat world whose unit is one pixel of the pictures. The middle of the stage is at 0, and Y goes up from the lower edge of the
/// pictures. People and jars always stand on the lower edge of the window, so nobody ever ends in the air.
/// </remarks>
internal sealed class StagePainter : IDisposable
{
    private readonly GameFiles files;
    private readonly PlainShapes shapes;
    private readonly Camera camera;
    private readonly WorldEffects effects = new();
    private readonly PlacePainter places;
    private readonly JarPainter jars;
    private readonly Dictionary<string, FigurePicture> figures = new(StringComparer.Ordinal);

    /// <exception cref="ShvlchckException">Thrown when a picture is missing or damaged.</exception>
    public StagePainter(GameData data, GameFiles files, PlainShapes shapes, GraphicsDevice graphics)
    {
        this.files = files;
        this.shapes = shapes;
        camera = StageView.CreateCamera(files.Stage);
        places = new PlacePainter(data, files, shapes, graphics);
        jars = new JarPainter(data, files, graphics);

        foreach (string name in files.Figures.Keys)
        {
            figures.Add(name, FigurePicture.Load(data, files.Cast.People[name].Person!.Figure, graphics));
        }
    }

    /// <summary>Frees the pictures on the graphics card.</summary>
    public void Dispose()
    {
        places.Dispose();
        jars.Dispose();

        foreach (FigurePicture figure in figures.Values)
        {
            figure.Dispose();
        }
    }

    /// <summary>Draws everything.</summary>
    /// <param name="frame">Where to draw.</param>
    /// <param name="show">What everybody does.</param>
    /// <param name="blend">How far the picture is from the step before to the last one, from 0 to 1.</param>
    public void Draw(Frame frame, StageShow show, float blend)
    {
        Vector2 viewSize = camera.GetViewSize(frame.ScreenSize);
        Vector2 view = new(show.Scenery.Sway.Get(blend), show.Scenery.Up.Get(blend));
        camera.Target = new Vector3(view.X, view.Y + (viewSize.Y / 2f), 0f);
        frame.UseCamera(camera);
        frame.ShakeView(show.Scenery.GetShake(blend));

        if (show.Scenery.Place is not null)
        {
            UseLight(frame, show.Scenery.GetLight(blend));
            places.Draw(frame, show.Scenery, camera, view, blend);
        }

        for (int index = 0; index < show.Figures.Count; index++)
        {
            DrawFigure(frame, show, show.Figures[index], view, viewSize.X, blend);
        }

        shapes.Fill(frame, Color.Black with { Alpha = Math.Clamp(1f - show.PlaceBrightness.Get(blend), 0f, 1f) });
    }

    private void UseLight(Frame frame, in ShownLight light)
    {
        effects.LightColor = light.Light;
        effects.Mood = light.Mood;
        effects.DarkCorners = light.DarkCorners;
        effects.HaloStrength = files.Stage.HaloStrength;
        effects.HaloReach = files.Stage.HaloReach;
        frame.UseEffects(effects);
    }

    private void DrawFigure(Frame frame, StageShow show, ShownFigure shown, Vector2 view, float viewWidth, float blend)
    {
        if (show.FindJar(shown.Name) is ShownJar jar)
        {
            // A jar cannot walk, so it only appears.
            float presence = Math.Clamp(shown.Presence.Get(blend), 0f, 1f);
            jars.Draw(frame, shown.Name, jar, new Vector2(files.Stage.ToPixel(shown.Spot.Get(blend)), view.Y), presence, blend);
            return;
        }

        // In a wide window people walk in from farther away, so that nobody appears out of nothing.
        float middle = show.FindPixel(shown, viewWidth, blend);
        float brightness = shown.Brightness.Get(blend);
        Vector2 foot = new(middle + (view.X * (1f - files.Stage.SpeedOfPeople)), view.Y);
        figures[shown.Name].Draw(frame, shown.Movement!, foot, blend, new Color(brightness, brightness, brightness), DrawLayers.People);
    }
}

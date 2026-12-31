// 261226_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Draws the giant honey badger, its mound and its stink clouds.</summary>
internal sealed class BadgerPainter : IDisposable
{
    private readonly BadgerLook look;
    private readonly int stepsOfHitTint;
    private readonly FigurePicture body;
    private readonly FigurePicture mound;
    private readonly FigurePicture cloud;
    private readonly ShapePicture warningSign;
    private readonly ShapePicture stuckSign;

    /// <param name="look">The colors and shapes.</param>
    /// <param name="figures">The animations.</param>
    /// <param name="times">How many steps make one second.</param>
    /// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
    /// <param name="graphics">The graphics card.</param>
    public BadgerPainter(LookFile look, BadgerFigures figures, StepTimes times, int pixelsPerTile, GraphicsDevice graphics)
    {
        this.look = look.Badger;
        stepsOfHitTint = times.Count(look.Fight.SecondsOfHitColor);

        // The sheet is so large that a second copy in the color of a hit would need too much memory. A tint does it instead.
        body = new FigurePicture(figures.Body.Sheet, look.Badger.Shadow, hitColor: null, pixelsPerTile, graphics);
        mound = new FigurePicture(figures.Mound.Sheet, shadowLook: null, hitColor: null, pixelsPerTile, graphics);
        cloud = new FigurePicture(figures.Cloud.Sheet, shadowLook: null, hitColor: null, pixelsPerTile, graphics);
        warningSign = new ShapePicture(look.Fight.WarningSign, pixelsPerTile, graphics);
        stuckSign = new ShapePicture(look.Fight.DazedSign, pixelsPerTile, graphics);
    }

    /// <summary>
    /// Moves a sign into the picture, so that a warning always shows, also when the badger is so large or so far away that the place above
    /// it is outside.
    /// </summary>
    /// <param name="wanted">Where the sign would be.</param>
    /// <param name="view">What the picture shows.</param>
    /// <param name="tilesFromEdge">How far from its edge the sign stays.</param>
    public static Vector2 MoveIntoView(Vector2 wanted, GroundBox view, float tilesFromEdge)
    {
        Vector2 edge = new(tilesFromEdge);
        return Vector2.Clamp(wanted, view.LowerLeft + edge, Vector2.Max(view.LowerLeft + edge, view.UpperRight - edge));
    }

    /// <param name="frame">The frame.</param>
    /// <param name="view">What the picture shows.</param>
    /// <param name="badger">The badger.</param>
    /// <param name="animator">Which picture of it shows.</param>
    /// <param name="feet">Where its feet are drawn.</param>
    /// <param name="blend">How far the picture is between the last two steps.</param>
    public void DrawBadger(Frame frame, GroundBox view, Badger badger, BadgerAnimator animator, Vector2 feet, float blend)
    {
        Vector2 ground = feet + new Vector2(0f, badger.Box.Size.Y / 2f);

        if (badger.IsUnderground)
        {
            mound.Draw(frame, animator.Mound.GetCellBetweenSteps(blend), ground);
        }
        else
        {
            Color tint = badger.StepsSinceHit < stepsOfHitTint ? look.HitTint : Color.White;
            body.Draw(frame, animator.Body.GetCellBetweenSteps(blend), ground, tint: tint);
        }

        ShapePicture? sign = badger.StepsUntilAttack is not null ? warningSign
            : badger.CanBeHurt ? stuckSign
            : null;
        Vector2 above = ground + new Vector2(0f, badger.IsUnderground ? look.MoundSignUp : look.SignUp);
        sign?.Draw(frame, MoveIntoView(above, view, look.SignTilesFromEdge), look.SignScale, DrawLayer.Signs);
    }

    /// <summary>Draws a cloud. It gets denser while it grows, so a cloud that covers little cannot hurt her yet.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="shown">The cloud.</param>
    /// <param name="clouds">All clouds, which know how old it is.</param>
    /// <param name="animator">Which picture of it shows.</param>
    /// <param name="blend">How far the picture is between the last two steps.</param>
    public void DrawCloud(Frame frame, in StinkCloud shown, StinkClouds clouds, BadgerAnimator animator, float blend)
    {
        const float ShareWhileGrowing = 0.5f;
        float growth = clouds.GetGrowth(shown);
        float density = growth < 1f ? growth * ShareWhileGrowing : MathF.Min(1f, clouds.GetTimeLeft(shown) / look.CloudFadeShare);
        cloud.Draw(frame, animator.Cloud.GetCellBetweenSteps(blend), shown.Place, layer: DrawLayer.Flying, opacity: look.CloudOpacity * density);
    }

    public void Dispose()
    {
        body.Dispose();
        mound.Dispose();
        cloud.Dispose();
        warningSign.Dispose();
        stuckSign.Dispose();
    }
}

// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Animating;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Graphics;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Draws everybody, what they throw, the mounds and the stink cloud.</summary>
internal sealed class FigurePainter : IDisposable
{
    private readonly FigureSheets sheets;
    private readonly FigureLook look;
    private readonly ThingPainter things;
    private readonly LightPainter light;
    private readonly Dictionary<string, AnimationPicture> pictures = [];

    /// <param name="sheets">The movements.</param>
    /// <param name="look">How everybody is drawn.</param>
    /// <param name="things">The pictures of the rings and shadows.</param>
    /// <param name="light">How much everybody shines in the dark.</param>
    /// <param name="graphics">The graphics card.</param>
    public FigurePainter(FigureSheets sheets, FigureLook look, ThingPainter things, LightPainter light, GraphicsDevice graphics)
    {
        this.sheets = sheets;
        this.look = look;
        this.things = things;
        this.light = light;

        foreach ((string name, AnimationSheet sheet) in sheets.All)
        {
            pictures.Add(name, new AnimationPicture(sheet, graphics));
        }
    }

    /// <summary>Draws somebody, with the ring that says whose side they are on.</summary>
    /// <param name="frame">The frame. It already uses the camera.</param>
    /// <param name="piece">Who it is.</param>
    /// <param name="corner">The lower left corner of the tiles that they cover in the picture.</param>
    /// <param name="height">How high above the ground they stand, in tiles.</param>
    /// <param name="pose">What they do.</param>
    /// <param name="isDone">Whether they can do nothing more in this turn, and stand still.</param>
    public void Draw(Frame frame, SeenPiece piece, Vector2 corner, float height, FigurePose pose, bool isDone)
    {
        Vector2 ground = corner + pose.Offset + new Vector2(0f, height);
        DrawRing(frame, piece, corner, ground, pose.Opacity);

        float brightness = isDone ? look.FinishedBrightness : 1f;
        Sprite sprite = pictures[sheets.GetFileName(piece.Kind)].CreateSprite(pose.Cell, GetFeet(piece.Kind.Size, ground));
        frame.Draw(sprite with
        {
            Layer = DrawLayer.Standing,
            Tint = new Color(brightness, brightness, brightness, pose.Opacity),
            Glow = light.People,
        });
    }

    /// <summary>Draws something that flies.</summary>
    public void DrawFlying(Frame frame, FigureActs.Effect effect, float seconds)
    {
        string name = effect.Thrown!;
        DrawMoving(frame, name, MovementNames.Get(MovementNames.Fly, effect.GetSide()), effect.GetPlace(), seconds, DrawLayer.Flying);
    }

    /// <summary>Draws something that moves on one place without end, such as a mound.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="sheet">The name of the file with its movements.</param>
    /// <param name="movement">The name of the movement, with the side.</param>
    /// <param name="middle">Its middle on the ground, in tiles.</param>
    /// <param name="seconds">For how long the battle has been in the picture.</param>
    /// <param name="layer">What it covers.</param>
    /// <param name="opacity">How much it covers what is behind it.</param>
    public void DrawMoving(Frame frame, string sheet, string movement, Vector2 middle, float seconds, int layer, float opacity = 1f)
    {
        SpriteAnimation animation = sheets.All[sheet][movement];
        int picture = (int)(seconds * (animation.FramesPerSecond ?? 0f)) % animation.FrameCount;
        frame.Draw(pictures[sheet].CreateSprite(animation.GetCell(picture), middle) with
        {
            Layer = layer,
            Tint = Color.White with { Alpha = opacity },
            Glow = light.People,
        });
    }

    /// <summary>Draws the small picture of whoever comes out of a hole next.</summary>
    public void DrawArrival(Frame frame, PieceKind kind, Vector2 feet)
    {
        AnimationSheet sheet = sheets.Get(kind);
        int cell = sheet[MovementNames.Get(MovementNames.Stand, GridDirection.Left)].GetCell(0);
        frame.Draw(pictures[sheets.GetFileName(kind)].CreateSprite(cell, feet, scale: look.ArrivalSize) with { Layer = DrawLayer.InSigns });
    }

    public void Dispose()
    {
        foreach (AnimationPicture picture in pictures.Values)
        {
            picture.Dispose();
        }
    }

    private Vector2 GetFeet(int size, Vector2 ground)
    {
        return ground + new Vector2(size / 2f, size == 1 ? look.FeetHeight : look.LargeFeetHeight);
    }

    private void DrawRing(Frame frame, SeenPiece piece, Vector2 corner, Vector2 ground, float opacity)
    {
        if (piece.Kind.Size > 1)
        {
            things.Draw(frame, "ring-raider-corners-large", corner, DrawLayer.Marks, opacity: opacity, glow: LightPainter.Marks);
            return;
        }

        Vector2 feet = GetFeet(piece.Kind.Size, ground);
        things.DrawSign(frame, "shadow", feet, DrawLayer.Marks, opacity);
        things.DrawSign(frame, piece.Side == Side.Villagers ? "ring-villager" : "ring-raider", feet, DrawLayer.Marks, opacity, LightPainter.Marks);
    }
}

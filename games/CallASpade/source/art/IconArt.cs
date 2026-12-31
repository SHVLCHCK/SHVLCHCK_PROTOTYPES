// 261228_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art;

/// <summary>Draws the icon of the game: a card with a shovel, in front of the back of another one, on the wood of the table.</summary>
/// <remarks>
/// It is pixel art like the game, but with fewer and larger pixels than a real card, because it is also shown very small in a list of files.
/// </remarks>
internal static class IconArt
{
    /// <summary>Each pixel of the art is a square of 16 by 16. The export command needs 1024 by 1024.</summary>
    private const int PixelSize = 16;

    private const int Width = 1024 / PixelSize;
    private const float CardWidth = 30f;
    private const float CardHeight = 42f;
    private const float CornerRadius = 4f;
    private const float LineWidth = 1.25f;
    private const float PaperWidth = 2.5f;

    private static readonly Color Wood = Palette.FromHex(0x8a5a34);
    private static readonly Color WoodLine = Palette.FromHex(0x6d4427);

    public static Image Draw()
    {
        PixelPicture picture = new(Width, Width);
        DrawTable(picture);
        DrawBack(picture, new Vector2(25f, 31f), degrees: -14f);
        DrawShovelCard(picture, new Vector2(38f, 33f), degrees: 8f);

        Image image = new(Width * PixelSize, Width * PixelSize);
        picture.CopyTo(image, 0, 0, PixelSize);
        return image;
    }

    private static void DrawTable(PixelPicture picture)
    {
        Shape table = Shapes.Box(2f, 2f, Width - 4f, Width - 4f, cornerRadius: 11f);
        picture.Fill(table, Palette.Night);
        picture.FillSolid(Shapes.Grow(table, -LineWidth), Palette.CreateRamp(Wood));

        Shape boards = Shapes.Together(Shapes.Box(4f, 18f, Width - 8f, 1f), Shapes.Box(4f, 34f, Width - 8f, 1f), Shapes.Box(4f, 50f, Width - 8f, 1f));
        picture.Fill(boards, WoodLine);
    }

    private static void DrawBack(PixelPicture picture, Vector2 middle, float degrees)
    {
        DrawPaper(picture, middle, degrees, Palette.Back);
        picture.Fill(Turn(Shapes.Ellipse(0f, 0f, 8f, 8f), middle, degrees), Palette.Honey);
    }

    private static void DrawShovelCard(PixelPicture picture, Vector2 middle, float degrees)
    {
        LandColors land = LandColors.SnowyEvening;
        Shape inside = DrawPaper(picture, middle, degrees, land.Sky[1]);
        picture.Fill(Shapes.Inside(inside, Turn(Shapes.Box(-CardWidth, 4f, CardWidth * 2f, CardHeight), middle, degrees)), land.Field);
        picture.Fill(Shapes.Inside(inside, Turn(Shapes.Ellipse(0f, 24f, 18f, 13f), middle, degrees)), land.Earth);

        // The blade stands in front of the earth, so that the shovel can be recognized in the smallest size.
        const float size = 31f;
        Shape handle = Shapes.Line(3.2f, new(0f, -0.42f * size), new(0f, 0.1f * size));
        Shape grip = Shapes.Line(3.6f, new(-0.17f * size, -0.44f * size), new(0.17f * size, -0.44f * size));
        Shape blade = Shapes.Polygon(new(-8f, 0f), new(8f, 0f), new(8f, 7f), new(4.5f, 12.5f), new(0f, 15.5f), new(-4.5f, 12.5f), new(-8f, 7f));
        picture.Fill(Turn(Shapes.Grow(Shapes.Together(handle, grip, blade), LineWidth), middle, degrees), Palette.Night);
        picture.FillSolid(Turn(Shapes.Together(handle, grip), middle, degrees), Palette.CreateRamp(Palette.EarthLight));
        picture.FillSolid(Turn(blade, middle, degrees), Palette.CreateRamp(Palette.Steel));
    }

    /// <summary>Draws an empty card and gives the part of it inside its edge of paper.</summary>
    private static Shape DrawPaper(PixelPicture picture, Vector2 middle, float degrees, Color ground)
    {
        Shape card = Shapes.Box(-CardWidth / 2f, -CardHeight / 2f, CardWidth, CardHeight, CornerRadius);
        Shape inside = Turn(Shapes.Grow(card, -PaperWidth), middle, degrees);
        picture.Fill(Turn(Shapes.Grow(card, LineWidth), middle, degrees), Palette.Night);
        picture.Fill(Turn(card, middle, degrees), Palette.Paper);
        picture.Fill(inside, ground);
        return inside;
    }

    /// <summary>Turns a shape that was drawn around 0, 0 clockwise, and puts it somewhere.</summary>
    private static Shape Turn(Shape shape, Vector2 middle, float degrees)
    {
        Matrix3x2 back = Matrix3x2.CreateRotation(-float.DegreesToRadians(degrees));
        return point => shape(Vector2.Transform(point - middle, back));
    }
}

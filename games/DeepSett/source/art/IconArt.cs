// 261226_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Art;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Art;

/// <summary>Draws the icon of the game: the giant honey badger looks out of its burrow.</summary>
/// <remarks>It has smooth edges and few parts, because the pixel art of the game is too small to see in a list of files.</remarks>
internal static class IconArt
{
    /// <summary>The export command needs exactly this size.</summary>
    private const int Size = 1024;

    private const float Middle = Size / 2f;
    private const float Margin = 64f;
    private const float RoundingRadius = 180f;
    private const float GrassHeight = 150f;
    private const float OutlineThickness = 14f;

    // The colors of the badger and the earth are close to those of the game, in art/figures/colors.json.
    private static readonly Color Grass = FromBytes(92, 150, 74);
    private static readonly Color Earth = FromBytes(138, 82, 36);
    private static readonly Color Pebble = FromBytes(180, 120, 58);
    private static readonly Color Dark = FromBytes(24, 16, 22);
    private static readonly Color Outline = FromBytes(15, 12, 20);
    private static readonly Color Fur = FromBytes(51, 46, 58);
    private static readonly Color Mantle = FromBytes(230, 224, 212);
    private static readonly Color Eye = FromBytes(240, 138, 36);
    private static readonly Color BrightEye = FromBytes(255, 214, 120);
    private static readonly Color Muzzle = FromBytes(92, 82, 98);
    private static readonly Color Nose = FromBytes(15, 12, 20);
    private static readonly Color Mouth = FromBytes(177, 58, 68);
    private static readonly Color Tooth = FromBytes(255, 250, 234);

    public static Image Draw()
    {
        Image image = new(Size, Size);
        Canvas canvas = new(image, 0, 0, Size);
        DrawBurrow(canvas);
        DrawHead(canvas);
        DrawFace(canvas);
        return image;
    }

    private static void DrawBurrow(Canvas canvas)
    {
        Shape square = Shapes.RoundedSquare(Margin, Margin, Size - (2f * Margin), RoundingRadius);
        canvas.Fill(square, Earth);
        canvas.Fill(Shapes.Inside(square, point => point.Y - Margin - GrassHeight), Grass);
        canvas.Fill(Shapes.Ellipse(150f, 330f, 40f, 28f), Pebble);
        canvas.Fill(Shapes.Ellipse(885f, 400f, 34f, 24f), Pebble);
        canvas.Fill(Shapes.Ellipse(150f, 800f, 32f, 24f), Pebble);
        canvas.Fill(Shapes.Ellipse(872f, 820f, 42f, 30f), Pebble);
        canvas.Fill(Shapes.Inside(square, Shapes.Ellipse(Middle, 610f, 375f, 385f)), Dark);
    }

    /// <summary>A honey badger is dark below and light above, with a straight edge between the two just over its eyes.</summary>
    private static void DrawHead(Canvas canvas)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            canvas.FillWithOutline(Shapes.Circle(Middle + (side * 235f), 445f, 62f), Fur, Outline, OutlineThickness);
        }

        Shape head = Shapes.Together(
            Shapes.Ellipse(Middle, 560f, 290f, 245f),
            Shapes.Ellipse(Middle, 700f, 190f, 185f));
        canvas.FillWithOutline(head, Fur, Outline, OutlineThickness);

        // The lower edge of the light fur hangs a little in the middle.
        canvas.Fill(Shapes.Inside(head, Shapes.Ellipse(Middle, 330f, 420f, 190f)), Mantle);
    }

    private static void DrawFace(Canvas canvas)
    {
        canvas.Fill(Shapes.Ellipse(Middle, 735f, 135f, 105f), Muzzle);

        foreach (float side in new[] { -1f, 1f })
        {
            canvas.FillWithOutline(Shapes.Ellipse(Middle + (side * 135f), 590f, 50f, 42f), Eye, Outline, OutlineThickness);
            canvas.Fill(Shapes.Circle(Middle + (side * 125f), 594f, 20f), Outline);
            canvas.Fill(Shapes.Circle(Middle + (side * 125f) - 14f, 578f, 10f), BrightEye);

            // The brows go down toward the nose, which makes it look angry.
            canvas.Fill(Shapes.Line(Middle + (side * 205f), 520f, Middle + (side * 75f), 566f, thickness: 34f), Outline);
        }

        canvas.FillWithOutline(Shapes.Ellipse(Middle, 805f, 88f, 48f), Mouth, Outline, OutlineThickness);

        foreach (float side in new[] { -1f, 1f })
        {
            canvas.Fill(
                Shapes.Polygon(
                    new Vector2(Middle + (side * 66f), 772f),
                    new Vector2(Middle + (side * 26f), 764f),
                    new Vector2(Middle + (side * 44f), 830f)),
                Tooth);
        }

        canvas.Fill(Shapes.Ellipse(Middle, 690f, 68f, 46f), Nose);
        canvas.Fill(Shapes.Ellipse(Middle - 20f, 674f, 20f, 11f), Muzzle);
    }

    private static Color FromBytes(byte red, byte green, byte blue)
    {
        return new Color(red / 255f, green / 255f, blue / 255f);
    }
}

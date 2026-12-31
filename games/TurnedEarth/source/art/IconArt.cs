// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Art;
using Shvlchck.Graphics;

namespace Shvlchck.Games.TurnedEarth.Art;

/// <summary>Draws the icon of the game: a shovel that has just turned one tile of a meadow into a ditch.</summary>
/// <remarks>It has smooth edges and few parts, because the pixel art of the game is too small to see in a list of files.</remarks>
internal static class IconArt
{
    /// <summary>The export command needs exactly this size.</summary>
    private const int Size = 1024;

    private const float Margin = 64f;
    private const float RoundingRadius = 180f;
    private const int TilesInRow = 3;
    private const float TileSize = (Size - (2f * Margin)) / TilesInRow;
    private const float OutlineThickness = 14f;

    private static readonly Color Grass = FromBytes(98, 156, 78);
    private static readonly Color LightGrass = FromBytes(120, 176, 92);
    private static readonly Color Earth = FromBytes(138, 82, 36);
    private static readonly Color LightEarth = FromBytes(180, 120, 58);
    private static readonly Color Ditch = FromBytes(54, 32, 24);
    private static readonly Color Outline = FromBytes(20, 14, 20);
    private static readonly Color Wood = FromBytes(204, 146, 82);
    private static readonly Color DarkWood = FromBytes(150, 98, 52);
    private static readonly Color Steel = FromBytes(200, 208, 218);
    private static readonly Color DarkSteel = FromBytes(140, 150, 166);

    // The shovel goes from the grip at the upper right to the tip in the ditch.
    private static readonly Vector2 Grip = new(815f, 205f);
    private static readonly Vector2 Tip = new(330f, 690f);
    private static readonly Vector2 Along = Vector2.Normalize(Tip - Grip);
    private static readonly Vector2 Across = new(-Along.Y, Along.X);

    public static Image Draw()
    {
        Image image = new(Size, Size);
        Canvas canvas = new(image, 0, 0, Size);
        DrawTiles(canvas);
        DrawHeap(canvas);
        DrawShovel(canvas);
        return image;
    }

    private static void DrawTiles(Canvas canvas)
    {
        Shape square = Shapes.RoundedSquare(Margin, Margin, Size - (2f * Margin), RoundingRadius);
        canvas.Fill(square, Grass);

        for (int index = 1; index < TilesInRow * TilesInRow; index += 2)
        {
            canvas.Fill(Shapes.Inside(square, CreateTile(index % TilesInRow, index / TilesInRow, space: 0f)), LightGrass);
        }

        // The dug tile is in the lower left, and its rim shows the earth.
        canvas.Fill(Shapes.Inside(square, CreateTile(column: 0, rowFromTop: 2, space: 0f)), Earth);
        canvas.Fill(Shapes.Inside(square, CreateTile(column: 0, rowFromTop: 2, space: 34f)), Ditch);
    }

    /// <summary>What came out of the ditch lies on the tile beside it.</summary>
    private static void DrawHeap(Canvas canvas)
    {
        Shape heap = Shapes.Together(
            Shapes.Line(570f, 835f, 830f, 835f, thickness: 140f),
            Shapes.Ellipse(660f, 780f, 125f, 95f),
            Shapes.Ellipse(750f, 800f, 95f, 75f));
        canvas.FillWithOutline(heap, Earth, Outline, OutlineThickness);
        canvas.Fill(Shapes.Ellipse(640f, 755f, 62f, 38f), LightEarth);
        canvas.Fill(Shapes.Ellipse(765f, 795f, 36f, 22f), LightEarth);
        canvas.Fill(Shapes.Ellipse(600f, 850f, 30f, 18f), LightEarth);
    }

    private static void DrawShovel(Canvas canvas)
    {
        Vector2 bladeTop = At(along: 390f, across: 0f);
        canvas.FillWithOutline(CreateLine(Grip, bladeTop, thickness: 54f), Wood, Outline, OutlineThickness);
        canvas.Fill(CreateLine(At(20f, 14f), At(385f, 14f), thickness: 16f), DarkWood);
        canvas.FillWithOutline(CreateLine(At(0f, -90f), At(0f, 90f), thickness: 64f), Wood, Outline, OutlineThickness);

        Shape blade = Shapes.Polygon(
            At(375f, -118f), At(375f, 118f), At(560f, 112f), At(640f, 66f), At(690f, 0f), At(640f, -66f), At(560f, -112f));
        canvas.FillWithOutline(blade, Steel, Outline, OutlineThickness);
        canvas.Fill(Shapes.Polygon(At(385f, 14f), At(385f, 108f), At(556f, 102f), At(632f, 60f), At(672f, 8f)), DarkSteel);
        canvas.FillWithOutline(CreateLine(At(365f, 0f), At(440f, 0f), thickness: 66f), DarkSteel, Outline, OutlineThickness);
    }

    /// <summary>Gives a place on the shovel.</summary>
    /// <param name="along">How far it is from the grip toward the tip.</param>
    /// <param name="across">How far it is beside the middle of the handle.</param>
    private static Vector2 At(float along, float across)
    {
        return Grip + (Along * along) + (Across * across);
    }

    private static Shape CreateLine(Vector2 from, Vector2 to, float thickness)
    {
        return Shapes.Line(from.X, from.Y, to.X, to.Y, thickness);
    }

    private static Shape CreateTile(int column, int rowFromTop, float space)
    {
        float left = Margin + (column * TileSize) + space;
        float top = Margin + (rowFromTop * TileSize) + space;
        float right = left + TileSize - (2f * space);
        float bottom = top + TileSize - (2f * space);
        return Shapes.Polygon(new Vector2(left, top), new Vector2(right, top), new Vector2(right, bottom), new Vector2(left, bottom));
    }

    private static Color FromBytes(byte red, byte green, byte blue)
    {
        return new Color(red / 255f, green / 255f, blue / 255f);
    }
}

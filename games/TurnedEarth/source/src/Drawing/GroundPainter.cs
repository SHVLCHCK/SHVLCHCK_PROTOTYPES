// 261227_code
// 261227_documentation
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Graphics;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Draws the ground, the ditches in it and the walls of one place, as far as a side knows them.</summary>
/// <remarks>The patterns go on over several tiles. Where a ground ends, each quarter of a tile gets the pattern that fits its edge.</remarks>
internal sealed class GroundPainter : IDisposable
{
    private const int HalvesPerTile = 2;

    private static readonly int CaseCount = Enum.GetValues<QuarterCase>().Length;

    private readonly GroundPicturesFile file;
    private readonly LookFile look;
    private readonly WorldPicture picture;
    private readonly SeenDitches ditches = new();
    private readonly GroundLayout ditchLayout;
    private readonly int patternTiles;
    private readonly int groundTiles;
    private readonly int tileSize;
    private readonly int patternSize;
    private readonly int quarterSize;
    private readonly int wallPixels;
    private PlacePictures place;
    private SeenGrounds grounds;
    private GroundLayout groundLayout;

    /// <param name="data">The game's data.</param>
    /// <param name="file">Where everything is in the picture.</param>
    /// <param name="look">What the grounds look like.</param>
    /// <param name="firstPlace">The place of the first battle.</param>
    /// <param name="grayShines">How much of its brightness something gray keeps in the dark, from 0 to 1.</param>
    /// <param name="graphics">The graphics card.</param>
    /// <exception cref="ShvlchckException">Thrown when the picture has a mistake.</exception>
    public GroundPainter(GameData data, GroundPicturesFile file, LookFile look, PlaceLook firstPlace, float grayShines, GraphicsDevice graphics)
    {
        this.file = file;
        this.look = look;
        ditchLayout = new GroundLayout(ditches);
        patternTiles = file.PatternTiles;
        groundTiles = file.GroundTiles;
        tileSize = file.PixelsPerTile;
        patternSize = patternTiles * tileSize;
        quarterSize = tileSize / HalvesPerTile;
        wallPixels = (int)MathF.Round(look.WallHeight * tileSize);
        picture = new WorldPicture(data, GroundPicturesFile.FileName, file.Picture, tileSize, grayShines, graphics);
        file.Places.Values.ToList().ForEach(CheckRegions);
        GoTo(firstPlace);
    }

    /// <summary>Draws another place from now on.</summary>
    [MemberNotNull(nameof(place), nameof(grounds), nameof(groundLayout))]
    public void GoTo(PlaceLook newPlace)
    {
        place = file.Places[newPlace.Pictures];
        grounds = new SeenGrounds(look.Grounds, newPlace.UsualGround);
        groundLayout = new GroundLayout(grounds);
    }

    /// <summary>Uses what a side knows for everything that is drawn next.</summary>
    public void Use(SideView view)
    {
        grounds.View = view;
        ditches.View = view;
    }

    /// <summary>Draws the ground of a tile, with a ditch in it.</summary>
    /// <param name="frame">The frame. It already uses the camera.</param>
    /// <param name="column">The column.</param>
    /// <param name="row">The row.</param>
    /// <param name="waterPicture">Which picture of moving water shows. It can be any number.</param>
    /// <param name="isGray">Whether nobody sees the tile now.</param>
    public void DrawGround(Frame frame, int column, int row, int waterPicture, bool isGray)
    {
        PixelRegion usual = FindTile(place.Ground.X, place.Ground.Y, column, row, groundTiles);
        picture.Draw(frame, usual, new Vector2(column, row), DrawLayer.Ground, isGray);
        DrawLaid(frame, groundLayout, column, row, waterPicture, DrawLayer.Ground, isGray);
        DrawLaid(frame, ditchLayout, column, row, waterPicture, DrawLayer.Earth, isGray);
    }

    /// <summary>Says whether the side knows a wall at a tile.</summary>
    public bool IsWall(int column, int row)
    {
        return groundLayout.IsWall(column, row);
    }

    /// <summary>
    /// Draws the front of a wall and its upper side above it. Walls are lower than people, so that whoever stands behind one can be seen.
    /// </summary>
    public void DrawWall(Frame frame, int column, int row, bool isGray)
    {
        for (int half = 0; half < HalvesPerTile; half++)
        {
            int side = half == 0 ? -1 : 1;
            int pattern = groundLayout.IsWall(column + side, row) ? 0 : 1;
            int x = place.WallFront.X + (pattern * patternSize) + (((Repeat(column, patternTiles) * HalvesPerTile) + half) * quarterSize);
            PixelRegion region = new(x, place.WallFront.Y + tileSize - wallPixels, quarterSize, wallPixels);
            picture.Draw(frame, region, new Vector2(column + (half * 0.5f), row), DrawLayer.Standing, isGray);
        }

        Vector2 topCorner = new(column, row + ((float)wallPixels / tileSize));

        for (int index = 0; index < TileQuarter.All.Count; index++)
        {
            TileQuarter quarter = TileQuarter.All[index];
            QuarterCase edges = groundLayout.FindCaseOfWall(column, row, quarter);
            DrawQuarter(frame, FindPattern(place.WallTop.X, place.WallTop.Y, edges, column, row), quarter, topCorner, DrawLayer.Standing, isGray);
        }
    }

    public void Dispose()
    {
        picture.Dispose();
    }

    private void DrawLaid(Frame frame, GroundLayout layout, int column, int row, int waterPicture, int layer, bool isGray)
    {
        if (layout.GetGround(column, row) is not string ground)
        {
            return;
        }

        LaidGroundPictures pictures = place.Marks[ground];
        int y = pictures.Y + (waterPicture % pictures.Pictures * patternSize);

        for (int index = 0; index < TileQuarter.All.Count; index++)
        {
            TileQuarter quarter = TileQuarter.All[index];
            QuarterCase edges = layout.FindCaseOfGround(ground, column, row, quarter);
            DrawQuarter(frame, FindPattern(pictures.X, y, edges, column, row), quarter, new Vector2(column, row), layer, isGray);
        }
    }

    /// <summary>Finds the part that a tile shows of the pattern for some edges. The five patterns are beside each other.</summary>
    private PixelRegion FindPattern(int x, int y, QuarterCase edges, int column, int row)
    {
        return FindTile(x + ((int)edges * patternSize), y, column, row, patternTiles);
    }

    private void DrawQuarter(Frame frame, PixelRegion tile, TileQuarter quarter, Vector2 lowerLeft, int layer, bool isGray)
    {
        PixelRegion region = new(
            tile.X + (quarter.IsRight ? quarterSize : 0), tile.Y + (quarter.IsUpper ? 0 : quarterSize), quarterSize, quarterSize);
        Vector2 inTile = new(quarter.IsRight ? 0.5f : 0f, quarter.IsUpper ? 0.5f : 0f);
        picture.Draw(frame, region, lowerLeft + inTile, layer, isGray);
    }

    /// <summary>Finds the part of a pattern that a tile shows. Rows count up, and pixels down.</summary>
    private PixelRegion FindTile(int x, int y, int column, int row, int tilesOfPattern)
    {
        int tilesDown = tilesOfPattern - 1 - Repeat(row, tilesOfPattern);
        return new PixelRegion(x + (Repeat(column, tilesOfPattern) * tileSize), y + (tilesDown * tileSize), tileSize, tileSize);
    }

    private static int Repeat(int place, int length)
    {
        int rest = place % length;
        return rest < 0 ? rest + length : rest;
    }

    private void CheckRegions(PlacePictures place)
    {
        int width = CaseCount * patternSize;
        picture.Check("ground", new PixelRegion(place.Ground.X, place.Ground.Y, groundTiles * tileSize, groundTiles * tileSize));
        picture.Check("wallTop", new PixelRegion(place.WallTop.X, place.WallTop.Y, width, patternSize));
        picture.Check("wallFront", new PixelRegion(place.WallFront.X, place.WallFront.Y, HalvesPerTile * patternSize, tileSize));

        foreach ((string name, LaidGroundPictures ground) in place.Marks)
        {
            picture.Check(name, new PixelRegion(ground.X, ground.Y, width, ground.Pictures * patternSize));
        }
    }
}

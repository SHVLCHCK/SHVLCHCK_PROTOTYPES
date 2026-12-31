// 261226_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Shows what decides where everybody can walk and who hits whom, for whoever makes the game.</summary>
/// <param name="look">The colors.</param>
/// <param name="rules">The numbers of the fight, which say how large everything is.</param>
/// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
/// <param name="rectangles">What draws the boxes.</param>
internal sealed class BoxPainter(BoxesLook look, RunRules rules, int pixelsPerTile, PlainRectangles rectangles)
{
    /// <param name="frame">The frame. It already uses the camera.</param>
    /// <param name="visible">The tiles that the picture shows.</param>
    /// <param name="run">Who is where.</param>
    /// <param name="blend">How far the picture is between the last two steps.</param>
    public void Draw(Frame frame, TileRange visible, AreaRun run, float blend)
    {
        DrawSolidTiles(frame, visible, run.Area);
        DrawSwing(frame, run.Hero, GetPlace(run.Hero.Walker, blend) - run.Hero.Walker.Feet);
        Fill(frame, GroundBox.At(GetPlace(run.Hero.Walker, blend), rules.Walk.Box), run.Hero.CanBeHurt ? look.Hero : look.SafeHero);

        for (int index = 0; index < run.Enemies.All.Count; index++)
        {
            DrawEnemy(frame, run.Enemies.All[index], blend);
        }

        if (run.Badger is { IsDrivenOff: false } badger)
        {
            DrawBadger(frame, badger, blend);
        }

        for (int index = 0; index < run.Clouds.All.Count; index++)
        {
            StinkCloud cloud = run.Clouds.All[index];
            Color color = run.Clouds.GetGrowth(cloud) >= 1f ? look.Attack : look.Enemy;
            DrawCircle(frame, cloud.Place, run.Clouds.Tiles, color);
        }

        for (int index = 0; index < run.Spits.All.Count; index++)
        {
            Fill(frame, run.Spits.GetBox(run.Spits.All[index]), look.Attack);
        }
    }

    private static Vector2 GetPlace(Walker walker, float blend)
    {
        return Vector2.Lerp(walker.PreviousFeet, walker.Feet, blend);
    }

    private void DrawSolidTiles(Frame frame, TileRange visible, Area area)
    {
        for (int column = visible.FirstColumn; column <= visible.LastColumn; column++)
        {
            for (int row = visible.FirstRow; row <= visible.LastRow; row++)
            {
                if (area.Map.Contains(column, row) && area.Map.GetShape(column, row) == TileShape.Solid)
                {
                    rectangles.Fill(frame, new Vector2(column, row), Vector2.One, look.Solid, DrawLayer.Boxes);
                }
            }
        }
    }

    private void DrawEnemy(Frame frame, Enemy enemy, float blend)
    {
        CommonEnemyRules common = rules.Enemies.GetCommon(enemy.Kind);
        GroundBox box = GroundBox.At(GetPlace(enemy.Walker, blend), common.Walk.Box);
        bool isHurting = enemy.State == EnemyState.Attacking;
        Fill(frame, isHurting ? box.Grow(common.Attack.TilesOfReach) : box, isHurting ? look.Attack : look.Enemy);
    }

    private void DrawBadger(Frame frame, Badger badger, float blend)
    {
        Vector2 shift = Vector2.Lerp(badger.PreviousFeet, badger.Feet, blend) - badger.Feet;
        GroundBox box = new(badger.Box.LowerLeft + shift, badger.Box.UpperRight + shift);

        if (badger.State == BadgerState.Bursting)
        {
            DrawCircle(frame, box.Middle, badger.TilesOfBurst, look.Attack);
        }

        bool isCharging = badger.State == BadgerState.Charging;
        Fill(frame, isCharging ? box.Grow(badger.TilesOfReach) : box, isCharging ? look.Attack : look.Enemy);
    }

    private void DrawCircle(Frame frame, Vector2 middle, float radius, Color color)
    {
        float rowHeight = 1f / pixelsPerTile;
        int rows = (int)(radius * pixelsPerTile);

        for (int row = -rows; row < rows; row++)
        {
            float up = (row + 0.5f) * rowHeight;
            float halfWidth = MathF.Sqrt((radius * radius) - (up * up));
            Vector2 lowerLeft = middle + new Vector2(-halfWidth, row * rowHeight);
            rectangles.Fill(frame, lowerLeft, new Vector2(2f * halfWidth, rowHeight), color, DrawLayer.Boxes);
        }
    }

    /// <summary>Draws the round area as rows that are one pixel high.</summary>
    private void DrawSwing(Frame frame, Hero hero, Vector2 shift)
    {
        SwingArea swing = hero.SwingArea;
        Color color = hero.IsBladeHitting ? look.HittingSwing : look.Swing;
        float rowHeight = 1f / pixelsPerTile;
        int rows = (int)MathF.Ceiling(swing.Reach * pixelsPerTile);

        for (int row = -rows; row < rows; row++)
        {
            float up = (row + 0.5f) * rowHeight;

            if (MathF.Abs(up) >= swing.Reach || (swing.Ahead.Y != 0f && up * swing.Ahead.Y < -swing.Behind))
            {
                continue;
            }

            float halfWidth = MathF.Sqrt((swing.Reach * swing.Reach) - (up * up));
            float left = swing.Ahead.X > 0f ? -MathF.Min(swing.Behind, halfWidth) : -halfWidth;
            float right = swing.Ahead.X < 0f ? MathF.Min(swing.Behind, halfWidth) : halfWidth;
            Vector2 lowerLeft = swing.Middle + shift + new Vector2(left, row * rowHeight);
            rectangles.Fill(frame, lowerLeft, new Vector2(right - left, rowHeight), color, DrawLayer.Boxes);
        }
    }

    private void Fill(Frame frame, in GroundBox box, Color color)
    {
        rectangles.Fill(frame, box.LowerLeft, box.Size, color, DrawLayer.Boxes);
    }
}

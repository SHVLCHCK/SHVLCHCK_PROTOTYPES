// 261227_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Graphics;
using Shvlchck.Particles;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Draws an area in a slanted view: the ground from above, and everything that stands on it from the front.</summary>
internal sealed class AreaPainter : IDisposable
{
    /// <summary>A wall is one tile high, so it reaches as far up.</summary>
    private const int TilesOfWall = 1;

    private readonly Area area;
    private readonly GroundPainter ground;
    private readonly ThingPainter things;
    private readonly FighterPainter fighters;
    private readonly BystanderPainter bystanders;
    private readonly BadgerPainter? badgerPainter;
    private readonly DrawOrder<StandingThing> standing = new();
    private readonly SpriteSheet plainSquare;

    /// <param name="data">The game's data.</param>
    /// <param name="files">The area, and how everything looks.</param>
    /// <param name="fighters">What draws the hero and the enemies. It belongs to somebody else.</param>
    /// <param name="times">How many steps make one second.</param>
    /// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
    /// <param name="graphics">The graphics card.</param>
    /// <param name="plainSquare">One white pixel, which becomes each square of dust.</param>
    /// <exception cref="ShvlchckException">Thrown when a picture has a mistake.</exception>
    public AreaPainter(
        GameData data,
        GameFiles files,
        FighterPainter fighters,
        StepTimes times,
        int pixelsPerTile,
        GraphicsDevice graphics,
        SpriteSheet plainSquare)
    {
        this.plainSquare = plainSquare;
        area = files.Area;
        this.fighters = fighters;
        ground = new GroundPainter(data, files.Pictures.Grounds, area, pixelsPerTile, graphics);
        things = new ThingPainter(data, files.Pictures.Things, pixelsPerTile, graphics);
        bystanders = new BystanderPainter(files.Look, files.Figures, pixelsPerTile, graphics);
        badgerPainter = files.Figures.Badger is BadgerFigures figures
            ? new BadgerPainter(files.Look, figures, times, pixelsPerTile, graphics)
            : null;
    }

    /// <summary>Finds the tiles that a picture shows.</summary>
    public static TileRange FindVisibleTiles(Frame frame, Camera camera)
    {
        GroundBox view = FindView(frame, camera);

        // One more on each side, because the engine moves the view to whole pixels.
        return TileRange.Find(view.LowerLeft, view.UpperRight).Grow(1);
    }

    private static GroundBox FindView(Frame frame, Camera camera)
    {
        Vector2 middle = new(camera.Target.X, camera.Target.Y);
        Vector2 halfView = camera.GetViewSize(frame.ScreenSize) / 2f;
        return new GroundBox(middle - halfView, middle + halfView);
    }

    /// <param name="frame">The frame. It already uses the camera.</param>
    /// <param name="camera">The camera, which decides what the picture shows.</param>
    /// <param name="run">Who is where.</param>
    /// <param name="hero">What the hero does.</param>
    /// <param name="others">What everybody else does.</param>
    /// <param name="effects">The dust, earth and sparks that fly.</param>
    /// <param name="blend">How far the picture is between the last two steps.</param>
    public void Draw(
        Frame frame, Camera camera, AreaRun run, HeroAnimator hero, AreaAnimator others, ParticleCloud effects, float blend)
    {
        TileRange visible = FindVisibleTiles(frame, camera);
        ground.DrawGround(frame, visible, others.WaterPicture);
        standing.Clear();

        // Something below the picture can reach up into it.
        ListWalls(visible.Grow(TilesOfWall));
        ListThings(frame, run.Area, visible.Grow(things.MostTilesAround));
        ListFighters(run, blend);
        ListBystanders(others, blend);
        ListBadger(run, blend);
        ListEffects(effects);
        standing.Sort();

        for (int index = 0; index < standing.Count; index++)
        {
            StandingThing thing = standing[index];

            switch (thing.Kind)
            {
                case ThingKind.Wall:
                    ground.DrawWall(frame, thing.Column, thing.Row);
                    break;

                case ThingKind.Thing:
                    things.DrawStanding(frame, run.Area.GetShownMark(thing.Column, thing.Row)!, thing.Column, thing.Row);
                    break;

                case ThingKind.Hero:
                    fighters.DrawHero(frame, run.Hero, hero, thing.Feet, blend);
                    break;

                case ThingKind.Enemy:
                    Enemy enemy = run.Enemies.All[thing.Index];
                    fighters.DrawEnemy(frame, enemy, others.Get(enemy), thing.Feet, blend);
                    break;

                case ThingKind.Spit:
                    fighters.DrawSpit(frame, thing.Feet);
                    break;

                case ThingKind.Badger:
                    badgerPainter?.DrawBadger(frame, FindView(frame, camera), run.Badger!, others.Badger!, thing.Feet, blend);
                    break;

                case ThingKind.Cloud:
                    badgerPainter?.DrawCloud(frame, run.Clouds.All[thing.Index], run.Clouds, others.Badger!, blend);
                    break;

                case ThingKind.Villager:
                    bystanders.DrawVillager(frame, others.Villagers[thing.Index]);
                    break;

                case ThingKind.Honeyguide:
                    bystanders.DrawHoneyguide(frame, others.Honeyguides[thing.Index], blend);
                    break;

                case ThingKind.Particle:
                    frame.Draw(effects.CreateSprite(thing.Index, plainSquare, blend) with { Layer = DrawLayer.Standing });
                    break;
            }
        }
    }

    public void Dispose()
    {
        ground.Dispose();
        things.Dispose();
        bystanders.Dispose();
        badgerPainter?.Dispose();
    }

    private void ListWalls(TileRange range)
    {
        for (int column = range.FirstColumn; column <= range.LastColumn; column++)
        {
            for (int row = range.FirstRow; row <= range.LastRow; row++)
            {
                if (ground.IsWall(column, row))
                {
                    standing.Add(StandingThing.OfTile(ThingKind.Wall, column, row), row);
                }
            }
        }
    }

    /// <summary>
    /// Lists what stands there, in the area as it is now, with what she has dug and opened. What lies flat is drawn right away, because it
    /// covers only the ground.
    /// </summary>
    private void ListThings(Frame frame, Area asItIs, TileRange range)
    {
        for (int column = range.FirstColumn; column <= range.LastColumn; column++)
        {
            for (int row = range.FirstRow; row <= range.LastRow; row++)
            {
                if (asItIs.GetShownMark(column, row) is not string mark)
                {
                    continue;
                }

                if (things.IsStanding(mark))
                {
                    standing.Add(StandingThing.OfTile(ThingKind.Thing, column, row), row);
                }
                else
                {
                    things.DrawFlat(frame, mark, column, row);
                }
            }
        }
    }

    private void ListFighters(AreaRun run, float blend)
    {
        AddFighter(ThingKind.Hero, run.Hero.Walker, index: 0, blend);

        for (int index = 0; index < run.Enemies.All.Count; index++)
        {
            AddFighter(ThingKind.Enemy, run.Enemies.All[index].Walker, index, blend);
        }

        for (int index = 0; index < run.Spits.All.Count; index++)
        {
            Spit spit = run.Spits.All[index];
            Add(ThingKind.Spit, index, Vector2.Lerp(spit.PreviousPlace, spit.Place, blend));
        }
    }

    private void ListBystanders(AreaAnimator others, float blend)
    {
        for (int index = 0; index < others.Villagers.Count; index++)
        {
            Add(ThingKind.Villager, index, others.Villagers[index].Ground);
        }

        for (int index = 0; index < others.Honeyguides.Count; index++)
        {
            HoneyguideAnimator bird = others.Honeyguides[index];
            Add(ThingKind.Honeyguide, index, BirdPlace.Lerp(bird.PreviousPlace, bird.Place, blend).Ground);
        }
    }

    private void ListBadger(AreaRun run, float blend)
    {
        if (run.Badger is not { IsDrivenOff: false } badger)
        {
            return;
        }

        Add(ThingKind.Badger, index: 0, Vector2.Lerp(badger.PreviousFeet, badger.Feet, blend));

        for (int index = 0; index < run.Clouds.All.Count; index++)
        {
            Add(ThingKind.Cloud, index, run.Clouds.All[index].Place);
        }
    }

    private void ListEffects(ParticleCloud effects)
    {
        for (int index = 0; index < effects.Count; index++)
        {
            Add(ThingKind.Particle, index, ParticleCloud.GetGround(effects.Particles[index].Position));
        }
    }

    private void AddFighter(ThingKind kind, Walker walker, int index, float blend)
    {
        Add(kind, index, Vector2.Lerp(walker.PreviousFeet, walker.Feet, blend));
    }

    private void Add(ThingKind kind, int index, Vector2 feet)
    {
        standing.Add(new StandingThing(kind, index, feet, Column: 0, Row: 0), feet.Y);
    }

    /// <summary>Something that stands on the ground.</summary>
    /// <param name="Kind">What it is.</param>
    /// <param name="Index">Which one of its kind it is. A wall and a thing have a tile instead.</param>
    /// <param name="Feet">Where its feet are, in tiles.</param>
    /// <param name="Column">The tile of a wall or a thing.</param>
    /// <param name="Row">The row of that tile.</param>
    private readonly record struct StandingThing(ThingKind Kind, int Index, Vector2 Feet, int Column, int Row)
    {
        public static StandingThing OfTile(ThingKind kind, int column, int row)
        {
            return new StandingThing(kind, Index: 0, Feet: default, column, row);
        }
    }

    private enum ThingKind
    {
        Wall,
        Thing,
        Hero,
        Enemy,
        Spit,
        Badger,
        Cloud,
        Villager,
        Honeyguide,
        Particle,
    }
}

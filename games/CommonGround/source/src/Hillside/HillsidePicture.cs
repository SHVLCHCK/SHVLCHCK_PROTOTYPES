// 261230_code
// 261230_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Enemies;
using Shvlchck.FightViews;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Graphics;
using Shvlchck.MapViews;

namespace Shvlchck.Games.CommonGround.Hillside;

/// <summary>Draws the hillside. It only watches the rules and never changes them.</summary>
internal sealed class HillsidePicture : IDisposable
{
    private const string GroundFileName = "side/ground.json";
    private const string HeartsFileName = "hearts.json";
    private const string BossBarFileName = "boss-bar.json";

    private readonly HillsideField field;
    private readonly int stepsPerSecond;
    private readonly ScrollingBackground background;
    private readonly SideGround ground;
    private readonly SideHeroPicture hero;
    private readonly SideFigurePictures goalPictures;
    private readonly SideEnemyPictures enemies;
    private readonly AttackPicture attacks;
    private readonly HeartsPicture hearts;
    private readonly BossBar bossBar;

    /// <summary>What shows the boxes of the rules, or null when nobody asked for it.</summary>
    private readonly FightView? boxes;
    private readonly LevelCamera camera;
    private SideFigure goal;
    private SideFigure restingPlace;
    private int shownRun;

    public HillsidePicture(CornerTools tools, HillsideField field, HillsideLook look)
    {
        this.field = field;
        stepsPerSecond = tools.StepsPerSecond;
        ground = new SideGround(tools.Data, GroundFileName, field.Map, tools.Graphics);
        background = FarPicture.LoadAll(tools.Data, look.Background, look.Attacks.PixelsPerTile, tools.Graphics);
        hero = new SideHeroPicture(tools.Data, look.Hero, field.Moves, tools.Graphics, stepsPerSecond, HillsideField.Throw);
        goalPictures = new SideFigurePictures(tools.Data, look.Goal, tools.Graphics);
        enemies = new SideEnemyPictures(tools.Data, look.Enemies, HillsideLook.FileName, tools.Graphics, stepsPerSecond);
        attacks = new AttackPicture(look.Attacks, HillsideLook.FileName);
        hearts = new HeartsPicture(tools.Data, HeartsFileName, tools.Graphics);
        bossBar = new BossBar(tools.Data, BossBarFileName, tools.Graphics);
        boxes = tools.ShowsBoxes ? new FightView() : null;
        goal = new SideFigure(goalPictures, stepsPerSecond);
        restingPlace = new SideFigure(goalPictures, stepsPerSecond);
        shownRun = field.RunNumber;

        Camera view = new() { ViewHeight = look.ViewTilesHigh, MinimumViewWidth = look.ViewTilesWide };
        camera = new LevelCamera(look.Camera, view, new Vector2(field.Map.Columns, field.Map.Rows), field.Hero.Feet, stepsPerSecond);
    }

    /// <summary>Follows a step of the rules.</summary>
    public void Step(ScreenSize screen)
    {
        if (shownRun != field.RunNumber)
        {
            shownRun = field.RunNumber;
            enemies.Clear();
            hero.Restart();
            goal = new SideFigure(goalPictures, stepsPerSecond);
            restingPlace = new SideFigure(goalPictures, stepsPerSecond);
            camera.JumpTo(field.Hero.Feet);
        }

        hero.Step(field.Hero, field.Character.Speed, field.Character.WalkedDistance, field.Character.HasLanded);
        goal.Step(field.HasReachedGoal ? SidePose.Rise : SidePose.Stand, 0f);
        restingPlace.Step(field.HasRested ? SidePose.Rise : SidePose.Stand, 0f);

        foreach (Enemy enemy in field.Enemies.All)
        {
            enemies.Step(enemy);
        }

        camera.Follow(field.Hero.Feet, screen, field.Character.IsOnGround);
    }

    public void Draw(Frame frame, float blend)
    {
        Camera view = camera.GetCamera(blend, frame.ScreenSize);
        frame.Clear(background.Air);
        frame.UseCamera(view);
        background.Draw(frame, view, MapLayers.FarPictures);
        ground.Draw(frame, TilesInView.Find(view, frame.ScreenSize));
        goalPictures.Draw(frame, goal, field.Goal, blend);
        goalPictures.Draw(frame, restingPlace, field.RestingPlace, blend);
        enemies.Draw(frame, field.Enemies.All, blend);
        hero.Draw(frame, field.Hero, blend);
        attacks.Draw(frame, field.Fight, blend);
        boxes?.Draw(frame, field.Fight);
        hearts.Draw(frame, field.Hero.Health, field.Hero.MostHealth);
        bossBar.Draw(frame, field.Enemies);
    }

    public void Dispose()
    {
        background.Dispose();
        ground.Dispose();
        hero.Dispose();
        goalPictures.Dispose();
        enemies.Dispose();
        hearts.Dispose();
        bossBar.Dispose();
    }
}

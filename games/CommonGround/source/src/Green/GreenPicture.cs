// 261230_code
// 261230_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Enemies;
using Shvlchck.FightViews;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Graphics;
using Shvlchck.MapViews;

namespace Shvlchck.Games.CommonGround.Green;

/// <summary>Draws the green. It only watches the rules and never changes them.</summary>
internal sealed class GreenPicture : IDisposable
{
    private const string GroundFileName = "ground/ground.json";
    private const string HeartsFileName = "hearts.json";
    private const string BossBarFileName = "boss-bar.json";

    private readonly GreenField field;
    private readonly MapGround ground;
    private readonly HeroPicture heroine;
    private readonly EnemyPictures enemies;
    private readonly AttackPicture attacks;
    private readonly HeartsPicture hearts;
    private readonly BossBar bossBar;

    /// <summary>What shows the boxes of the rules, or null when nobody asked for it.</summary>
    private readonly FightView? boxes;
    private readonly FightPicture standing;
    private readonly LevelCamera camera;
    private int shownFight;

    public GreenPicture(CornerTools tools, GreenField field, LookFile look)
    {
        this.field = field;
        ground = new MapGround(tools.Data, GroundFileName, field.Map, tools.Graphics);
        heroine = new HeroPicture(
            tools.Data, look.Heroine, field.Moves, tools.Graphics, tools.StepsPerSecond, GreenField.Swing, GreenField.Roll);
        enemies = new EnemyPictures(
            tools.Data, look.Enemies, LookFile.FileName, look.SecondsOfWhite, tools.Graphics, tools.StepsPerSecond);
        standing = new FightPicture(ground, heroine, enemies);
        attacks = new AttackPicture(look.Attacks, LookFile.FileName);
        hearts = new HeartsPicture(tools.Data, HeartsFileName, tools.Graphics);
        bossBar = new BossBar(tools.Data, BossBarFileName, tools.Graphics);
        boxes = tools.ShowsBoxes ? new FightView() : null;
        shownFight = field.FightNumber;

        Camera view = new() { ViewHeight = look.ViewTilesHigh, MinimumViewWidth = look.ViewTilesWide };
        camera = new LevelCamera(
            look.Camera, view, new Vector2(field.Map.Columns, field.Map.Rows), field.Heroine.Feet, tools.StepsPerSecond);
    }

    /// <summary>Follows a step of the rules. Nobody calls it while everybody stands still after a hit.</summary>
    public void Step(ScreenSize screen)
    {
        if (shownFight != field.FightNumber)
        {
            shownFight = field.FightNumber;
            enemies.Clear();
            heroine.Restart(field.Heroine);
            camera.JumpTo(field.Heroine.Feet);
        }

        heroine.Step(field.Heroine);

        foreach (Enemy enemy in field.Enemies.All)
        {
            enemies.Step(enemy);
        }

        camera.Follow(field.Heroine.Feet, screen);
    }

    public void Draw(Frame frame, float blend)
    {
        Camera view = camera.GetCamera(blend, frame.ScreenSize);
        frame.UseCamera(view);
        standing.Draw(frame, view, field.Heroine, field.Enemies.All, blend);
        attacks.Draw(frame, field.Fight, blend);
        hearts.DrawOnGround(frame, field.Enemies.Things, blend);
        boxes?.Draw(frame, field.Fight);
        boxes?.Draw(frame, field.Enemies);

        if (field.Waves is not null)
        {
            boxes?.Draw(frame, field.Waves, field.Heroine);
        }

        hearts.Draw(frame, field.Heroine.Health, field.Heroine.MostHealth);
        bossBar.Draw(frame, field.Enemies);
    }

    public void Dispose()
    {
        ground.Dispose();
        heroine.Dispose();
        enemies.Dispose();
        hearts.Dispose();
        bossBar.Dispose();
    }
}

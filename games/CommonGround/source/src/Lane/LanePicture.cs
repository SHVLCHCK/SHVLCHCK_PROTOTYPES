// 261230_code
// 261230_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Finds;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Graphics;
using Shvlchck.MapViews;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;

namespace Shvlchck.Games.CommonGround.Lane;

/// <summary>Draws the lane. It only watches the rules and never changes them.</summary>
internal sealed class LanePicture : IDisposable
{
    private const string GroundFileName = "ground/ground.json";
    private const string Stand = "stand";
    private const string Walk = "walk";

    private readonly LaneField field;
    private readonly MapGround ground;
    private readonly MapOrder order = new();
    private readonly MapFigurePicture heroine;
    private readonly MapFigureMotion heroineMotion;
    private readonly MapPeople people;
    private readonly LevelCamera camera;

    public LanePicture(CornerTools tools, LaneField field, LaneLook look)
    {
        this.field = field;
        ground = new MapGround(tools.Data, GroundFileName, field.Map, tools.Graphics);
        MapFigureAnimations animations = new(tools.Data, look.Heroine.Animations, [Stand, Walk]);
        heroine = new MapFigurePicture(animations, look.Heroine, tools.Graphics);
        heroineMotion = new MapFigureMotion(animations, Stand, tools.StepsPerSecond);
        heroineMotion.Restart(Stand, field.Walker.Facing.GetDirection());
        people = new MapPeople(
            tools.Data,
            [.. field.People.Select(person => new MapPerson(person.Name, person.Tile))],
            look.People,
            LaneLook.FileName,
            tools.Graphics,
            tools.StepsPerSecond,
            feetAboveTile: field.BoxHeight / 2f);

        Camera view = new() { ViewHeight = look.ViewTilesHigh, MinimumViewWidth = look.ViewTilesWide };
        camera = new LevelCamera(
            look.Camera, view, new Vector2(field.Map.Columns, field.Map.Rows), field.Walker.Feet, tools.StepsPerSecond);
    }

    /// <summary>Follows a step of the rules.</summary>
    public void Step(ScreenSize screen)
    {
        float way = Vector2.Distance(field.Walker.PreviousFeet, field.Walker.Feet);
        heroineMotion.Step(way > 0f ? Walk : Stand, field.Walker.Facing.GetDirection(), way);
        people.Step(field.Speaker?.Name, field.Walker.Feet);
        camera.Follow(field.Walker.Feet, screen);
    }

    /// <summary>The numbers of the order: first the people, then the heroine, then every tile of a chest or a gate.</summary>
    public void Draw(Frame frame, float blend)
    {
        Camera view = camera.GetCamera(blend, frame.ScreenSize);
        frame.UseCamera(view);
        order.Clear();
        ground.Draw(frame, TilesInView.Find(view, frame.ScreenSize), order);
        people.AddTo(order);
        order.AddFigure(people.Count, FindHeroine(blend).Y);
        int number = people.Count + 1;

        foreach (ChestOrDoor one in field.Places.All)
        {
            foreach (TileMark tile in one.Tiles)
            {
                order.AddFigure(number++, tile.Row);
            }
        }

        order.Sort();

        for (int index = 0; index < order.Count; index++)
        {
            if (!ground.DrawStanding(frame, order[index]))
            {
                DrawFigure(frame, order[index].Number, blend);
            }
        }
    }

    public void Dispose()
    {
        ground.Dispose();
        heroine.Dispose();
        people.Dispose();
    }

    private Vector2 FindHeroine(float blend)
    {
        return Vector2.Lerp(field.Walker.PreviousFeet, field.Walker.Feet, blend);
    }

    private void DrawFigure(Frame frame, int number, float blend)
    {
        if (number < people.Count)
        {
            people.Draw(frame, number, blend);
            return;
        }

        if (number == people.Count)
        {
            // The point on the ground between the feet is in the middle of the box.
            heroine.Draw(frame, heroineMotion, FindHeroine(blend) + new Vector2(0f, field.BoxHeight / 2f), blend);
            return;
        }

        int left = number - people.Count - 1;

        foreach (ChestOrDoor one in field.Places.All)
        {
            if (left < one.Tiles.Count)
            {
                string picture = (one.IsDoor ? "gate" : "chest") + (field.Places.IsOpen(one.Name) ? "-open" : "");
                ground.DrawThing(frame, picture, one.Tiles[left].Column, one.Tiles[left].Row);
                return;
            }

            left -= one.Tiles.Count;
        }
    }
}

// 261231_code
// 261231_documentation
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Effects;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Graphics;
using Shvlchck.Inventory;
using Shvlchck.JointedFigures;
using Shvlchck.MapRooms;
using Shvlchck.Particles;
using Shvlchck.TopDown;

namespace Shvlchck.Games.CommonGround.Cellar;

/// <summary>Draws the room, the player and everything that lies there. It follows the rules and never decides anything.</summary>
internal sealed class CellarPicture : IDisposable
{
    private const string Stand = "stand";
    private const string Walk = "walk";
    private const float WalksFrom = 0.3f;
    private const float ShadowDarkness = 0.5f;

    private readonly CellarLook look;
    private readonly CellarField field;
    private readonly GraphicsDevice graphics;
    private readonly PictureShelf shelf;
    private readonly Dictionary<string, ModelMeshes> models;
    private readonly Dictionary<string, SpriteSheet> things;
    private readonly SoftSpot spot;
    private readonly EffectPlayer effects;
    private readonly Effect taken;
    private readonly FollowCamera camera;
    private readonly JointedActor person;
    private readonly Light light;
    private IReadOnlyList<PlacedWallThing> placed = [];
    private RoomMeshes room;
    private int shownVisit;

    public CellarPicture(GameData data, CellarLook look, CellarField field, IReadOnlyDictionary<string, Texture> thingPictures, GraphicsDevice graphics)
    {
        this.look = look;
        this.field = field;
        this.graphics = graphics;
        shelf = new PictureShelf(data, graphics);
        shelf.Prepare(look.Room.ListPictures());
        ModelsFile file = ModelsFile.Load(data, look.Models);
        string? missing = look.AlongWalls.Select(thing => thing.Model).Append("chest").Append("way").FirstOrDefault(name => !file.Models.ContainsKey(name));
        models = missing is null
            ? file.Models.Keys.ToDictionary(name => name, new ModelShelf(file, shelf, graphics).Create)
            : throw DataMistake.In(CellarLook.FileName, $"There is no model '{missing}' in {look.Models}.");
        things = thingPictures.ToDictionary(thing => thing.Key, thing => new SpriteSheet(thing.Value, pixelsPerUnit: 1f));
        spot = new SoftSpot(graphics);
        effects = new EffectPlayer(graphics, ParticleView.Space);
        taken = Effect.Read(data, look.Taken);
        effects.Prepare(taken);
        JointedFigure figure = JointedFigure.Load(data, look.Person, look.Movements, graphics);
        person = new JointedActor(figure, Stand, FindFeet(1f), Vector2.UnitY, look.PersonTilesHigh);
        camera = new FollowCamera(look.Camera, FindFeet(1f));
        light = new Light
        {
            Direction = new Vector3(0.3f, -1f, -0.4f),
            Color = look.LightColor,
            Strength = look.LightStrength,
            AmbientStrength = look.LightStrength,
            HasShadows = false,
        };
        Enter();
    }

    /// <summary>Whether a foot came down in the last step.</summary>
    public bool HasStepped { get; private set; }

    /// <summary>Goes on by one step, after the rules.</summary>
    public void Step(float seconds)
    {
        if (shownVisit != field.VisitNumber)
        {
            Enter();
        }

        Vector3 feet = FindFeet(1f);
        bool walks = field.Page is null && field.Walker.Velocity.Length() > WalksFrom;
        person.Player.Play(walks ? Walk : Stand);

        if (field.Page is null && field.Ground.Taken.Count > 0)
        {
            person.Player.PlayOver("pick-up");
            effects.Start(taken, feet + (Vector3.UnitY * look.ThingTilesHigh));
        }

        person.Chosen.Clear();

        foreach (string thing in field.WornThings)
        {
            person.Chosen.Add(thing);
        }

        person.Step(feet, RoomShapes.ToGround(field.Walker.Facing.GetDirection()), seconds);
        HasStepped = walks && (person.Player.HasReached("right-foot-down") || person.Player.HasReached("left-foot-down"));
        camera.Follow(feet, seconds);
        effects.Step(seconds);
    }

    public void Draw(Frame frame, float blend)
    {
        Camera view = camera.GetCamera(blend);
        Vector3 feet = FindFeet(blend);
        frame.Clear(look.Background);
        frame.UseCamera(view);
        frame.UseLight(light);
        frame.Draw(new Lamp(field.LightReach) { Position = feet + (Vector3.UnitY * look.PersonTilesHigh), Color = look.LampColor, Strength = look.LampStrength });
        DrawRoom(frame);

        foreach (GroundThing thing in field.Ground.All)
        {
            DrawThing(frame, thing, view);
        }

        spot.Draw(frame, feet, new Vector2(0.8f, 0.4f), ShadowDarkness, camera.UpOnScreen);
        person.Draw(frame, blend, feet, view);
        effects.Draw(frame, blend);
    }

    public void Dispose()
    {
        room.Dispose();
        models.Values.ToList().ForEach(model => model.Dispose());
    }

    /// <summary>Makes the shapes of another room. The camera jumps there, because it would otherwise fly through the walls.</summary>
    [MemberNotNull(nameof(room))]
    private void Enter()
    {
        shownVisit = field.VisitNumber;
        room?.Dispose();
        room = new RoomMeshes(RoomShapes.Build(field.Map, look.Room), shelf, graphics);
        HashSet<(int, int)> pillars = [.. field.Map.FindMarks("pillar").Select(mark => (mark.Column, mark.Row))];
        HashSet<(int, int)> keepFree = [.. field.Map.Marks.Where(mark => mark.Name is "way" or "chest")
            .SelectMany(mark => Enumerable.Range(mark.Column - 1, 3).Select(column => (column, mark.Row)))];
        placed = WallThings.Place(field.Map, pillars, keepFree, look.AlongWalls, field.Plan.GetSeed(field.Place.Number));
        effects.Clear();
        person.Restart(Stand, FindFeet(1f), Vector2.UnitY);
        camera.JumpTo(FindFeet(1f));
    }

    private void DrawRoom(Frame frame)
    {
        room.Draw(frame);

        foreach (PlacedWallThing thing in placed)
        {
            models[thing.Thing.Model].Draw(frame, RoomShapes.ToWorld(thing.Place, thing.IsOnWall ? look.Room.WallHeight : 0f), Quaternion.Identity);
        }

        foreach (Vector2 place in field.Ways)
        {
            models["way"].Draw(frame, RoomShapes.ToWorld(place), Quaternion.Identity);
        }

        if (field.ChestPlace is Vector2 chestPlace)
        {
            models["chest"].Draw(frame, RoomShapes.ToWorld(chestPlace), Quaternion.Identity);
        }
    }

    private void DrawThing(Frame frame, GroundThing thing, Camera view)
    {
        Vector3 foot = RoomShapes.ToWorld(thing.Place);
        spot.Draw(frame, foot, new Vector2(look.ThingTilesHigh, look.ThingTilesHigh / 2f), ShadowDarkness, camera.UpOnScreen);
        frame.Draw(Sprite.CreateStanding(things[thing.Stack.Thing], foot, look.ThingTilesHigh, view, frame.ScreenSize));
    }

    private Vector3 FindFeet(float blend)
    {
        return RoomShapes.ToWorld(Vector2.Lerp(field.Walker.PreviousFeet, field.Walker.Feet, blend));
    }
}

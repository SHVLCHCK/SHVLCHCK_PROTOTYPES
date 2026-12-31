// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Showing;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Drawing;

/// <summary>
/// Draws the room and the guest behind the table. They are flat pictures that face the camera at the far edge of the table, and are always
/// as large as pixels of the art fit into the view. The table and the cards are drawn over them.
/// </summary>
internal sealed class RoomPicture : IDisposable
{
    private const int RoomLayer = -4;
    private const int ThingsLayer = -3;
    private const int GuestLayer = -2;

    /// <summary>The fingers lie over the cards, which are on layer 0.</summary>
    private const int HandsLayer = 1;

    private readonly RoomFile room;
    private readonly SpriteSheet roomSheet;
    private readonly AnimationPicture[] guests;
    private readonly int[] handCells;
    private readonly AnimationPicture fire;
    private readonly AnimationPicture candle;
    private readonly AnimationPicture snow;
    private readonly AnimationPicture jar;
    private readonly int jarCell;

    /// <summary>The place in the world where the middle of the far edge of the table is.</summary>
    private readonly Vector3 origin;

    /// <summary>One pixel of the art to the right and up, in units of the world.</summary>
    private readonly Vector3 right;
    private readonly Vector3 up;

    /// <param name="files">The numbers of the game.</param>
    /// <param name="graphics">The graphics card.</param>
    /// <param name="roomImage">The picture of the room.</param>
    /// <param name="camera">The view of the table. It must stay as it is.</param>
    public RoomPicture(GameFiles files, GraphicsDevice graphics, Image roomImage, Camera camera)
    {
        room = files.Room;
        roomSheet = new SpriteSheet(graphics.CreateTexture(roomImage, TextureFilter.Pixelated), pixelsPerUnit: 1f);
        guests = [.. files.Pictures.Guests.Select(sheet => new AnimationPicture(sheet, graphics))];
        handCells = [.. files.Pictures.Guests.Select(sheet => sheet[GuestMovement.HandsName].GetCell(0))];
        fire = new AnimationPicture(files.Pictures.Fire, graphics);
        candle = new AnimationPicture(files.Pictures.Candle, graphics);
        snow = new AnimationPicture(files.Pictures.Snow, graphics);
        jar = new AnimationPicture(files.Pictures.Jar, graphics);
        jarCell = files.Pictures.Jar[RoomMovement.Standing].GetCell(0);

        origin = new Vector3(0f, 0f, files.Table.Wood.Back);
        float size = FindPixelSize(camera, origin) / room.PixelsInView;
        right = Vector3.Transform(Vector3.UnitX, camera.Rotation) * size;
        up = Vector3.Transform(Vector3.UnitY, camera.Rotation) * size;
    }

    /// <summary>Finds the place in the world of a point of the art, such as where a line of the guest stands.</summary>
    /// <param name="files">The numbers of the game.</param>
    /// <param name="camera">The view of the table.</param>
    /// <param name="point">Pixels of the art to the right of the middle and above the far edge of the table.</param>
    public static Vector3 FindPlace(GameFiles files, Camera camera, Vector2 point)
    {
        Vector3 start = new(0f, 0f, files.Table.Wood.Back);
        float size = FindPixelSize(camera, start) / files.Room.PixelsInView;
        Vector3 across = Vector3.Transform(Vector3.UnitX, camera.Rotation) * size;
        Vector3 upward = Vector3.Transform(Vector3.UnitY, camera.Rotation) * size;
        return start + (across * point.X) + (upward * point.Y);
    }

    /// <summary>Draws the room with everything in it but the guest.</summary>
    public void DrawRoom(Frame frame, RoomMovement movement)
    {
        float brightness = 1f - ((1f - movement.FireBrightness) * room.Light.RoomShare);
        Color light = new(brightness, brightness, brightness);
        Vector2 center = new((roomSheet.Texture.Width / 2f) - room.OriginX, room.OriginY - (roomSheet.Texture.Height / 2f));
        frame.Draw(Face(new Sprite(roomSheet) { Size = new Vector2(roomSheet.Texture.Width, roomSheet.Texture.Height) }, center, RoomLayer) with { Tint = light });

        DrawThing(frame, snow, movement.Snow.Cell, room.Snow, halo: room.Snow.Halo);
        DrawThing(frame, fire, movement.Fire.Cell, room.Fire, room.Fire.Halo * movement.FireBrightness);
        DrawThing(frame, candle, movement.Candle.Cell, room.Candle, room.Candle.Halo * movement.FireBrightness);

        for (int index = 0; index < movement.JarsLeft; index++)
        {
            Vector2 place = new(room.Jars.X + (index * room.Jars.Spacing), room.Jars.Y);
            Draw(frame, jar, jarCell, place, ThingsLayer, new Glow(Brightness: 0f, room.Jars.Halo));
        }
    }

    /// <summary>Draws the guest behind the cards, and the hands over them.</summary>
    /// <param name="frame">The picture.</param>
    /// <param name="number">The place of the guest in <c>guests.json</c>.</param>
    /// <param name="movement">The face of the guest.</param>
    public void DrawGuest(Frame frame, int number, GuestMovement movement)
    {
        Draw(frame, guests[number], movement.Cell, new Vector2(0f, room.Guest.Y), GuestLayer, glow: default);
        Draw(frame, guests[number], handCells[number], Vector2.Zero, HandsLayer, glow: default);
    }

    public void Dispose()
    {
        roomSheet.Texture.Dispose();
        fire.Dispose();
        candle.Dispose();
        snow.Dispose();
        jar.Dispose();

        foreach (AnimationPicture guest in guests)
        {
            guest.Dispose();
        }
    }

    /// <summary>Finds how high the view is at a place, in units of the world. Farther away, it shows more.</summary>
    private static float FindPixelSize(Camera camera, Vector3 place)
    {
        Vector3 forward = Vector3.Transform(-Vector3.UnitZ, camera.Rotation);
        float angle = MathF.Tan(camera.FieldOfView / 2f);
        float distanceToTarget = camera.ViewHeight / 2f / angle;
        return 2f * angle * (distanceToTarget + Vector3.Dot(place - camera.Target, forward));
    }

    private void DrawThing(Frame frame, AnimationPicture picture, int cell, RoomThing thing, float halo)
    {
        Draw(frame, picture, cell, new Vector2(thing.X, thing.Y), ThingsLayer, new Glow(Brightness: halo > 0f ? 1f : 0f, halo));
    }

    private void Draw(Frame frame, AnimationPicture picture, int cell, Vector2 place, int layer, Glow glow)
    {
        Sprite sprite = picture.CreateSprite(cell, place);
        frame.Draw(Face(sprite, new Vector2(sprite.Position.X, sprite.Position.Y), layer) with { Glow = glow });
    }

    /// <summary>Puts a sprite, whose place and size are in pixels of the art, into the world.</summary>
    private Sprite Face(in Sprite sprite, Vector2 center, int layer)
    {
        return sprite with
        {
            Position = origin + (right * center.X) + (up * center.Y),
            Size = sprite.Size * right.Length(),
            Facing = SpriteFacing.Camera,
            Layer = layer,
        };
    }
}

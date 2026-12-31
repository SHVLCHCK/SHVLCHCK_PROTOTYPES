// 261227_code
// 261227_documentation
using Shvlchck.Animation;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Showing;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>All pictures with movements.</summary>
/// <param name="Guests">The guests, in the order of <c>guests.json</c>.</param>
/// <param name="Fire">The fire in the hearth.</param>
/// <param name="Candle">The flame of the candle.</param>
/// <param name="Snow">The snow behind the window.</param>
/// <param name="Jar">A honey jar.</param>
internal sealed record MovingPictures(
    IReadOnlyList<AnimationSheet> Guests, AnimationSheet Fire, AnimationSheet Candle, AnimationSheet Snow, AnimationSheet Jar)
{
    /// <exception cref="ShvlchckException">Thrown when a file is missing or a movement is not in it.</exception>
    public static MovingPictures Load(GameData data, IReadOnlyList<Guest> guests, RoomFile room)
    {
        return new MovingPictures(
            [.. guests.Select(guest => AnimationSheet.Load(data, guest.Animations, GuestMovement.NeededAnimations))],
            AnimationSheet.Load(data, room.Fire.Animations, RoomMovement.Burning),
            AnimationSheet.Load(data, room.Candle.Animations, RoomMovement.Burning),
            AnimationSheet.Load(data, room.Snow.Animations, RoomMovement.Falling),
            AnimationSheet.Load(data, room.Jars.Animations, RoomMovement.Standing));
    }
}

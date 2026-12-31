// 261227_code
// 261227_documentation
namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>
/// What covers what. A higher layer is in front. The world ends at <see cref="Flying"/>: what is above it belongs to the player and not
/// to the place, so light and weather must leave it alone.
/// </summary>
internal static class DrawLayer
{
    public const int Ground = 0;

    /// <summary>Ditches, which are dug into every ground, and heaps and holes on it.</summary>
    public const int Earth = 1;

    /// <summary>Marked tiles, the arrow of a way and the rings below the feet. They are pictures of their own, so they can stay bright.</summary>
    public const int Marks = 2;

    /// <summary>Everybody and everything that stands on the ground. <see cref="DrawOrder{T}"/> decides what is in front of what.</summary>
    public const int Standing = 3;

    /// <summary>What is thrown.</summary>
    public const int Flying = 4;

    /// <summary>The pattern of the areas that nobody sees now or has never seen.</summary>
    public const int Unseen = 5;

    /// <summary>Marks that also show in areas that nobody has seen.</summary>
    public const int MarksOfUnseen = 6;

    /// <summary>Hearts, previews and signs.</summary>
    public const int Signs = 7;

    /// <summary>Whoever is in a sign.</summary>
    public const int InSigns = 8;
}

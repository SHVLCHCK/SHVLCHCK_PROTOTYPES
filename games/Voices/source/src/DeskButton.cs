// 261227_code
// 261227_documentation
using System.Numerics;

namespace Shvlchck.Games.Voices;

/// <summary>A button of the program.</summary>
internal sealed record DeskButton
{
    public required string Text { get; init; }

    /// <summary>The middle of the button.</summary>
    public required Vector2 Center { get; init; }

    public required Vector2 Size { get; init; }

    public required Action Press { get; init; }

    /// <summary>Says whether its choice counts now.</summary>
    public Func<bool> IsOn { get; init; } = () => false;

    /// <summary>Says whether a point is on the button.</summary>
    public bool Contains(Vector2 point)
    {
        Vector2 way = Vector2.Abs(point - Center);
        return way.X <= Size.X / 2f && way.Y <= Size.Y / 2f;
    }
}

/// <summary>A line of text between the buttons.</summary>
/// <param name="Text">Makes the text, which can change.</param>
/// <param name="Left">The left side.</param>
/// <param name="Middle">The middle, from the bottom to the top.</param>
internal sealed record DeskHeading(Func<string> Text, float Left, float Middle);

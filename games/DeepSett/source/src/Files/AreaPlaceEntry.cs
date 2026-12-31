// 261226_code
// 261226_documentation
using Shvlchck.Core;
using Shvlchck.TopDown;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>A place in an area where she arrives from another one.</summary>
internal sealed record AreaPlaceEntry
{
    [DataValue("The side to which she looks when she arrives.")]
    public required Facing Facing { get; init; }
}

// 261227_code
// 261226_documentation
using Shvlchck.Cars;
using Shvlchck.Physics;

namespace Shvlchck.Games.Roadworks.Driving;

/// <summary>Somewhere to drive.</summary>
internal interface IDrivingPlace
{
    /// <summary>Everything that the car can touch.</summary>
    IReadOnlyList<Surface> Surfaces { get; }

    /// <summary>The height of the lowest ground. A car far below it has fallen out.</summary>
    float LowestHeight { get; }

    /// <summary>Where the car starts.</summary>
    StandingPlace Start { get; }

    /// <summary>Whether another place has the same shape, so that a car can stay where it is when the files are read again.</summary>
    bool HasSameShapeAs(IDrivingPlace other);
}

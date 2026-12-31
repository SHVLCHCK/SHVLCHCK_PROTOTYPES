// 261227_code
// 261227_documentation
using System.Numerics;

namespace Shvlchck.Games.TurnedEarth.Animating;

/// <summary>What can happen in the picture that raises dust, throws earth or makes a noise.</summary>
internal enum ActMomentKind
{
    /// <summary>A blow has landed on somebody.</summary>
    Struck,

    /// <summary>A shovel has entered the ground.</summary>
    EarthLoosened,

    /// <summary>The earth leaves the shovel.</summary>
    EarthThrown,

    /// <summary>The badger comes out of the ground.</summary>
    BurstUp,

    /// <summary>The badger has run into a ditch.</summary>
    GotStuck,

    /// <summary>The badger begins to dig itself in.</summary>
    DigsIn,

    /// <summary>The badger begins to climb out of a ditch.</summary>
    ClimbsOut,
}

/// <summary>Something that has just happened in the picture. The watching side has seen whoever did it.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Place">Where, in tiles.</param>
internal readonly record struct ActMoment(ActMomentKind Kind, Vector2 Place)
{
    /// <summary>Where thrown earth goes, or where a blow came from.</summary>
    public Vector2 OtherPlace { get; init; }

    /// <summary>Who did it.</summary>
    public int Piece { get; init; }

    /// <summary>Who was struck.</summary>
    public int Struck { get; init; }
}

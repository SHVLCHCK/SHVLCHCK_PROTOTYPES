// 261226_code
// 261226_documentation
namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>What the giant honey badger does.</summary>
internal enum BadgerState
{
    /// <summary>It has not noticed the hero.</summary>
    Waiting,

    /// <summary>It roars, at the start and before a new stage.</summary>
    Roaring,

    /// <summary>It walks around her until its next attack.</summary>
    Prowling,

    /// <summary>It paws the ground and will charge.</summary>
    ChargeWarning,

    Charging,

    /// <summary>It digs in.</summary>
    DiggingIn,

    /// <summary>It moves below the ground, and only a mound shows.</summary>
    Tunneling,

    /// <summary>The mound stands still and shakes. It will burst up there.</summary>
    BurstWarning,

    /// <summary>It bursts up and hurts everybody around it.</summary>
    Bursting,

    /// <summary>It stands still after an attack.</summary>
    Resting,

    /// <summary>It is stuck in a hole or in soft ground. Only now can the shovel hurt it.</summary>
    Stuck,

    /// <summary>It is still stuck, but heaves and will burst out.</summary>
    BreakingFree,

    /// <summary>It gives up. It lies there, digs in and flees.</summary>
    Defeated,

    /// <summary>It is gone for good.</summary>
    DrivenOff,
}

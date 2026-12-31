// 261227_code
// 261227_documentation
namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>Why the rules do not allow a command.</summary>
internal enum Refusal
{
    /// <summary>It is allowed.</summary>
    None,

    /// <summary>One side has won.</summary>
    BattleIsOver,

    /// <summary>Nobody in the battle has this number.</summary>
    NobodyThere,

    /// <summary>Whoever should do it is out.</summary>
    IsOut,

    /// <summary>Whoever should do it has not come out of their hole yet.</summary>
    IsNotHereYet,

    /// <summary>The other side has its turn.</summary>
    NotTheirTurn,

    /// <summary>Whoever should do it has already done something in this turn.</summary>
    IsFinished,

    /// <summary>Whoever should do it, or whoever should have another turn, is dazed.</summary>
    IsDazed,

    /// <summary>They were pushed into a ditch, which holds them. They can only strike.</summary>
    IsHeld,

    /// <summary>They have already gone in this turn.</summary>
    HasGone,

    /// <summary>They stand there already.</summary>
    StandsThere,

    /// <summary>There is no way to the place that their side sees, or it takes too many steps.</summary>
    OutOfReach,

    /// <summary>Somebody stands there. One can go through friends, but not stop on them, and nobody digs below somebody.</summary>
    PlaceIsTaken,

    /// <summary>Nobody strikes their own side.</summary>
    TargetIsFriend,

    /// <summary>Whoever should be helped is out.</summary>
    TargetIsOut,

    /// <summary>Nobody of their side sees the one to strike. That is also so when they are out or have not come yet.</summary>
    TargetIsNotSeen,

    /// <summary>The one to strike, or to feed, is not right beside them.</summary>
    TargetIsNotBeside,

    /// <summary>The one to strike is farther away than they can throw or charge.</summary>
    TargetIsTooFar,

    /// <summary>A charge goes only straight ahead.</summary>
    TargetIsNotStraightAhead,

    /// <summary>A wall, a tree or a heap is in the way of a throw, or somebody else in the way of a charge.</summary>
    SomethingIsInTheWay,

    /// <summary>Nobody charges or pushes to where their side sees nothing.</summary>
    LeadsIntoTheDark,

    /// <summary>Nobody charges out of a ditch.</summary>
    StandsInDitch,

    /// <summary>Nobody of the other side saw them when this turn began, so they cannot strike in it.</summary>
    CameUnseen,

    /// <summary>They have not gone in this turn.</summary>
    HasNotGone,

    /// <summary>Their way uncovered something, or their old place was dug up or covered.</summary>
    CannotGoBack,

    /// <summary>They cannot do such a thing.</summary>
    CannotDoThat,

    /// <summary>They have used it as often as they can in this battle.</summary>
    NothingIsLeft,

    /// <summary>They have to rest before they can do it again.</summary>
    NeedsRest,

    /// <summary>The tile is not right beside them, or it is the one that they dig up.</summary>
    TileIsNotBeside,

    /// <summary>The ground cannot be dug up, or it is a ditch already.</summary>
    CannotBeDugUp,

    /// <summary>Earth cannot be thrown there, because the ground is closed or a heap is there already.</summary>
    CannotBeCovered,

    /// <summary>Only a friend can be helped, and nobody helps themselves.</summary>
    TargetIsNotFriend,

    /// <summary>Whoever should get hearts has all of them.</summary>
    TargetHasAllHearts,

    /// <summary>Whoever should have another turn is not finished.</summary>
    TargetIsNotFinished,

    /// <summary>The badger does first what it has announced. Before that, nobody of its side can do anything.</summary>
    BadgerIsFirst,

    /// <summary>The badger is stuck in a ditch.</summary>
    IsStuck,

    /// <summary>The badger has announced nothing for this round.</summary>
    NothingIsAnnounced,

    /// <summary>The badger never does the same thing in the same place twice in a row.</summary>
    DidItJustBefore,

    /// <summary>
    /// No charge ends there. A charge goes straight ahead, as far as it can, and never into something solid or where its side has never
    /// been. Ground that can be dug has to be in its way.
    /// </summary>
    CannotChargeThere,

    /// <summary>The badger cannot come up there: it is too far away, or the ground is hard, closed, a hole or unknown to its side.</summary>
    CannotComeUpThere,
}

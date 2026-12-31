// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Commanding;

/// <summary>A command that was done, for the picture and the texts, with what the side that watches saw of it.</summary>
/// <param name="Command">The command.</param>
/// <param name="Way">
/// The way that somebody went or charged, with the first and the last place, or an empty list. Whoever is taken back has only these two.
/// </param>
/// <param name="Blow">What a blow did, or null.</param>
internal sealed record DoneCommand(BattleCommand Command, IReadOnlyList<GridPlace> Way, BlowResult? Blow)
{
    /// <summary>True for each place of the way that nobody of the watching side saw. It is empty when they saw all of it.</summary>
    public IReadOnlyList<bool> HiddenOnWay { get; init; } = [];

    /// <summary>Whoever did it, as they were before, or null when the watching side did not see them.</summary>
    public SeenPiece? Actor { get; init; }

    /// <summary>Whoever was struck, fed or whistled for, as they were before, or null when the watching side did not see them.</summary>
    public SeenPiece? Target { get; init; }

    /// <summary>What the badger did when it carried out what it had announced, or null.</summary>
    public BadgerDeed? Deed { get; init; }

    /// <summary>Everybody who was in the way of the badger.</summary>
    public IReadOnlyList<DoneHit> Hits { get; init; } = [];

    /// <summary>What the badger was announced to do when this command had just been done, or nothing.</summary>
    public Announcement Announced { get; init; }

    /// <summary>What the end of the turn brought, when the command ended it. Nothing of it is there when nobody saw it.</summary>
    public DoneEndOfTurn EndOfTurn { get; init; } = DoneEndOfTurn.Nothing;

    /// <summary>False when the watching side saw nothing of it. Then nothing may tell that it happened.</summary>
    public bool IsSeen { get; init; } = true;

    /// <summary>Says whether the watching side did not see a place of the way.</summary>
    /// <param name="index">The number of the place in <see cref="Way"/>.</param>
    public bool IsHidden(int index)
    {
        return HiddenOnWay.Count > 0 && HiddenOnWay[index];
    }
}

/// <summary>Somebody who was in the way of the badger.</summary>
/// <param name="Hit">What happened to them.</param>
/// <param name="Who">Who it is, as they were before, or null when the watching side did not see them.</param>
internal readonly record struct DoneHit(BadgerHit Hit, SeenPiece? Who);

/// <summary>What the end of a turn brought.</summary>
/// <param name="WhoClimbsOut">The badger when it climbed out of a ditch, or null.</param>
/// <param name="LeavesCloud">True when it left a stink cloud then.</param>
/// <param name="InCloud">Everybody whom the watching side saw losing hearts in the stink cloud, as they were before, and how many.</param>
internal sealed record DoneEndOfTurn(SeenPiece? WhoClimbsOut, bool LeavesCloud, IReadOnlyList<(SeenPiece Who, int Hearts)> InCloud)
{
    public static DoneEndOfTurn Nothing { get; } = new(null, LeavesCloud: false, []);

    /// <summary>How many sacks of grain the raiders took. Both sides know how much grain there is.</summary>
    public int SacksTaken { get; init; }

    /// <summary>How many sacks of grain are left afterwards.</summary>
    public int SacksLeft { get; init; }

    public bool IsAnything => WhoClimbsOut is not null || InCloud.Count > 0 || SacksTaken > 0;
}

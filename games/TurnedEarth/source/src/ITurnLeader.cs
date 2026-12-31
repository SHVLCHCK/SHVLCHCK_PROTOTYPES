// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.TurnedEarth;

/// <summary>Whoever leads a turn that the player only watches: the computer, or a battle that was played before.</summary>
internal interface ITurnLeader
{
    /// <summary>True when the whole turn is known.</summary>
    bool IsReady { get; }

    /// <summary>The commands of the turn. They count once it is ready.</summary>
    IReadOnlyList<BattleCommand> Commands { get; }

    /// <summary>Begins a turn.</summary>
    /// <param name="battle">The battle. It does not change.</param>
    /// <param name="settings">How much the computer compares.</param>
    void BeginTurn(Battle battle, TurnPlannerSettings settings);

    /// <summary>Goes on for one step of the game, until it is ready.</summary>
    void Think();
}

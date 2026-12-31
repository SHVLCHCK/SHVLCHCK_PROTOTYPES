// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>What everybody of one kind can do.</summary>
/// <param name="Key">Its name in the data files, such as <c>smith</c>.</param>
/// <param name="Name">Its name for the player.</param>
/// <param name="Size">How many tiles it is wide and high.</param>
/// <param name="Hearts">How many hearts it begins with.</param>
/// <param name="Steps">How many steps it can go in a turn.</param>
/// <param name="Sight">How many tiles far it sees.</param>
/// <param name="Blow">How it strikes.</param>
/// <param name="Special">What else it can do, or null.</param>
internal sealed record PieceKind(string Key, string Name, int Size, int Hearts, int Steps, int Sight, Blow Blow, Special? Special = null)
{
    /// <summary>
    /// What only the badger can do, or null for everybody else. The badger never goes or strikes like the others. It announces instead
    /// what it does, and nobody can push it or hurt it while it is not stuck.
    /// </summary>
    public BadgerKind? Badger { get; init; }
}

/// <summary>How a blow gets to whoever is struck.</summary>
[JsonConverter(typeof(DataEnumConverter<BlowWay>))]
internal enum BlowWay
{
    /// <summary>It reaches only somebody right beside.</summary>
    Beside,

    /// <summary>It flies in a straight line, and nothing that hides may be in between.</summary>
    Throw,

    /// <summary>Whoever strikes runs straight ahead first. A ditch, a heap or a wall in the way stops them.</summary>
    Charge,
}

/// <summary>How somebody strikes.</summary>
/// <param name="Name">What the player reads, such as "hammer".</param>
/// <param name="Hearts">How many hearts it takes away.</param>
/// <param name="Pushes">True when it pushes whoever is struck one tile back.</param>
internal sealed record Blow(string Name, int Hearts, bool Pushes)
{
    public BlowWay Way { get; init; } = BlowWay.Beside;

    /// <summary>How many tiles away somebody can be who is thrown at or charged at. Right beside is 1.</summary>
    public int Reach { get; init; } = 1;

    /// <summary>How many more hearts it takes away when another one of the same kind and side is beside whoever is struck.</summary>
    public int MoreHeartsTogether { get; init; }

    /// <summary>How many steps fewer whoever is struck has in their next turn.</summary>
    public int StepsTaken { get; init; }
}

/// <summary>What somebody can do instead of striking.</summary>
[JsonConverter(typeof(DataEnumConverter<SpecialKind>))]
internal enum SpecialKind
{
    /// <summary>Digs up a tile beside and throws the earth on another one beside.</summary>
    Dig,

    /// <summary>Gives hearts back to a friend beside.</summary>
    Feed,

    /// <summary>Lets a friend who is finished have another turn.</summary>
    Whistle,
}

/// <summary>What somebody can do instead of striking.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Name">What the player reads, such as "honey cake".</param>
internal sealed record Special(SpecialKind Kind, string Name)
{
    /// <summary>How many hearts <see cref="SpecialKind.Feed"/> gives back.</summary>
    public int Hearts { get; init; }

    /// <summary>How often somebody can use <see cref="SpecialKind.Feed"/> in a battle.</summary>
    public int Uses { get; init; }

    /// <summary>How many rounds later <see cref="SpecialKind.Whistle"/> works again. 2 is every second round.</summary>
    public int Rounds { get; init; }
}

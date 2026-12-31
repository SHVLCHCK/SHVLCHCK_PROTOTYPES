// 261227_code
// 261227_documentation
namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>What digging has made of a tile. Digging it up goes one down, and throwing earth on it one up.</summary>
internal enum Earth : sbyte
{
    Ditch = -1,

    /// <summary>Nobody has dug here, or it was filled again.</summary>
    Level = 0,

    Heap = 1,
}

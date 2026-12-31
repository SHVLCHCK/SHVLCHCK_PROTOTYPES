// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>Who somebody belongs to. The villagers begin each round.</summary>
[JsonConverter(typeof(DataEnumConverter<Side>))]
internal enum Side
{
    Villagers,
    Raiders,
}

internal static class SideExtensions
{
    /// <summary>Gives the side against this one.</summary>
    public static Side GetOther(this Side side)
    {
        return side == Side.Villagers ? Side.Raiders : Side.Villagers;
    }
}

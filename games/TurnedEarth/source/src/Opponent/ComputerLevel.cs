// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>How much the computer compares before it decides. The rules are the same for all of them.</summary>
[JsonConverter(typeof(DataEnumConverter<ComputerLevel>))]
internal enum ComputerLevel
{
    Easy,
    Normal,
    Hard,
}

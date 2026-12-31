// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.CallASpade.Opponent;

/// <summary>How well the computer thinks. The rules and the cards are the same for all of them.</summary>
[JsonConverter(typeof(DataEnumConverter<ComputerLevel>))]
internal enum ComputerLevel
{
    Easy,
    Normal,
    Hard,
}

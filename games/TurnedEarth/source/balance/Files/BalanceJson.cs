// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;

namespace Shvlchck.Games.TurnedEarth.Balance.Files;

/// <summary>The code that .NET generates for reading and writing the files of this program. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(FairnessFile))]
[JsonSerializable(typeof(SavedBattleFile))]
internal sealed partial class BalanceJson : JsonSerializerContext;

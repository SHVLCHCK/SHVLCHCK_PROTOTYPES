// 261230_code
// 261226_documentation
using System.Text.Json.Serialization;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Graphics;
using Shvlchck.TopDown;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The code that .NET generates for reading and writing the data files. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(AreaFile))]
[JsonSerializable(typeof(AreasFile))]
[JsonSerializable(typeof(EffectsFile))]
[JsonSerializable(typeof(SoundsFile))]
[JsonSerializable(typeof(BadgerRules))]
[JsonSerializable(typeof(EnemyRules))]
[JsonSerializable(typeof(FightRules))]
[JsonSerializable(typeof(FindingRules))]
[JsonSerializable(typeof(GroundsFile))]
[JsonSerializable(typeof(HeroFile))]
[JsonSerializable(typeof(InventoryFile))]
[JsonSerializable(typeof(ItemsFile))]
[JsonSerializable(typeof(LevelCameraSettings))]
[JsonSerializable(typeof(LookFile))]
[JsonSerializable(typeof(MenusFile))]
[JsonSerializable(typeof(QuestsFile))]
[JsonSerializable(typeof(TalkFile))]
[JsonSerializable(typeof(ThingsFile))]
[JsonSerializable(typeof(TravelFile))]
[JsonSerializable(typeof(WalkSettings))]
internal sealed partial class DeepSettJson : JsonSerializerContext;

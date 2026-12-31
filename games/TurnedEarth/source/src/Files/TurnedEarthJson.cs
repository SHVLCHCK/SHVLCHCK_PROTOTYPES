// 261230_code
// 261227_documentation
using System.Text.Json.Serialization;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The code that .NET generates for reading and writing the data files. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(BadgerFile))]
[JsonSerializable(typeof(BattleFile))]
[JsonSerializable(typeof(BattleSaveFile))]
[JsonSerializable(typeof(BattlesFile))]
[JsonSerializable(typeof(CameraFile))]
[JsonSerializable(typeof(EffectsFile))]
[JsonSerializable(typeof(GroundFile))]
[JsonSerializable(typeof(GroundPicturesFile))]
[JsonSerializable(typeof(HudFile))]
[JsonSerializable(typeof(LightingFile))]
[JsonSerializable(typeof(LookFile))]
[JsonSerializable(typeof(MenusFile))]
[JsonSerializable(typeof(PiecesFile))]
[JsonSerializable(typeof(PlanningFile))]
[JsonSerializable(typeof(PointingFile))]
[JsonSerializable(typeof(ProgressFile))]
[JsonSerializable(typeof(SoundsFile))]
[JsonSerializable(typeof(StoryFile))]
[JsonSerializable(typeof(ThingPicturesFile))]
[JsonSerializable(typeof(WatchingFile))]
internal sealed partial class TurnedEarthJson : JsonSerializerContext;

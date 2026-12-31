// 261228_code
// 261228_documentation
using System.Text.Json.Serialization;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>The code that .NET generates for reading and writing the files of the game.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(SceneFile<WellSpokenDirection>), TypeInfoPropertyName = "SceneFile")]
[JsonSerializable(typeof(CastFile))]
[JsonSerializable(typeof(PlacesFile))]
[JsonSerializable(typeof(SceneryFile))]
[JsonSerializable(typeof(JarsFile))]
[JsonSerializable(typeof(StageFile))]
[JsonSerializable(typeof(SoundsFile))]
[JsonSerializable(typeof(ReadingFile))]
[JsonSerializable(typeof(MenusFile))]
[JsonSerializable(typeof(LastJarFile))]
[JsonSerializable(typeof(PreferencesFile))]
[JsonSerializable(typeof(EndingsFile))]
internal sealed partial class WellSpokenJson : JsonSerializerContext;

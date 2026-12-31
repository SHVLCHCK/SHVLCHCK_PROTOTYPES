// 261230_code
// 261227_documentation
using System.Text.Json.Serialization;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The code that .NET generates for reading and writing the data files. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(DeckFile))]
[JsonSerializable(typeof(DraggingFile))]
[JsonSerializable(typeof(GuestsFile))]
[JsonSerializable(typeof(HudFile))]
[JsonSerializable(typeof(LessonFile))]
[JsonSerializable(typeof(LinesFile))]
[JsonSerializable(typeof(LookFile))]
[JsonSerializable(typeof(MenusFile))]
[JsonSerializable(typeof(MotionFile))]
[JsonSerializable(typeof(PlanningFile))]
[JsonSerializable(typeof(RoomFile))]
[JsonSerializable(typeof(SoundsFile))]
[JsonSerializable(typeof(StoryFile))]
[JsonSerializable(typeof(TableFile))]
[JsonSerializable(typeof(TreasuresFile))]
internal sealed partial class CallASpadeJson : JsonSerializerContext;

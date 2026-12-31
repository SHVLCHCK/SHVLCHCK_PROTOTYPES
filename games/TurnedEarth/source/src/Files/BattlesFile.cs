// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>battles.json</c>: which battles there are.</summary>
internal sealed record BattlesFile
{
    public const string FileName = "battles.json";

    public static DataFormat<BattlesFile> Format { get; } = new(
        "battles", version: 3, "The battles of the game.", TurnedEarthJson.Default.BattlesFile);

    [DataValue("The files of the battles, in the order in which they are played. The game begins with the first one.")]
    public required IReadOnlyList<string> Battles { get; init; }

    [DataValue("The file of the battle that a development key begins, to try the badger.", FileExtension = ".json")]
    public required string Badger { get; init; }
}

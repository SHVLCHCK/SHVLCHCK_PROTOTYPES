// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>pointing.json</c>: how the player chooses tiles.</summary>
internal sealed record PointingFile
{
    public const string FileName = "pointing.json";

    public static DataFormat<PointingFile> Format { get; } = new(
        "pointing", version: 2, "How the player chooses tiles and confirms.", TurnedEarthJson.Default.PointingFile);

    [DataValue("How the chosen tile moves with the keys or a gamepad.")]
    public required GridPointerSettings Keys { get; init; }

    [DataValue("What needs a second press.")]
    public required Confirming Confirm { get; init; }
}

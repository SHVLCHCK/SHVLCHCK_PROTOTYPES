// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>camera.json</c>: how the view shows the map and moves over it.</summary>
internal sealed record CameraFile
{
    public const string FileName = "camera.json";

    public static DataFormat<CameraFile> Format { get; } = new(
        "camera", version: 2, "How the view shows the map and moves over it.", TurnedEarthJson.Default.CameraFile);

    [DataValue("The view of a battle.")]
    public required MapCameraSettings View { get; init; }

    [DataValue(
        "How many seconds the view has to show somebody of the side whose turn begins. Until then, the edge of the window does not move it.",
        Minimum = 0,
        Maximum = 10)]
    public required float SecondsToShowSide { get; init; }
}

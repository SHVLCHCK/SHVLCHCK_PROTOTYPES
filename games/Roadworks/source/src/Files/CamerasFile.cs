// 261227_code
// 261227_documentation
using Shvlchck.ChaseCameras;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Cameras;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>camera.json</c>: the views that a key changes between, and the one behind the title.</summary>
internal sealed record CamerasFile
{
    public const string FileName = "camera.json";

    public static DataFormat<CamerasFile> Format { get; } = new(
        "camera", version: 2, "How the camera follows the car.", RoadworksJson.Default.CamerasFile);

    [DataValue("The views. The game starts with the first one, and a key changes to the next.")]
    public required IReadOnlyList<ChaseCameraSettings> Views { get; init; }

    [DataValue("The view of the car behind the title and the choice of a color.")]
    public required TitleCameraSettings Title { get; init; }

    /// <summary>Finds the mistakes that the schema cannot express.</summary>
    /// <exception cref="ShvlchckException">Thrown when there is no view.</exception>
    public static CamerasFile Read(GameData data)
    {
        CamerasFile cameras = data.Read(FileName, Format);
        return cameras.Views.Count > 0
            ? cameras
            : throw DataMistake.In(FileName, "'views' is empty. The camera needs at least one view.");
    }
}

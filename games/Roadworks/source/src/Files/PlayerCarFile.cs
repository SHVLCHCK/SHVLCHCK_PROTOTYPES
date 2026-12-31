// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>The contents of <c>player-car.json</c>, which is kept for the player.</summary>
internal sealed record PlayerCarFile
{
    public const string FileName = "player-car.json";

    public static DataFormat<PlayerCarFile> Format { get; } = new(
        "player-car", version: 1, "The car that a player chose.", RoadworksJson.Default.PlayerCarFile);

    [DataValue("The 'id' of the color in car-colors.json.")]
    public required string Color { get; init; }
}

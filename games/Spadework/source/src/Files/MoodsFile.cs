// 261230_code
// 261230_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>moods.json</c>: when a mood of <c>music.json</c> is true. It never changes the game.</summary>
internal sealed record MoodsFile
{
    public const string FileName = "moods.json";

    public static DataFormat<MoodsFile> Format { get; } = new(
        "moods", version: 1, "When the moods of music.json are true in Spadework.", SpadeworkJson.Default.MoodsFile);

    [DataValue("How near a creature has to be for the mood 'enemyNear'.")]
    public required NearDistance EnemyNear { get; init; }

    [DataValue("She is nearly beaten when she can take only this many hits, or fewer. 0 is never.", Minimum = 0, Maximum = 100)]
    public required int NearlyBeatenHitsLeft { get; init; }
}

/// <summary>How far from the hero something can be and still counts as near.</summary>
internal sealed record NearDistance
{
    [DataValue("To the left and to the right, in tiles.", Minimum = 0, Maximum = 1000)]
    public required float TilesToEachSide { get; init; }

    [DataValue("Above and below, in tiles.", Minimum = 0, Maximum = 1000)]
    public required float TilesUpAndDown { get; init; }
}

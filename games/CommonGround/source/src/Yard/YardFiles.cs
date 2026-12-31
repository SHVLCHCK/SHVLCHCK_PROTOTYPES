// 261230_code
// 261230_documentation
using System.Text.Json.Serialization;
using Shvlchck.BattleViews;
using Shvlchck.Core;
using Shvlchck.Grids;

namespace Shvlchck.Games.CommonGround.Yard;

/// <summary>The contents of <c>yard/look.json</c>: how the yard looks and sounds. The rules are in the two files of the battle.</summary>
internal sealed record YardLook
{
    public const string FileName = "yard/look.json";

    public static DataFormat<YardLook> Format { get; } = new(
        "yard-look", version: 1, "How the yard looks and sounds.", YardJson.Default.YardLook);

    [DataValue("How the battle looks. The names of 'things' are in ground/ground.json.")]
    public required BattleLook Battle { get; init; }

    [DataValue("How the tile moves that is pointed at while a direction is held.")]
    public required GridPointerSettings Pointing { get; init; }

    [DataValue("The sounds.")]
    public required YardSounds Sounds { get; init; }

    [DataValue("The texts.")]
    public required BattleTexts Texts { get; init; }
}

/// <summary>The sounds of the yard.</summary>
internal sealed record YardSounds
{
    [DataValue("The sounds during the battle.")]
    public required BattleSoundsLook Battle { get; init; }

    [DataValue("When the battle is won.", FileExtension = ".wav")]
    public required string Won { get; init; }

    [DataValue("When it is lost.", FileExtension = ".wav")]
    public required string Lost { get; init; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(YardLook))]
internal sealed partial class YardJson : JsonSerializerContext;

// 261230_code
// 261230_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Fights;
using Shvlchck.FightViews;
using Shvlchck.Graphics;
using Shvlchck.MapViews;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.CommonGround.Hillside;

/// <summary>The contents of <c>hillside/hillside.json</c>: what the hero can take, and the map.</summary>
internal sealed record HillsideFile
{
    public const string FileName = "hillside/hillside.json";
    public const string FeelFileName = "hillside/feel.json";
    public const string MovesFileName = "hillside/moves.json";
    public const string EnemiesFileName = "hillside/enemies.json";

    public static DataFormat<HillsideFile> Format { get; } = new(
        "hillside", version: 1, "The hillside: what the hero can take, and the map.", HillsideJson.Default.HillsideFile);

    [DataValue("What the hero can take, and what happens when she is hit or jumps on somebody.")]
    public required FighterSettings Hero { get; init; }

    [DataValue("How high she bounces from an enemy while the player holds the jump, in tiles.", Minimum = 0, Maximum = 20)]
    public required float BounceTilesHighWithJump { get; init; }

    [DataValue(
        "The map. The hero begins at the mark 'hero' and wants to reach 'goal'. After she was at 'resting-place', she begins again there. Each mark "
            + "with the name of an enemy is its home. The marks of the things are in side/ground.json.")]
    public required TileMapEntry Map { get; init; }
}

/// <summary>The contents of <c>hillside/look.json</c>: how the hillside looks and sounds.</summary>
internal sealed record HillsideLook
{
    public const string FileName = "hillside/look.json";

    public static DataFormat<HillsideLook> Format { get; } = new(
        "hillside-look", version: 1, "How the hillside looks and sounds.", HillsideJson.Default.HillsideLook);

    [DataValue("How many tiles the picture is wide at least.", Minimum = 5, Maximum = 200)]
    public required float ViewTilesWide { get; init; }

    [DataValue("How many tiles the picture is high.", Minimum = 5, Maximum = 200)]
    public required float ViewTilesHigh { get; init; }

    [DataValue("How the view follows the hero.")]
    public required LevelCameraSettings Camera { get; init; }

    [DataValue("The pictures behind the hillside, from the farthest one to the nearest.")]
    public required IReadOnlyList<FarPicture> Background { get; init; }

    [DataValue("The hero.")]
    public required SideHeroLook Hero { get; init; }

    [DataValue("Each kind of enemy, by its name.")]
    public required IReadOnlyDictionary<string, SideFigureLook> Enemies { get; init; }

    [DataValue("The flags at the goal and at the resting place. They rise when the hero was there.")]
    public required SideFigureLook Goal { get; init; }

    [DataValue("Warnings and shots.")]
    public required AttackLook Attacks { get; init; }

    [DataValue("The line at the top after the hero was driven off. The name of an action in braces, such as {throw}, becomes its key.")]
    public required string OverText { get; init; }

    [DataValue("The line at the top when she is at the flag, but somebody still guards it.")]
    public required string GuardedText { get; init; }

    [DataValue("The line at the top when she reached the goal.")]
    public required string GoalText { get; init; }

    [DataValue("The line at the bottom.")]
    public required string HelpText { get; init; }

    [DataValue("What helps against an enemy, by its name. It is the line at the bottom while one of them is after the hero.")]
    public required IReadOnlyDictionary<string, string> Hints { get; init; }

    [DataValue("The sound of a jump.", FileExtension = ".wav")]
    public required string JumpSound { get; init; }

    [DataValue("The sound at the goal.", FileExtension = ".wav")]
    public required string GoalSound { get; init; }

    [DataValue("The sounds of the fight.")]
    public required FightSoundsLook Sounds { get; init; }
}

/// <summary>The code that .NET generates for reading and writing the files of the hillside.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(HillsideFile))]
[JsonSerializable(typeof(HillsideLook))]
internal sealed partial class HillsideJson : JsonSerializerContext;

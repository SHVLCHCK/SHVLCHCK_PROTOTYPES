// 261230_code
// 261230_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Enemies;
using Shvlchck.Fights;
using Shvlchck.FightViews;
using Shvlchck.Graphics;
using Shvlchck.MapViews;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;

namespace Shvlchck.Games.CommonGround.Green;

/// <summary>The contents of <c>green/green.json</c>: the heroine, who comes, and the map.</summary>
internal sealed record GreenFile
{
    public const string FileName = "green/green.json";
    public const string MovesFileName = "green/moves.json";
    public const string EnemiesFileName = "green/enemies.json";
    public const string WavesFileName = "green/waves.json";

    public static DataFormat<GreenFile> Format { get; } = new(
        "green", version: 1, "The green: the heroine, who comes, and the map.", GreenJson.Default.GreenFile);

    [DataValue("How the heroine walks.")]
    public required WalkSettings Walk { get; init; }

    [DataValue("What the heroine can take, and what happens when she is hit.")]
    public required FighterSettings Heroine { get; init; }

    [DataValue("Which of the 'difficulties' in waves.json is chosen at first.")]
    public required string StartsWith { get; init; }

    [DataValue("The rats, for a player who tries a crowd instead of a round.")]
    public required EnemyCrowdSettings Crowd { get; init; }

    [DataValue("The enemies who live on the green when a crowd is there.")]
    public required EnemyHomesSettings Residents { get; init; }

    [DataValue("The holes, which catch the badger.")]
    public required HoleRule Holes { get; init; }

    [DataValue(
        "The map. The mark 'heroine' is where she begins, rats come from the marks 'arrival', each mark 'hole' is a hole, and each mark with the "
            + "name of a resident is a home. The waves can use all marks. A solid tile without a mark is a wall. The marks of grounds and things "
            + "are in ground/ground.json.")]
    public required TileMapEntry Map { get; init; }
}

/// <summary>When a hole catches somebody. It is the only rule of the badger that the engine does not know.</summary>
internal sealed record HoleRule
{
    [DataValue("The move that begins when somebody dashes into a hole. Whoever does not know it runs over the hole.")]
    public required string Begins { get; init; }

    [DataValue("How far in front of its middle somebody steps into a hole, in tiles.", Minimum = 0, Maximum = 10)]
    public required float TilesInFront { get; init; }

    [DataValue("How near the hole has to be to that place, in tiles.", Minimum = 0, Maximum = 10)]
    public required float WithinTiles { get; init; }
}

/// <summary>The contents of <c>green/look.json</c>: how the green looks and sounds.</summary>
internal sealed record LookFile
{
    public const string FileName = "green/look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "green-look", version: 1, "How the green looks and sounds.", GreenJson.Default.LookFile);

    [DataValue("How many tiles the picture is wide at least.", Minimum = 5, Maximum = 200)]
    public required float ViewTilesWide { get; init; }

    [DataValue("How many tiles the picture is high.", Minimum = 5, Maximum = 200)]
    public required float ViewTilesHigh { get; init; }

    [DataValue("How the view follows the heroine.")]
    public required LevelCameraSettings Camera { get; init; }

    [DataValue("The heroine.")]
    public required HeroLook Heroine { get; init; }

    [DataValue("Each kind of enemy, by its name.")]
    public required IReadOnlyDictionary<string, MapFigureLook> Enemies { get; init; }

    [DataValue("Warnings, shots and clouds.")]
    public required AttackLook Attacks { get; init; }

    [DataValue("How long an enemy is white after a hit.", Minimum = 0, Maximum = 2)]
    public required float SecondsOfWhite { get; init; }

    [DataValue("The texts.")]
    public required GreenTexts Texts { get; init; }

    [DataValue("The sounds of the fight.")]
    public required FightSoundsLook Sounds { get; init; }

    [DataValue("When a wave begins.", FileExtension = ".wav")]
    public required string WaveSound { get; init; }

    [DataValue("When the heroine picks up a heart.", FileExtension = ".wav")]
    public required string HeartSound { get; init; }

    [DataValue("When all waves are over.", FileExtension = ".wav")]
    public required string WonSound { get; init; }
}

/// <summary>The texts on the screen. The name of an action in braces, such as <c>{swing}</c>, becomes the key that does it now.</summary>
internal sealed record GreenTexts
{
    [DataValue("The line at the top before the first fight.")]
    public required string Welcome { get; init; }

    [DataValue("The line at the top after the heroine was driven off.")]
    public required string Over { get; init; }

    [DataValue("The line at the top after the last wave.")]
    public required string Won { get; init; }

    [DataValue("What stands below it while the player chooses what comes next. {game} is the name of it.")]
    public required string Choice { get; init; }

    [DataValue("The name of a round with waves, by its difficulty.")]
    public required IReadOnlyDictionary<string, string> Rounds { get; init; }

    [DataValue("The name of a crowd. {count} is how many rats are in it.")]
    public required string Crowd { get; init; }

    [DataValue("The line at the top during a round. {wave} is which wave it is, {waves} how many there are, and {left} how many enemies are left.")]
    public required string WaveCount { get; init; }

    [DataValue("The line at the top with a crowd. {count} is how many rats there are, and {beaten} how many were driven off.")]
    public required string CrowdCount { get; init; }

    [DataValue("The line at the bottom.")]
    public required string Help { get; init; }

    [DataValue("The line at the bottom with a crowd.")]
    public required string CrowdHelp { get; init; }

    [DataValue("What helps against an enemy, by its name. It is the line at the bottom while one of them is there.")]
    public required IReadOnlyDictionary<string, string> Hints { get; init; }
}

/// <summary>The code that .NET generates for reading and writing the files of the green.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(GreenFile))]
[JsonSerializable(typeof(LookFile))]
internal sealed partial class GreenJson : JsonSerializerContext;

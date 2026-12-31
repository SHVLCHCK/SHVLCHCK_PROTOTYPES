// 261228_code
// 261228_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>The contents of <c>cast.json</c>: everybody who can be on the stage.</summary>
internal sealed record CastFile
{
    public const string FileName = "cast.json";

    public static DataFormat<CastFile> Format { get; } = new(
        "cast", version: 1, "Everybody who can be on the stage.", WellSpokenJson.Default.CastFile);

    [DataValue("The people, badgers and jars. Each has the name of their usual voice in voices/voices.json.")]
    public required IReadOnlyDictionary<string, CastMember> People { get; init; }

    /// <summary>The same people, for the scenes.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, SceneCastMember> ForScenes => forScenes ??= People.ToDictionary(
        member => member.Key,
        member => new SceneCastMember(member.Value.Name, member.Value.Stands, member.Value.NameColor),
        StringComparer.Ordinal);

    private IReadOnlyDictionary<string, SceneCastMember>? forScenes;
}

/// <summary>Somebody who can be on the stage.</summary>
internal sealed record CastMember
{
    [DataValue("The name that the player reads above the words.")]
    public required string Name { get; init; }

    [DataValue("The color of the name.")]
    public required Color NameColor { get; init; }

    [DataValue("The echo that goes wherever they go, such as that of a jar, by its name in sounds.json. Without it, it is that of the place.")]
    public string? Echo { get; init; }

    [DataValue("Where they stand when a scene does not say it.")]
    public required StageSpot Stands { get; init; }

    [DataValue("The person who shows. Everybody has either this or 'jar'.")]
    public PersonOnStage? Person { get; init; }

    [DataValue("The jar that shows. Its pictures have the same name in scenery.json. Everybody has either this or 'person'.")]
    public JarOnStage? Jar { get; init; }
}

/// <summary>A person or the badger, who is made of painted pictures.</summary>
internal sealed record PersonOnStage
{
    [DataValue("The file with their pictures, such as figures/heroine.json.", FileExtension = ".json")]
    public required string Figure { get; init; }

    [DataValue("How much room they take from side to side, in the unit of stage.json. Others step aside for it.", Minimum = 0, Maximum = 2000)]
    public required float Room { get; init; }

    [DataValue("Who is in front of whom. A higher number is nearer to the player. Jars are in front of everybody.", Minimum = 0, Maximum = 100)]
    public required int Depth { get; init; }
}

/// <summary>A jar with a voice in it.</summary>
internal sealed record JarOnStage
{
    [DataValue("Whether it opens without the player, such as one that falls. Without it, the player opens it by hand.")]
    public bool? OpensByItself { get; init; }

    [DataValue("What the player pulls off to open it, for the words that say how. Without it, it is that of jars.json.")]
    public string? Closing { get; init; }
}

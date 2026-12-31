// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.Voices;

/// <summary>The contents of <c>cast.json</c>: who can be heard, and what they say.</summary>
internal sealed record CastFile
{
    public const string FileName = "cast.json";

    public static DataFormat<CastFile> Format { get; } = new(
        "cast", version: 1, "Everybody who can be heard, with what they say.", VoicesJson.Default.CastFile);

    [DataValue("The people, badgers and jars, in the order of their buttons. There is room for 12.")]
    public required IReadOnlyList<Speaker> Speakers { get; init; }
}

/// <summary>Somebody who can be heard.</summary>
internal sealed record Speaker
{
    [DataValue("The name on the button.")]
    public required string Name { get; init; }

    [DataValue("The name of the voice in voices.json.", IsVoiceName = true)]
    public required string Voice { get; init; }

    [DataValue("The color of the face.")]
    public required Color Color { get; init; }

    [DataValue("The name of the echo in listening.json that the voice has at first.")]
    public required string Echo { get; init; }

    [DataValue("What they say. There is room for 6 lines.", IsSpoken = true)]
    public required IReadOnlyList<string> Lines { get; init; }
}

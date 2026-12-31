// 261227_code
// 261227_documentation
using Shvlchck.Audio;
using Shvlchck.Core;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>The contents of <c>sounds.json</c>: what is heard, and how loud.</summary>
internal sealed record SoundsFile
{
    public const string FileName = "sounds/sounds.json";

    public static DataFormat<SoundsFile> Format { get; } = new(
        "sounds", version: 1, "What is heard, and how loud.", TurnedEarthJson.Default.SoundsFile);

    [DataValue("By how much a repeated sound can be higher or lower, from 0 for none.", Minimum = 0, Maximum = 0.5f)]
    public required float PitchRange { get; init; }

    [DataValue("How far somebody walks from one step to the next, in tiles.", Minimum = 0.1f, Maximum = 10)]
    public required float TilesBetweenSteps { get; init; }

    [DataValue("At least this much time passes between two sounds of a voice, in seconds.", Minimum = 0.01f, Maximum = 1)]
    public required float SecondsBetweenLetters { get; init; }

    [DataValue("How high each one speaks, by their name as the conversations write it.")]
    public required IReadOnlyDictionary<string, float> VoicePitches { get; init; }

    [DataValue("The blow of each kind of piece, by its name in pieces.json or badger.json.")]
    public required IReadOnlyDictionary<string, SoundEntry> Strikes { get; init; }

    [DataValue("The special of each kind of piece that has one, by its name in pieces.json.")]
    public required IReadOnlyDictionary<string, SoundEntry> Specials { get; init; }

    [DataValue("When somebody is chosen.")]
    public required SoundEntry Choose { get; init; }

    [DataValue("A step.")]
    public required SoundEntry Step { get; init; }

    [DataValue("A shovel enters the earth.")]
    public required SoundEntry Dig { get; init; }

    [DataValue("The earth is thrown.")]
    public required SoundEntry ThrowEarth { get; init; }

    [DataValue("A boar is dazed.")]
    public required SoundEntry Dazed { get; init; }

    [DataValue("Somebody is out.")]
    public required SoundEntry Out { get; init; }

    [DataValue("The badger says what it will do.")]
    public required SoundEntry Announce { get; init; }

    [DataValue("The badger charges.")]
    public required SoundEntry Charge { get; init; }

    [DataValue("The badger bursts up.")]
    public required SoundEntry Burst { get; init; }

    [DataValue("The badger is stuck in a ditch.")]
    public required SoundEntry Stuck { get; init; }

    [DataValue("The badger digs itself in.")]
    public required SoundEntry DigIn { get; init; }

    [DataValue("The badger climbs out.")]
    public required SoundEntry ClimbOut { get; init; }

    [DataValue("The badger leaves a stink cloud.")]
    public required SoundEntry Cloud { get; init; }

    [DataValue("A new round begins.")]
    public required SoundEntry NewRound { get; init; }

    [DataValue("A battle is won.")]
    public required SoundEntry Won { get; init; }

    [DataValue("A battle is lost.")]
    public required SoundEntry Lost { get; init; }

    [DataValue("Another line of a menu is selected.")]
    public required SoundEntry MenuMove { get; init; }

    [DataValue("A line of a menu is chosen.")]
    public required SoundEntry MenuSelect { get; init; }

    [DataValue("The voice of whoever speaks.")]
    public required SoundEntry Talk { get; init; }

    /// <summary>Lists all of them, to load each once.</summary>
    /// <summary>Finds sounds for somebody who is not in the game.</summary>
    /// <param name="pieceKeys">Everybody there is.</param>
    public IEnumerable<string> FindMistakes(IReadOnlyList<string> pieceKeys)
    {
        foreach ((string list, IEnumerable<string> keys) in new[] { ("strikes", Strikes.Keys), ("specials", Specials.Keys) })
        {
            foreach (string key in keys.Where(key => !pieceKeys.Contains(key)))
            {
                yield return $"'{list}' has '{key}', who is nobody. The keys are {string.Join(", ", pieceKeys)}.";
            }
        }
    }

    public IEnumerable<SoundEntry> ListAll()
    {
        return
        [
            .. Strikes.Values, .. Specials.Values, Choose, Step, Dig, ThrowEarth, Dazed, Out, Announce, Charge, Burst, Stuck, DigIn,
            ClimbOut, Cloud, NewRound, Won, Lost, MenuMove, MenuSelect, Talk,
        ];
    }
}

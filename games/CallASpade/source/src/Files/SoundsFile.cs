// 261227_code
// 261227_documentation
using Shvlchck.Audio;
using Shvlchck.Core;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>sounds/sounds.json</c>: what is heard, and how loud.</summary>
internal sealed record SoundsFile
{
    public const string FileName = "sounds/sounds.json";

    public static DataFormat<SoundsFile> Format { get; } = new(
        "sounds", version: 1, "What is heard, and how loud.", CallASpadeJson.Default.SoundsFile);

    [DataValue("By how much a repeated sound can be higher or lower, from 0 for none.", Minimum = 0, Maximum = 0.5f)]
    public required float PitchRange { get; init; }

    [DataValue("At least this much time passes between two sounds of a voice, in seconds.", Minimum = 0.01f, Maximum = 1)]
    public required float SecondsBetweenLetters { get; init; }

    [DataValue("How high each one speaks, by the name that the conversations write.")]
    public required IReadOnlyDictionary<string, float> VoicePitches { get; init; }

    [DataValue("A card is picked up. One of them is heard.")]
    public required IReadOnlyList<SoundEntry> PickUp { get; init; }

    [DataValue("A card is put down. One of them is heard.")]
    public required IReadOnlyList<SoundEntry> PutDown { get; init; }

    [DataValue("A card turns over, or comes from the pile. One of them is heard.")]
    public required IReadOnlyList<SoundEntry> TurnOver { get; init; }

    [DataValue("A carried card comes above another hole.")]
    public required SoundEntry Move { get; init; }

    [DataValue("A game is dealt.")]
    public required SoundEntry Shuffle { get; init; }

    [DataValue("A hole that is not deep yet gets deeper.")]
    public required SoundEntry DigShallow { get; init; }

    [DataValue("A hole of middle depth gets deeper.")]
    public required SoundEntry DigMiddle { get; init; }

    [DataValue("A deep hole gets deeper.")]
    public required SoundEntry DigDeep { get; init; }

    [DataValue("Somebody takes a treasure.")]
    public required SoundEntry Treasure { get; init; }

    [DataValue("A hole caves in.")]
    public required SoundEntry CaveIn { get; init; }

    [DataValue("Earth is thrown back.")]
    public required SoundEntry Heap { get; init; }

    [DataValue("A honey cake.")]
    public required SoundEntry HoneyCake { get; init; }

    [DataValue("Bees.")]
    public required SoundEntry Bees { get; init; }

    [DataValue("The hammer.")]
    public required SoundEntry Hammer { get; init; }

    [DataValue("The spectacles.")]
    public required SoundEntry Spectacles { get; init; }

    [DataValue("The claw.")]
    public required SoundEntry Claw { get; init; }

    [DataValue("Somebody plays one more card.")]
    public required SoundEntry OnceMore { get; init; }

    [DataValue("A game is won. It is heard only without music.")]
    public required SoundEntry Won { get; init; }

    [DataValue("A game is lost. It is heard only without music.")]
    public required SoundEntry Lost { get; init; }

    [DataValue("The voice of whoever speaks.")]
    public required SoundEntry Talk { get; init; }

    [DataValue("Another line of a menu is selected.")]
    public required SoundEntry MenuMove { get; init; }

    [DataValue("A line of a menu is chosen.")]
    public required SoundEntry MenuSelect { get; init; }

    [DataValue("The crackle of the hearth, which repeats all the time.")]
    public required SoundEntry Hearth { get; init; }

    public IEnumerable<SoundEntry> ListAll()
    {
        return
        [
            .. PickUp, .. PutDown, .. TurnOver, Move, Shuffle, DigShallow, DigMiddle, DigDeep, Treasure, CaveIn, Heap, HoneyCake, Bees,
            Hammer, Spectacles, Claw, OnceMore, Won, Lost, Talk, MenuMove, MenuSelect, Hearth,
        ];
    }

    /// <summary>Finds lists without a sound.</summary>
    public IEnumerable<string> FindMistakes()
    {
        foreach ((string name, IReadOnlyList<SoundEntry> list) in new[] { ("pickUp", PickUp), ("putDown", PutDown), ("turnOver", TurnOver) })
        {
            if (list.Count == 0)
            {
                yield return $"'{name}' is empty. It needs at least one sound.";
            }
        }
    }
}

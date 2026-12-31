// 261226_code
// 261226_documentation
using Shvlchck.Audio;
using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of <c>sounds/sounds.json</c>: what is heard, and how loud.</summary>
internal sealed record SoundsFile
{
    public const string FileName = "sounds/sounds.json";

    public static DataFormat<SoundsFile> Format { get; } = new(
        "sounds", version: 1, "The sounds of Deep Sett.", DeepSettJson.Default.SoundsFile);

    [DataValue(
        "How much higher or lower a step, a swing or a hit can sound than in its file, so that they are not all alike. 0.1 is a tenth.",
        Minimum = 0,
        Maximum = 0.5)]
    public required float PitchRange { get; init; }

    [DataValue("The shortest time from one step sound to the next, in seconds.", Minimum = 0, Maximum = 2)]
    public required float SecondsBetweenSteps { get; init; }

    [DataValue("The shortest time from one sound of a voice to the next while words appear, in seconds.", Minimum = 0.02, Maximum = 2)]
    public required float SecondsBetweenLetters { get; init; }

    [DataValue(
        "How high each voice is, by the mark of the villager. 1 is as in the file of 'talk', which is also used for somebody who is not "
            + "here. The bird has its own sound.")]
    public required IReadOnlyDictionary<string, float> VoicePitches { get; init; }

    [DataValue("Each step of the hero.")]
    public required SoundEntry Step { get; init; }

    [DataValue("She swings the shovel.")]
    public required SoundEntry Swing { get; init; }

    [DataValue("She rolls.")]
    public required SoundEntry Roll { get; init; }

    [DataValue("The blade goes into the ground.")]
    public required SoundEntry Dig { get; init; }

    [DataValue("The earth flies off the blade.")]
    public required SoundEntry Throw { get; init; }

    [DataValue("The shovel hits an enemy.")]
    public required SoundEntry Hit { get; init; }

    [DataValue("An enemy is beaten.")]
    public required SoundEntry EnemyBeaten { get; init; }

    [DataValue("A blow bounces off the badger.")]
    public required SoundEntry Clank { get; init; }

    [DataValue("The spit of a toad bursts.")]
    public required SoundEntry Spit { get; init; }

    [DataValue("The shovel sweeps the spit away.")]
    public required SoundEntry Sweep { get; init; }

    [DataValue("Something hurts her.")]
    public required SoundEntry Hurt { get; init; }

    [DataValue("That was her last hit.")]
    public required SoundEntry Beaten { get; init; }

    [DataValue("An enemy notices her.")]
    public required SoundEntry Notice { get; init; }

    [DataValue("An enemy warns, and will attack soon.")]
    public required SoundEntry Warn { get; init; }

    [DataValue("An enemy attacks.")]
    public required SoundEntry Attack { get; init; }

    [DataValue("An enemy runs into a wall.")]
    public required SoundEntry Thud { get; init; }

    [DataValue("She rests at a fire.")]
    public required SoundEntry Rest { get; init; }

    [DataValue("She opens a chest or a door.")]
    public required SoundEntry Open { get; init; }

    [DataValue("She gets an item.")]
    public required SoundEntry Item { get; init; }

    [DataValue("She eats something.")]
    public required SoundEntry Eat { get; init; }

    [DataValue("A door stays locked.")]
    public required SoundEntry Locked { get; init; }

    [DataValue("Another line of a menu, a list or an answer is selected, or a setting changes.")]
    public required SoundEntry MenuMove { get; init; }

    [DataValue("A line of a menu or an answer is chosen, or a menu or the inventory opens or closes.")]
    public required SoundEntry MenuSelect { get; init; }

    [DataValue("The voice of a villager while words appear.")]
    public required SoundEntry Talk { get; init; }

    [DataValue("The voice of the honeyguide.")]
    public required SoundEntry Bird { get; init; }

    [DataValue("The badger notices her, or its next stage begins.")]
    public required SoundEntry BadgerRoar { get; init; }

    [DataValue("The badger warns.")]
    public required SoundEntry BadgerWarn { get; init; }

    [DataValue("The badger charges.")]
    public required SoundEntry BadgerCharge { get; init; }

    [DataValue("The badger digs in.")]
    public required SoundEntry BadgerDig { get; init; }

    [DataValue("The badger bursts up.")]
    public required SoundEntry BadgerBurst { get; init; }

    [DataValue("The badger is stuck.")]
    public required SoundEntry BadgerStuck { get; init; }

    [DataValue("The shovel hurts the badger.")]
    public required SoundEntry BadgerHit { get; init; }

    [DataValue("The badger gives up.")]
    public required SoundEntry BadgerDefeated { get; init; }

    [DataValue("The badger is gone for good.")]
    public required SoundEntry BadgerFlees { get; init; }

    [DataValue("The badger leaves a stink cloud.")]
    public required SoundEntry Cloud { get; init; }
}

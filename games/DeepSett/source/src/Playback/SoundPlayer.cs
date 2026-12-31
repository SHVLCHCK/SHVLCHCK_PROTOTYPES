// 261226_code
// 261226_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;

namespace Shvlchck.Games.DeepSett.Playback;

/// <summary>Plays the sounds of the game. It never changes the game.</summary>
internal sealed class SoundPlayer
{
    private const int Seed = 1;

    private readonly SoundsFile file;
    private readonly SoundMixer mixer;
    private readonly Dictionary<string, Sound> sounds;
    private readonly int stepsBetweenFootsteps;
    private readonly int stepsBetweenLetters;

    /// <summary>Its own, because the numbers of the game must stay the same with and without sound.</summary>
    private readonly RandomNumbers random = new(Seed);

    private int stepsSinceFootstep;
    private int stepsSinceLetter;

    /// <summary>Reads all the sounds.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="file">What is heard, and how loud.</param>
    /// <param name="mixer">What plays it.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <exception cref="ShvlchckException">Thrown when a sound is missing or damaged.</exception>
    public SoundPlayer(GameData data, SoundsFile file, SoundMixer mixer, int stepsPerSecond)
    {
        this.file = file;
        this.mixer = mixer;
        stepsBetweenFootsteps = (int)MathF.Round(file.SecondsBetweenSteps * stepsPerSecond);
        stepsBetweenLetters = (int)MathF.Round(file.SecondsBetweenLetters * stepsPerSecond);
        stepsSinceFootstep = stepsBetweenFootsteps;
        stepsSinceLetter = stepsBetweenLetters;
        sounds = ListAll(file).Select(entry => entry.File).Distinct().ToDictionary(name => name, name => Sound.Load(data, name));
    }

    /// <summary>Gives the sound of something that happens in a fight, or null when it is silent.</summary>
    public static SoundEntry? Find(SoundsFile file, FightEventKind kind)
    {
        return kind switch
        {
            FightEventKind.SwingStarted => file.Swing,
            FightEventKind.RollStarted => file.Roll,
            FightEventKind.HeroHurt => file.Hurt,
            FightEventKind.HeroBeaten => file.Beaten,
            FightEventKind.Rested => file.Rest,
            FightEventKind.EnemyNoticed => file.Notice,
            FightEventKind.EnemyWarned => file.Warn,
            FightEventKind.EnemyAttacked => file.Attack,
            FightEventKind.EnemyHit => file.Hit,
            FightEventKind.EnemyBeaten => file.EnemyBeaten,
            FightEventKind.EnemyRanIntoWall => file.Thud,
            FightEventKind.SpitBurst => file.Spit,
            FightEventKind.SpitSweptAway => file.Sweep,
            FightEventKind.BadgerNoticed or FightEventKind.BadgerStageBegan => file.BadgerRoar,
            FightEventKind.BadgerWarned => file.BadgerWarn,
            FightEventKind.BadgerCharged => file.BadgerCharge,
            FightEventKind.BadgerDugIn => file.BadgerDig,
            FightEventKind.BadgerBurstUp => file.BadgerBurst,
            FightEventKind.BadgerGotStuck => file.BadgerStuck,
            FightEventKind.BlowBouncedOff => file.Clank,
            FightEventKind.BadgerHit => file.BadgerHit,
            FightEventKind.BadgerDefeated => file.BadgerDefeated,
            FightEventKind.BadgerDrivenOff => file.BadgerFlees,
            FightEventKind.CloudLeft => file.Cloud,

            // Nothing happens to anybody that one could hear.
            FightEventKind.AttackDodged or FightEventKind.StartedAgain or FightEventKind.EnemyGaveUp => null,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Say which sound it has, or that it is silent."),
        };
    }

    /// <summary>Lets time go by. Call this once in every step of the game.</summary>
    public void Step()
    {
        stepsSinceFootstep++;
        stepsSinceLetter++;
    }

    /// <summary>Plays what happened in the last step of a fight.</summary>
    public void PlayEvents(FightEvents events)
    {
        for (int index = 0; index < events.Current.Count; index++)
        {
            FightEventKind kind = events.Current[index].Kind;

            if (Find(file, kind) is SoundEntry entry)
            {
                bool varies = kind is FightEventKind.SwingStarted or FightEventKind.EnemyHit;
                Play(entry, varies ? NextPitch() : 1f);
            }
        }
    }

    /// <summary>A foot of the hero touches the ground.</summary>
    public void PlayFootstep()
    {
        if (stepsSinceFootstep >= stepsBetweenFootsteps)
        {
            stepsSinceFootstep = 0;
            Play(file.Step, NextPitch());
        }
    }

    public void PlayDig()
    {
        Play(file.Dig, NextPitch());
    }

    public void PlayThrow()
    {
        Play(file.Throw, NextPitch());
    }

    public void PlayOpen()
    {
        Play(file.Open);
    }

    public void PlayItem()
    {
        Play(file.Item);
    }

    public void PlayEat()
    {
        Play(file.Eat);
    }

    public void PlayLocked()
    {
        Play(file.Locked);
    }

    public void PlayMenu(bool hasMoved, bool hasChosen)
    {
        if (hasChosen)
        {
            Play(file.MenuSelect);
        }
        else if (hasMoved)
        {
            Play(file.MenuMove);
        }
    }

    /// <summary>Gives a voice to words that appear. Not every letter has a sound, or it would be one long noise.</summary>
    /// <param name="speaker">The mark of who speaks.</param>
    public void PlayVoice(string speaker)
    {
        if (stepsSinceLetter < stepsBetweenLetters)
        {
            return;
        }

        stepsSinceLetter = 0;

        if (speaker == AreaMark.Honeyguide)
        {
            Play(file.Bird, NextPitch());
        }
        else
        {
            Play(file.Talk, file.VoicePitches.GetValueOrDefault(speaker, 1f) * NextPitch());
        }
    }

    private static SoundEntry[] ListAll(SoundsFile file)
    {
        return
        [
            file.Step, file.Swing, file.Roll, file.Dig, file.Throw, file.Hit, file.EnemyBeaten, file.Clank, file.Spit, file.Sweep,
            file.Hurt, file.Beaten, file.Notice, file.Warn, file.Attack, file.Thud, file.Rest, file.Open, file.Item, file.Eat,
            file.Locked, file.MenuMove, file.MenuSelect, file.Talk, file.Bird, file.BadgerRoar, file.BadgerWarn, file.BadgerCharge,
            file.BadgerDig, file.BadgerBurst, file.BadgerStuck, file.BadgerHit, file.BadgerDefeated, file.BadgerFlees, file.Cloud,
        ];
    }

    private float NextPitch()
    {
        return random.NextFloat(1f - file.PitchRange, 1f + file.PitchRange);
    }

    private void Play(SoundEntry entry, float pitch = 1f)
    {
        mixer.PlayEffect(sounds[entry.File], entry.Volume, pitch: pitch);
    }
}

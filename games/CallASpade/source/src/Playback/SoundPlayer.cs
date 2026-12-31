// 261227_code
// 261227_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Games.CallASpade.Showing;

namespace Shvlchck.Games.CallASpade.Playback;

/// <summary>Plays the sounds, together with what is seen. It never changes the game.</summary>
internal sealed class SoundPlayer : IDisposable
{
    private const int Seed = 1;

    /// <summary>A hole up to this deep sounds light, and from <see cref="DeepFrom"/> on heavy.</summary>
    private const int ShallowUpTo = 4;
    private const int DeepFrom = 9;

    private readonly SoundsFile file;
    private readonly SoundMixer mixer;
    private readonly Dictionary<string, Sound> sounds;

    /// <summary>Its own, because the numbers of the game must stay the same with and without sound.</summary>
    private readonly RandomNumbers random = new(Seed);

    private SoundLoop? hearth;
    private DuelDesk? followed;
    private int? carried;
    private int? target;
    private int? depth;
    private int playedCards;
    private float secondsSinceLetter;

    /// <summary>Reads all the sounds and begins the crackle of the hearth.</summary>
    public SoundPlayer(GameData data, SoundsFile file, SoundMixer mixer)
    {
        this.file = file;
        this.mixer = mixer;
        sounds = file.ListAll().Select(entry => entry.File).Distinct().ToDictionary(name => name, name => Sound.Load(data, name));
        hearth = mixer.PlayLoop(sounds[file.Hearth.File], file.Hearth.Volume);
    }

    public void Dispose()
    {
        hearth?.Stop();
        hearth = null;
    }

    /// <summary>Lets the time go by that a voice has to wait.</summary>
    public void Step(float seconds)
    {
        secondsSinceLetter += seconds;
    }

    /// <summary>Plays what the hand of the player does, in a step in which the game is played.</summary>
    public void FollowHand(DuelDesk desk)
    {
        if (!ReferenceEquals(desk, followed))
        {
            followed = desk;
            carried = null;
            target = null;
            depth = null;
            playedCards = desk.History.Count;
        }

        // The card of the computer turns over, which TableMovement tells.
        int? nowCarried = desk.IsComputersTurn ? null : desk.CarriedCard;
        int? nowTarget = nowCarried is null ? null : desk.TargetHole;
        int? nowDepth = nowCarried is null ? null : desk.Question?.Digs;
        bool wasPlayed = desk.History.Count != playedCards;

        if (nowCarried is not null && carried is null)
        {
            Play(Pick(file.PickUp));
        }
        else if (nowCarried is null && carried is not null && !wasPlayed)
        {
            Play(Pick(file.PutDown));
        }
        else if ((nowTarget is not null && nowTarget != target) || (nowDepth is not null && depth is not null && nowDepth != depth))
        {
            Play(file.Move);
        }

        carried = nowCarried;
        target = nowTarget;
        depth = nowDepth;
        playedCards = desk.History.Count;
    }

    /// <summary>Plays what can be seen on the table just now.</summary>
    /// <param name="moment">What happened.</param>
    /// <param name="setup">What the duel is played with, which says what a card is.</param>
    public void Play(in TableMoment moment, DuelSetup setup)
    {
        switch (moment.Kind)
        {
            case TableMomentKind.Dealt:
                Play(file.Shuffle);
                break;

            case TableMomentKind.Drawn or TableMomentKind.CardShown:
                Play(Pick(file.TurnOver));
                break;

            case TableMomentKind.CardHit:
                PlayHit(moment.Outcome, setup.Cards[moment.Outcome.Command.Card].Kind);
                break;
        }
    }

    public void PlayWon()
    {
        Play(file.Won);
    }

    public void PlayLost()
    {
        Play(file.Lost);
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
    /// <param name="speaker">The name of who speaks, or null when nobody does.</param>
    public void PlayVoice(string? speaker)
    {
        if (secondsSinceLetter >= file.SecondsBetweenLetters)
        {
            secondsSinceLetter = 0f;
            Play(file.Talk, file.VoicePitches.GetValueOrDefault(speaker ?? "", 1f));
        }
    }

    private void PlayHit(in PlayOutcome outcome, CardKind card)
    {
        Play(Pick(file.PutDown));
        SoundEntry? own = card switch
        {
            CardKind.HoneyCake => file.HoneyCake,
            CardKind.Bees => file.Bees,
            CardKind.Heap => file.Heap,
            CardKind.Hammer => file.Hammer,
            CardKind.Spectacles => file.Spectacles,
            CardKind.Claw => file.Claw,
            _ => null,
        };

        if (own is not null)
        {
            Play(own);
        }

        bool isTaken = false;
        bool isCavedIn = false;
        int deepest = 0;

        foreach (HoleChange change in outcome.Holes)
        {
            isTaken |= change.Kind == HoleChangeKind.Takes;
            isCavedIn |= change.Kind == HoleChangeKind.CavesIn;

            if (change.Kind is HoleChangeKind.Digs or HoleChangeKind.Takes or HoleChangeKind.CavesIn)
            {
                deepest = Math.Max(deepest, change.Dug);
            }
        }

        if (deepest > 0)
        {
            Play(deepest <= ShallowUpTo ? file.DigShallow : deepest >= DeepFrom ? file.DigDeep : file.DigMiddle);
        }

        if (isTaken)
        {
            Play(file.Treasure);
        }

        if (isCavedIn)
        {
            Play(file.CaveIn);
        }

        if (outcome.PlaysOnceMore)
        {
            Play(file.OnceMore);
        }
    }

    private SoundEntry Pick(IReadOnlyList<SoundEntry> list)
    {
        return list[random.NextInteger(0, list.Count - 1)];
    }

    private void Play(SoundEntry entry, float voicePitch = 1f)
    {
        float pitch = voicePitch * random.NextFloat(1f - file.PitchRange, 1f + file.PitchRange);
        mixer.PlayEffect(sounds[entry.File], entry.Volume, pitch: pitch);
    }
}

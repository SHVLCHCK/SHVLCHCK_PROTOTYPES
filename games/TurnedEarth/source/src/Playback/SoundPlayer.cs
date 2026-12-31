// 261227_code
// 261227_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Animating;
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Playback;

/// <summary>
/// Plays the sounds of the game, together with what is seen: it follows only what the picture shows, so whatever is in the dark stays
/// silent. It never changes the game.
/// </summary>
internal sealed class SoundPlayer
{
    private const int Seed = 1;

    private readonly SoundsFile file;
    private readonly SoundMixer mixer;
    private readonly Dictionary<string, Sound> sounds;

    /// <summary>Its own, because the numbers of the game must stay the same with and without sound.</summary>
    private readonly RandomNumbers random = new(Seed);

    private float[] tilesWalked = [];
    private string[] movements = [];
    private BattleDesk? followed;
    private int chosen = Battle.Nobody;
    private int round;
    private float secondsSinceLetter;

    /// <summary>Reads all the sounds.</summary>
    public SoundPlayer(GameData data, SoundsFile file, SoundMixer mixer)
    {
        this.file = file;
        this.mixer = mixer;
        sounds = file.ListAll().Select(entry => entry.File).Distinct().ToDictionary(name => name, name => Sound.Load(data, name));
    }

    /// <summary>Plays what happened in one step of a battle. It is only for steps in which the battle was played.</summary>
    /// <param name="desk">The battle after the step.</param>
    public void FollowBattle(BattleDesk desk)
    {
        if (!ReferenceEquals(desk, followed))
        {
            Forget(desk);
        }

        FollowMoments(desk);
        FollowMovements(desk);
        FollowCommands(desk);
    }

    /// <summary>Lets the time go by that a voice has to wait.</summary>
    public void Step(float seconds)
    {
        secondsSinceLetter += seconds;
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
            Play(file.Talk, file.VoicePitches.GetValueOrDefault(speaker ?? "", 1f) * NextPitch());
        }
    }

    /// <summary>A battle that has just begun, or was continued, makes no noise about what is there already.</summary>
    private void Forget(BattleDesk desk)
    {
        followed = desk;
        chosen = desk.Commander.Chosen;
        round = desk.Commander.Battle.Round;
        tilesWalked = new float[desk.Commander.Battle.PieceCount];
        movements = new string[desk.Commander.Battle.PieceCount];
    }

    private void FollowMoments(BattleDesk desk)
    {
        for (int index = 0; index < desk.Acts.Happened.Count; index++)
        {
            ActMoment moment = desk.Acts.Happened[index];

            SoundEntry? entry = moment.Kind switch
            {
                ActMomentKind.Struck => file.Strikes.GetValueOrDefault(desk.Commander.Battle.GetKind(moment.Piece).Key),
                ActMomentKind.EarthLoosened => file.Dig,
                ActMomentKind.EarthThrown => file.ThrowEarth,
                ActMomentKind.BurstUp => file.Burst,
                ActMomentKind.GotStuck => file.Stuck,
                ActMomentKind.DigsIn => file.DigIn,
                ActMomentKind.ClimbsOut => file.ClimbOut,
                _ => null,
            };

            if (entry is not null)
            {
                Play(entry, NextPitch());
            }
        }
    }

    /// <summary>Plays the steps of whoever is seen on their way, a charge as it begins and whoever goes home or runs away.</summary>
    private void FollowMovements(BattleDesk desk)
    {
        for (int piece = 0; piece < tilesWalked.Length; piece++)
        {
            if (desk.FindShown(piece) is null)
            {
                tilesWalked[piece] = 0f;
                movements[piece] = "";
                continue;
            }

            string movement = desk.Acts.GetPose(piece).Movement;

            if (!string.Equals(movement, movements[piece], StringComparison.Ordinal))
            {
                if (movement.StartsWith(MovementNames.Charge, StringComparison.Ordinal))
                {
                    Play(file.Charge);
                }
                else if (movement.StartsWith(MovementNames.Leave, StringComparison.Ordinal))
                {
                    Play(file.Out);
                }

                movements[piece] = movement;
            }

            tilesWalked[piece] += desk.Figures.GetDistance(piece);

            if (tilesWalked[piece] >= file.TilesBetweenSteps)
            {
                tilesWalked[piece] = 0f;
                Play(file.Step, NextPitch());
            }
        }
    }

    private void FollowCommands(BattleDesk desk)
    {
        foreach (DoneCommand done in desk.Commander.Done)
        {
            if (!done.IsSeen)
            {
                continue;
            }

            if (done.Announced.Deed != AnnouncedDeed.None)
            {
                Play(file.Announce);
            }

            if (done.Command.Kind is CommandKind.Feed or CommandKind.Whistle && done.Actor is SeenPiece actor
                && file.Specials.TryGetValue(actor.Kind.Key, out SoundEntry? special))
            {
                Play(special);
            }

            if (done.Blow is { StoppedBy: not ChargeStop.Nothing })
            {
                Play(file.Dazed);
            }

            if (done.EndOfTurn.LeavesCloud)
            {
                Play(file.Cloud);
            }
        }

        int nowChosen = desk.Commander.Chosen;

        if (nowChosen != chosen)
        {
            chosen = nowChosen;

            if (nowChosen != Battle.Nobody)
            {
                Play(file.Choose);
            }
        }

        if (desk.Commander.Battle.Round != round)
        {
            round = desk.Commander.Battle.Round;
            Play(file.NewRound);
        }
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

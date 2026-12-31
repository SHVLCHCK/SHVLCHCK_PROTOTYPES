// 261230_code
// 261230_documentation
using System.Numerics;
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Drawing;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Playback;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Games.CallASpade.Showing;
using Shvlchck.Graphics;
using Shvlchck.Music;

namespace Shvlchck.Games.CallASpade;

/// <summary>What is said, heard and played around the duels.</summary>
internal sealed partial class CallASpadeGame
{
    private ConversationBox? talk;

    /// <summary>What happens when <see cref="talk"/> is over.</summary>
    private Action? afterTalk;

    /// <summary>The guest who is seen behind the table while somebody speaks, and their face.</summary>
    private (int Guest, GuestMovement Movement)? speaker;

    private Font? talkFont;
    private SoundPlayer? sounds;
    private MusicFollower? music;

    /// <summary>The conversation that goes on, or null.</summary>
    internal ConversationBox? CurrentTalk => talk;

    /// <summary>The lines of the guest during the game.</summary>
    internal GuestChatter Chatter { get; private set; } = null!;

    /// <summary>The music, for tests.</summary>
    internal GameMusic? Music => music?.Music;

    private Font TalkFont
    {
        get => talkFont ?? throw new InvalidOperationException("The engine loads the font when the game loads.");
        set => talkFont = value;
    }

    private (int Guest, GuestMovement Movement)? SpeakerAtTable => talk is null ? null : speaker;

    /// <summary>Uses the sounds of the files, and this music.</summary>
    private void UseAudio(MusicFollower newMusic)
    {
        sounds?.Dispose();
        sounds = new SoundPlayer(data, files.Sounds, GetDevices().Mixer);
        music = newMusic;
    }

    private MusicFollower LoadMusic()
    {
        return new MusicFollower(data, GetDevices().Mixer, stepsPerSecond);
    }

    private void BeginAudioStep(float seconds)
    {
        sounds?.Step(seconds);
    }

    private void PlayMenuSounds()
    {
        sounds?.PlayMenu(Flow.HasMenuMoved, Flow.HasChosen);
    }

    private GuestChatter CreateChatter()
    {
        return new GuestChatter(files.Lines, Desk.Opponent, Desk.Seed);
    }

    private void ApplyStoryRequests()
    {
        if (Flow.IsStoryRequested)
        {
            TellStory();
        }

        if (Flow.IsGiveUpRequested)
        {
            GiveUp();
        }
    }

    /// <summary>Counts the game on the table as lost, and goes to the menu. The prepared first game can be played again.</summary>
    private void GiveUp()
    {
        if (Desk.IsComputerPlaying && !Desk.Duel.IsOver)
        {
            book.Finish(Desk.Match with { IsLesson = false }, Desk.Opponent, isWon: false);
        }

        Desk = LayTableBehindTheMenu();
        Movement = CreateMovement(isDealt: false);
        Chatter = CreateChatter();
        Flow.ShowTitle();
    }

    /// <summary>Tells the story at the door, and the end too once the evening is over.</summary>
    private void TellStory()
    {
        Music?.Play(MusicFollower.Knock);
        BeginTalks(
            book.FindNextGuest(files.Guests) is null ? [files.Story.Door, files.Story.Ending] : [files.Story.Door],
            null,
            Flow.ShowTitle);
    }

    /// <summary>Speaks before a game of the evening: at the door the first time, and then the guest.</summary>
    private void BeginEveningTalk(MatchSetup match)
    {
        if (!match.IsEvening)
        {
            Chatter.Begin(Desk.Opponent.TakesJar ? files.Room.Jars.Count - book.CountJars(files.Room.Jars.Count) : 0);
            return;
        }

        List<string> conversations = [];

        bool isAtDoor = !book.IsStoryHeard;

        if (isAtDoor)
        {
            book.HearStory();
            conversations.Add(files.Story.Door);
        }

        conversations.Add(files.Story.Guests[Desk.Opponent.Name]);

        // The badger is heard knocking, at the door and before its own game.
        if (isAtDoor || Desk.Opponent.TakesJar)
        {
            Music?.Play(MusicFollower.Knock);
        }

        BeginTalks(conversations, null, () =>
        {
            Flow.ShowDuel();
            Chatter.Begin(Desk.Opponent.TakesJar ? files.Room.Jars.Count - book.CountJars(files.Room.Jars.Count) : 0);
        });
    }

    /// <summary>Plays the tune for the end of a game, lets the guest speak after a game of the evening, and then goes on.</summary>
    /// <param name="isWon">True when the player has won.</param>
    /// <param name="showResult">Shows who has won.</param>
    private void EndWithTalk(bool isWon, Action showResult)
    {
        Chatter.Stop();
        music?.EndGame(isWon);

        // The song has its own tune, so the sound of the end is only for whoever has switched the music off.
        if (Settings.MusicVolume == 0)
        {
            if (isWon)
            {
                sounds?.PlayWon();
            }
            else
            {
                sounds?.PlayLost();
            }
        }

        if (!Desk.Match.IsEvening || !Desk.IsComputerPlaying)
        {
            showResult();
            return;
        }

        bool isEveningOver = isWon && book.FindNextGuest(files.Guests) is null;
        List<string> conversations = [files.Story.Guests[Desk.Opponent.Name]];

        if (isEveningOver)
        {
            conversations.Add(files.Story.Ending);
        }

        BeginTalks(conversations, isWon ? "won" : "lost", () =>
        {
            if (isEveningOver)
            {
                music?.EndSong();
            }

            showResult();
        });
    }

    /// <summary>Lets conversations play one after the other.</summary>
    /// <param name="conversations">Their files.</param>
    /// <param name="fact">What is true while they are told, or null.</param>
    /// <param name="then">What happens after the last one.</param>
    private void BeginTalks(IReadOnlyList<string> conversations, string? fact, Action then)
    {
        if (conversations.Count == 0)
        {
            then();
            return;
        }

        Conversation conversation = new(files.Conversations[conversations[0]], asked => asked == fact, _ => { });
        talk = new ConversationBox(conversation, files.Story.Box, TalkFont, stepsPerSecond);
        afterTalk = () => BeginTalks([.. conversations.Skip(1)], fact, then);
        speaker = null;
        LookForSpeaker();
        Flow.ShowTalk();
    }

    /// <summary>Goes on with what is said, or skips the conversation.</summary>
    private void Talk(InputState input)
    {
        if (talk is not ConversationBox current)
        {
            return;
        }

        bool isClicked = input.WasPressed("grab");
        bool isOnSkip = input.MousePosition is Vector2 mouse
            && new HudLayout(files.Hud).IsOnButton(files.Story.Skip, mouse, input.ScreenSize);

        if (input.WasPressed("back") || (isClicked && isOnSkip))
        {
            EndTalk();
            return;
        }

        current.Step(new ConversationInput(input.WasPressed("choose"), input.WasPressed("menu-up"), input.WasPressed("menu-down"))
        {
            IsClickPressed = isClicked,
            HasMouseMoved = input.HasMouseMoved,
            Pointer = input.MousePosition,
            ScreenSize = input.ScreenSize,
        });

        if (current.HasNewWords)
        {
            sounds?.PlayVoice(current.Who);
        }

        if (current.IsOver)
        {
            EndTalk();
            return;
        }

        LookForSpeaker();
    }

    private void EndTalk()
    {
        Action? then = afterTalk;
        talk = null;
        afterTalk = null;
        speaker = null;
        then?.Invoke();
    }

    /// <summary>Puts whoever speaks behind the table. Somebody who only tells something leaves the one before there.</summary>
    private void LookForSpeaker()
    {
        if (talk?.Who is not string who || !files.Story.Speakers.TryGetValue(who, out string? name))
        {
            return;
        }

        int number = Enumerable.Range(0, files.Guests.Count).First(guest => files.Guests[guest].Name == name);

        if (speaker?.Guest != number)
        {
            speaker = (number, new GuestMovement(files.Pictures.Guests[number], files.Room.Guest.ReactionSeconds, stepsPerSecond));
        }
    }

    /// <summary>Lets the sounds, the music and the guest follow what the picture shows.</summary>
    private void FollowTable(InputState input, bool isPlayed, float seconds)
    {
        GetDevices().Mixer.EffectsVolume = Settings.EffectsLoudness;
        GetDevices().Mixer.MusicVolume = Settings.MusicLoudness;
        speaker?.Movement.Step(isThinking: false, winner: null, seconds, Flow.IsCalm);

        if (isPlayed)
        {
            sounds?.FollowHand(Desk);
            Chatter.Step(seconds);
        }

        foreach (TableMoment moment in Movement.Moments)
        {
            sounds?.Play(moment, Desk.Duel.Setup);

            if (moment.Kind == TableMomentKind.CardHit)
            {
                React(moment.Outcome);
            }
        }

        Movement.Moments.Clear();
        bool isAtTable = Flow.Screen is GameScreen.Playing or GameScreen.DuelOver
            || (Desk.Duel.IsOver && Flow.Screen is GameScreen.Talking or GameScreen.LookingAtCards);
        music?.Step(isAtTable, Desk, Movement);
    }

    private void React(in PlayOutcome outcome)
    {
        music?.React(outcome);

        // The first game teaches with its own sentences.
        if (Desk.IsComputerPlaying && !Desk.Match.IsLesson && !Flow.IsQuiet && !Desk.Duel.IsOver)
        {
            Chatter.React(outcome, Desk.Duel.Setup.Cards[outcome.Command.Card].Kind);
        }
    }

    private void DrawTalk(Frame frame, Painters loaded)
    {
        loaded.Talk.Draw(frame, talk!);
        loaded.Hud.DrawSkip(frame, files.Story.Skip);
    }

    /// <summary>Draws the line of the guest beside their head.</summary>
    private void DrawLine(Frame frame, Painters loaded)
    {
        if (!Desk.IsComputerPlaying || Chatter.Line is not string line)
        {
            return;
        }

        GuestLines guest = files.Lines.Guests[Desk.Opponent.Name];
        Vector3 place = RoomPicture.FindPlace(files, Desk.Layout.Camera, new Vector2(guest.X, guest.Y));

        if (Desk.Layout.Camera.WorldToScreen(place, frame.ScreenSize) is Vector2 pixel)
        {
            loaded.Hud.DrawSpeech(frame, files.Lines, line, pixel);
        }
    }

    private void ReportStory(GameState state)
    {
        talk?.ReportState(state.AddGroup("talk"));
        state.Add("line", Chatter.Line);
        state.Add("linesAreOn", !Flow.IsQuiet);
        Music?.ReportState(state.AddGroup("music"));
    }
}

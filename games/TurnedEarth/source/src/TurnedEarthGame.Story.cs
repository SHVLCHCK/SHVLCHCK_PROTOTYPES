// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Games.TurnedEarth.Saving;

namespace Shvlchck.Games.TurnedEarth;

/// <summary>The story around the battles: the title, who speaks, what is saved and the sentences about the rules.</summary>
internal sealed partial class TurnedEarthGame
{
    private readonly int stepsPerSecond;

    /// <summary>What is saved, or null without a story, such as in a test that begins in a battle.</summary>
    private GameSaves? saves;
    private RuleSentences rules = new([]);
    private ConversationBox? talk;

    /// <summary>What happens when <see cref="talk"/> is over.</summary>
    private Action? afterTalk;

    /// <summary>The round of the battle that has been saved, or 0.</summary>
    private int savedRound;

    /// <summary>The seed of the computer in that round. The next one follows from it, so that it does not matter when the player quit.</summary>
    private int? roundSeed;
    private Vector2? mousePosition;

    /// <summary>The conversation that goes on, or null.</summary>
    internal ConversationBox? CurrentTalk => talk;

    /// <summary>The sentence about a rule that shows now, or null.</summary>
    internal string? RuleSentence => rules.Shown is string rule && IsTeaching ? files.Story.Rules[rule] : null;

    /// <summary>The rules are taught in the first battle of the story.</summary>
    private bool IsTeaching => saves is not null && battleName == files.Battles.Battles[0] && Flow.Screen == GameScreen.Playing;

    /// <summary>The files of the battles that are won, in the order of the story.</summary>
    private IReadOnlyList<string> WonBattles => [.. files.Battles.Battles.Where(name => saves!.HasWon(name))];

    private void BeginStory()
    {
        saves = new GameSaves(playerFiles);
        Flow.Level = saves.Level ?? files.Planning.Level;
        Flow.IsCalm = saves.IsCalm;
        Light.IsCalm = saves.IsCalm;
        ShowWhatCanBeChosen();
        Flow.ShowTitle();
    }

    /// <summary>Saves what is next, and tells the menus what the player can choose now.</summary>
    private void Keep(BattleSaveFile battle)
    {
        saves!.KeepBattle(battle);
        ShowWhatCanBeChosen();
    }

    private void ShowWhatCanBeChosen()
    {
        Flow.CanContinue = saves!.Battle is BattleSaveFile saved && saved.Battle.Length > 0 && files.Battles.Battles.Contains(saved.Battle);
        Flow.WonBattles = [.. WonBattles.Select(name => data.Read(name, BattleFile.Format).Title)];
    }

    private void ApplyCalm(bool wasCalm)
    {
        if (Flow.IsCalm != wasCalm)
        {
            Light.IsCalm = Flow.IsCalm;
            saves?.ChooseCalm(Flow.IsCalm);
        }
    }

    private void ApplyStoryRequests()
    {
        if (saves is null)
        {
            return;
        }

        if (Flow.Level != (saves.Level ?? files.Planning.Level))
        {
            saves.ChooseLevel(Flow.Level);
        }

        if (Flow.IsNewGameRequested)
        {
            saves.ChooseLevel(Flow.Level);
            BeginStoryBattle(files.Battles.Battles[0]);
        }
        else if (Flow.IsContinueRequested)
        {
            ContinueSaved();
        }
        else if (Flow.ChosenBattle is int chosen && chosen < WonBattles.Count)
        {
            BeginStoryBattle(WonBattles[chosen]);
        }
        else if (Flow.IsNewBattleRequested)
        {
            savedRound = 0;
            KeepFresh(battleName);
        }
    }

    /// <summary>Begins a battle of the story from its start, with what is said before it.</summary>
    private void BeginStoryBattle(string name)
    {
        if (!ChangeBattle(name))
        {
            Flow.ShowTitle();
            return;
        }

        if (name == files.Battles.Battles[0])
        {
            rules = new RuleSentences([]);
        }

        KeepFresh(name);
        BeginTalk(files.Story.Battles.GetValueOrDefault(name)?.Before, Flow.ShowBattle);
    }

    /// <summary>Keeps that this battle is next, from its start.</summary>
    private void KeepFresh(string name)
    {
        Keep(new BattleSaveFile { Battle = name, BuiltLevel = Flow.Level, ShownRules = rules.Met });
    }

    private void ContinueSaved()
    {
        if (saves!.Battle is not BattleSaveFile saved)
        {
            return;
        }

        if (!ChangeBattle(saved.Battle, saved.Round is null ? null : saved.BuiltLevel))
        {
            Flow.ShowTitle();
            return;
        }

        rules = new RuleSentences(saved.ShownRules);

        if (saved.Round is not SavedRound round || BattleSnapshot.Restore(files.Battle, round) is not Battle battle)
        {
            BeginTalk(files.Story.Battles.GetValueOrDefault(battleName)?.Before, Flow.ShowBattle);
            return;
        }

        Desk = new BattleDesk(files, random, battle) { Level = Flow.Level };
        Desk.SeedComputer(round.Seed);
        BattleSnapshot.RestoreNotes(Desk.Computer!.Notes, round);
        savedRound = battle.Round;
        roundSeed = round.Seed;
    }

    /// <summary>Saves the battle at the start of each round, when nothing is being decided.</summary>
    private void SaveStory()
    {
        Battle battle = Desk.Commander.Battle;

        if (saves is null || Flow.Screen != GameScreen.Playing || Desk.IsWatching || Desk.Computer is null || battle.Winner is not null
            || battle.Turn != Side.Villagers || battle.Round == savedRound)
        {
            return;
        }

        // The computer goes on with numbers from this seed, so that the battle can be continued as if nothing had happened.
        int seed = roundSeed is int last ? new RandomNumbers(last).NextInteger(0, int.MaxValue) : random.NextInteger(0, int.MaxValue);
        Desk.SeedComputer(seed);
        roundSeed = seed;
        Keep(new BattleSaveFile
        {
            Battle = battleName,
            BuiltLevel = builtLevel,
            ShownRules = rules.Met,
            Round = BattleSnapshot.Capture(battle, Desk.Computer.Notes, seed),
        });
        savedRound = battle.Round;
    }

    /// <summary>Keeps what was won or lost, lets the people speak and then shows the result.</summary>
    /// <param name="winner">Who has won.</param>
    /// <param name="showResult">Shows the result. It is told whether this was the last battle of the story.</param>
    private void EndBattle(Side winner, Action<bool> showResult)
    {
        PlayEnd(winner);

        if (saves is null)
        {
            showResult(false);
            return;
        }

        if (winner != Side.Villagers)
        {
            KeepFresh(battleName);
            showResult(false);
            return;
        }

        saves.AddWon(battleName);
        bool isLast = battleName == files.Battles.Battles[^1];
        rules = new RuleSentences(rules.Met);
        Keep(new BattleSaveFile { Battle = isLast ? "" : FindNextBattle(), BuiltLevel = Flow.Level, ShownRules = rules.Met });
        BeginTalk(files.Story.Battles.GetValueOrDefault(battleName)?.After, () => showResult(isLast));
    }

    /// <summary>The song has its own short tune, so the sound of the end is only for whoever has switched the music off.</summary>
    private void PlayEnd(Side winner)
    {
        Music.EndBattle(Desk, winner == Side.Villagers);

        if (Settings.MusicVolume > 0)
        {
            return;
        }

        if (winner == Side.Villagers)
        {
            GetPainters().Sounds.PlayWon();
        }
        else
        {
            GetPainters().Sounds.PlayLost();
        }
    }

    /// <summary>Lets the people speak, or goes on at once when there is nothing to say.</summary>
    private void BeginTalk(string? fileName, Action then)
    {
        if (fileName is null)
        {
            then();
            return;
        }

        Conversation conversation = new(files.Conversations[fileName], _ => false, _ => { });
        talk = new ConversationBox(conversation, files.Story.Box, GetPainters().TalkFont, stepsPerSecond);
        afterTalk = then;
        Flow.ShowTalk();
    }

    /// <summary>Goes on with what is said, or skips all of it.</summary>
    private void Talk(InputState input)
    {
        if (talk is not ConversationBox current)
        {
            return;
        }

        bool isClicked = input.WasPressed("click");
        bool isOnSkip = input.MousePosition is Vector2 mouse
            && new Drawing.HudLayout(files.Hud).IsOnButton(files.Story.Skip, mouse, input.ScreenSize);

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
            GetPainters().Sounds.PlayVoice(current.Who);
        }

        if (current.IsOver)
        {
            EndTalk();
        }
    }

    private void EndTalk()
    {
        Action? then = afterTalk;
        talk = null;
        afterTalk = null;
        then?.Invoke();
    }

    private void StepRuleSentences(float seconds)
    {
        if (IsTeaching)
        {
            rules.Step(Desk, files.Story.RuleSeconds, seconds);
        }
    }

    private void ApplyVolumes(GameDevices gameDevices)
    {
        gameDevices.Mixer.EffectsVolume = Settings.EffectsLoudness;
        gameDevices.Mixer.MusicVolume = Settings.MusicLoudness;
    }

    private void ReportStory(GameState state)
    {
        talk?.ReportState(state.AddGroup("talk"));
        state.Add("ruleSentence", RuleSentence);
        state.Add("isCalm", Light.IsCalm);
    }
}

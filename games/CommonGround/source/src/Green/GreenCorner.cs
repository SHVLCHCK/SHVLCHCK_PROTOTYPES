// 261230_code
// 261230_documentation
using System.Globalization;
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Enemies;
using Shvlchck.FightViews;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CommonGround.Green;

/// <summary>The green: a round of waves with a badger at its end, or a crowd of rats. It connects the rules to the player.</summary>
internal sealed class GreenCorner : ICorner
{
    private readonly CornerTools tools;
    private readonly GreenTexts texts;
    private readonly GreenPicture picture;
    private readonly FightSounds sounds;
    private readonly Sound waveSound;
    private readonly Sound heartSound;
    private readonly Sound wonSound;

    /// <summary>The line at the top and what it was written from. It is written again only when something in it changes.</summary>
    private ((string Pattern, GreenChoice Choice, int First, int Second) From, string Text) shownLine;

    public GreenCorner(CornerTools tools)
    {
        this.tools = tools;
        Field = new GreenField(tools.Data, tools.Random, tools.StepsPerSecond);
        LookFile look = tools.Data.Read(LookFile.FileName, LookFile.Format);
        texts = look.Texts;
        picture = new GreenPicture(tools, Field, look);
        sounds = new FightSounds(tools.Data, look.Sounds, tools.Mixer);
        waveSound = Sound.Load(tools.Data, look.WaveSound);
        heartSound = Sound.Load(tools.Data, look.HeartSound);
        wonSound = Sound.Load(tools.Data, look.WonSound);
    }

    public GreenField Field { get; }

    public CornerResult? Result { get; private set; }

    public bool IsWon => Field.IsWon;

    public void Step(InputState input)
    {
        GreenWish wish = new(
            HeroineWalk.Read(input),
            input.WasPressed("swing"),
            input.WasPressed("roll"),
            (input.WasPressed("more") ? 1 : 0) - (input.WasPressed("fewer") ? 1 : 0));
        (bool wasWon, bool wasOver) = (Field.IsWon, Field.IsOver);

        if (Field.Step(wish))
        {
            picture.Step(input.ScreenSize);
            PlaySounds(wasWon, wasOver);
        }

        CornerMusic.Follow(tools.Music, Field.Enemies, Field.IsOver);

        if (Field.IsWon != wasWon)
        {
            Result = Field.IsWon ? CreateResult() : null;
        }
    }

    public void Draw(Frame frame, float blend)
    {
        // While everybody stands still, there is nothing between the last two steps.
        picture.Draw(frame, Field.Fight.IsFrozen ? 1f : blend);
        tools.Help.Draw(frame, WriteTopLine(), isAtTop: true);
        string help = Field.WantedCount > 0 ? texts.CrowdHelp : texts.Help;
        tools.Help.Draw(frame, tools.Help.NameControls(EnemyHints.Find(texts.Hints, Field.Enemies.All) ?? help), isAtTop: false);
    }

    public void ReportState(GameState state)
    {
        GameState green = state.AddGroup("green");
        green.Add("difficulty", Field.Choice.Difficulty);
        green.Add("wantedRats", Field.WantedCount);
        green.Add("drivenOff", Field.BeatenCount);
        green.Add("isChoosing", Field.IsChoosing);
        green.Add("isOver", Field.IsOver);
        green.Add("isWon", Field.IsWon);
        green.Add("isAnyoneAfterHeroine", Field.Enemies.IsAnyoneFollowing);
        Field.Waves?.ReportState(green.AddGroup("waves"));
        Field.Enemies.ReportState(green.AddGroup("enemies"));
        Field.Fight.ReportState(green.AddGroup("fight"));
    }

    public void Dispose()
    {
        picture.Dispose();
    }

    /// <summary>A round is better when it is shorter. A crowd has no end, so it has no result.</summary>
    private CornerResult CreateResult()
    {
        return new CornerResult(
            "green", Field.SecondsOfRound, Field.Choice.Difficulty, new Dictionary<string, double> { ["hearts"] = Field.Heroine.Health });
    }

    private void PlaySounds(bool wasWon, bool wasOver)
    {
        sounds.Play(Field.Fight, Field.Heroine);

        if (Field.Waves is { HasJustBegun: true })
        {
            tools.Mixer.PlayEffect(waveSound);
        }

        if (Field.Enemies.PickedUp.Length > 0)
        {
            tools.Mixer.PlayEffect(heartSound);
        }

        if (Field.IsWon && !wasWon)
        {
            CornerMusic.PlayEnd(tools, CornerMusic.Won, wonSound);
        }
        else if (Field.IsOver && !wasOver)
        {
            tools.Music.Play(CornerMusic.Lost);
        }
    }

    private string WriteTopLine()
    {
        if (Field.IsChoosing)
        {
            string pattern = Field.IsOver ? texts.Over : Field.IsWon ? texts.Won : texts.Welcome;
            return tools.Help.NameControls(Write($"{pattern}\n{texts.Choice}", 0, 0));
        }

        return Field.Waves is EnemyWaves waves
            ? Write(texts.WaveCount, waves.Number, waves.RemainingCount)
            : Write(texts.CrowdCount, Field.RatCount, Field.BeatenCount);
    }

    private string Write(string pattern, int first, int second)
    {
        (string, GreenChoice, int, int) from = (pattern, Field.Choice, first, second);

        if (shownLine.From != from)
        {
            string game = Field.Choice.Difficulty is string difficulty ? texts.Rounds[difficulty] : Fill(texts.Crowd, "count", Field.Choice.Rats);
            string text = pattern.Replace("{game}", game, StringComparison.Ordinal);
            text = Fill(Fill(text, "wave", first), "count", first);
            text = Fill(Fill(Fill(text, "left", second), "beaten", second), "waves", Field.Waves?.Count ?? 0);
            shownLine = (from, text);
        }

        return shownLine.Text;
    }

    private static string Fill(string text, string name, int number)
    {
        return text.Replace("{" + name + "}", number.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }
}

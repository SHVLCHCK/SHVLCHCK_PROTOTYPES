// 261230_code
// 261230_documentation
using System.Numerics;
using Shvlchck.Audio;
using Shvlchck.Battles;
using Shvlchck.BattleViews;
using Shvlchck.Core;
using Shvlchck.FightViews;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Graphics;
using Shvlchck.Grids;

namespace Shvlchck.Games.CommonGround.Yard;

/// <summary>The yard: a battle in turns on a map with tiles. It connects the rules to the player.</summary>
internal sealed class YardCorner : ICorner
{
    private const string GroundFileName = "ground/ground.json";
    private const string HeartsFileName = "hearts.json";

    /// <summary>A stick counts as a direction from this strength on.</summary>
    private const float DirectionStrength = 0.5f;

    private readonly CornerTools tools;
    private readonly BattlePicture picture;
    private readonly BattleWords words;
    private readonly HeartsPicture hearts;
    private readonly BattleSounds sounds;
    private readonly Sound wonSound;
    private readonly Sound lostSound;
    private int shownBattle;

    public YardCorner(CornerTools tools)
    {
        this.tools = tools;
        YardLook look = tools.Data.Read(YardLook.FileName, YardLook.Format);
        Field = new YardField(tools.Data, look.Pointing, tools.Random);
        picture = new BattlePicture(
            tools.Data, look.Battle, YardLook.FileName, GroundFileName, Field.File, Field.Battle, tools.Graphics, tools.StepsPerSecond);
        shownBattle = Field.BattleNumber;
        hearts = new HeartsPicture(tools.Data, HeartsFileName, tools.Graphics);
        words = new BattleWords(look.Texts, look.Battle, YardLook.FileName);
        sounds = new BattleSounds(tools.Data, look.Sounds.Battle, tools.Mixer);
        wonSound = Sound.Load(tools.Data, look.Sounds.Won);
        lostSound = Sound.Load(tools.Data, look.Sounds.Lost);
    }

    public YardField Field { get; }

    /// <summary>A battle can be won early or with everybody well, so no single number says how good it was.</summary>
    public bool IsWon => Field.Battle.Winner == BattleSide.Heroes;

    public void Step(InputState input)
    {
        BattleChooserInput choice = new()
        {
            Pointer = new GridPointerInput
            {
                StepsRight = GetDirection(input, "move-right", "move-left"),
                StepsUp = GetDirection(input, "move-up", "move-down"),
                MousePlace = input.MousePosition is Vector2 pixel ? picture.FindPlace(pixel, input.ScreenSize) : null,
                IsMouseUsed = input.HasMouseMoved || input.WasPressed("menu-click"),
            },
            IsConfirmed = input.WasPressed("choose"),
            IsCancelled = input.WasPressed("back"),
            StepsToAction = GetSteps(input),
            StepsToFighter = input.WasPressed("next-person") ? 1 : 0,
            EndsTurn = input.WasPressed("end-turn"),
        };
        Field.Step(new YardWish(choice, GetSteps(input)), 1f / tools.StepsPerSecond, picture.Show.IsShowing);

        if (shownBattle != Field.BattleNumber)
        {
            shownBattle = Field.BattleNumber;
            picture.Begin(Field.Battle);
        }

        picture.Step(Field.Turns.Events, Field.Turns.Way);
        tools.Music.SetMood(CornerMusic.Fight, Field.IsRaidersTurn);

        foreach (BattleEvent begun in picture.Show.Begun)
        {
            PlaySound(begun);
        }
    }

    public void Draw(Frame frame, float blend)
    {
        picture.Draw(frame, Field.IsChoosingLevel ? null : Field.Turns.Chooser, blend);
        DrawHeartsOfProtected(frame);
        tools.Help.Draw(frame, tools.Help.NameControls(words.WriteTop(Field.Battle, Field.IsChoosingLevel)), isAtTop: true);

        if (!Field.IsChoosingLevel && Field.Turns.Chooser.IsTurn && !picture.Show.IsShowing)
        {
            tools.Help.Draw(frame, tools.Help.NameControls(words.WriteChoice(Field.Battle, Field.Turns.Chooser, Field.Turns.DoneCount)), isAtTop: false);
        }
    }

    public void ReportState(GameState state)
    {
        GameState yard = state.AddGroup("yard");
        yard.Add("isChoosingLevel", Field.IsChoosingLevel);
        yard.Add("isThinking", Field.Turns.IsThinking);
        yard.Add("isShowing", picture.Show.IsShowing);
        yard.Add("top", words.WriteTop(Field.Battle, Field.IsChoosingLevel));
        yard.Add("choice", words.WriteChoice(Field.Battle, Field.Turns.Chooser, Field.Turns.DoneCount));
        yard.Add("chosen", Field.Turns.Chooser.Fighter?.Name);

        if (Field.Turns.Chooser.Tile is GridPlace tile)
        {
            yard.Add("column", tile.Column);
            yard.Add("row", tile.Row);
        }

        Field.Battle.ReportState(yard.AddGroup("battle"));
    }

    public void Dispose()
    {
        picture.Dispose();
        hearts.Dispose();
    }

    /// <summary>The player loses with whoever has to be kept safe, so those hearts are also in the corner of the screen.</summary>
    private void DrawHeartsOfProtected(Frame frame)
    {
        foreach (BattleFighter fighter in Field.Battle.Fighters)
        {
            if (fighter.Side == BattleSide.Heroes && fighter.Name == Field.Battle.Aim.Fighter)
            {
                hearts.Draw(frame, picture.Show.Fighters[fighter.Number].Health, fighter.Kind.Health);
            }
        }
    }

    private void PlaySound(in BattleEvent begun)
    {
        if (begun.Kind == BattleEventKind.Ended)
        {
            bool isWon = begun.Side == BattleSide.Heroes;
            CornerMusic.PlayEnd(tools, isWon ? CornerMusic.Won : CornerMusic.Lost, isWon ? wonSound : lostSound);
        }
        else
        {
            sounds.Play(begun);
        }
    }

    private static int GetSteps(InputState input)
    {
        return (input.WasPressed("more") ? 1 : 0) - (input.WasPressed("fewer") ? 1 : 0);
    }

    private static int GetDirection(InputState input, string more, string less)
    {
        return (input.GetStrength(more) >= DirectionStrength ? 1 : 0) - (input.GetStrength(less) >= DirectionStrength ? 1 : 0);
    }
}

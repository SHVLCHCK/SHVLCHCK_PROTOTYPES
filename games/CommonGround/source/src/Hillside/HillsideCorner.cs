// 261230_code
// 261230_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.FightViews;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Graphics;
using Shvlchck.Platforming;

namespace Shvlchck.Games.CommonGround.Hillside;

/// <summary>The hillside: beetles, frogs, bees and toads that are seen from the side. It connects the rules to the player.</summary>
internal sealed class HillsideCorner : ICorner
{
    private readonly CornerTools tools;
    private readonly HillsideLook look;
    private readonly HillsidePicture picture;
    private readonly FightSounds sounds;
    private readonly Sound jumpSound;
    private readonly Sound goalSound;

    public HillsideCorner(CornerTools tools)
    {
        this.tools = tools;
        Field = new HillsideField(tools.Data, tools.Random, tools.StepsPerSecond);
        look = tools.Data.Read(HillsideLook.FileName, HillsideLook.Format);
        picture = new HillsidePicture(tools, Field, look);
        sounds = new FightSounds(tools.Data, look.Sounds, tools.Mixer);
        jumpSound = Sound.Load(tools.Data, look.JumpSound);
        goalSound = Sound.Load(tools.Data, look.GoalSound);
    }

    public HillsideField Field { get; }

    public CornerResult? Result { get; private set; }

    public bool IsWon => Field.HasReachedGoal;

    public void Step(InputState input)
    {
        PlatformerInput movement = new(
            input.GetStrength("move-right") - input.GetStrength("move-left"),
            IsJumpPressed: input.WasPressed("jump"),
            IsJumpHeld: input.IsDown("jump"),
            Down: input.GetStrength("move-down"));
        (bool wasAtGoal, bool hadRested, bool wasOver) = (Field.HasReachedGoal, Field.HasRested, Field.IsOver);

        if (Field.Step(new HillsideWish(movement, input.WasPressed("throw"))))
        {
            picture.Step(input.ScreenSize);
            PlaySounds(Field.HasReachedGoal && !wasAtGoal, Field.HasRested && !hadRested, Field.IsOver && !wasOver);
        }

        CornerMusic.Follow(tools.Music, Field.Enemies, Field.IsOver);

        if (Field.HasReachedGoal != wasAtGoal)
        {
            Result = Field.HasReachedGoal ? new CornerResult("hillside", Field.SecondsOfClimb) : null;
        }
    }

    public void Draw(Frame frame, float blend)
    {
        // While everybody stands still, there is nothing between the last two steps.
        picture.Draw(frame, Field.IsOver || Field.Fight.IsFrozen ? 1f : blend);

        string? topText = Field.IsOver ? look.OverText
            : Field.HasReachedGoal ? look.GoalText
            : Field.Hero.Feet.X >= Field.Goal.X ? look.GuardedText : null;

        if (topText is not null)
        {
            tools.Help.Draw(frame, tools.Help.NameControls(topText), isAtTop: true);
        }

        tools.Help.Draw(frame, tools.Help.NameControls(EnemyHints.Find(look.Hints, Field.Enemies.All) ?? look.HelpText), isAtTop: false);
    }

    public void ReportState(GameState state)
    {
        GameState hillside = state.AddGroup("hillside");
        hillside.Add("isOver", Field.IsOver);
        hillside.Add("hasReachedGoal", Field.HasReachedGoal);
        hillside.Add("isGoalGuarded", Field.IsGoalGuarded);
        hillside.Add("hasRested", Field.HasRested);
        Field.Enemies.ReportState(hillside.AddGroup("enemies"));
        Field.Fight.ReportState(hillside.AddGroup("fight"));
    }

    public void Dispose()
    {
        picture.Dispose();
    }

    private void PlaySounds(bool isAtGoal, bool isAtRestingPlace, bool isDrivenOff)
    {
        sounds.Play(Field.Fight, Field.Hero);

        if (Field.Character.HasJumped)
        {
            tools.Mixer.PlayEffect(jumpSound);
        }

        if (isAtGoal)
        {
            CornerMusic.PlayEnd(tools, CornerMusic.Won, goalSound);
        }
        else if (isAtRestingPlace)
        {
            tools.Mixer.PlayEffect(goalSound);
        }

        if (isDrivenOff)
        {
            tools.Music.Play(CornerMusic.Lost);
        }
    }
}

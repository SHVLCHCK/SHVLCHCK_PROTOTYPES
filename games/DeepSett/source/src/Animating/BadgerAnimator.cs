// 261226_code
// 261226_documentation
using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Games.DeepSett.Fighting;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>
/// Decides which picture of the giant honey badger shows, or which one of its mound. It only watches. The pictures of everything that takes
/// a known time follow the rules, so the last picture of a warning is always the one right before the attack.
/// </summary>
internal sealed class BadgerAnimator
{
    /// <summary>A shorter way than this in one step is not a way, in tiles.</summary>
    private const float SmallestWay = 0.0005f;

    /// <summary>When it stops for less than this many steps, it goes on with the same stride.</summary>
    private const int StepsUntilStanding = 4;

    private readonly BadgerFigures figures;
    private readonly SideTurn turn;
    private int stepsWithoutWay = StepsUntilStanding;

    /// <param name="figures">The animations.</param>
    /// <param name="badger">The badger as it is at first.</param>
    /// <param name="secondsToTurnAround">How long its picture takes to turn to the other side.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public BadgerAnimator(BadgerFigures figures, Badger badger, float secondsToTurnAround, int stepsPerSecond)
    {
        this.figures = figures;
        turn = new SideTurn(SeenSide.From(badger.Aim, new SeenSide(0)), secondsToTurnAround, stepsPerSecond);
        Body = new AnimationPlayer(figures.Body.Sheet, figures.Body.GetName(Motion, turn.Shown), stepsPerSecond);
        Mound = new AnimationPlayer(
            figures.Mound.Sheet, figures.Mound.GetName(FigureMotion.Move, BadgerFigures.OnlySide), stepsPerSecond);
        Cloud = new AnimationPlayer(
            figures.Cloud.Sheet, figures.Cloud.GetName(FigureMotion.Drift, BadgerFigures.OnlySide), stepsPerSecond);
        Body.Step();
        Mound.Step();
        Cloud.Step();
    }

    /// <summary>Gets what knows the picture of the badger.</summary>
    public AnimationPlayer Body { get; }

    /// <summary>Gets what knows the picture of its mound.</summary>
    public AnimationPlayer Mound { get; }

    /// <summary>Gets what knows the picture of all its clouds.</summary>
    public AnimationPlayer Cloud { get; }

    /// <summary>Gets the movement of the badger that shows.</summary>
    public string Motion { get; private set; } = FigureMotion.Stand;

    /// <summary>Follows a step of the badger.</summary>
    public void Step(Badger badger)
    {
        Cloud.Step();

        if (badger.IsUnderground)
        {
            StepMound(badger.State == BadgerState.Tunneling ? FigureMotion.Move : FigureMotion.Shake);
        }
        else
        {
            StepBody(badger);
        }
    }

    private void StepMound(string motion)
    {
        string name = figures.Mound.GetName(motion, BadgerFigures.OnlySide);

        if (Mound.Animation.Name != name)
        {
            Mound.Play(name);
        }

        Mound.Step();
    }

    private void StepBody(Badger badger)
    {
        float way = Vector2.Distance(badger.PreviousFeet, badger.Feet);
        stepsWithoutWay = way < SmallestWay ? stepsWithoutWay + 1 : 0;
        turn.StepTo(SeenSide.From(badger.Aim, turn.Wanted));

        string motion = FindMotion(badger.State);
        string name = figures.Body.GetName(motion, turn.Shown);

        if (FollowsProgress(badger.State))
        {
            int frames = figures.Body.Sheet[name].FrameCount;
            Body.Play(name, Math.Min((int)(badger.Progress * frames), frames - 1));
        }
        else if (motion == Motion)
        {
            Body.ContinueAs(name);
        }
        else
        {
            Body.Play(name);
        }

        Motion = motion;
        Body.Step(way);
    }

    private string FindMotion(BadgerState state)
    {
        return state switch
        {
            BadgerState.Roaring => FigureMotion.Roar,
            BadgerState.ChargeWarning => FigureMotion.Warn,
            BadgerState.Charging => FigureMotion.Attack,
            BadgerState.DiggingIn => FigureMotion.DigIn,
            BadgerState.Bursting => FigureMotion.BurstUp,
            BadgerState.Resting => FigureMotion.Rest,
            BadgerState.Stuck => FigureMotion.Stuck,
            BadgerState.BreakingFree => FigureMotion.Heave,
            BadgerState.Defeated => FigureMotion.Beaten,
            _ => stepsWithoutWay < StepsUntilStanding ? FigureMotion.Walk : FigureMotion.Stand,
        };
    }

    private static bool FollowsProgress(BadgerState state)
    {
        return state is BadgerState.Roaring or BadgerState.ChargeWarning or BadgerState.DiggingIn or BadgerState.Bursting or BadgerState.Defeated;
    }
}

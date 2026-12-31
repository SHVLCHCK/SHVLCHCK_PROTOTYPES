// 261227_code
// 261227_documentation
namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>What the computer asks about a situation.</summary>
internal enum Question
{
    /// <summary>Who is still standing, and who is out?</summary>
    Standing,

    /// <summary>Who has how many hearts?</summary>
    Hearts,

    /// <summary>Who misses a turn, or cannot go?</summary>
    MissedTurns,

    /// <summary>What can the others do to us next?</summary>
    OwnDanger,

    /// <summary>What can we do to the others next?</summary>
    TheirDanger,

    /// <summary>How far away is everybody from somebody to strike?</summary>
    WayToGoal,

    /// <summary>Who has a friend near?</summary>
    Together,

    /// <summary>What will come of what the badger has announced, and who stands in its stink cloud?</summary>
    Badger,

    /// <summary>Who has won, and what of the goal of the battle is reached: the grain and the holes.</summary>
    Goal,
}

/// <summary>The answers to all questions about a situation. The sum of them says how good it is.</summary>
internal readonly record struct Judgment(
    int Standing, int Hearts, int MissedTurns, int OwnDanger, int TheirDanger, int WayToGoal, int Together, int Badger, int Goal)
{
    public int Total => Standing + Hearts + MissedTurns + OwnDanger + TheirDanger + WayToGoal + Together + Badger + Goal;

    public int this[Question question] => question switch
    {
        Question.Standing => Standing,
        Question.Hearts => Hearts,
        Question.MissedTurns => MissedTurns,
        Question.OwnDanger => OwnDanger,
        Question.TheirDanger => TheirDanger,
        Question.WayToGoal => WayToGoal,
        Question.Together => Together,
        Question.Badger => Badger,
        Question.Goal => Goal,
        _ => throw new ArgumentOutOfRangeException(nameof(question), question, "There is no such question."),
    };

    /// <summary>Says what is better, and what is worse, than in another situation.</summary>
    public static Judgment operator -(Judgment judgment, Judgment other)
    {
        return new Judgment(
            judgment.Standing - other.Standing,
            judgment.Hearts - other.Hearts,
            judgment.MissedTurns - other.MissedTurns,
            judgment.OwnDanger - other.OwnDanger,
            judgment.TheirDanger - other.TheirDanger,
            judgment.WayToGoal - other.WayToGoal,
            judgment.Together - other.Together,
            judgment.Badger - other.Badger,
            judgment.Goal - other.Goal);
    }
}

// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Opponent;

/// <summary>How good a situation is for one side, with a number for each reason. More is better.</summary>
/// <param name="Honey">The honey that it has more than the other one.</param>
/// <param name="Reach">
/// The treasures that one card could reach. They are good for whoever plays next, and bad for the one who has left them.
/// </param>
/// <param name="End">That the game is over, and won or lost.</param>
/// <param name="Character">What only one guest cares about, such as deep treasures or cards that are kept.</param>
internal readonly record struct Judgment(int Honey, int Reach, int End, int Character = 0)
{
    public int Score => Honey + Reach + End + Character;

    public static Judgment operator +(Judgment first, Judgment second)
    {
        return new Judgment(first.Honey + second.Honey, first.Reach + second.Reach, first.End + second.End, first.Character + second.Character);
    }

    public static Judgment operator -(Judgment first, Judgment second)
    {
        return new Judgment(first.Honey - second.Honey, first.Reach - second.Reach, first.End - second.End, first.Character - second.Character);
    }

    public static Judgment operator /(Judgment judgment, int count)
    {
        return new Judgment(judgment.Honey / count, judgment.Reach / count, judgment.End / count, judgment.Character / count);
    }
}

// 261227_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.TurnPlanning;

namespace Shvlchck.Games.CallASpade.Opponent;

/// <summary>Explains a duel to the search of the engine. A move is a command, the same that a player gives.</summary>
internal sealed class DuelTurnGame(DuelSetup setup, DuelJudge judge) : ITurnGame<Duel, DuelCommand>
{
    /// <summary>A large odd number, so that every part of a key changes all of it.</summary>
    private const ulong KeyFactor = 0x9E3779B97F4A7C15;

    public Duel CreateSituation()
    {
        return new Duel(setup);
    }

    public void Copy(Duel from, Duel to)
    {
        to.CopyFrom(from);
    }

    public int GetTurn(Duel situation)
    {
        return situation.TurnNumber;
    }

    public int GetSide(Duel situation)
    {
        return (int)situation.Turn;
    }

    /// <summary>Lists what is allowed. Of two cards with the same front, only the first one is in it.</summary>
    public void ListMoves(Duel situation, bool isAnswer, List<DuelCommand> moves)
    {
        DuelRules.ListCommands(situation, moves);
        ReadOnlySpan<byte> hand = situation.GetHand(situation.Turn);
        int kept = 0;

        for (int index = 0; index < moves.Count; index++)
        {
            if (IsFirstOfItsKind(hand, moves[index].Card))
            {
                moves[kept++] = moves[index];
            }
        }

        moves.RemoveRange(kept, moves.Count - kept);
    }

    public bool TryMove(Duel situation, DuelCommand move)
    {
        if (DuelRules.Check(situation, move) != Refusal.None)
        {
            return false;
        }

        DuelRules.Play(situation, move);
        return true;
    }

    public int Judge(Duel situation, int side)
    {
        return judge.Judge(situation, (Side)side).Score;
    }

    /// <summary>
    /// Gets the same number for two situations that mean the same: neither the order of a hand nor the order of the played cards counts,
    /// and two cards with the same front are the same card.
    /// </summary>
    public ulong GetKey(Duel situation)
    {
        ulong key = Mix(0, situation.TurnNumber);
        key = Mix(key, (situation.MustPlayOnceMore ? 1 : 0) + (situation.IsOver ? 2 : 0) + (situation.IsOtherHandSeen ? 4 : 0));
        key = Mix(key, situation.GetHoney(Side.Near));
        key = Mix(key, situation.GetHoney(Side.Far));

        for (int number = 0; number < Duel.HoleCount; number++)
        {
            Hole hole = situation.GetHole(number);
            key = Mix(key, hole.Treasure);
            key = Mix(key, hole.Dug);
            key = Mix(key, hole.Depth);
            key = Mix(key, hole.Worth);
            key = Mix(key, (int)hole.LastTool);
            key = Mix(key, situation.IsOpen(number) ? 1 : 0);
        }

        return AddHand(AddHand(key, situation.GetHand(Side.Near)), situation.GetHand(Side.Far));
    }

    private static ulong Mix(ulong key, int part)
    {
        key = (key ^ (uint)part) * KeyFactor;
        return key ^ (key >> 32);
    }

    private bool IsFirstOfItsKind(ReadOnlySpan<byte> hand, int card)
    {
        foreach (byte other in hand)
        {
            if (setup.Cards[other] == setup.Cards[card])
            {
                return other == card;
            }
        }

        return true;
    }

    private ulong AddHand(ulong key, ReadOnlySpan<byte> hand)
    {
        ulong sum = 0;

        foreach (byte number in hand)
        {
            // A sum is the same in every order.
            Card card = setup.Cards[number];
            sum += Mix(Mix(Mix(1, (int)card.Kind), card.Number), (int)card.Tool);
        }

        return (key ^ sum) * KeyFactor;
    }
}

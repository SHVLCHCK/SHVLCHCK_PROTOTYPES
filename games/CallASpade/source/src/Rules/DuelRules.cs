// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Rules;

/// <summary>The rules of a duel: which commands are allowed, what each one will do, and doing it.</summary>
internal static class DuelRules
{
    /// <summary>Makes the command for a card that is put into a hole.</summary>
    /// <param name="setup">The cards.</param>
    /// <param name="card">The number of the card.</param>
    /// <param name="hole">The hole into which it is put. For a card that does the same everywhere, it makes no difference.</param>
    /// <param name="digs">How deep the claw digs. Other cards ignore it.</param>
    public static DuelCommand CreateCommand(DuelSetup setup, int card, int hole, int digs)
    {
        Card face = setup.Cards[card];
        return new DuelCommand(card, face.IsForEveryHole ? Duel.EveryHole : hole, face.NeedsDepth ? digs : 0);
    }

    /// <summary>Says why a command is not allowed, or <see cref="Refusal.None"/> when it is.</summary>
    public static Refusal Check(Duel duel, DuelCommand command)
    {
        if (duel.IsOver)
        {
            return Refusal.DuelIsOver;
        }

        if (command.Card is < 0 or > DuelSetup.MostThings || !duel.GetHand(duel.Turn).Contains((byte)command.Card))
        {
            return Refusal.NotInHand;
        }

        Card card = duel.Setup.Cards[command.Card];

        if (!IsDepthRight(card, command.Digs, duel.Setup.Numbers))
        {
            return Refusal.WrongDepth;
        }

        if (card.IsForEveryHole)
        {
            // Somebody has a turn only while a hole is open, so there is always one for these.
            return command.Hole == Duel.EveryHole ? Refusal.None : Refusal.WrongHole;
        }

        if (command.Hole is < 0 or >= Duel.HoleCount)
        {
            return Refusal.WrongHole;
        }

        if (!duel.GetHole(command.Hole).HasTreasure)
        {
            return Refusal.NoTreasure;
        }

        return duel.IsOpen(command.Hole) ? Refusal.None : Refusal.ClosedByBees;
    }

    /// <summary>Lists everything that is allowed, always in the same order. It is empty only when the duel is over.</summary>
    /// <param name="duel">The situation.</param>
    /// <param name="commands">The list to add to.</param>
    public static void ListCommands(Duel duel, List<DuelCommand> commands)
    {
        if (duel.IsOver)
        {
            return;
        }

        foreach (byte card in duel.GetHand(duel.Turn))
        {
            Card face = duel.Setup.Cards[card];

            if (face.IsForEveryHole)
            {
                commands.Add(new DuelCommand(card, Duel.EveryHole));
                continue;
            }

            for (int hole = 0; hole < Duel.HoleCount; hole++)
            {
                if (duel.IsOpen(hole))
                {
                    AddDepths(duel.Setup.Numbers, new DuelCommand(card, hole), face, commands);
                }
            }
        }
    }

    /// <summary>Says what a command will do. It needs nothing that is hidden from the one who plays.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the command is not allowed.</exception>
    public static PlayOutcome Foresee(Duel duel, DuelCommand command)
    {
        if (Check(duel, command) is Refusal refusal and not Refusal.None)
        {
            throw new InvalidOperationException($"{command} is not allowed: {refusal}.");
        }

        Card card = duel.Setup.Cards[command.Card];
        PlayOutcome outcome = new() { Side = duel.Turn, Command = command };
        int hiddenTreasures = duel.HiddenTreasureCount;
        bool isTreasureLeft = false;
        bool isHoleOpen = false;

        for (int hole = 0; hole < Duel.HoleCount; hole++)
        {
            HoleChange change = IsMeant(duel, command, hole) ? ForeseeHole(duel, card, command.Digs, hole) : default;
            outcome.Holes[hole] = change;
            bool staysUsed = duel.GetHole(hole).HasTreasure && (!change.EmptiesHole || hiddenTreasures-- > 0);
            isTreasureLeft |= staysUsed;
            isHoleOpen |= staysUsed && duel.IsOpen(hole);
        }

        // The card itself is still in the hand.
        bool isCardLeft = duel.GetHand(duel.Turn).Length > 1;
        outcome.EndsDuel = !isTreasureLeft || duel.PlayedCount + 1 == duel.Setup.Cards.Count;
        outcome.PlaysOnceMore = AsksForOneMore(duel, card, command) && isCardLeft && isHoleOpen && !outcome.EndsDuel;
        return outcome;
    }

    /// <summary>Plays a card. When the turn is over, whoever played fills their hand and the next turn begins.</summary>
    /// <returns>What happened, which is exactly what <see cref="Foresee"/> says.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the command is not allowed. Then nothing has changed.</exception>
    public static PlayOutcome Play(Duel duel, DuelCommand command)
    {
        PlayOutcome outcome = Foresee(duel, command);
        duel.Apply(outcome);
        return outcome;
    }

    private static bool IsDepthRight(Card card, int digs, CardNumbers numbers)
    {
        return card.NeedsDepth ? digs >= numbers.ClawLeast && digs <= numbers.ClawMost : digs == 0;
    }

    private static void AddDepths(CardNumbers numbers, DuelCommand command, Card card, List<DuelCommand> commands)
    {
        if (!card.NeedsDepth)
        {
            commands.Add(command);
            return;
        }

        for (int digs = numbers.ClawLeast; digs <= numbers.ClawMost; digs++)
        {
            commands.Add(command with { Digs = digs });
        }
    }

    /// <summary>Bees keep the hammer out of their hole too.</summary>
    private static bool IsMeant(Duel duel, DuelCommand command, int hole)
    {
        return duel.IsOpen(hole) && (command.Hole == hole || command.Hole == Duel.EveryHole);
    }

    private static HoleChange ForeseeHole(Duel duel, Card card, int digs, int number)
    {
        Hole hole = duel.GetHole(number);
        CardNumbers numbers = duel.Setup.Numbers;
        HoleChange unchanged = new(HoleChangeKind.None, hole.Dug, hole.Depth, hole.Worth);

        return card.Kind switch
        {
            CardKind.Digging => Dig(unchanged, card.Number),
            CardKind.Claw => Dig(unchanged, digs),
            CardKind.Hammer => Dig(unchanged, numbers.HammerDepth),
            CardKind.Heap => unchanged with { Kind = HoleChangeKind.ThrowsBack, Depth = hole.Depth + numbers.HeapDepth },
            CardKind.HoneyCake => unchanged with { Kind = HoleChangeKind.Sweetens, Worth = hole.Worth + numbers.CakeHoney },
            CardKind.Bees => unchanged with { Kind = HoleChangeKind.Closes },
            _ => default,
        };
    }

    private static HoleChange Dig(HoleChange before, int digs)
    {
        int dug = before.Dug + digs;
        HoleChangeKind kind = dug == before.Depth ? HoleChangeKind.Takes
            : dug > before.Depth ? HoleChangeKind.CavesIn
            : HoleChangeKind.Digs;
        return before with { Kind = kind, Dug = dug };
    }

    /// <summary>The same tool as before in a hole asks for one more card, also when that card finishes the hole.</summary>
    private static bool AsksForOneMore(Duel duel, Card card, DuelCommand command)
    {
        return card.Kind == CardKind.Spectacles
            || (card.Tool != Tool.None && card.Tool == duel.GetHole(command.Hole).LastTool);
    }
}

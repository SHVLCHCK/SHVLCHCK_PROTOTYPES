// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Balance.Players;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Measuring;

namespace Shvlchck.Games.TurnedEarth.Balance.Playing;

/// <summary>
/// Plays one battle from the beginning to the end, without a window. Everything follows from the contest, the number and the data
/// files, so any thread can play any battle at any time.
/// </summary>
internal sealed class BattlePlay
{
    /// <summary>The random numbers of the players begin far away from those of the starting tiles, so that they have nothing in common.</summary>
    private const int FirstPlayerSeed = 1_000_000_000;

    private const int SideCount = 2;

    private readonly Contest contest;
    private readonly int number;
    private readonly BattleRules rules;
    private readonly SideView[] views;
    private readonly SideNotes[] notes;
    private readonly ITestPlayer[] players;
    private readonly PieceDeeds[] deeds;
    private readonly List<BattleCommand> commands = [];
    private int timesBadgerStuck;

    private BattlePlay(Contest contest, int number, int stepsFromStart, TestPlayers testPlayers)
    {
        this.contest = contest;
        this.number = number;
        Battle = new Battle(CreateSetup(contest, number, stepsFromStart));
        rules = new BattleRules(Battle.Setup);
        views = [.. Enumerable.Range(0, SideCount).Select(side => new SideView(Battle, (Side)side))];
        notes = [.. views.Select(view => new SideNotes(view))];
        players =
        [
            .. Enumerable.Range(0, SideCount).Select(side => testPlayers.Create(
                contest.GetRole(number, (Side)side), Battle.Setup, (Side)side, new RandomNumbers(FirstPlayerSeed + (number * SideCount) + side))),
        ];
        deeds = [.. Battle.Setup.Pieces.Select(piece => new PieceDeeds(piece.Kind.Key, piece.Side))];
    }

    private Battle Battle { get; }

    /// <summary>Gives what the battle of a number begins with.</summary>
    public static BattleSetup CreateSetup(Contest contest, int number, int stepsFromStart)
    {
        BattleSetup varied = StartVariation.Vary(contest.Battle, stepsFromStart, new RandomNumbers(number));
        return varied with
        {
            Pieces = [.. varied.Pieces.Select(piece => piece with { Kind = contest.GetRole(number, piece.Side).Change(piece.Kind) })],
        };
    }

    /// <summary>Plays the battle of a number.</summary>
    /// <param name="contest">Who plays what.</param>
    /// <param name="number">The number. The same one always gives the same battle.</param>
    /// <param name="stepsFromStart">How many steps away from their tile everybody can begin.</param>
    /// <param name="testPlayers">Makes the players.</param>
    /// <returns>How it went, and everything that both sides did.</returns>
    public static (PlayedBattle Result, IReadOnlyList<BattleCommand> Commands) Play(
        Contest contest, int number, int stepsFromStart, TestPlayers testPlayers)
    {
        BattlePlay play = new(contest, number, stepsFromStart, testPlayers);
        string? brokenRule = play.PlayToTheEnd();
        return (play.Describe(brokenRule), play.commands);
    }

    /// <summary>Prepares to play many battles of some contests, on several processor cores.</summary>
    /// <param name="contests">The contests.</param>
    /// <param name="battlesOfEach">How many battles of each contest to play.</param>
    /// <param name="stepsFromStart">How many steps away from their tile everybody can begin.</param>
    /// <param name="testPlayers">Makes the players.</param>
    /// <param name="cores">How many battles to play at the same time.</param>
    public static Measurement<Contest, PlayedBattle> PrepareMany(
        IReadOnlyList<Contest> contests, int battlesOfEach, int stepsFromStart, TestPlayers testPlayers, int cores)
    {
        return new Measurement<Contest, PlayedBattle>(
            contests, battlesOfEach, (contest, number) => Play(contest, number, stepsFromStart, testPlayers).Result, cores);
    }

    private string? PlayToTheEnd()
    {
        while (Battle.Winner is null && Battle.Round <= contest.Battle.LastRound)
        {
            int side = (int)Battle.Turn;

            foreach (BattleCommand command in players[side].PlanTurn(Battle, notes[side]))
            {
                if (rules.Check(Battle, command) is Refusal refusal and not Refusal.None)
                {
                    return $"{command} was refused in round {Battle.Round}, because of {refusal}.";
                }

                Do(command);
                views[1 - side].Update(Battle);
                notes[1 - side].Update(views[1 - side]);
            }

            views[side].Update(Battle);
        }

        return null;
    }

    private void Do(BattleCommand command)
    {
        commands.Add(command);

        if (command.Kind == CommandKind.Strike)
        {
            Note(command.Piece, command.Target, Blows.Foresee(Battle, command.Piece, Battle.GetPiece(command.Piece).Place, command.Target));
        }
        else if (command.Kind is CommandKind.Dig or CommandKind.Feed or CommandKind.Whistle)
        {
            deeds[command.Piece].Specials++;
        }

        else if (command.Kind == CommandKind.CarryOut)
        {
            NoteDeedOfBadger(command.Piece);
        }

        rules.Do(Battle, command);
    }

    private void NoteDeedOfBadger(int badger)
    {
        List<BadgerHit> hits = [];
        BadgerDeed deed = Badgers.CarryOut(Battle.Copy(), hits);
        timesBadgerStuck += deed.IsStuck ? 1 : 0;

        foreach (BadgerHit hit in hits)
        {
            deeds[badger].HeartsTaken += hit.Hearts;
            deeds[badger].Pushes += hit.PushedTo is not null ? 1 : 0;
            deeds[hit.Piece].HeartsLost += hit.Hearts;
        }
    }

    private void Note(int striker, int target, BlowResult blow)
    {
        deeds[striker].HeartsTaken += blow.Hearts;
        deeds[striker].Pushes += blow.PushedTo is not null || blow.IsPushedAgainst ? 1 : 0;
        deeds[striker].Slowed += blow.StepsTaken > 0 ? 1 : 0;
        deeds[striker].StoppedCharges += blow.StoppedBy != ChargeStop.Nothing ? 1 : 0;
        deeds[target].HeartsLost += blow.Hearts;
    }

    private PlayedBattle Describe(string? brokenRule)
    {
        for (int piece = 0; piece < deeds.Length; piece++)
        {
            deeds[piece].IsOut = Battle.GetPiece(piece).IsOut;
        }

        return new PlayedBattle
        {
            Number = number,
            Winner = Battle.Winner,
            IsWon = Battle.Winner == contest.GetTestedSide(number),
            Round = Math.Min(Battle.Round, contest.Battle.LastRound),
            BrokenRule = brokenRule,
            Fingerprint = FindFingerprint(),
            VillagerHeartsLeft = CountHearts(Side.Villagers),
            RaiderHeartsLeft = CountHearts(Side.Raiders),
            TimesBadgerStuck = timesBadgerStuck,
            Deeds = deeds,
        };
    }

    private int CountHearts(Side side)
    {
        return Enumerable.Range(0, Battle.PieceCount).Where(piece => Battle.GetSide(piece) == side).Sum(piece => Battle.GetPiece(piece).Hearts);
    }

    private ulong FindFingerprint()
    {
        ulong key = SituationKey.Find(Battle);

        foreach (BattleCommand command in commands)
        {
            key = SituationKey.Mix(key, (ulong)(((int)command.Kind * 10_000) + (command.Piece * 100) + command.Target));
            key = SituationKey.Mix(key, (ulong)((command.Place.Column * 1000) + command.Place.Row));
            key = SituationKey.Mix(key, (ulong)((command.Onto.Column * 1000) + command.Onto.Row));
        }

        return key;
    }
}

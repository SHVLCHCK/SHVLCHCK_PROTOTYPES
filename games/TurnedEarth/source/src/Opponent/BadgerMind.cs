// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Opponent;

/// <summary>
/// Chooses what the badger announces: whom it would hit if everybody stayed where they are, and how that helps its raiders. It knows
/// only what its side sees.
/// </summary>
/// <remarks>
/// It sees a ditch that is there already, but it never thinks of one that somebody could still dig in its way. It is proud, and
/// otherwise it could only choose places where nobody can stop it.
/// </remarks>
internal static class BadgerMind
{
    /// <summary>Chooses the next announcement.</summary>
    /// <param name="view">What the side of the badger sees. The badger has to be able to announce something now.</param>
    /// <param name="random">Chooses between announcements that are almost equally good.</param>
    /// <returns>The command, with the number of the real battle. When nothing can be announced, the badger rests for a round.</returns>
    public static BattleCommand Choose(SideView view, RandomNumbers random)
    {
        ImaginedBattle imagined = new(view);
        List<(BattleCommand Command, int Score)> choices = Judge(imagined.Start);

        if (choices.Count == 0)
        {
            return imagined.ToReal(BattleCommand.Finish(imagined.Start.Setup.Badger));
        }

        int worst = choices.Max(choice => choice.Score) - GetNumbers(imagined.Start).AlmostEqual;
        BattleCommand[] best = [.. choices.Where(choice => choice.Score >= worst).Select(choice => choice.Command)];
        return imagined.ToReal(random.Pick(best));
    }

    /// <summary>Says how good each announcement is that is possible now.</summary>
    public static List<(BattleCommand Command, int Score)> Judge(Battle battle)
    {
        List<BattleCommand> commands = [];
        Badgers.AddAnnouncements(battle, commands);
        Battle trial = battle.Copy();
        List<BadgerHit> hits = [];
        List<(BattleCommand, int)> choices = [];

        foreach (BattleCommand command in commands)
        {
            // It imagines that nobody moves until then.
            trial.CopyFrom(battle);
            hits.Clear();
            BattleRules.DoLastThing(trial, command);
            BadgerDeed deed = Badgers.CarryOut(trial, hits);
            choices.Add((command, Judge(battle, deed, hits)));
        }

        return choices;
    }

    private static ChoosingNumbers GetNumbers(Battle battle)
    {
        return battle.GetKind(battle.Setup.Badger).Badger!.Choosing;
    }

    private static int Judge(Battle before, BadgerDeed deed, List<BadgerHit> hits)
    {
        ChoosingNumbers numbers = GetNumbers(before);
        int score = deed.IsStuck ? -numbers.DitchInTheWay : 0;

        foreach (BadgerHit hit in hits)
        {
            if (before.GetSide(hit.Piece) == Side.Raiders)
            {
                score -= hit.Hearts * numbers.HeartOfFriend;
                continue;
            }

            score += (hit.Hearts * numbers.HeartTaken) + (hit.IsOut ? numbers.SomebodyOut : 0);
            score += CountRaidersNear(before, hit.Piece, numbers.NearSteps) * numbers.FriendNear;
        }

        return score - (CountStepsToNearestVillager(before, deed.EndsAt) * numbers.StepAway);
    }

    private static int CountRaidersNear(Battle battle, int villager, int nearSteps)
    {
        GridPlace place = battle.GetPiece(villager).Place;
        return Enumerable.Range(0, battle.PieceCount).Count(piece => piece != battle.Setup.Badger
            && battle.GetSide(piece) == Side.Raiders
            && battle.GetPiece(piece).IsHere
            && battle.GetPiece(piece).Place.GetStepsTo(place) <= nearSteps);
    }

    /// <summary>Counts the tiles between an area and the nearest villager in sight. It is 0 when there is none.</summary>
    private static int CountStepsToNearestVillager(Battle battle, GridArea area)
    {
        return Enumerable.Range(0, battle.PieceCount)
            .Where(piece => battle.GetSide(piece) == Side.Villagers && battle.GetPiece(piece).IsHere)
            .Select(piece => Enumerable.Range(0, area.TileCount).Min(tile => area.GetTile(tile).GetStepsTo(battle.GetPiece(piece).Place)))
            .DefaultIfEmpty(0)
            .Min();
    }
}

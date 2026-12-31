// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Balance.Saving;

/// <summary>Saves a picture after every turn of a battle, for whoever cannot watch it move.</summary>
internal static class BattlePictures
{
    /// <summary>More steps than any turn takes to be shown. It only keeps a mistake from running forever.</summary>
    private const int MostStepsOfATurn = 100_000;

    /// <summary>Plays the recording as fast as it goes and saves the pictures.</summary>
    /// <param name="recorded">The battle.</param>
    /// <param name="data">The data of the game.</param>
    /// <param name="folder">Where to save. Older pictures with the same names are replaced.</param>
    /// <returns>How many pictures there are.</returns>
    public static int Save(RecordedBattle recorded, GameData data, string folder)
    {
        Directory.CreateDirectory(folder);
        using HeadlessGame<TurnedEarthGame> game = HeadlessGame.Start(
            start => new TurnedEarthGame(start, battleName: null, recorded), canTakeScreenshots: true, data: data);
        game.TakeScreenshot().SavePng(Path.Combine(folder, "round-00-start.png"));
        int count = 1;

        while (game.Game.Desk.Commander.Battle.Winner is null && !game.Game.Desk.IsRecordingOver)
        {
            Battle battle = game.Game.Desk.Commander.Battle;
            string name = $"round-{battle.Round:00}-{(battle.Turn == Side.Villagers ? "a-villagers" : "b-raiders")}.png";
            PlayTurn(game);
            game.TakeScreenshot().SavePng(Path.Combine(folder, name));
            count++;
        }

        return count;
    }

    private static void PlayTurn(HeadlessGame<TurnedEarthGame> game)
    {
        Battle battle = game.Game.Desk.Commander.Battle;
        (Side side, int round) = (battle.Turn, battle.Round);

        for (int step = 0; step < MostStepsOfATurn && battle.Winner is null && (battle.Turn, battle.Round) == (side, round); step++)
        {
            game.Play("hold choose for 1 step");
        }
    }
}

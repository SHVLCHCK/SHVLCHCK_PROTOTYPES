// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Balance.Playing;
using Shvlchck.Games.TurnedEarth.Balance.Players;
using Shvlchck.Games.TurnedEarth.Files;

namespace Shvlchck.Games.TurnedEarth.Balance.Files;

/// <summary>Everything that the program reads: how to measure, and the numbers and battles of the game.</summary>
/// <param name="Fairness">How to measure, and the targets.</param>
/// <param name="Mirror">The battle with the same people on both sides.</param>
/// <param name="Battles">The battles that the player should be able to win.</param>
/// <param name="Players">Makes the test players.</param>
internal sealed record BalanceFiles(FairnessFile Fairness, MeasuredBattle Mirror, IReadOnlyList<MeasuredBattle> Battles, TestPlayers Players)
{
    private const string MirrorName = "mirror";

    /// <summary>Reads all files.</summary>
    /// <param name="ownData">The data of this program, with <c>fairness.json</c>.</param>
    /// <param name="gameData">The data of the game.</param>
    /// <exception cref="ShvlchckException">Thrown when a file is missing or has a mistake.</exception>
    public static BalanceFiles Read(GameData ownData, GameData gameData)
    {
        FairnessFile fairness = ownData.Read(FairnessFile.FileName, FairnessFile.Format);
        ThrowIfWrong(FairnessFile.FileName, fairness.FindMistakes());
        GameFiles mirrorFiles = GameFiles.Read(gameData, fairness.Mirror.File);
        ThrowIfWrong(fairness.Mirror.File, StartVariation.FindMistakesInMirror(mirrorFiles.Battle));
        MeasuredBattle mirror = new(MirrorName, mirrorFiles.Battle, fairness.Mirror.LastRound, IsMirrored: true) { File = fairness.Mirror.File };
        MeasuredBattle[] battles =
        [
            .. fairness.Battles.Select(battle =>
                new MeasuredBattle(battle.Key, GameFiles.Read(gameData, battle.Value.File).Battle, battle.Value.LastRound, IsMirrored: false)
                {
                    File = battle.Value.File,
                }),
        ];
        return new BalanceFiles(fairness, mirror, battles, new TestPlayers(mirrorFiles.Planning, fairness.Tricks));
    }

    private static void ThrowIfWrong(string fileName, IEnumerable<string> mistakes)
    {
        string[] found = [.. mistakes];

        if (found.Length > 0)
        {
            throw DataMistake.In(fileName, found);
        }
    }
}

// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Opponent;

namespace Shvlchck.Games.TurnedEarth.Saving;

/// <summary>Keeps what the player has won and chosen, and the battle that waits to go on. A damaged file never stops the game.</summary>
internal sealed class GameSaves
{
    private readonly SafePlayerFiles files;
    private readonly HashSet<string> won = new(StringComparer.Ordinal);

    /// <param name="files">The player's files.</param>
    public GameSaves(SafePlayerFiles files)
    {
        this.files = files;
        ProgressFile? progress = files.Read(ProgressFile.FileName, ProgressFile.Format);
        won.UnionWith(progress?.Won ?? []);
        Level = progress?.Level;
        IsCalm = progress?.IsCalm ?? false;
        Battle = files.Read(BattleSaveFile.FileName, BattleSaveFile.Format);
    }

    /// <summary>The level that the player chose, or null when they never chose one.</summary>
    public ComputerLevel? Level { get; private set; }

    /// <summary>True when the player wants nothing to flicker, flash or shake.</summary>
    public bool IsCalm { get; private set; }

    /// <summary>The battle that waits to go on, or null.</summary>
    public BattleSaveFile? Battle { get; private set; }

    /// <summary>Says whether there is a battle to continue.</summary>
    public bool CanContinue => Battle is { Battle.Length: > 0 };

    public bool HasWon(string battleName)
    {
        return won.Contains(battleName);
    }

    public void AddWon(string battleName)
    {
        if (won.Add(battleName))
        {
            WriteProgress();
        }
    }

    public void ChooseLevel(ComputerLevel level)
    {
        if (Level != level)
        {
            Level = level;
            WriteProgress();
        }
    }

    public void ChooseCalm(bool isCalm)
    {
        if (IsCalm != isCalm)
        {
            IsCalm = isCalm;
            WriteProgress();
        }
    }

    /// <summary>Keeps a battle, in place of the one that was kept.</summary>
    public void KeepBattle(BattleSaveFile battle)
    {
        Battle = battle;
        files.Write(BattleSaveFile.FileName, battle, BattleSaveFile.Format);
    }

    private void WriteProgress()
    {
        ProgressFile progress = new() { Won = [.. won.Order(StringComparer.Ordinal)], Level = Level, IsCalm = IsCalm };
        files.Write(ProgressFile.FileName, progress, ProgressFile.Format);
    }
}

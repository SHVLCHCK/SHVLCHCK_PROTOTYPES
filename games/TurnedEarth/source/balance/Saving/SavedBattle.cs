// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Balance.Files;
using Shvlchck.Games.TurnedEarth.Balance.Playing;
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Balance.Saving;

/// <summary>Turns a battle that was played into a file, and a file into a battle that the game can show.</summary>
internal static class SavedBattle
{
    /// <summary>Errors of saved battles start with this, the way the engine's errors start with a code.</summary>
    public const string ErrorCode = "TURNEDEARTH2";

    public static SavedBattleFile ToFile(Contest contest, int number, IReadOnlyList<BattleCommand> commands)
    {
        return new SavedBattleFile { Contest = contest.Name, Number = number, Commands = [.. commands.Select(CommandText.Write)] };
    }

    /// <summary>Gives the battle to show, after checking that the rules of now still allow everything in it.</summary>
    /// <exception cref="ShvlchckException">Thrown when the numbers or the map have changed too much since it was saved.</exception>
    public static RecordedBattle ToRecording(SavedBattleFile file, Contest contest, int stepsFromStart)
    {
        BattleSetup setup = BattlePlay.CreateSetup(contest, file.Number, stepsFromStart);
        Battle battle = new(setup);
        BattleRules rules = new(setup);
        List<BattleCommand> commands = [];

        foreach (string text in file.Commands)
        {
            if (CommandText.Read(text) is not BattleCommand command)
            {
                throw new ShvlchckException(ErrorCode, $"The saved battle has a command that does not exist: '{text}'. Save the battle again.");
            }

            if (rules.Check(battle, command) is Refusal refusal and not Refusal.None)
            {
                throw new ShvlchckException(
                    ErrorCode,
                    $"The rules do not allow '{text}' in round {battle.Round}, because of {refusal}. The numbers or the map have changed since the "
                        + "battle was saved. Save it again.");
            }

            rules.Do(battle, command);
            commands.Add(command);
        }

        return new RecordedBattle(setup, commands, $"The last round is over. This was {contest.Name} {file.Number}.")
        {
            BattleFile = contest.Battle.File,
        };
    }
}

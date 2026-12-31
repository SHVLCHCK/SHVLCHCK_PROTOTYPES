// 261227_code
// 261227_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.TurnedEarth.Balance.Files;

/// <summary>A battle that was saved to watch it. Its name and number say how it begins, and the commands what happens then.</summary>
internal sealed record SavedBattleFile
{
    public static DataFormat<SavedBattleFile> Format { get; } = new(
        "saved-battle", version: 1, "A battle that the balance program has played.", BalanceJson.Default.SavedBattleFile);

    [DataValue("Which battle it is and who played it, such as orchard-careful.")]
    public required string Contest { get; init; }

    [DataValue("The number of the battle.", Minimum = 1)]
    public required int Number { get; init; }

    [DataValue("Everything that both sides did, one command each, such as 'go 0 5,7' or 'strike 0 6'. Somebody is a number in the battle.")]
    public required IReadOnlyList<string> Commands { get; init; }
}

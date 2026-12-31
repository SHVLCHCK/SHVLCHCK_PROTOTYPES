// 261227_code
// 261227_documentation
using System.Diagnostics;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth;
using Shvlchck.Games.TurnedEarth.Balance;
using Shvlchck.Games.TurnedEarth.Balance.Files;

const int Failed = 1;
const int WrongUsage = 2;

if (BalanceArguments.Parse(args) is not BalanceArguments arguments)
{
    Console.Error.WriteLine(BalanceArguments.Help);
    return WrongUsage;
}

try
{
    if (arguments.Task == BalanceTask.Report)
    {
        // Whoever uses the computer at the same time goes first.
        using Process process = Process.GetCurrentProcess();
        process.PriorityClass = ProcessPriorityClass.BelowNormal;
    }

    using GameData ownData = GameData.Open(typeof(BalanceProgram).Assembly);
    using GameData gameData = arguments.DataFolder is string folder ? GameData.OpenFolder(folder) : GameData.Open(typeof(TurnedEarthGame).Assembly);
    new BalanceProgram(arguments, BalanceFiles.Read(ownData, gameData), gameData, Console.Out).Run();
    return 0;
}
catch (ShvlchckException exception)
{
    Console.Error.WriteLine(exception.Message);
    return Failed;
}

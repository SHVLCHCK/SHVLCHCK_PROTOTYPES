// 261228_code
// 261226_documentation
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Art;

// The text files are in the folder art of the game, and the pictures belong in its data folder.
if (args is not [string gameFolder])
{
    Console.Error.WriteLine("Name the folder of the game, such as games/prototypes/DeepSett.");
    return 1;
}

try
{
    string dataFolder = GameArt.Save(gameFolder);
    IconArt.Draw().SavePng(Path.Combine(dataFolder, "art", "icon.png"));

    Console.WriteLine($"Saved the pictures in {dataFolder}");
    return 0;
}
catch (ShvlchckException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}

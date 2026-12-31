// 261231_code
// 261230_documentation
using Shvlchck.Core;
using Shvlchck.Games.CommonGround.Art;
using Shvlchck.Graphics;

// The text files are in the folder art of the game, and the picture belongs in its data folder.
if (args is not [string gameFolder])
{
    Console.Error.WriteLine("Name the folder of the game, such as games/CommonGround.");
    return 1;
}

try
{
    FenceArt art = FenceArt.Draw(gameFolder);
    art.Picture.SavePng(Path.Combine(gameFolder, "src", "data", FenceArt.PictureName));

    // They belong in the entries 'fence' and 'gate' of ground.json, which a person writes. A test compares them.
    Console.WriteLine($"Saved {FenceArt.PictureName}. Its pieces are here:");

    foreach ((string name, string place) in art.DescribePieces())
    {
        Console.WriteLine($"{name}: {place}");
    }

    foreach ((string name, Image picture) in PlaceholderArt.Draw(gameFolder))
    {
        picture.SavePng(Path.Combine(gameFolder, "src", "data", PlaceholderArt.Folder, name));
        Console.WriteLine($"Saved {PlaceholderArt.Folder}/{name}.");
    }

    return 0;
}
catch (ShvlchckException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}

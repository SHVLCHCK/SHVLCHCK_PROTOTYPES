// 261228_code
// 261227_documentation
using Shvlchck.Games.CallASpade.Art;
using Shvlchck.Graphics;

// The pictures belong in the game's data folder, which is beside the folder of this program.
if (args is not [string folder])
{
    Console.Error.WriteLine("Name the game's data folder, such as games/prototypes/CallASpade/src/data.");
    return 1;
}

Directory.CreateDirectory(Path.Combine(folder, "art"));
Directory.CreateDirectory(Path.Combine(folder, "animations"));

foreach ((string name, Func<Image> draw) in AllArt.Pictures)
{
    draw().SavePng(Path.Combine(folder, name));
}

foreach (SheetWriter sheet in AllArt.CreateSheets())
{
    sheet.CreateImage().SavePng(Path.Combine(folder, AllArt.GetPictureName(sheet)));
    File.WriteAllText(Path.Combine(folder, AllArt.GetTextName(sheet)), sheet.CreateText());
}

Console.WriteLine($"Saved all pictures in {folder}");
return 0;

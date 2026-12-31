// 261228_code
// 261228_documentation
using Shvlchck.Games.WellSpoken.Art;

// The pictures belong in the game's data folder, which is beside the folder of this program.
if (args is not [string folder])
{
    Console.Error.WriteLine("Name the game's data folder, such as games/prototypes/WellSpoken/src/data.");
    return 1;
}

Directory.CreateDirectory(Path.Combine(folder, "art", "places"));
Directory.CreateDirectory(Path.Combine(folder, "figures"));

Parallel.ForEach(AllArt.People, person =>
{
    FigureSheet sheet = FigureSheet.Create(person);
    sheet.CreateImage().SavePng(Path.Combine(folder, sheet.PictureName));
    File.WriteAllText(Path.Combine(folder, sheet.TextName), sheet.CreateText());
});

ScenerySheet scenery = ScenerySheet.Create();
Parallel.ForEach(scenery.CreateImages(), picture => picture.Image.SavePng(Path.Combine(folder, picture.Name)));
File.WriteAllText(Path.Combine(folder, ScenerySheet.TextName), scenery.CreateText());

IconArt.Draw().SavePng(Path.Combine(folder, IconArt.PictureName));

Console.WriteLine($"Saved all people, places, jars and the icon in {folder}");
return 0;

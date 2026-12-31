// 261230_code
// 261226_documentation
using Shvlchck.Cars;
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Files;

/// <summary>Everything that the game reads from its data files, so that a key can read all of it again.</summary>
internal sealed record GameFiles(
    CarSettings Car,
    WorldFile World,
    RulesFile Rules,
    RaceFile Race,
    DriversFile Drivers,
    CarColorsFile Colors,
    RoadsFile Roads,
    IReadOnlyList<TrackEntry> Tracks,
    AreaFile Area,
    CamerasFile Cameras,
    LookFile Look,
    SceneryFile Scenery,
    BuggyFile Buggy,
    HudFile Hud,
    MenusFile Menus,
    SoundsFile Sounds)
{
    public const string CarFileName = "car.json";

    /// <exception cref="ShvlchckException">Thrown when a file is missing or has a mistake.</exception>
    public static GameFiles Read(GameData data)
    {
        RoadsFile roads = data.Read(RoadsFile.FileName, RoadsFile.Format);
        DriversFile drivers = DriversFile.Read(data);
        LookFile look = LookFile.Read(data);
        SceneryFile scenery = SceneryFile.Read(data);
        return new GameFiles(
            CarSettings.Load(data, CarFileName),
            data.Read(WorldFile.FileName, WorldFile.Format),
            data.Read(RulesFile.FileName, RulesFile.Format),
            RaceFile.Read(data, drivers),
            drivers,
            CarColorsFile.Read(data, drivers),
            roads,
            TrackReader.Read(data, roads, look, scenery),
            data.Read(AreaFile.FileName, AreaFile.Format),
            CamerasFile.Read(data),
            look,
            scenery,
            BuggyFile.Read(data),
            data.Read(HudFile.FileName, HudFile.Format),
            data.Read(MenusFile.FileName, MenusFile.Format),
            SoundsFile.Read(data));
    }
}

// 261230_code
// 261226_documentation
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Items;
using Shvlchck.Graphics;
using Shvlchck.TopDown;
using Shvlchck.Travel;

namespace Shvlchck.Games.DeepSett;

/// <summary>Everything that the data files say, read and checked. A development key reads them again while the game runs.</summary>
internal sealed record GameFiles(
    RunRules Rules,
    LevelCameraSettings Camera,
    LookFile Look,
    MenusFile Menus,
    SoundsFile Sounds,
    EffectsFile Effects,
    TravelFile Travel,
    TalkFile Talk,
    IReadOnlyDictionary<string, ConversationFile> Conversations,
    InventoryFile Inventory,
    QuestsFile Quests,
    AreaPictures Pictures,
    string FirstAreaFileName,
    string AreaFileName,
    string NextAreaFileName,
    string? BadgerAreaFileName,
    Area Area,
    HeroFile Hero,
    HeroAnimations HeroAnimations,
    FigureFiles Figures)
{
    /// <param name="data">The game's data.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <param name="areaFileName">The file of the area to be in, or null for the first one. When it is no longer there, it is the first one too.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake. The message says where, and how to correct it.</exception>
    public static GameFiles Read(GameData data, int stepsPerSecond, string? areaFileName = null)
    {
        WalkSettings walk = data.Read(WalkFile.FileName, WalkFile.Format);
        LookFile look = data.Read(LookFile.FileName, LookFile.Format);
        AreaPictures pictures = AreaPictures.Read(data, look);
        IReadOnlyList<string> areaFiles = AreasFile.Read(data).Areas;
        int areaIndex = areaFiles.TakeWhile(file => file != areaFileName).Count() % areaFiles.Count;
        CheckExits(data, areaFiles);
        Area area = Area.Load(data, areaFiles[areaIndex], pictures);
        CheckRoom(area, areaFiles[areaIndex], walk, stepsPerSecond);
        CheckAnimationScreen(look.AnimationScreen);
        TravelFile travel = data.Read(TravelFile.FileName, TravelFile.Format);
        TalkFile talk = TalkFile.Read(data, pictures.Villagers);
        IReadOnlyList<AreaFile> allAreas = [.. areaFiles.Distinct().Select(fileName => data.Read(fileName, AreaFile.Format))];
        IReadOnlyDictionary<string, ConversationFile> conversations = talk.ReadConversations(
            data,
            Playthrough.ListOwnFacts(areaFiles, pictures.Items.Items.Keys),
            allAreas.Select(one => one.HoneyguideSays).OfType<string>());
        InventoryFile inventory = data.Read(InventoryFile.FileName, InventoryFile.Format);
        QuestsFile quests = data.Read(QuestsFile.FileName, QuestsFile.Format);
        CheckItems(data, inventory, pictures.Items, quests, allAreas, areaFiles, conversations.Values);
        HeroFile hero = data.Read(HeroFile.FileName, HeroFile.Format);
        RunRules rules = new(
            walk,
            data.Read(FightFile.FileName, FightFile.Format),
            EnemiesFile.Read(data),
            data.Read(FindingRules.FileName, FindingRules.Format))
        {
            Badger = BadgerRules.Read(data),
            RestsWithinTiles = travel.RestsWithinTiles,
            TalksWithinTiles = talk.StartsWithinTiles,
        };

        return new GameFiles(
            rules,
            data.Read(CameraFile.FileName, CameraFile.Format),
            look,
            data.Read(MenusFile.FileName, MenusFile.Format),
            data.Read(SoundsFile.FileName, SoundsFile.Format),
            data.Read(EffectsFile.FileName, EffectsFile.Format),
            travel,
            talk,
            ListSpeakers(talk, conversations, data.Read(areaFiles[areaIndex], AreaFile.Format)),
            inventory,
            quests,
            pictures,
            areaFiles[0],
            areaFiles[areaIndex],
            areaFiles[(areaIndex + 1) % areaFiles.Count],
            areaFiles.Distinct().Zip(allAreas).FirstOrDefault(entry => HasBadger(entry.Second)).First,
            area,
            hero,
            HeroAnimations.Load(data, hero),
            FigureFiles.Load(data, look, area.Map.Marks.Select(mark => mark.Name).ToHashSet()));
    }

    /// <summary>Gives what everybody says in one area, by their mark. The honeyguide says something else in each area.</summary>
    private static Dictionary<string, ConversationFile> ListSpeakers(
        TalkFile talk,
        IReadOnlyDictionary<string, ConversationFile> conversations,
        AreaFile area)
    {
        Dictionary<string, ConversationFile> speakers =
            talk.Conversations.ToDictionary(villager => villager.Key, villager => conversations[villager.Value]);

        if (area.HoneyguideSays is string hints)
        {
            speakers[AreaMark.Honeyguide] = conversations[hints];
        }

        return speakers;
    }

    private static bool HasBadger(AreaFile area)
    {
        return area.Map.Legend.Values.Any(tile => tile.Mark == AreaMark.Badger);
    }

    /// <summary>Everything that the items, the doors and the quests need must be there somewhere, or a player would be stuck.</summary>
    private static void CheckItems(
        GameData data,
        InventoryFile inventory,
        ItemsFile items,
        QuestsFile quests,
        IReadOnlyList<AreaFile> areas,
        IReadOnlyList<string> areaFiles,
        IEnumerable<ConversationFile> conversations)
    {
        // This font only measures, and does not need the graphics card.
        Font font = Font.Load(data, inventory.Font, graphics: null);
        ItemsCheck check = new(data, font, inventory, items);
        HashSet<string> factsOfConversations =
            [.. conversations.SelectMany(conversation => conversation.Parts.Values).SelectMany(part => part.Sets ?? [])];
        ThrowIfMistaken(InventoryFile.FileName, check.FindMistakesOfScreen());
        ThrowIfMistaken(ItemsFile.FileName, check.FindMistakesOfItems(factsOfConversations));

        HashSet<string> obtainable =
        [
            .. areas.SelectMany(area => (area.Buried?.Values ?? []).Concat(area.Chests?.Values ?? [])),
            .. items.Gifts?.Values ?? [],
        ];
        ThrowIfMistaken(
            areaFiles[0],
            areas.SelectMany(area => area.Doors ?? new Dictionary<string, string>())
                .Where(door => !obtainable.Contains(door.Value))
                .Select(door => $"Nobody can get the item '{door.Value}', which the door '{door.Key}' needs. Put it in a chest, bury it, or "
                    + "let a conversation give it.")
                .ToArray());

        HashSet<string> facts = [.. Playthrough.ListOwnFacts(areaFiles, obtainable), .. factsOfConversations];
        ThrowIfMistaken(QuestsFile.FileName, check.FindMistakesOfQuests(quests, facts));
    }

    private static void ThrowIfMistaken(string fileName, IReadOnlyList<string> mistakes)
    {
        if (mistakes.Count > 0)
        {
            throw DataMistake.In(fileName, mistakes);
        }
    }

    /// <summary>Looks at all areas, and not only at the one to be in, because a player would come to a missing place much later.</summary>
    private static void CheckExits(GameData data, IReadOnlyList<string> areaFiles)
    {
        AreaLinks[] areas = [.. areaFiles.Distinct().Select(fileName =>
        {
            AreaFile file = data.Read(fileName, AreaFile.Format);
            return new AreaLinks(fileName, file.Exits ?? new Dictionary<string, AreaExit>(), [.. file.ListPlaces().Select(place => place.Name)]);
        })];
        ExitCheck.ThrowIfWrong(data, areas, AreaFile.ExitsPath);
    }

    private static void CheckRoom(Area area, string areaFile, WalkSettings walk, int stepsPerSecond)
    {
        foreach ((string name, AreaPlace place) in area.Places)
        {
            if (!new Walker(area.Map, walk, place.Feet, stepsPerSecond).IsFree)
            {
                throw DataMistake.In(
                    WalkFile.FileName,
                    $"The box is too large for a place where the hero stands at first. Make 'box' smaller, or make room around the mark '{name}' "
                        + $"in {areaFile}.");
            }
        }
    }

    private static void CheckAnimationScreen(AnimationScreenLook look)
    {
        if (look.SmallPictures.Count != SeenSide.Main.Count)
        {
            throw DataMistake.In(
                LookFile.FileName,
                $"'animationScreen.smallPictures' has {look.SmallPictures.Count} places, but there are {SeenSide.Main.Count} sides: down, right, up and "
                    + "left. Name one place for each.");
        }

        if (look.Slownesses.Count == 0 || look.Slownesses.Any(slowness => slowness < 1))
        {
            throw DataMistake.In(LookFile.FileName, "'animationScreen.slownesses' needs at least one number, and none below 1. 1 is the usual speed.");
        }
    }
}

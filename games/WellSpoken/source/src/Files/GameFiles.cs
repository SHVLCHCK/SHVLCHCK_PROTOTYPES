// 261228_code
// 261230_documentation
using Shvlchck.Core;
using Shvlchck.Figures;
using Shvlchck.Games.WellSpoken.Telling;
using Shvlchck.Graphics;
using Shvlchck.Scenes;
using Shvlchck.Voices;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>Everything that the game reads from its data files.</summary>
/// <param name="Story">All scenes.</param>
/// <param name="Cast">Who can be on the stage.</param>
/// <param name="Figures">The pictures of each person in parts, by their names in the cast. Jars have none.</param>
/// <param name="Faces">How people look with each feeling.</param>
/// <param name="Movement">How much people move, and how fast.</param>
/// <param name="Scenery">The painted pictures of places, things and jars.</param>
/// <param name="Places">Where the story happens.</param>
/// <param name="Jars">How jars are opened, shine and break.</param>
/// <param name="Stage">Where people stand, and in which light.</param>
/// <param name="Reading">How the text looks, and how fast the story goes on.</param>
/// <param name="Sounds">The sounds and the echoes.</param>
/// <param name="Menus">The menus.</param>
/// <param name="Bank">The voices.</param>
/// <param name="Feelings">How feelings change the voices.</param>
internal sealed record GameFiles(
    Story Story,
    CastFile Cast,
    IReadOnlyDictionary<string, FigureFile> Figures,
    FacesFile Faces,
    FigureMovementFile Movement,
    SceneryFile Scenery,
    PlacesFile Places,
    JarsFile Jars,
    StageFile Stage,
    ReadingFile Reading,
    SoundsFile Sounds,
    MenusFile Menus,
    VoiceBank Bank,
    FeelingsFile Feelings)
{
    private const string StoryName = "story.json";
    private const string FacesName = "faces.json";
    private const string MovementName = "movement.json";
    private const string VoicesName = "voices/voices.json";
    private const string WordsName = "voices/words.json";
    private const string FeelingsName = "voices/feelings.json";

    /// <summary>The format of the scenes, which have directions of this game.</summary>
    public static DataFormat<SceneFile<WellSpokenDirection>> SceneFormat { get; } =
        Shvlchck.Scenes.SceneFormat.Create(WellSpokenJson.Default.SceneFile);

    /// <summary>Reads all files, and reports what is wrong in them before the player could get there.</summary>
    /// <exception cref="ShvlchckException">Thrown when a file is missing or has a mistake.</exception>
    public static GameFiles Read(GameData data)
    {
        CastFile cast = data.Read(CastFile.FileName, CastFile.Format);
        ReadingFile reading = data.Read(ReadingFile.FileName, ReadingFile.Format);

        FacesFile faces = data.Read(FacesName, FacesFile.Format);
        PlacesFile places = data.Read(PlacesFile.FileName, PlacesFile.Format);
        SoundsFile sounds = data.Read(SoundsFile.FileName, SoundsFile.Format);
        VoiceBank bank = VoiceBank.Load(data, VoicesName, WordsName);
        FeelingsFile feelings = data.Read(FeelingsName, FeelingsFile.Format);

        StorySettings settings = new()
        {
            Cast = cast.ForScenes,
            Looks = [new SceneLook(reading.Box, reading.SaidPage), new SceneLook(reading.LargeBox, reading.LargeSaidPage, "large words")],
            Rules = StoryRules.All,
            FindFactForNextStory = JarForLater.FindFoundFact,
            Places = [.. places.Places.Keys],
            Sounds = [.. sounds.Sounds.Keys],
            Voices = bank.VoiceNames,
            Feelings = [.. feelings.Feelings.Keys],
            Faces = [.. faces.Feelings.Keys],
        };
        GameFiles files = new(
            Story.Load(data, StoryName, settings, SceneFormat),
            cast,
            ReadFigures(data, cast),
            faces,
            data.Read(MovementName, FigureMovementFile.Format),
            data.Read(SceneryFile.FileName, SceneryFile.Format),
            places,
            data.Read(JarsFile.FileName, JarsFile.Format),
            data.Read(StageFile.FileName, StageFile.Format),
            reading,
            sounds,
            data.Read(MenusFile.FileName, MenusFile.Format),
            bank,
            feelings);

        // This font only measures, and does not need the graphics card.
        GameFilesCheck check = new(data, files, Font.Load(data, reading.Box.Font, graphics: null));

        foreach (IGrouping<string, string> mistakes in check.FindMistakes().GroupBy(mistake => mistake.File, mistake => mistake.Text))
        {
            throw DataMistake.In(mistakes.Key, mistakes);
        }

        return files;
    }

    private static Dictionary<string, FigureFile> ReadFigures(GameData data, CastFile cast)
    {
        Dictionary<string, FigureFile> figures = new(StringComparer.Ordinal);

        foreach ((string name, CastMember member) in cast.People)
        {
            if (member.Person?.Figure is string fileName)
            {
                figures.Add(name, FigureFile.Load(data, fileName));
            }
        }

        return figures;
    }
}

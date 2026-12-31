// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.Figures;
using Shvlchck.Games.WellSpoken.Telling;
using Shvlchck.Graphics;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>Something wrong in a file.</summary>
/// <param name="File">The name of the file.</param>
/// <param name="Text">Where it is, what is wrong and how to correct it.</param>
internal readonly record struct FileMistake(string File, string Text);

/// <summary>
/// Finds the mistakes in the files of the game that no schema can find, such as an unknown name or a text that is too long. In the scenes the
/// engine has looked for everything but the jars, which only this game has.
/// </summary>
/// <param name="data">The data of the game, for finding the line of a mistake.</param>
/// <param name="files">What was read from it.</param>
/// <param name="font">The font of the box.</param>
internal sealed class GameFilesCheck(GameData data, GameFiles files, Font font)
{
    /// <summary>Finds all mistakes.</summary>
    public IEnumerable<FileMistake> FindMistakes()
    {
        IReadOnlySet<string> facts = files.Story.Facts;

        return Describe(CastFile.FileName, FindMistakesInCast())
            .Concat(Describe("faces.json", FindMistakesInFaces()))
            .Concat(Describe(PlacesFile.FileName, FindMistakesInPlaces(facts)))
            .Concat(Describe(StageFile.FileName, [("titlePlace", FindUnknown(files.Stage.TitlePlace, files.Places.Places.Keys, "place"))]))
            .Concat(Describe(MenusFile.FileName, FindMistakesInEndings().Concat(FindMistakesInMenus())))
            .Concat(Describe(SoundsFile.FileName, FindMistakesInSounds()))
            .Concat(Describe(JarsFile.FileName, FindMistakesInHelp()))
            .Concat(files.Story.Scenes.Values.SelectMany(
                scene => Describe(scene.Name, FindMistakesInScene(scene))));
    }

    private static string? FindUnknown(string? name, IEnumerable<string> names, string kind)
    {
        return name is null || names.Contains(name, StringComparer.Ordinal)
            ? null
            : $"There is no {kind} '{name}'. Correct the name, or add it. These exist: {string.Join(", ", names.Order(StringComparer.Ordinal))}.";
    }

    private IEnumerable<FileMistake> Describe(string fileName, IEnumerable<(string Path, string? Problem)> problems)
    {
        byte[] contents = data.ReadBytes(fileName);
        return problems
            .Where(problem => problem.Problem is not null)
            .Select(problem => new FileMistake(fileName, $"{JsonPlaceFinder.FindValue(contents, problem.Path)}: {problem.Problem}"));
    }

    private IEnumerable<(string Path, string? Problem)> FindMistakesInCast()
    {
        foreach ((string name, CastMember member) in files.Cast.People)
        {
            yield return ($"people.{name}", FindUnknown(name, files.Bank.VoiceNames, "voice"));
            yield return ($"people.{name}.echo", FindUnknown(member.Echo, files.Sounds.Echoes.Keys, "echo"));

            if (member.Person is null == member.Jar is null)
            {
                yield return ($"people.{name}", "Everybody needs either 'person' or 'jar', and not both. Remove one of them, or add the "
                    + "missing one.");
            }

            if (member.Jar is not null)
            {
                yield return ($"people.{name}.jar", FindUnknown(name, files.Scenery.Jars.Keys, "painted jar"));
            }
        }
    }

    private IEnumerable<(string Path, string? Problem)> FindMistakesInFaces()
    {
        foreach (string feeling in files.Feelings.Feelings.Keys.Where(feeling => !files.Faces.Feelings.ContainsKey(feeling)))
        {
            yield return ("feelings", $"The feeling '{feeling}' of the voices has no face. Add one with this name.");
        }

        foreach ((string name, PersonFaces own) in files.Faces.People)
        {
            yield return ($"people.{name}", FindUnknown(name, files.Cast.People.Keys, "person"));

            foreach (string feeling in own.Feelings?.Keys ?? [])
            {
                string? problem = FindUnknown(feeling, files.Faces.Feelings.Keys, "feeling for everybody with the name");
                yield return ($"people.{name}.feelings.{feeling}", problem);
            }
        }
    }

    private IEnumerable<(string Path, string? Problem)> FindMistakesInPlaces(IReadOnlySet<string> facts)
    {
        foreach ((string name, StoryPlace place) in files.Places.Places)
        {
            string path = $"places.{name}";
            yield return ($"{path}.echo", FindUnknown(place.Echo, files.Sounds.Echoes.Keys, "echo"));
            yield return ($"{path}.picture", FindUnknown(place.Picture, files.Scenery.Pictures.Keys, "painted place"));
            yield return ($"{path}.light", FindUnknown(place.Light, files.Places.Lights.Keys, "light"));

            yield return ($"{path}.sound", FindUnknown(place.Sound, files.Sounds.Sounds.Keys, "sound"));
            yield return ($"{path}.steps", FindUnknown(place.Steps, files.Sounds.Sounds.Keys, "sound"));

            foreach (string air in place.Air ?? [])
            {
                yield return ($"{path}.air", FindUnknown(air, files.Places.Air.Keys, "air"));
            }

            foreach ((int index, ThingOnPlace thing) in (place.Things ?? []).Index())
            {
                yield return ($"{path}.things[{index}]", FindMistakeInThing(place, thing));
            }

            foreach ((int index, PlaceInstead other) in (place.Instead ?? []).Index())
            {
                yield return ($"{path}.instead[{index}]", FindMistakeInInstead(place, other, facts));
            }
        }
    }

    private string? FindMistakeInThing(StoryPlace place, ThingOnPlace thing)
    {
        string[] things = [.. files.Scenery.Things.Where(painted => painted.Value.Picture == place.Picture).Select(painted => painted.Key)];
        return FindUnknown(thing.Thing, things, $"thing for the picture '{place.Picture}' with the name");
    }

    private string? FindMistakeInInstead(StoryPlace place, PlaceInstead other, IReadOnlySet<string> facts)
    {
        return FindUnknown(other.Place, files.Places.Places.Keys, "place")
            ?? other.Needs.Select(fact => FindUnknown(fact, facts, "fact")).FirstOrDefault(problem => problem is not null)
            ?? (files.Places.Places[other.Place].Echo == place.Echo
                ? null
                : $"'{other.Place}' has another echo, so voices would sound wrong there. Give both the same one.");
    }

    private IEnumerable<(string Path, string? Problem)> FindMistakesInEndings()
    {
        IReadOnlyList<string> endings = files.Story.Endings;

        foreach (string name in files.Menus.Ended.Keys)
        {
            yield return ($"ended.{name}", FindUnknown(name, endings, "ending"));
        }

        foreach (string ending in endings.Where(ending => !files.Menus.Ended.ContainsKey(ending)))
        {
            yield return ("ended", $"The ending '{ending}' has no screen. Add one with this name.");
        }
    }

    /// <summary>Only what stands in a jar can be opened and closed.</summary>
    private IEnumerable<(string Path, string? Problem)> FindMistakesInScene(StoryScene scene)
    {
        string[] jars = [.. files.Cast.People.Where(member => member.Value.Jar is not null).Select(member => member.Key)];

        foreach (string part in scene.Conversation.Parts.Keys)
        {
            foreach ((int line, StoryLine said) in scene.GetLines(part).Index())
            {
                foreach ((int number, WellSpokenDirection direction) in said.Directions.Cast<WellSpokenDirection>().Index())
                {
                    string path = $"parts.{part}.lines[{line}].before[{number}]";
                    yield return ($"{path}.open", FindUnknown(direction.Open, jars, "jar in cast.json with the name"));
                    yield return ($"{path}.seal", FindUnknown(direction.Seal, jars, "jar in cast.json with the name"));
                }
            }
        }
    }

    private IEnumerable<(string Path, string? Problem)> FindMistakesInMenus()
    {
        foreach ((int index, ChapterName chapter) in files.Menus.Chapters.Items.Index())
        {
            yield return ($"chapters.items[{index}].scene", FindUnknown(chapter.Scene, files.Story.Scenes.Keys, "scene in story.json with the name"));
        }

        yield return ("example.voice", FindUnknown(files.Menus.Example.Voice, files.Bank.VoiceNames, "voice"));
        yield return ("example.echo", FindUnknown(files.Menus.Example.Echo, files.Sounds.Echoes.Keys, "echo"));
    }

    private IEnumerable<(string Path, string? Problem)> FindMistakesInSounds()
    {
        SoundCues cues = files.Sounds.Cues;

        foreach ((string key, string name) in new[] { ("jarArrives", cues.JarArrives), ("waxLoose", cues.WaxLoose), ("waxOff", cues.WaxOff), ("menuMove", cues.MenuMove), ("menuSelect", cues.MenuSelect) })
        {
            yield return ($"cues.{key}", FindUnknown(name, files.Sounds.Sounds.Keys, "sound"));
        }

        yield return ("cues.badger", FindUnknown(cues.Badger, files.Cast.People.Keys, "person"));
    }

    /// <summary>The help for opening a jar has to fit across the picture, in both sizes and for both ways to play.</summary>
    private IEnumerable<(string Path, string? Problem)> FindMistakesInHelp()
    {
        JarOpeningStyle opening = files.Jars.Opening;
        float designWidth = files.Reading.Box.DesignWidth;
        float largest = files.Reading.For(TextSize.Large, TextSpeed.Normal).TextScale;
        IEnumerable<string> closings = files.Cast.People.Values
            .Where(member => member.Jar is not null)
            .Select(member => member.Jar!.Closing ?? opening.UsualClosing)
            .Distinct(StringComparer.Ordinal);

        foreach ((string key, string help) in new[] { ("opening.help", opening.Help), ("opening.gamepadHelp", opening.GamepadHelp) })
        {
            foreach (string closing in closings)
            {
                string words = help.Replace("{closing}", closing, StringComparison.Ordinal);
                Text text = new(font, words) { LineHeight = opening.HelpText.LineHeight * largest };

                if (text.Measure().X + (2f * opening.HelpText.Margin) > designWidth)
                {
                    yield return (key, $"'{words}' is too wide for the picture with large words. Make it shorter.");
                }
            }
        }
    }
}

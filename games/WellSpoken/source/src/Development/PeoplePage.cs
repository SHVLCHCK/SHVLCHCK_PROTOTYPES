// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.Figures;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Games.WellSpoken.Playback;
using Shvlchck.Games.WellSpoken.Showing;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Development;

/// <summary>
/// Shows one person after the other with every feeling, at every place, for whoever draws them or changes how they move. Everything can change at any
/// moment, also in the middle of another change. The story knows nothing of this page.
/// </summary>
internal sealed class PeoplePage
{
    private const string Example = "There is something in the wall. A jar, and it is sealed! Who puts a voice into a jar, and why?";

    private readonly GameFiles files;
    private readonly LineSpeaker speaker;
    private readonly string[] people;
    private readonly string?[] feelings;
    private readonly string[] places;
    private int person;
    private int feeling;
    private int place;
    private bool isAway;
    private bool isPartnerLeft;
    private bool isSpeaking;

    public PeoplePage(GameFiles files, LineSpeaker speaker, int stepsPerSecond)
    {
        this.files = files;
        this.speaker = speaker;
        people = [.. files.Figures.Keys];
        feelings = [null, .. files.Faces.Feelings.Keys];
        places = [.. files.Places.Places.Keys];
        place = Array.IndexOf(places, files.Stage.TitlePlace);
        Show = new StageShow(files, stepsPerSecond);
        Stage = CreateStage();
        Show.Jump(Stage, default);
        Lines = DescribeLines();
    }

    /// <summary>The stage of this page. It moves like that of the story.</summary>
    public StageShow Show { get; }

    /// <summary>The person of the page in the middle, and somebody to look at.</summary>
    public Stage Stage { get; private set; }

    /// <summary>What the page says about itself, and which keys it has.</summary>
    public IReadOnlyList<string> Lines { get; private set; }

    public string Person => people[person];

    public string? Feeling => feelings[feeling];

    public string Place => places[place];

    public void Step(InputState input)
    {
        if (ReadKeys(input))
        {
            Stage = CreateStage();
            Lines = DescribeLines();
        }

        isSpeaking = isSpeaking && speaker.IsSpeaking;
        Show.Step(Stage, new FigureSpeech(isSpeaking ? Person : null, Feeling, speaker.MouthOpenness));
    }

    private static int FindStep(InputState input, string previous, string next)
    {
        return (input.WasPressed(next) ? 1 : 0) - (input.WasPressed(previous) ? 1 : 0);
    }

    /// <summary>Does what the keys say, and says whether something changed.</summary>
    private bool ReadKeys(InputState input)
    {
        int personStep = FindStep(input, "menu-left", "menu-right");
        int feelingStep = FindStep(input, "menu-up", "menu-down");
        bool isWalking = input.WasPressed("read-by-self");
        bool isTurning = input.WasPressed("go-back");
        bool isCalmer = input.WasPressed("skip");
        person = (person + personStep + people.Length) % people.Length;
        feeling = (feeling + feelingStep + feelings.Length) % feelings.Length;
        bool isTraveling = input.WasPressed("show-said");
        place = (place + (isTraveling ? 1 : 0)) % places.Length;
        isAway ^= isWalking;
        isPartnerLeft ^= isTurning;
        Show.IsCalm ^= isCalmer;

        if (input.WasPressed("go-on"))
        {
            // Some feelings change only the face.
            string? voice = Feeling is string name && files.Feelings.Feelings.ContainsKey(name) ? name : null;
            isSpeaking = speaker.Say(new StoryLine(Person, Example) { Feeling = voice }, Stage.Place);
        }

        return personStep != 0 || feelingStep != 0 || isWalking || isTurning || isCalmer || isTraveling;
    }

    private Stage CreateStage()
    {
        string partner = people[(person + 1) % people.Length];
        StageSpot spot = isPartnerLeft ? StageSpot.FarLeft : StageSpot.FarRight;
        Stage stage = Stage.Empty
            .After(new StageDirection { ChangePlace = Place }, files.Cast.ForScenes)
            .After(new StageDirection { Enter = partner, At = spot }, files.Cast.ForScenes);

        if (!isAway)
        {
            stage = stage.After(new StageDirection { Enter = Person, At = StageSpot.Middle }, files.Cast.ForScenes);
        }

        return Feeling is null || isAway ? stage : stage.After(new StageDirection { Who = Person, Feels = Feeling }, files.Cast.ForScenes);
    }

    private string[] DescribeLines()
    {
        return
        [
            $"{Person}, {Feeling ?? "no feeling"}, {Place}{(Show.IsCalm ? ", calm" : string.Empty)}",
            "Left and right: another person. Up and down: another feeling.",
            "Space: speak. R: walk away and back. B: look to the other side.",
            "H: the next place. K: calm movements. F5: read the data again. F6: back.",
        ];
    }
}

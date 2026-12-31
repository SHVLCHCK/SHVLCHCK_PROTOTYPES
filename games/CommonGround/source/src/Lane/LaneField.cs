// 261230_code
// 261230_documentation
using System.Numerics;
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Finds;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Graphics;
using Shvlchck.Menus;
using Shvlchck.Quests;
using Shvlchck.SavedGames;
using Shvlchck.StoryMaps;
using Shvlchck.TileMaps;
using Shvlchck.TopDown;

namespace Shvlchck.Games.CommonGround.Lane;

/// <summary>What the player wants in one step.</summary>
internal readonly record struct LaneWish(Vector2 Way, bool IsUsePressed, ConversationInput Talk);

/// <summary>The rules of the lane. It walks, talks and opens, and keeps the story in the saved game.</summary>
internal sealed class LaneField
{
    private const string StartMark = "heroine";

    private readonly LaneFile file;
    private readonly LaneLook look;
    private readonly Story story;
    private readonly Font font;
    private readonly int stepsPerSecond;
    private readonly Notice notice;
    private bool wasOnWay;
    private bool wasWalking;
    private Vector2 safeFeet;

    public LaneField(
        GameData data, Story story, LaneLook look, int stepsPerSecond, Func<string, string?> findSentenceMistake)
    {
        this.story = story;
        this.look = look;
        this.stepsPerSecond = stepsPerSecond;
        notice = new Notice((int)(look.SecondsOfMessage * stepsPerSecond));
        file = data.Read(LaneFile.FileName, LaneFile.Format);

        // Measuring the words needs no graphics card.
        font = Font.Load(data, look.Box.Font, graphics: null);
        FindsRules finds = FindsRules.Load(data, LaneFile.FindsFileName);
        QuestRules quests = QuestRules.Load(data, LaneFile.QuestsFileName);
        Map = TileMap.Load(data, LaneFile.FileName, file.Map);
        Map.IsSolidAboveAndBelow = true;
        IReadOnlyList<StoryPerson> people = LoadPeople(data, finds, quests);
        People = people;
        StoryCheck.ThrowIfWrong(
            new WalkArea(LaneFile.FileName, Map.Copy()),
            StartMark,
            finds,
            quests,
            people,
            file.Ways.Select(way => KeyValuePair.Create(way.Key, Story.GetWonFact(way.Value))),
            findSentenceMistake);

        Carried = new CarriedThings(finds, story.Memory);
        Places = new ChestsAndDoors(Carried, Map);
        Quests = new QuestLog(quests, story.Memory);
        Walker = new Walker(Map, file.Walk, FindStart(), stepsPerSecond);

        if (!Walker.IsFree)
        {
            // The map has changed since the game was saved.
            Walker.PlaceAt(GetMark(StartMark).BottomCenter);
        }

        safeFeet = Walker.Feet;
        wasOnWay = FindWay() is not null;

        // Whatever a conversation gave before the game was closed comes now.
        _ = Carried.FollowFacts();
    }

    public TileMap Map { get; }

    /// <summary>How high the box of the heroine is, in tiles.</summary>
    public float BoxHeight => file.Walk.Box.TilesHigh;

    public Walker Walker { get; }

    public CarriedThings Carried { get; }

    public ChestsAndDoors Places { get; }

    public QuestLog Quests { get; }

    public IReadOnlyList<StoryPerson> People { get; }

    /// <summary>Who is talking to the heroine, or null.</summary>
    public StoryPerson? Speaker { get; private set; }

    /// <summary>The box with what is being said, or null.</summary>
    public ConversationBox? Box { get; private set; }

    public StoryEvents Events { get; private set; }

    /// <summary>The corner whose way the heroine has just stepped on, or null.</summary>
    public string? WantedCorner { get; private set; }

    /// <summary>What has just happened, in words, or null when it has been on the screen long enough.</summary>
    public string? Message => notice.Words;

    public void Step(in LaneWish wish)
    {
        Events = StoryEvents.None;
        WantedCorner = null;

        // A message waits while somebody speaks, so that it can be read afterward.
        if (Box is not null)
        {
            Listen(wish.Talk);
            return;
        }

        notice.Step();

        Walk(wish.Way);

        if (WantedCorner is null && wish.IsUsePressed)
        {
            Use();
        }

        Follow();
    }

    /// <summary>Gives who is near enough to talk to, or null.</summary>
    public StoryPerson? FindPersonNear()
    {
        return StoryPerson.FindNear(People, Walker.Feet, file.WithinTiles);
    }

    /// <summary>Gives the chest or closed door that is near enough to open, or null. An open chest is not offered any more.</summary>
    public ChestOrDoor? FindToOpen()
    {
        ChestOrDoor? near = Places.FindNear(Walker.Feet, file.WithinTiles);
        return near is not null && Places.IsOpen(near.Name) ? null : near;
    }

    /// <summary>Says what she carries, or null when it is nothing.</summary>
    public string? DescribeCarried()
    {
        IReadOnlyList<CarriedThing> things = Carried.List();
        return things.Count == 0 ? null : look.Texts.Carries.Replace(
            "{things}", ThingWords.Write(things), StringComparison.Ordinal);
    }

    /// <summary>The sentence of the first quest that is being followed, or the end of the last one.</summary>
    public string? DescribeQuest()
    {
        QuestState? open = Quests.Quests.FirstOrDefault(quest => quest.Status == QuestStatus.Open);
        return (open ?? Quests.Quests.LastOrDefault(quest => quest.Status != QuestStatus.NotBegun))?.Says;
    }

    private List<StoryPerson> LoadPeople(GameData data, FindsRules finds, QuestRules quests)
    {
        IEnumerable<string> otherFacts = finds.ListFacts()
            .Concat(quests.Quests.Select(quest => QuestRules.GetFinishedFact(quest.Id)))
            .Concat(file.Ways.Values.Select(Story.GetWonFact));
        IReadOnlyDictionary<string, ConversationFile> conversations =
            ConversationFile.LoadAll(data, file.People.Values, look.Box, otherFacts);
        return [.. file.People.Select(person => new StoryPerson(person.Key, GetMark(person.Key), conversations[person.Value]))];
    }

    private TileMark GetMark(string name)
    {
        return Map.Marks.FirstOrDefault(mark => mark.Name == name)
            ?? throw DataMistake.In(LaneFile.FileName, $"The map has no tile with the mark '{name}'.");
    }

    private Vector2 FindStart()
    {
        return story.Place is SavedPlace place && place.AreaPath == LaneFile.FileName
            ? new Vector2(place.X, place.Y)
            : GetMark(StartMark).BottomCenter;
    }

    private string? FindWay()
    {
        int column = (int)MathF.Floor(Walker.Feet.X);
        int row = (int)MathF.Floor(Walker.Feet.Y + (file.Walk.Box.TilesHigh / 2f));

        foreach (TileMark mark in Map.Marks)
        {
            if (mark.Column == column && mark.Row == row && file.Ways.TryGetValue(mark.Name, out string? corner))
            {
                return corner;
            }
        }

        return null;
    }

    private void Walk(Vector2 way)
    {
        Walker.Step(way);
        string? corner = FindWay();

        if (corner is not null && !wasOnWay)
        {
            // She comes back to where she was just before, and not onto the way, which would lead away again.
            WantedCorner = corner;
            Keep(safeFeet);
        }
        else if (corner is null)
        {
            safeFeet = Walker.Feet;

            bool isWalking = Walker.Velocity != Vector2.Zero;

            if (wasWalking && !isWalking)
            {
                Keep(safeFeet);
            }

            wasWalking = isWalking;
        }

        wasOnWay = corner is not null;
    }

    private void Use()
    {
        // What is said now replaces what was said before.
        notice.Clear();

        if (FindPersonNear() is StoryPerson person)
        {
            Walker.TurnTo(person.Tile.BottomCenter - Walker.Feet);
            Conversation conversation = new(person.Conversation, story.Memory.HasFact, story.Memory.AddFact);
            Speaker = person;
            Box = new ConversationBox(conversation, look.Box, font, stepsPerSecond);
            Events |= StoryEvents.Spoke;
        }
        else if (Places.FindNear(Walker.Feet, file.WithinTiles) is ChestOrDoor near)
        {
            Open(near);
        }
    }

    private void Open(ChestOrDoor near)
    {
        Opening opening = Places.Open(near.Name);

        switch (opening.Outcome)
        {
            case OpeningOutcome.Opened:
                Events |= StoryEvents.Opened;
                Announce(look.Texts.Found, opening.Things);
                Keep(safeFeet);
                break;

            case OpeningOutcome.Locked:
                Events |= StoryEvents.StayedShut;
                notice.Add(near.Lock.LockedSays ?? look.Texts.Locked);
                break;

            default:
                notice.Add(look.Texts.Empty);
                break;
        }
    }

    private void Listen(in ConversationInput input)
    {
        Box!.Step(input);
        Follow();

        if (Box.IsOver)
        {
            Box = null;
            Speaker = null;
            Keep(safeFeet);
        }
    }

    /// <summary>Lets gifts, takes and quests follow the facts.</summary>
    private void Follow()
    {
        IReadOnlyList<ThingChange> changes = Carried.FollowFacts();

        if (changes.Count > 0)
        {
            Announce(look.Texts.Given, changes.Where(change => change.Count > 0));
            Announce(look.Texts.Taken, changes.Where(change => change.Count < 0));
        }

        foreach (QuestNews news in Quests.Step())
        {
            Events |= StoryEvents.QuestNews;
            notice.Add(look.Texts.New.Replace("{says}", news.Quest.Says, StringComparison.Ordinal));
        }
    }

    /// <summary>Says which things came or went, or nothing when none did.</summary>
    private void Announce(string pattern, IEnumerable<ThingChange> changes)
    {
        string things = ThingWords.Write(changes);

        if (things.Length > 0)
        {
            notice.Add(pattern.Replace("{things}", things, StringComparison.Ordinal));
        }
    }

    private void Keep(Vector2 feet)
    {
        story.Keep(new SavedPlace("The lane", LaneFile.FileName, feet.X, feet.Y, Walker.Facing.ToString()));
    }
}

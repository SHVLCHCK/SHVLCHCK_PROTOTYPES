// 261230_code
// 261230_documentation
using Shvlchck.Conversations;
using Shvlchck.Core;
using Shvlchck.Finds;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Graphics;
using Shvlchck.Menus;
using Shvlchck.Quests;
using Shvlchck.StoryMaps;

namespace Shvlchck.Games.CommonGround.Lane;

/// <summary>The lane: seen from above, with two people, a quest, a chest and a gate. It connects the rules to the player.</summary>
internal sealed class LaneCorner : IStoryCorner
{
    private readonly CornerTools tools;
    private readonly LaneLook look;
    private readonly LanePicture picture;
    private readonly ConversationPainter talkPainter;
    private readonly StorySounds sounds;

    public LaneCorner(CornerTools tools)
    {
        this.tools = tools;
        look = tools.Data.Read(LaneLook.FileName, LaneLook.Format);
        StoryTools story = tools.Story ?? throw new ArgumentException("The lane needs the tools for a story.", nameof(tools));
        Field = new LaneField(tools.Data, story.Saved, look, tools.StepsPerSecond, story.FindQuestSentenceMistake);
        picture = new LanePicture(tools, Field, look);
        talkPainter = new ConversationPainter(look.Box, Font.Load(tools.Data, look.Box.Font, tools.Graphics), tools.Graphics);
        sounds = new StorySounds(tools, look.Sounds);
    }

    public LaneField Field { get; }

    /// <summary>The lane has no list of best results.</summary>
    /// <summary>The lane is where the story is told, not a place that is won.</summary>
    public bool IsWon => false;

    public string? WantedCorner => Field.WantedCorner;

    public bool IsQuestPageWanted { get; private set; }

    public void Step(InputState input)
    {
        bool wasTalking = Field.Box is not null;
        ConversationInput talk = new(input.WasPressed("use"), input.WasPressed("menu-up"), input.WasPressed("menu-down"))
        {
            IsClickPressed = input.WasPressed("menu-click"),
            HasMouseMoved = input.HasMouseMoved,
            Pointer = input.MousePosition,
            ScreenSize = input.ScreenSize,
        };
        Field.Step(new LaneWish(HeroineWalk.Read(input), input.WasPressed("use"), talk));
        IsQuestPageWanted = !wasTalking && Field.Box is null && input.WasPressed("quests");
        picture.Step(input.ScreenSize);
        sounds.Play(Field.Events, Field.Quests.Quests.All(quest => quest.Status == QuestStatus.Finished));
    }

    public void Draw(Frame frame, float blend)
    {
        // While somebody speaks, nobody moves.
        picture.Draw(frame, Field.Box is null ? blend : 1f);

        if (Field.Box is ConversationBox box)
        {
            talkPainter.Draw(frame, box);
        }

        if (WriteTop() is string top)
        {
            tools.Help.Draw(frame, tools.Help.NameControls(top), isAtTop: true);
        }

        if (Field.Box is null)
        {
            tools.Help.Draw(frame, tools.Help.NameControls(WriteBottom()), isAtTop: false);
        }
    }

    public IReadOnlyList<QuestLine> ListQuests()
    {
        return
        [
            .. Field.Quests.Quests.Where(quest => quest.Status != QuestStatus.NotBegun).Select(quest => new QuestLine(
                quest.Name, quest.Says, quest.Status is QuestStatus.Finished or QuestStatus.Failed)),
        ];
    }

    public void ReportState(GameState state)
    {
        GameState lane = state.AddGroup("lane");
        lane.Add("feet", Field.Walker.Feet);
        lane.Add("speaker", Field.Speaker?.Name);
        lane.Add("isChoosing", Field.Box is { Choices.Count: > 0 });
        lane.Add("near", Field.FindPersonNear()?.Name ?? Field.FindToOpen()?.Name);
        lane.Add("message", Field.Message);
        lane.Add("carries", Field.DescribeCarried());
        Field.Quests.ReportState(lane);
    }

    public void Dispose()
    {
        picture.Dispose();
        talkPainter.Dispose();
    }

    private string? WriteTop()
    {
        string? quest = Field.DescribeQuest();
        string? carried = Field.DescribeCarried();
        return quest is null ? carried : carried is null ? quest : $"{quest}\n{carried}";
    }

    private string WriteBottom()
    {
        if (Field.FindPersonNear() is StoryPerson person)
        {
            return look.Texts.TalkTo.Replace("{name}", person.Name, StringComparison.Ordinal);
        }

        if (Field.Message is string message)
        {
            return message;
        }

        return Field.FindToOpen() is ChestOrDoor near
            ? near.IsDoor ? look.Texts.OpenGate : look.Texts.OpenChest
            : look.Texts.Help;
    }
}

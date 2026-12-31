// 261231_code
// 261231_documentation
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.CommonGround.Shared;
using Shvlchck.Graphics;
using Shvlchck.Inventory;
using Shvlchck.InventoryViews;

namespace Shvlchck.Games.CommonGround.Cellar;

/// <summary>The cellar: rooms in 3D that are different each time, somebody with joints, a bag and a chest. It connects the rules to the player.</summary>
internal sealed class CellarCorner : ICorner
{
    private readonly CornerTools tools;
    private readonly CellarLook look;
    private readonly IReadOnlyDictionary<string, Texture> thingPictures;
    private readonly CellarPicture picture;
    private readonly Font font;
    private readonly InventoryPainter bagPainter;
    private readonly Dictionary<string, Sound> sounds;

    /// <summary>What the page with the bag says about each thing.</summary>
    private readonly Dictionary<string, InventoryHint> hints;

    public CellarCorner(CornerTools tools)
    {
        this.tools = tools;
        look = tools.Data.Read(CellarLook.FileName, CellarLook.Format);
        Field = new CellarField(tools.Data, look.Texts, tools.Random, tools.StepsPerSecond);
        thingPictures = InventoryPainter.LoadPictures(tools.Data, tools.Graphics, Field.Things);
        picture = new CellarPicture(tools.Data, look, Field, thingPictures, tools.Graphics);
        font = Font.Load(tools.Data, "fonts/plain.json", tools.Graphics);
        bagPainter = new InventoryPainter(tools.Graphics, Field.PageLook, font, thingPictures);
        sounds = look.Sounds.ToDictionary(sound => sound.Key, sound => Sound.Load(tools.Data, sound.Value));
        hints = Field.Things.Things.ToDictionary(thing => thing.Key, thing => new InventoryHint(thing.Value.Name, thing.Value.Sentence, Lines:
            [.. Field.File.Worn.GetValueOrDefault(thing.Key, []).Select(change => new InventoryHintLine(look.Texts.Numbers[change.Number], Sign: 1))]));
    }

    public CellarField Field { get; }

    public bool IsWon => Field.IsWon;

    public void Step(InputState input)
    {
        int visit = Field.VisitNumber;
        bool wasWon = Field.IsWon;
        Field.Step(HeroineWalk.Read(input), InventoryInput.Read(input));
        picture.Step(1f / tools.StepsPerSecond);
        PlaySounds(visit);

        if (Field.IsWon && !wasWon && sounds.TryGetValue("won", out Sound? won))
        {
            CornerMusic.PlayEnd(tools, CornerMusic.Won, won);
        }
    }

    public void Draw(Frame frame, float blend)
    {
        picture.Draw(frame, blend);

        if (Field.Page is InventoryPage page)
        {
            InventoryHint? hint = page.Told is SquarePlace place ? hints[Field.Grids[place].Thing] : null;
            bagPainter.Draw(frame, page, hint, nameKeys: tools.Help.NameControls);
        }
        else
        {
            tools.Help.Draw(frame, tools.Help.NameControls(ChooseText()), isAtTop: true);
        }
    }

    public void ReportState(GameState state)
    {
        GameState cellar = state.AddGroup("cellar");
        cellar.Add("room", Field.Place.Room);
        cellar.Add("x", Field.Walker.Feet.X);
        cellar.Add("y", Field.Walker.Feet.Y);
        cellar.Add("lying", string.Join(", ", Field.Ground.All.Select(thing => thing.Stack.Thing)));
        cellar.Add("inChest", Field.CountInChest);
        cellar.Add("isWon", Field.IsWon);
        cellar.Add("lightReach", Field.LightReach);
        cellar.Add("isBagOpen", Field.Page is not null);
        Field.Page?.ReportState(cellar.AddGroup("bag"));
    }

    public void Dispose()
    {
        picture.Dispose();
        bagPainter.Dispose();
        font.Dispose();
        thingPictures.Values.ToList().ForEach(texture => texture.Dispose());
    }

    private string ChooseText()
    {
        return Field.IsWon ? look.Texts.Won
            : Field.IsNearChest ? look.Texts.Chest
            : Field.Ground.All.Any(thing => thing.IsRefused) ? look.Texts.NoRoom
            : look.Texts.Help;
    }

    private void PlaySounds(int visitBefore)
    {
        InventoryDeed deed = Field.Page?.Deed ?? InventoryDeed.None;
        bool isWalking = Field.Page is null;
        Play("enter", Field.VisitNumber != visitBefore);
        Play("step", picture.HasStepped);
        Play("taken", isWalking && Field.Ground.Taken.Count > 0);
        Play("moved", deed is InventoryDeed.Moved or InventoryDeed.Used);
        Play("refused", deed == InventoryDeed.Refused || (isWalking && Field.Ground.WasRefused));
    }

    private void Play(string sound, bool isHeard)
    {
        if (isHeard && sounds.TryGetValue(sound, out Sound? loaded))
        {
            tools.Mixer.PlayEffect(loaded);
        }
    }
}

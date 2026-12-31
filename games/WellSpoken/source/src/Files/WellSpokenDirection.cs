// 261230_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.Scenes;

namespace Shvlchck.Games.WellSpoken.Files;

/// <summary>
/// Something that happens on the stage between two lines. Beside the directions of the engine, this story opens and closes jars, and plays
/// short tunes of its song.
/// </summary>
internal sealed record WellSpokenDirection : StageDirection
{
    /// <summary>The mark of a jar that is open.</summary>
    private const string OpenMark = "open";

    [DataValue(
        "The jar that is opened now, by the name in cast.json. The player pulls its wax off, or holds the button for reading. A jar that opens "
            + "by itself in cast.json needs nobody. An open jar breaks when it leaves.")]
    public string? Open { get; init; }

    [DataValue("The open jar that is closed again, by the name in cast.json.")]
    public string? Seal { get; init; }

    [DataValue("A short tune of the song, such as when the water comes back, by its name in music.json.")]
    public string? PlayStinger { get; init; }

    /// <summary>Says whether a jar is open. It breaks when it goes away.</summary>
    public static bool IsOpen(Stage stage, string jar)
    {
        return stage.HasMark(jar, OpenMark);
    }

    protected override IReadOnlyList<StageAction> ListActions()
    {
        return [.. base.ListActions(), new("open", Open), new("seal", Seal), new("playStinger", PlayStinger)];
    }

    protected override IReadOnlyList<StageAction> ListPeople()
    {
        return [new("open", Open), new("seal", Seal)];
    }

    protected override Stage Change(Stage stage)
    {
        return this switch
        {
            { Open: string jar } => stage.Mark(jar, OpenMark),
            { Seal: string jar } => stage.Unmark(jar, OpenMark),
            _ => stage,
        };
    }

    protected override string? FindMistake(Stage stage)
    {
        return this switch
        {
            { Open: string jar } when IsOpen(stage, jar) => $"'{jar}' is opened, but is open already. Remove one of the two directions.",
            { Seal: string jar } when !IsOpen(stage, jar) => $"'{jar}' is closed, but was not open. Open it with 'open' first.",
            _ => null,
        };
    }
}

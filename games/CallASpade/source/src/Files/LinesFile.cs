// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>The contents of <c>lines.json</c>: the short lines that a guest says during a game, and where they stand.</summary>
internal sealed record LinesFile
{
    public const string FileName = "lines.json";

    public static DataFormat<LinesFile> Format { get; } = new(
        "lines", version: 1, "What the guests say now and then while a game is played.", CallASpadeJson.Default.LinesFile);

    [DataValue("The size and color of the words.")]
    public required TextStyle Text { get; init; }

    [DataValue("The color behind them.")]
    public required Color Panel { get; init; }

    [DataValue("How wide the field with a line is, in the places of hud.json.", Minimum = 40, Maximum = 600)]
    public required float Width { get; init; }

    [DataValue("The space between the edge of the field and its words.", Minimum = 0, Maximum = 100)]
    public required float Margin { get; init; }

    [DataValue("For how many seconds a line stays.", Minimum = 0.5f, Maximum = 20)]
    public required float Seconds { get; init; }

    [DataValue("After a line, this many cards are played before the next one. It keeps a guest from talking all the time.", Minimum = 1, Maximum = 100)]
    public required int CardsBetween { get; init; }

    [DataValue("Of 100 times when a guest could speak, this many times they do.", Minimum = 0, Maximum = 100)]
    public required int SharePercent { get; init; }

    [DataValue("The lines of each guest, by their name in guests.json.")]
    public required IReadOnlyDictionary<string, GuestLines> Guests { get; init; }

    /// <summary>Finds what does not fit to the guests.</summary>
    /// <param name="guestNames">The names in <c>guests.json</c>.</param>
    public IEnumerable<string> FindMistakes(IReadOnlyList<string> guestNames)
    {
        foreach (string name in guestNames.Where(name => !Guests.ContainsKey(name)))
        {
            yield return $"'guests' has no lines for '{name}'.";
        }

        foreach ((string name, GuestLines lines) in Guests)
        {
            if (!guestNames.Contains(name))
            {
                yield return $"'guests' has '{name}', who is no guest.";
            }

            foreach ((LineMoment moment, IReadOnlyList<string> said) in lines.ListAll())
            {
                if (said.Any(string.IsNullOrWhiteSpace))
                {
                    yield return $"'guests' of '{name}' has an empty line for {moment}.";
                }
            }
        }
    }
}

/// <summary>What happened on the table that a guest can speak about. All of it can be seen by both.</summary>
internal enum LineMoment
{
    /// <summary>The guest took a treasure.</summary>
    Takes,

    /// <summary>The guest dug too deep.</summary>
    CavedIn,

    /// <summary>The player took a treasure.</summary>
    PlayerTakes,

    /// <summary>The player dug too deep.</summary>
    PlayerCavedIn,

    /// <summary>Somebody threw earth back.</summary>
    Heap,

    /// <summary>The guest played their own kind of card.</summary>
    OwnCard,

    /// <summary>The player played the guest's kind of card.</summary>
    PlayerCard,

    /// <summary>A game begins and jars are missing from the shelf.</summary>
    Jars,
}

/// <summary>The lines of one guest.</summary>
internal sealed record GuestLines
{
    [DataValue("Where the field with a line begins to the right of the middle of the guest, in pixels of the art.", Minimum = -300, Maximum = 300)]
    public required float X { get; init; }

    [DataValue("Where its top is above the far edge of the table, in pixels of the art.", Minimum = 0, Maximum = 400)]
    public required float Y { get; init; }

    [DataValue("After the guest took a treasure.")]
    public required IReadOnlyList<string> Takes { get; init; }

    [DataValue("After the guest dug too deep.")]
    public required IReadOnlyList<string> CavedIn { get; init; }

    [DataValue("After the player took a treasure.")]
    public required IReadOnlyList<string> PlayerTakes { get; init; }

    [DataValue("After the player dug too deep.")]
    public required IReadOnlyList<string> PlayerCavedIn { get; init; }

    [DataValue("After somebody threw earth back.")]
    public required IReadOnlyList<string> Heap { get; init; }

    [DataValue("After the guest played their own kind of card.")]
    public required IReadOnlyList<string> OwnCard { get; init; }

    [DataValue("After the player played that kind of card.")]
    public required IReadOnlyList<string> PlayerCard { get; init; }

    [DataValue("When a game begins and jars are missing from the shelf. Leave it out for nothing.")]
    public IReadOnlyList<string>? Jars { get; init; }

    /// <summary>Gives the lines for a moment, which can be none.</summary>
    public IReadOnlyList<string> Get(LineMoment moment)
    {
        return moment switch
        {
            LineMoment.Takes => Takes,
            LineMoment.CavedIn => CavedIn,
            LineMoment.PlayerTakes => PlayerTakes,
            LineMoment.PlayerCavedIn => PlayerCavedIn,
            LineMoment.Heap => Heap,
            LineMoment.OwnCard => OwnCard,
            LineMoment.PlayerCard => PlayerCard,
            LineMoment.Jars => Jars ?? [],
            _ => throw new ArgumentOutOfRangeException(nameof(moment), moment, "There is no such moment."),
        };
    }

    public IEnumerable<(LineMoment Moment, IReadOnlyList<string> Lines)> ListAll()
    {
        return Enum.GetValues<LineMoment>().Select(moment => (moment, Get(moment)));
    }
}

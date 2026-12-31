// 261227_code
// 261227_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Rules;

namespace Shvlchck.Games.CallASpade.Files;

/// <summary>A card that only one guest brings.</summary>
[JsonConverter(typeof(DataEnumConverter<GuestCard>))]
internal enum GuestCard
{
    HoneyCake = CardKind.HoneyCake,
    Bees = CardKind.Bees,
    Hammer = CardKind.Hammer,
    Spectacles = CardKind.Spectacles,
    Claw = CardKind.Claw,
}

/// <summary>The contents of <c>guests.json</c>: the guests of the evening, the cards that each brings, and how each plays.</summary>
internal sealed record GuestsFile
{
    public const string FileName = "guests.json";

    public static DataFormat<GuestsFile> Format { get; } = new(
        "guests", version: 1, "The guests of the evening, their cards and how they play.", CallASpadeJson.Default.GuestsFile);

    [DataValue("The guests in the order of the evening.")]
    public required IReadOnlyList<Guest> Guests { get; init; }
}

/// <summary>One guest.</summary>
internal sealed record Guest
{
    [DataValue("The name of the guest, as a sentence begins with it.")]
    public required string Name { get; init; }

    [DataValue("The line of the menu that chooses these cards.")]
    public required string MenuText { get; init; }

    [DataValue("The pictures of the guest.", FileExtension = ".json")]
    public required string Animations { get; init; }

    [DataValue("True when the guest takes a jar from the shelf for each game of the evening that the player loses against them.")]
    public required bool TakesJar { get; init; }

    [DataValue("The card.")]
    public required GuestCard Card { get; init; }

    [DataValue("How many of them come into the deck.", Minimum = 0, Maximum = 20)]
    public required int Count { get; init; }

    [DataValue("True when the player chooses another guest before this game, who lends their cards too.")]
    public required bool NeedsNeighbor { get; init; }

    [DataValue("What is important to the guest when the computer plays for them. The level says how well they think.")]
    public required GuestWeights Weights { get; init; }
}

/// <summary>What is important to one guest.</summary>
internal sealed record GuestWeights
{
    /// <summary>How somebody thinks who is no guest in particular, such as in a test.</summary>
    public static GuestWeights Plain { get; } = new() { ReachPercent = 45, DigPercent = 0, KeepPercent = 0, DeepPercent = 0 };

    [DataValue(
        "How much of a treasure counts, in percent, that whoever plays next could reach with one card. A high number means a guest who "
            + "hates to leave a treasure. The level can lower it, down to nothing.",
        Minimum = 0,
        Maximum = 100)]
    public required int ReachPercent { get; init; }

    [DataValue("How much the guest likes to dig holes deeper, even without taking anything yet, in percent of the treasure.", Minimum = 0, Maximum = 100)]
    public required int DigPercent { get; init; }

    [DataValue("How much the guest likes to keep a special card or a heap for later, in percent of one honey.", Minimum = 0, Maximum = 500)]
    public required int KeepPercent { get; init; }

    [DataValue(
        "How much more a deep treasure counts for the guest, in percent: its honey once it is owned, and the danger while it can be reached.",
        Minimum = 0,
        Maximum = 500)]
    public required int DeepPercent { get; init; }
}

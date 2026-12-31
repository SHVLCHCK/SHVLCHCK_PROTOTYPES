// 261229_code
// 261229_documentation
using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.Controls;

/// <summary>What a line of a menu does. The first seven make the gamepad vibrate.</summary>
[JsonConverter(typeof(DataEnumConverter<ControlsAction>))]
internal enum ControlsAction
{
    LightTap,
    SmallHit,
    HeavyBlow,
    SlowMotor,
    QuickMotor,
    LongShudder,
    SeveralAtOnce,
    ChooseKeys,
    TryKeys,
    Continue,
    LeaveKeys,
    Licenses,
    Quit,
}

/// <summary>One request to the gamepad.</summary>
internal sealed record Buzz
{
    [DataValue("How strongly the slow motor runs, from 0 to 1.", Minimum = 0, Maximum = 1)]
    public required float Slow { get; init; }

    [DataValue("How strongly the quick motor runs, from 0 to 1.", Minimum = 0, Maximum = 1)]
    public required float Quick { get; init; }

    [DataValue("For how long, in seconds.", Minimum = 0.02, Maximum = 10)]
    public required float Seconds { get; init; }
}

/// <summary>The contents of <c>vibrations.json</c>: what each line of the menu asks the gamepad for.</summary>
internal sealed record VibrationsFile
{
    public const string FileName = "vibrations.json";

    public static DataFormat<VibrationsFile> Format { get; } = new(
        "vibrations", version: 1, "What each line of the menu asks the gamepad for.", ControlsJson.Default.VibrationsFile);

    [DataValue("A tap, such as for a step in a list.")]
    public required IReadOnlyList<Buzz> LightTap { get; init; }

    [DataValue("A small hit.")]
    public required IReadOnlyList<Buzz> SmallHit { get; init; }

    [DataValue("A heavy blow.")]
    public required IReadOnlyList<Buzz> HeavyBlow { get; init; }

    [DataValue("The slow motor alone.")]
    public required IReadOnlyList<Buzz> SlowMotor { get; init; }

    [DataValue("The quick motor alone.")]
    public required IReadOnlyList<Buzz> QuickMotor { get; init; }

    [DataValue("Long enough to pause while it goes on.")]
    public required IReadOnlyList<Buzz> LongShudder { get; init; }

    [DataValue("Several requests at once, which do not add up.")]
    public required IReadOnlyList<Buzz> SeveralAtOnce { get; init; }

    /// <summary>Gives the requests of a line, or null for a line that does something else.</summary>
    public IReadOnlyList<Buzz>? Find(ControlsAction action)
    {
        return action switch
        {
            ControlsAction.LightTap => LightTap,
            ControlsAction.SmallHit => SmallHit,
            ControlsAction.HeavyBlow => HeavyBlow,
            ControlsAction.SlowMotor => SlowMotor,
            ControlsAction.QuickMotor => QuickMotor,
            ControlsAction.LongShudder => LongShudder,
            ControlsAction.SeveralAtOnce => SeveralAtOnce,
            _ => null,
        };
    }
}

/// <summary>The texts and places of the screen on which the player tries the keys.</summary>
internal sealed record TryTexts
{
    [DataValue("The large text.")]
    public required string Heading { get; init; }

    [DataValue("Where the top of the heading is.", Minimum = 0, Maximum = 10000)]
    public required float HeadingTop { get; init; }

    [DataValue("A help line. {jump} and {pause} become the names of the keys or buttons that do this now.")]
    public required string Help { get; init; }

    [DataValue("Where the top of the help line is.", Minimum = 0, Maximum = 10000)]
    public required float HelpTop { get; init; }

    [DataValue("Where the top of the first action is.", Minimum = 0, Maximum = 10000)]
    public required float ListTop { get; init; }

    [DataValue("Where the names of the actions begin.", Minimum = 0, Maximum = 10000)]
    public required float NameLeft { get; init; }

    [DataValue("Where the names of the keys and buttons begin.", Minimum = 0, Maximum = 10000)]
    public required float ControlLeft { get; init; }

    [DataValue("Where the text next to a held action begins.", Minimum = 0, Maximum = 10000)]
    public required float HeldLeft { get; init; }

    [DataValue("The text next to an action while it is held.")]
    public required string Held { get; init; }

    [DataValue("The color of an action while it is held.")]
    public required Color HeldColor { get; init; }
}

/// <summary>The contents of <c>menus.json</c>: the texts, places, sizes and colors of the menus.</summary>
internal sealed record MenusFile
{
    public const string FileName = "menus.json";

    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 1, "The menus of the program.", ControlsJson.Default.MenusFile);

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue("The screen with a line for each kind of vibration.")]
    public required MenuScreen<ControlsAction> Main { get; init; }

    [DataValue("The page on which players choose their keys and buttons.")]
    public required ControlsScreen Keys { get; init; }

    [DataValue("The screen on which players try them.")]
    public required TryTexts Try { get; init; }

    [DataValue("The pause menu.")]
    public required MenuScreen<ControlsAction> Paused { get; init; }

    [DataValue("What is behind the menu.")]
    public required Color Background { get; init; }
}

/// <summary>The code that .NET generates for reading and writing these files.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(VibrationsFile))]
[JsonSerializable(typeof(MenusFile))]
internal sealed partial class ControlsJson : JsonSerializerContext;

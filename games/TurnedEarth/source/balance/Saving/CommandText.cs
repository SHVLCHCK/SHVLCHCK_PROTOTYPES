// 261227_code
// 261227_documentation
using System.Globalization;
using System.Text.RegularExpressions;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Balance.Saving;

/// <summary>Writes a command as a few words, such as <c>go 0 5,7</c>, and reads it again.</summary>
internal static partial class CommandText
{
    private const string EndTurn = "end turn";

    public static string Write(BattleCommand command)
    {
        return command.Kind switch
        {
            CommandKind.Go => $"go {command.Piece} {Write(command.Place)}",
            CommandKind.Strike => $"strike {command.Piece} {command.Target}",
            CommandKind.Dig => $"dig {command.Piece} {Write(command.Place)} {Write(command.Onto)}",
            CommandKind.Feed => $"feed {command.Piece} {command.Target}",
            CommandKind.Whistle => $"whistle {command.Piece} {command.Target}",
            CommandKind.CarryOut => $"deed {command.Piece}",
            CommandKind.AnnounceCharge => $"charge {command.Piece} {Write(command.Place)}",
            CommandKind.DigIn => $"burrow {command.Piece} {Write(command.Place)}",
            CommandKind.Finish => $"finish {command.Piece}",
            CommandKind.EndTurn => EndTurn,
            _ => throw new ArgumentOutOfRangeException(nameof(command), command.Kind, "No test player does this."),
        };
    }

    /// <summary>Reads what <see cref="Write(BattleCommand)"/> wrote.</summary>
    /// <returns>The command, or null when the text is something else.</returns>
    public static BattleCommand? Read(string text)
    {
        if (text == EndTurn)
        {
            return BattleCommand.EndTurn;
        }

        Match match = Pattern().Match(text);

        if (!match.Success)
        {
            return null;
        }

        int piece = ReadNumber(match, "piece");
        return match.Groups["word"].Value switch
        {
            "go" when HasPlaces(match, 1) => BattleCommand.Go(piece, ReadPlace(match, "first")),
            "dig" when HasPlaces(match, 2) => BattleCommand.Dig(piece, ReadPlace(match, "first"), ReadPlace(match, "second")),
            "strike" when match.Groups["target"].Success => BattleCommand.Strike(piece, ReadNumber(match, "target")),
            "feed" when match.Groups["target"].Success => BattleCommand.Feed(piece, ReadNumber(match, "target")),
            "whistle" when match.Groups["target"].Success => BattleCommand.Whistle(piece, ReadNumber(match, "target")),
            "charge" when HasPlaces(match, 1) => BattleCommand.AnnounceCharge(piece, ReadPlace(match, "first")),
            "burrow" when HasPlaces(match, 1) => BattleCommand.DigIn(piece, ReadPlace(match, "first")),
            "deed" when HasPlaces(match, 0) && !match.Groups["target"].Success => BattleCommand.CarryOut(piece),
            "finish" when HasPlaces(match, 0) && !match.Groups["target"].Success => BattleCommand.Finish(piece),
            _ => null,
        };
    }

    private static string Write(GridPlace place)
    {
        return $"{place.Column},{place.Row}";
    }

    private static bool HasPlaces(Match match, int count)
    {
        return (match.Groups["firstColumn"].Success ? 1 : 0) + (match.Groups["secondColumn"].Success ? 1 : 0) == count;
    }

    private static GridPlace ReadPlace(Match match, string name)
    {
        return new GridPlace(ReadNumber(match, $"{name}Column"), ReadNumber(match, $"{name}Row"));
    }

    private static int ReadNumber(Match match, string name)
    {
        return int.Parse(match.Groups[name].Value, CultureInfo.InvariantCulture);
    }

    [GeneratedRegex(
        @"^(?<word>[a-z]+) (?<piece>\d{1,4})(?: (?<firstColumn>\d{1,4}),(?<firstRow>\d{1,4})(?: (?<secondColumn>\d{1,4}),(?<secondRow>\d{1,4}))?| (?<target>\d{1,4}))?$",
        RegexOptions.CultureInvariant)]
    private static partial Regex Pattern();
}

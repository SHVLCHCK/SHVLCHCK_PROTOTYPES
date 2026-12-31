// 261228_code
// 261227_documentation
using System.Globalization;

namespace Shvlchck.Games.TurnedEarth.Balance;

/// <summary>What the program should do.</summary>
internal enum BalanceTask
{
    /// <summary>Plays all battles and says how fair they are.</summary>
    Report,

    /// <summary>Lists the names of the contests.</summary>
    List,

    /// <summary>Saves one battle.</summary>
    Save,

    /// <summary>Shows one battle in a window.</summary>
    Watch,

    /// <summary>Saves a picture after every turn of one battle.</summary>
    Pictures,
}

/// <summary>What somebody wrote after the name of the program.</summary>
internal sealed record BalanceArguments(BalanceTask Task)
{
    public const string Help = """
        How fair are the battles of Turned Earth?

          (nothing)                     play all battles and write the report
          list                          list the contests
          watch <contest> <number>      show one battle in a window
          watch <file>                  show a battle that was saved
          save <contest> <number>       save one battle, to watch it after the numbers of the computer have changed
          pictures <contest> <number>   save a picture after every turn

        Options:
          --battles <number>            how many battles of each contest to play, instead of the number in fairness.json
          --only <names>                play only some contests, such as orchard-careful,orchard-run or everything of mirror
          --cores <number>              how many battles to play at the same time
          --data <folder>               use another folder instead of games/prototypes/TurnedEarth/src/data, such as a copy to try something
          --output <folder>             where to save, instead of artifacts/balance
        """;

    public string? Contest { get; init; }

    public int Number { get; init; }

    /// <summary>The path of a saved battle, or null.</summary>
    public string? File { get; init; }

    public int? Battles { get; init; }

    /// <summary>The contests or battles to play, or null for all.</summary>
    public IReadOnlyList<string>? Only { get; init; }

    public int? Cores { get; init; }

    public string? DataFolder { get; init; }

    public string OutputFolder { get; init; } = Path.Combine("artifacts", "balance");

    /// <summary>Reads the arguments.</summary>
    /// <returns>What to do, or null when they are wrong.</returns>
    public static BalanceArguments? Parse(IReadOnlyList<string> arguments)
    {
        List<string> words = [];
        BalanceArguments options = new(BalanceTask.Report);

        for (int index = 0; index < arguments.Count; index++)
        {
            if (!arguments[index].StartsWith("--", StringComparison.Ordinal))
            {
                words.Add(arguments[index]);
                continue;
            }

            if (index + 1 == arguments.Count || options.With(arguments[index], arguments[index + 1]) is not BalanceArguments next)
            {
                return null;
            }

            options = next;
            index++;
        }

        return options.WithWords(words);
    }

    private static int? ParseNumber(string text)
    {
        return int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int number) && number > 0 ? number : null;
    }

    private BalanceArguments? With(string option, string value)
    {
        return option switch
        {
            "--battles" when ParseNumber(value) is int battles => this with { Battles = battles },
            "--cores" when ParseNumber(value) is int cores => this with { Cores = cores },
            "--only" => this with { Only = value.Split(',') },
            "--data" => this with { DataFolder = value },
            "--output" => this with { OutputFolder = value },
            _ => null,
        };
    }

    private BalanceArguments? WithWords(IReadOnlyList<string> words)
    {
        return words switch
        {
            [] => this,
            ["list"] => this with { Task = BalanceTask.List },
            ["watch", string file] => this with { Task = BalanceTask.Watch, File = file },
            [string word, string contest, string text] when FindTaskForOne(word) is BalanceTask task && ParseNumber(text) is int number =>
                this with { Task = task, Contest = contest, Number = number },
            _ => null,
        };
    }

    private static BalanceTask? FindTaskForOne(string word)
    {
        return word switch
        {
            "watch" => BalanceTask.Watch,
            "save" => BalanceTask.Save,
            "pictures" => BalanceTask.Pictures,
            _ => null,
        };
    }
}

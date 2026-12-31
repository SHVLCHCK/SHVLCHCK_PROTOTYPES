// 261227_code
// 261227_documentation
using System.Globalization;
using System.Numerics;
using Shvlchck.Voices;

namespace Shvlchck.Games.Voices;

/// <summary>Puts the buttons for the files and the speaker into three columns.</summary>
internal sealed class DeskLayout
{
    private readonly ProgramFiles files;
    private readonly ListeningDesk desk;
    private readonly List<DeskButton> buttons = [];
    private readonly List<DeskHeading> headings = [];

    /// <param name="files">The files of the program.</param>
    /// <param name="desk">What the buttons change.</param>
    /// <param name="switchMusic">Turns the music on or off.</param>
    /// <param name="isMusicOn">Says whether the music plays.</param>
    public DeskLayout(ProgramFiles files, ListeningDesk desk, Action switchMusic, Func<bool> isMusicOn)
    {
        this.files = files;
        this.desk = desk;
        AddSpeakers();
        AddLines();
        AddChoices(switchMusic, isMusicOn);
    }

    public IReadOnlyList<DeskButton> Buttons => buttons;

    public IReadOnlyList<DeskHeading> Headings => headings;

    private ScreenTexts Texts => files.Look.Texts;

    private void AddSpeakers()
    {
        Rows rows = new(files.Look.Speakers);
        AddHeading(rows, () => Texts.Speakers);

        foreach (Speaker speaker in files.Cast.Speakers)
        {
            AddRow(rows, new Choice(speaker.Name, () => desk.Choose(speaker), () => desk.Speaker == speaker));
        }
    }

    private void AddLines()
    {
        Rows rows = new(files.Look.Lines);
        AddHeading(rows, () => Texts.Lines);

        for (int number = 0; number < desk.Speaker.Lines.Count; number++)
        {
            int line = number;
            AddRow(rows, new Choice(desk.Speaker.Lines[line], () => desk.Say(line), () => desk.Line == line));
        }

        AddRow(rows, new Choice(Texts.AllLines, desk.SayAll));
    }

    private void AddChoices(Action switchMusic, Func<bool> isMusicOn)
    {
        Rows rows = new(files.Look.Choices);
        AddHeading(rows, () => Texts.Feelings);
        AddPairs(rows, [CreateFeeling(Texts.NoFeeling, null), .. files.Feelings.Feelings.Keys.Select(name => CreateFeeling(name, name))]);

        AddHeading(rows, () => Describe(Texts.Pitch, desk.Pitch));
        AddRow(rows, new Choice(Texts.Less, () => desk.ChangePitch(-1)), new Choice(Texts.More, () => desk.ChangePitch(1)));
        AddHeading(rows, () => Describe(Texts.Speed, desk.Speed));
        AddRow(rows, new Choice(Texts.Less, () => desk.ChangeSpeed(-1)), new Choice(Texts.More, () => desk.ChangeSpeed(1)));

        AddHeading(rows, () => Texts.Echo);
        AddPairs(
            rows,
            [.. files.Listening.Echoes.Select(echo => new Choice(echo.Name, () => desk.ChooseEcho(echo.Name), () => desk.Echo == echo.Name))]);

        AddHeading(rows, () => Texts.Modes);
        AddPairs(
            rows,
            [
                CreateMode(Texts.WordsAndMurmurs, VoiceMode.WordsAndMurmurs),
                CreateMode(Texts.OnlyMurmurs, VoiceMode.OnlyMurmurs),
                CreateMode(Texts.Silent, VoiceMode.Silent),
                new Choice(Texts.Music, switchMusic, isMusicOn),
            ]);
    }

    private Choice CreateFeeling(string text, string? name)
    {
        return new Choice(text, () => desk.ChooseFeeling(name), () => desk.FeelingName == name);
    }

    private Choice CreateMode(string text, VoiceMode mode)
    {
        return new Choice(text, () => desk.ChooseMode(mode), () => desk.Speech.Mode == mode);
    }

    private void AddPairs(Rows rows, IReadOnlyList<Choice> choices)
    {
        foreach (Choice[] pair in choices.Chunk(2))
        {
            Vector2 half = rows.HalfSize;
            float middle = rows.TakeRow();

            for (int side = 0; side < pair.Length; side++)
            {
                AddButton(pair[side], new Vector2(rows.GetHalfCenter(side), middle), half);
            }
        }
    }

    /// <summary>Puts one button into the whole row, or two beside each other.</summary>
    private void AddRow(Rows rows, params ReadOnlySpan<Choice> choices)
    {
        if (choices.Length == 1)
        {
            AddButton(choices[0], new Vector2(rows.Center, rows.TakeRow()), rows.Size);
        }
        else
        {
            AddPairs(rows, choices.ToArray());
        }
    }

    private void AddButton(Choice choice, Vector2 center, Vector2 size)
    {
        buttons.Add(new DeskButton
        {
            Text = choice.Text,
            Center = center,
            Size = size,
            Press = choice.Press,
            IsOn = choice.IsOn ?? (() => false),
        });
    }

    private void AddHeading(Rows rows, Func<string> text)
    {
        headings.Add(new DeskHeading(text, rows.Left, rows.TakeHeading(files.Look.Buttons.TextHeight)));
    }

    private static string Describe(string text, float factor)
    {
        return text.Replace("{percent}", MathF.Round(factor * 100f).ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }

    private sealed record Choice(string Text, Action Press, Func<bool>? IsOn = null);

    /// <summary>Goes down a column, row by row.</summary>
    private sealed class Rows(ColumnLook look)
    {
        private float top = look.Top;

        public float Left => look.Left;

        public float Center => look.Left + (look.Width / 2f);

        public Vector2 Size => new(look.Width, look.RowHeight);

        public Vector2 HalfSize => new((look.Width - look.Gap) / 2f, look.RowHeight);

        /// <summary>Gives the middle of one half, from the left to the right.</summary>
        /// <param name="side">0 for the left one and 1 for the right one.</param>
        public float GetHalfCenter(int side)
        {
            return look.Left + (HalfSize.X / 2f) + (side * (HalfSize.X + look.Gap));
        }

        /// <summary>Gives the middle of the next row, from the bottom to the top.</summary>
        public float TakeRow()
        {
            return Take(look.RowHeight);
        }

        public float TakeHeading(float height)
        {
            return Take(height);
        }

        private float Take(float height)
        {
            float middle = top - (height / 2f);
            top -= height + look.Gap;
            return middle;
        }
    }
}

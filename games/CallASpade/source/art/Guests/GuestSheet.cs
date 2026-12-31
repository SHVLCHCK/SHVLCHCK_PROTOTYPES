// 261227_code
// 261227_documentation
namespace Shvlchck.Games.CallASpade.Art.Guests;

/// <summary>
/// Collects all pictures of one guest. A mood such as "pleased" has the movements "pleased-in", "pleased" and "pleased-out". The way out is
/// the way in backward, so the game can turn around at any frame.
/// </summary>
internal sealed class GuestSheet
{
    private const int InFrames = 5;
    private const int InFramesPerSecond = 20;

    private readonly GuestFigure guest;
    private readonly SheetWriter sheet;
    private readonly Dictionary<Expression, int> cells = [];

    private GuestSheet(GuestFigure guest)
    {
        this.guest = guest;
        sheet = new SheetWriter(guest.Name, GuestFigure.Width, GuestFigure.Height, GuestFigure.OriginX, GuestFigure.OriginY);
    }

    public static SheetWriter Create(GuestFigure guest)
    {
        GuestSheet collected = new(guest);
        collected.AddLoop(Mood.Waiting);

        foreach (Mood mood in Enum.GetValues<Mood>().Where(mood => mood != Mood.Waiting))
        {
            collected.AddMood(mood);
        }

        collected.sheet.AddAnimation("hands", [collected.sheet.Add(guest.DrawHands())], MoodLoops.FramesPerSecond);
        return collected.sheet;
    }

    private static string GetName(Mood mood)
    {
        return mood.ToString().ToLowerInvariant();
    }

    private static float Soften(float share)
    {
        return share * share * (3f - (2f * share));
    }

    private void AddMood(Mood mood)
    {
        Expression waiting = guest.GetExpression(Mood.Waiting);
        Expression face = guest.GetExpression(mood);
        int[] wayIn = [.. Enumerable.Range(1, InFrames).Select(frame => FindCell(Expression.Blend(waiting, face, Soften((float)frame / InFrames))))];
        string name = GetName(mood);
        sheet.AddAnimation($"{name}-in", wayIn, InFramesPerSecond, next: name);
        AddLoop(mood);
        sheet.AddAnimation($"{name}-out", [.. wayIn.Reverse()], InFramesPerSecond, next: GetName(Mood.Waiting));
    }

    private void AddLoop(Mood mood)
    {
        Expression face = guest.GetExpression(mood);
        sheet.AddAnimation(
            GetName(mood),
            [.. Enumerable.Range(0, MoodLoops.CountFrames(mood)).Select(frame => FindCell(MoodLoops.Move(mood, face, frame)))],
            MoodLoops.FramesPerSecond);
    }

    /// <summary>Finds the picture of a face, or draws it when there is none yet.</summary>
    private int FindCell(in Expression expression)
    {
        if (!cells.TryGetValue(expression, out int cell))
        {
            cell = sheet.Add(guest.Draw(expression));
            cells.Add(expression, cell);
        }

        return cell;
    }
}

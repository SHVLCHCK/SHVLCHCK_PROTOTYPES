// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Draws the hearts, what a blow would take, what is wrong with somebody, and who comes out of a hole next. Nothing covers them.</summary>
internal sealed class SignPainter(ThingPainter things, FigurePainter figures, FigureLook look)
{
    private const string Heart = "heart";

    /// <summary>How far the lower edge of the hearts is above that of the tile, in tiles. It is below it, so that the ring shows.</summary>
    private const float HeartsHeight = -0.1f;

    /// <summary>Finds the sign that stands over somebody, or null. When there are several, it is the worst one.</summary>
    public static string? FindState(PieceState state)
    {
        return state.IsDazed ? "state-dazed"
            : state.IsHeld ? "state-held"
            : state.IsStuck ? "state-stuck"
            : state.CameUnseen ? "state-came-unseen"
            : state.StepsTaken > 0 ? "state-slowed"
            : null;
    }

    /// <summary>Draws the hearts of somebody, and the sign of their state above them.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="piece">Who it is.</param>
    /// <param name="hearts">How many hearts they have in the picture.</param>
    /// <param name="corner">The lower left corner of the tiles that they cover in the picture.</param>
    /// <param name="threatened">How many hearts the blow would take that the player is about to choose.</param>
    /// <param name="showsState">False while a movement goes on. A badger that still runs is not stuck in the picture yet.</param>
    public void Draw(Frame frame, SeenPiece piece, int hearts, Vector2 corner, int threatened, bool showsState)
    {
        DrawHearts(frame, corner, piece.Kind, hearts, threatened);

        if (showsState && FindState(piece.State) is string sign)
        {
            things.DrawSign(frame, sign, corner + new Vector2(piece.Kind.Size / 2f, piece.Kind.Size - 1f + look.SignHeight));
        }
    }

    /// <summary>Shows over a hole whoever comes out of it next.</summary>
    public void DrawArrival(Frame frame, SeenArrival arrival)
    {
        Vector2 corner = new(arrival.Hole.Column, arrival.Hole.Row);
        Vector2 size = things.GetSize("arrival");
        Vector2 middle = corner + new Vector2(0.5f, 0.6f + (size.Y / 2f));
        things.DrawSign(frame, "arrival", middle);
        figures.DrawArrival(frame, arrival.Kind, middle - new Vector2(0f, 0.15f));
    }

    private void DrawHearts(Frame frame, Vector2 corner, PieceKind kind, int left, int threatened)
    {
        float heartWidth = things.GetSize(Heart).X;

        // Many hearts move together, so that they never stand on the next tile.
        float distance = MathF.Min(heartWidth, (kind.Size - heartWidth) / Math.Max(1, kind.Hearts - 1));
        float firstX = corner.X + (kind.Size / 2f) - (distance * (kind.Hearts - 1) / 2f);

        for (int heart = 0; heart < kind.Hearts; heart++)
        {
            string picture = heart >= left ? "heart-lost" : heart >= left - threatened ? "heart-threatened" : Heart;
            things.DrawSign(frame, picture, new Vector2(firstX + (heart * distance), corner.Y + HeartsHeight + (heartWidth / 2f)));
        }
    }
}

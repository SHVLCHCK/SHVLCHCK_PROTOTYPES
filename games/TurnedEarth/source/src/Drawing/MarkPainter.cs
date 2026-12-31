// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Graphics;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>
/// Marks tiles: where somebody can go and whom they can strike, the arrow of the way, the danger and what the badger does next. Every mark
/// has a shape of its own, so nobody has to tell them apart by their color. All of them stay as bright at night as by day.
/// </summary>
internal sealed class MarkPainter(ThingPainter things)
{
    private const string Large = "-large";

    /// <summary>Marks what the player needs to choose. All of it lies on the ground.</summary>
    public void Draw(Frame frame, Commander commander, TileMarks marks, GridPlace? pointed)
    {
        DrawTiles(frame, commander, marks);

        if (commander.IsUsingSpecial)
        {
            DrawTilesOfSpecial(frame, commander);
        }
        else if (commander.View.FindPiece(commander.Chosen) is not null)
        {
            foreach (int target in commander.Targets)
            {
                DrawArea(frame, "mark-target", commander.View.FindPiece(target)!.Value.Area);
            }
        }

        if (commander.Offer is { Kind: OfferKind.Strike, Blow.PushedTo: GridPlace pushedTo, Target: int pushed })
        {
            DrawArea(frame, "mark-push", new GridArea(pushedTo, commander.View.FindPiece(pushed)!.Value.Kind.Size));
        }

        DrawWay(frame, commander);
        DrawFrames(frame, commander, pointed);
    }

    /// <summary>Marks what the badger does next. It also shows where nobody has ever been, because everybody hears it.</summary>
    public void DrawAnnounced(Frame frame, SideView view)
    {
        for (int index = 0; index < view.Announced.TileCount; index++)
        {
            GridPlace tile = view.Announced.GetTile(index);

            if (view.Contains(tile))
            {
                bool isKnown = view.GetTile(tile).Sight == TileSight.Seen;
                things.Draw(frame, "mark-announced", new Vector2(tile.Column, tile.Row), isKnown ? DrawLayer.Marks : DrawLayer.MarksOfUnseen, glow: LightPainter.Marks);
            }
        }
    }

    private void DrawTiles(Frame frame, Commander commander, TileMarks marks)
    {
        SideView view = commander.View;

        for (int row = 0; row < view.Rows; row++)
        {
            for (int column = 0; column < view.Columns; column++)
            {
                GridPlace tile = new(column, row);

                if (marks.IsInReach(column, row))
                {
                    things.Draw(frame, "mark-reach", new Vector2(column, row), DrawLayer.Marks, glow: LightPainter.Marks);
                }

                if (commander.IsInDanger(tile) && view.GetTile(tile).Sight != TileSight.Hidden)
                {
                    things.Draw(frame, "mark-danger", new Vector2(column, row), DrawLayer.Marks, glow: LightPainter.Marks);
                }
            }
        }
    }

    private void DrawTilesOfSpecial(Frame frame, Commander commander)
    {
        foreach (GridPlace tile in commander.SpecialTiles)
        {
            DrawArea(frame, "mark-special", commander.View.FindPieceAt(tile)?.Area ?? new GridArea(tile, 1));
        }

        if (commander.TileToDigUp is GridPlace dug)
        {
            DrawArea(frame, "mark-dig", new GridArea(dug, 1));
        }
    }

    private void DrawWay(Frame frame, Commander commander)
    {
        if (commander.View.FindPiece(commander.Offer.Piece) is not SeenPiece piece)
        {
            return;
        }

        IReadOnlyList<GridPlace> way = commander.Way;

        for (int index = 0; index < way.Count; index++)
        {
            DrawArrow(frame, piece, index > 0 ? way[index - 1] : null, way[index], index < way.Count - 1 ? way[index + 1] : null);
        }

        if (commander.Offer.Blow.StrikerGoesTo is GridPlace end)
        {
            DrawCharge(frame, piece, commander.Offer.Place, end);
        }
    }

    /// <summary>Marks each place that a charge runs through.</summary>
    private void DrawCharge(Frame frame, SeenPiece piece, GridPlace from, GridPlace to)
    {
        GridPlace step = new(Math.Sign(to.Column - from.Column), Math.Sign(to.Row - from.Row));
        int steps = from.GetStepsTo(to);

        for (int index = 0; index <= steps; index++)
        {
            GridPlace place = GetPlace(index);
            DrawArrow(frame, piece, index > 0 ? GetPlace(index - 1) : null, place, index < steps ? GetPlace(index + 1) : null);
        }

        GridPlace GetPlace(int index)
        {
            return new GridPlace(from.Column + (step.Column * index), from.Row + (step.Row * index));
        }
    }

    private void DrawArrow(Frame frame, SeenPiece piece, GridPlace? before, GridPlace place, GridPlace? after)
    {
        if (WayPictures.Find(before, place, after) is string picture)
        {
            things.Draw(frame, picture, new Vector2(place.Column, place.Row) + new Vector2((piece.Kind.Size - 1) / 2f), DrawLayer.Marks, glow: LightPainter.Marks);
        }
    }

    private void DrawFrames(Frame frame, Commander commander, GridPlace? pointed)
    {
        SideView view = commander.View;

        if (view.FindPiece(commander.Chosen) is SeenPiece chosen)
        {
            DrawArea(frame, "frame-chosen", chosen.Area);
        }

        Offer offer = commander.Offer;

        if (offer.Kind == OfferKind.Go)
        {
            DrawArea(frame, "frame-pointer", new GridArea(offer.Place, view.FindPiece(offer.Piece)!.Value.Kind.Size), DrawLayer.MarksOfUnseen);
        }
        else if (view.FindPiece(offer.Target) is SeenPiece target)
        {
            DrawArea(frame, "frame-pointer", target.Area, DrawLayer.MarksOfUnseen);
        }
        else if (pointed is GridPlace tile)
        {
            DrawArea(frame, "frame-pointer", view.FindPieceAt(tile)?.Area ?? new GridArea(tile, 1), DrawLayer.MarksOfUnseen);
        }
    }

    private void DrawArea(Frame frame, string picture, GridArea area, int layer = DrawLayer.Marks)
    {
        // There is a picture for one tile and one for four.
        string name = area.Size == 1 ? picture : GetLargeName(picture);
        things.Draw(frame, name, new Vector2(area.Place.Column, area.Place.Row), layer, glow: LightPainter.Marks);
    }

    private static string GetLargeName(string picture)
    {
        return picture switch
        {
            "mark-target" => "mark-target" + Large,
            "mark-push" => "mark-push" + Large,
            "mark-special" => "mark-special" + Large,
            "frame-chosen" => "frame-chosen" + Large,
            "frame-pointer" => "frame-pointer" + Large,
            _ => throw new ArgumentOutOfRangeException(nameof(picture), picture, "There is no such mark for four tiles."),
        };
    }
}

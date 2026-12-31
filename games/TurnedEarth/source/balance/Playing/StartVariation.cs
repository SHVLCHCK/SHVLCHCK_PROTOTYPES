// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Opponent;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Balance.Playing;

/// <summary>Moves everybody a little before a battle begins. Without it, all battles between two careful players would be nearly the same.</summary>
internal static class StartVariation
{
    /// <summary>Lets everybody begin a few steps away from their tile. Whoever comes out of a hole still does.</summary>
    /// <param name="battle">The battle.</param>
    /// <param name="mostSteps">How many steps away they can begin.</param>
    /// <param name="random">Chooses the tiles.</param>
    public static BattleSetup Vary(MeasuredBattle battle, int mostSteps, RandomNumbers random)
    {
        BattleSetup setup = battle.Setup;
        BattlePiece[] pieces = [.. setup.Pieces];
        Battle ground = new(setup);
        GridWays ways = new(setup.Map.Columns, setup.Map.Rows);

        for (int index = 0; index < pieces.Length; index++)
        {
            BattlePiece piece = pieces[index];

            if (piece.ComesLater || (battle.IsMirrored && piece.Side == Side.Raiders))
            {
                continue;
            }

            int reflection = battle.IsMirrored ? FindReflection(setup, index) : index;
            ways.Find(new EmptyGround(ground), new GridArea(piece.Start, piece.Kind.Size), mostSteps);
            GridPlace[] places = [.. ways.Reached.ToArray().Where(place => IsFree(setup, pieces, index, reflection, place))];

            if (places.Length == 0)
            {
                continue;
            }

            pieces[index] = piece with { Start = random.Pick(places) };

            if (battle.IsMirrored)
            {
                pieces[reflection] = pieces[reflection] with { Start = Reflect(setup.Map, pieces[index].Start, piece.Kind.Size) };
            }
        }

        return setup with { Pieces = pieces };
    }

    /// <summary>Lists what is not the same on both sides of a mirrored battle, in words for whoever wrote its file.</summary>
    public static IEnumerable<string> FindMistakesInMirror(BattleSetup setup)
    {
        BattleMap map = setup.Map;

        if (setup.HasHiddenAreas)
        {
            yield return "A mirrored battle needs \"hidesAreas\": false, because one rule about hidden people helps only the villagers.";
        }

        if (setup.Holes.Count > 0)
        {
            yield return "A mirrored battle cannot have holes, because the raiders have their turn at the end of the round.";
        }

        for (int index = 0; index < map.Columns * map.Rows; index++)
        {
            GridPlace tile = new(index % map.Columns, index / map.Columns);

            if (map.GetGround(tile) != map.GetGround(Reflect(map, tile, size: 1)))
            {
                yield return $"The ground of line {map.Rows - tile.Row}, character {tile.Column + 1} is another one after half a turn of the map.";
            }
        }

        for (int index = 0; index < setup.Pieces.Count; index++)
        {
            if (FindReflection(setup, index) == Battle.Nobody)
            {
                yield return $"{setup.Pieces[index].Name} has nobody of the same kind in the same place on the other side.";
            }
        }
    }

    private static GridPlace Reflect(BattleMap map, GridPlace place, int size)
    {
        return new GridPlace(map.Columns - size - place.Column, map.Rows - size - place.Row);
    }

    private static int FindReflection(BattleSetup setup, int index)
    {
        BattlePiece piece = setup.Pieces[index];
        GridPlace place = Reflect(setup.Map, piece.Start, piece.Kind.Size);

        // Comparing the keys is enough, because a test can change what the people of one side can do.
        return Enumerable.Range(0, setup.Pieces.Count).FirstOrDefault(
            other => setup.Pieces[other].Side != piece.Side && setup.Pieces[other].Kind.Key == piece.Kind.Key && setup.Pieces[other].Start == place,
            Battle.Nobody);
    }

    private static bool IsFree(BattleSetup setup, BattlePiece[] pieces, int index, int reflection, GridPlace place)
    {
        GridArea area = new(place, pieces[index].Kind.Size);
        GridArea reflected = new(Reflect(setup.Map, place, area.Size), area.Size);

        if (Enumerable.Range(0, area.TileCount).Any(tile => setup.Holes.Contains(area.GetTile(tile))) || (reflection != index && Shares(area, reflected)))
        {
            return false;
        }

        return !pieces.Index().Any(other => other.Index != index
            && other.Index != reflection
            && !other.Item.ComesLater
            && (Shares(area, other.Item.StartArea) || (reflection != index && Shares(reflected, other.Item.StartArea))));
    }

    private static bool Shares(GridArea first, GridArea second)
    {
        return Enumerable.Range(0, first.TileCount).Any(tile => second.Contains(first.GetTile(tile)));
    }
}

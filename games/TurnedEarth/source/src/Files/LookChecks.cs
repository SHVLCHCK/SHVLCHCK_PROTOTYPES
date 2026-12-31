// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Rules;

namespace Shvlchck.Games.TurnedEarth.Files;

/// <summary>Finds names in <c>look.json</c> that do not fit the other files, which no schema can find.</summary>
/// <param name="look">The file.</param>
/// <param name="pictures">The pictures of the places.</param>
/// <param name="things">The pictures of the things.</param>
internal sealed class LookChecks(LookFile look, GroundPicturesFile pictures, ThingPicturesFile things)
{
    /// <summary>Lists what is wrong with the places, whatever battle is played.</summary>
    /// <param name="grounds">The kinds of ground.</param>
    public IEnumerable<string> FindMistakes(GroundFile grounds)
    {
        foreach (string ground in grounds.Grounds.Keys.Except(look.Grounds.Keys))
        {
            yield return $"'grounds' has no picture for '{ground}' of {GroundFile.FileName}.";
        }

        if (!look.Places.ContainsKey(look.UsualPlace))
        {
            yield return DataMistake.DescribeUnknown("place", look.UsualPlace, look.Places.Keys);
        }

        foreach (PlaceLook place in look.Places.Values)
        {
            foreach (string mistake in FindMistakes(place))
            {
                yield return mistake;
            }
        }

        foreach (BattleLook battle in look.Battles.Values)
        {
            if (!look.Places.ContainsKey(battle.Place))
            {
                yield return DataMistake.DescribeUnknown("place", battle.Place, look.Places.Keys);
            }

            foreach (string thing in battle.Decorations.SelectMany(ListThings).Where(thing => !things.Things.ContainsKey(thing)))
            {
                yield return DataMistake.DescribeUnknown("thing", thing, things.Things.Keys);
            }
        }
    }

    /// <summary>Lists what is wrong with the look of one battle.</summary>
    /// <param name="battleName">The file of the battle.</param>
    /// <param name="map">Its map.</param>
    public IEnumerable<string> FindMistakes(string battleName, BattleMap map)
    {
        return look.GetDecorations(battleName)
            .Where(decoration => decoration.Line > map.Rows || decoration.Character > map.Columns)
            .Select(decoration => $"'{decoration.Thing}' in line {decoration.Line}, character {decoration.Character} is outside of the map of {battleName}.");
    }

    private static IEnumerable<string> ListThings(DecorationLook decoration)
    {
        return decoration.Light is string light ? [decoration.Thing, light] : [decoration.Thing];
    }

    private IEnumerable<string> FindMistakes(PlaceLook place)
    {
        if (!look.Grounds.ContainsKey(place.UsualGround))
        {
            yield return DataMistake.DescribeUnknown("ground", place.UsualGround, look.Grounds.Keys);
        }

        foreach (string thing in place.Stands.Values.Where(thing => !things.Things.ContainsKey(thing)))
        {
            yield return DataMistake.DescribeUnknown("thing", thing, things.Things.Keys);
        }

        if (!pictures.Places.TryGetValue(place.Pictures, out PlacePictures? found))
        {
            yield return DataMistake.DescribeUnknown("place", place.Pictures, pictures.Places.Keys);
            yield break;
        }

        foreach (string laid in look.Grounds.Values.Select(ground => ground.Laid).OfType<string>().Distinct())
        {
            if (!found.Marks.ContainsKey(laid))
            {
                yield return DataMistake.DescribeUnknown("ground", laid, found.Marks.Keys);
            }
        }
    }
}

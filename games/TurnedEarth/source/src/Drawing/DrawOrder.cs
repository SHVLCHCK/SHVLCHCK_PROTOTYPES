// 261227_code
// 261227_documentation
namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>
/// Sorts everything that stands on the ground from the back to the front. The view is slanted, so what is lower in the picture is nearer
/// and covers what is behind it.
/// </summary>
/// <remarks>It uses its lists again for each picture, so it makes no garbage once they are long enough.</remarks>
/// <typeparam name="T">What is drawn.</typeparam>
internal sealed class DrawOrder<T>
{
    private readonly List<(T Item, float FrontEdge, int Number)> entries = [];

    /// <summary>How many there are.</summary>
    public int Count => entries.Count;

    /// <summary>Gives one of them. After <see cref="Sort"/>, 0 is the farthest.</summary>
    public T this[int index] => entries[index].Item;

    public void Clear()
    {
        entries.Clear();
    }

    /// <param name="item">What is drawn.</param>
    /// <param name="frontEdge">Where it touches the ground nearest to the viewer, in tiles from the lower edge of the map.</param>
    public void Add(T item, float frontEdge)
    {
        entries.Add((item, frontEdge, entries.Count));
    }

    /// <summary>Puts the farthest first. Of two at the same distance, the one that was added first stays first, so nothing flickers.</summary>
    public void Sort()
    {
        entries.Sort(static (one, other) =>
        {
            int byDistance = other.FrontEdge.CompareTo(one.FrontEdge);
            return byDistance != 0 ? byDistance : one.Number.CompareTo(other.Number);
        });
    }
}

// 261228_code
// 261228_documentation
using Shvlchck.Games.WellSpoken.Art.People;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>Everything that this program draws.</summary>
internal static class AllArt
{
    public static IReadOnlyList<Person> People { get; } =
        [new Heroine(), new Grandmother(), new Smith(), new Beekeeper(), new Baker(), new Child(), new Badger()];
}

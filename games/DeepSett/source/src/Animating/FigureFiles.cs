// 261226_code
// 261226_documentation
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>
/// The animations of everybody in an area but the hero. The pictures are large, so whoever is not there is not read.
/// </summary>
/// <param name="Enemies">The enemies, by their kind.</param>
/// <param name="Villagers">The villagers, by the mark of their tile.</param>
/// <param name="Honeyguide">The bird, or null when it is not there.</param>
/// <param name="Badger">The giant honey badger with everything that belongs to it, or null when it is not there.</param>
internal sealed record FigureFiles(
    IReadOnlyDictionary<EnemyKind, FigureAnimations> Enemies,
    IReadOnlyDictionary<string, FigureAnimations> Villagers,
    FigureAnimations? Honeyguide,
    BadgerFigures? Badger)
{
    /// <param name="data">The game's data.</param>
    /// <param name="look">Which files to read.</param>
    /// <param name="marks">The marks in the area, which say who is there.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static FigureFiles Load(GameData data, LookFile look, IReadOnlySet<string> marks)
    {
        return new FigureFiles(
            AreaMark.Enemies.Where(enemy => marks.Contains(enemy.Key)).ToDictionary(
                enemy => enemy.Value,
                enemy => FigureAnimations.Load(data, look.Enemies.Get(enemy.Value).Animations, FigureMotion.OfEnemies, SeenSide.All)),
            look.Villagers.Animations.Where(villager => marks.Contains(villager.Key)).ToDictionary(
                villager => villager.Key,
                villager => FigureAnimations.Load(data, villager.Value, FigureMotion.OfVillagers, SeenSide.Main)),
            marks.Contains(AreaMark.Honeyguide)
                ? FigureAnimations.Load(data, look.Honeyguide.Animations, FigureMotion.OfHoneyguide, SeenSide.All)
                : null,
            marks.Contains(AreaMark.Badger) ? BadgerFigures.Load(data, look.Badger) : null);
    }
}

/// <summary>The animations of the giant honey badger.</summary>
/// <param name="Body">The badger itself.</param>
/// <param name="Mound">The mound that shows while it is below the ground. It looks the same from every side.</param>
/// <param name="Cloud">A stink cloud. It looks the same from every side too.</param>
internal sealed record BadgerFigures(FigureAnimations Body, FigureAnimations Mound, FigureAnimations Cloud)
{
    /// <summary>The side from which the mound and the clouds show.</summary>
    public static readonly SeenSide OnlySide = new(0);

    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static BadgerFigures Load(GameData data, BadgerLook look)
    {
        return new BadgerFigures(
            FigureAnimations.Load(data, look.Animations, FigureMotion.OfBadger, SeenSide.All),
            FigureAnimations.Load(data, look.MoundAnimations, FigureMotion.OfMound, [OnlySide]),
            FigureAnimations.Load(data, look.CloudAnimations, FigureMotion.OfCloud, [OnlySide]));
    }
}

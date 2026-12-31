// 261226_code
// 261226_documentation
namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>The movements of the enemies, the villagers and the honeyguide. Each animation is named after one of them and a side.</summary>
internal static class FigureMotion
{
    public const string Stand = "stand";
    public const string Walk = "walk";

    /// <summary>Getting ready for an attack.</summary>
    public const string Warn = "warn";
    public const string Attack = "attack";

    /// <summary>Coming to rest after an attack.</summary>
    public const string Rest = "rest";
    public const string Dazed = "dazed";

    /// <summary>Falling over, and going away.</summary>
    public const string Beaten = "beaten";

    public const string Talk = "talk";

    /// <summary>Sitting on the ground.</summary>
    public const string Perch = "perch";
    public const string Fly = "fly";

    // These belong to the giant honey badger. It also stands, walks, warns, attacks and rests.
    public const string Roar = "roar";
    public const string DigIn = "dig-in";
    public const string BurstUp = "burst-up";
    public const string Stuck = "stuck";

    /// <summary>Heaving in a hole, right before it bursts out.</summary>
    public const string Heave = "heave";

    // These belong to its mound and its stink clouds.
    public const string Move = "move";
    public const string Shake = "shake";
    public const string Drift = "drift";

    /// <summary>Gets the movements that every enemy has.</summary>
    public static IReadOnlyList<string> OfEnemies { get; } = [Stand, Walk, Warn, Attack, Rest, Dazed, Beaten];

    /// <summary>Gets the movements of the giant honey badger.</summary>
    public static IReadOnlyList<string> OfBadger { get; } = [Stand, Walk, Warn, Attack, Rest, Roar, DigIn, BurstUp, Stuck, Heave, Beaten];

    /// <summary>Gets the movements of the mound that shows while the badger is below the ground.</summary>
    public static IReadOnlyList<string> OfMound { get; } = [Move, Shake];

    /// <summary>Gets the movements of a stink cloud.</summary>
    public static IReadOnlyList<string> OfCloud { get; } = [Drift];

    /// <summary>Gets the movements that every villager has.</summary>
    public static IReadOnlyList<string> OfVillagers { get; } = [Stand, Talk];

    /// <summary>Gets the movements of the honeyguide.</summary>
    public static IReadOnlyList<string> OfHoneyguide { get; } = [Perch, Fly];
}

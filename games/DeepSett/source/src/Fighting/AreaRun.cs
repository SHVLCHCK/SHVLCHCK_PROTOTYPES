// 261226_code
// 261226_documentation
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.TopDown;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>The numbers that decide how a fight goes.</summary>
/// <param name="Walk">How the hero walks.</param>
/// <param name="Fight">How she fights.</param>
/// <param name="Enemies">How the enemies behave.</param>
/// <param name="Finding">How she digs and opens things.</param>
internal sealed record RunRules(WalkSettings Walk, FightRules Fight, EnemyRules Enemies, FindingRules Finding)
{
    /// <summary>Gets how the giant honey badger fights.</summary>
    public required BadgerRules Badger { get; init; }

    /// <summary>Gets how far from a campfire she can rest, in tiles.</summary>
    public float RestsWithinTiles { get; init; }

    /// <summary>Gets how far from a villager she can talk, in tiles.</summary>
    public float TalksWithinTiles { get; init; }
}

/// <summary>
/// The hero and the enemies in an area, from the moment when she comes there until she is beaten, and then again. It knows nothing about keys
/// and pictures, and the same random numbers and inputs always give the same run.
/// </summary>
internal sealed class AreaRun
{
    private readonly RunRules rules;
    private readonly RandomNumbers random;
    private readonly StepTimes times;
    private int stepsOfImpactLeft;
    private bool hadEnemies;

    /// <summary>The tile in which she digs, until the hole is there or something stops her.</summary>
    private (int Column, int Row)? diggingAt;

    /// <param name="area">The area.</param>
    /// <param name="rules">The numbers.</param>
    /// <param name="random">The random numbers of the game.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <param name="beginning">How she begins, or null for the start of the area with all hits and all enemies.</param>
    public AreaRun(Area area, RunRules rules, RandomNumbers random, int stepsPerSecond, AreaBeginning? beginning = null)
    {
        Source = area;
        this.rules = rules;
        this.random = random;
        times = new StepTimes(stepsPerSecond);
        ReturnsTo = beginning ?? AreaBeginning.AtStartOf(area);
        Begin(ReturnsTo);
    }

    /// <summary>Gets the area as it is now, with what she has dug and opened.</summary>
    public Area Area { get; private set; }

    /// <summary>Gets the area as its file has it, from which each new start is made.</summary>
    public Area Source { get; }

    /// <summary>Gets or sets what says whether she has an item, which a door can ask for. Without it she has none.</summary>
    public Func<string, bool> HasItem { get; set; } = static _ => false;

    /// <summary>Gets or sets how the area starts again after she was beaten. She then has all hits.</summary>
    public AreaBeginning ReturnsTo { get; set; }

    public Hero Hero { get; private set; }

    public EnemyGroup Enemies { get; private set; }

    public SpitGroup Spits { get; private set; }

    /// <summary>Gets the giant honey badger, or null when it does not live here or was driven off before she came.</summary>
    public Badger? Badger { get; private set; }

    /// <summary>Gets the stink clouds that the badger left.</summary>
    public StinkClouds Clouds { get; private set; }

    /// <summary>Gets what happened. It goes on when the area starts again.</summary>
    public FightEvents Events { get; } = new();

    /// <summary>Gets how many times she was beaten.</summary>
    public int BeatenCount { get; private set; }

    /// <summary>Gets whether everything stood still in the last step, because a blow had landed.</summary>
    public bool StoodStill { get; private set; }

    /// <summary>Gets whether the area started again in the last step.</summary>
    public bool HasStartedAgain { get; private set; }

    /// <summary>Gets whether she rested in the last step.</summary>
    public bool HasRested { get; private set; }

    /// <summary>Gets the villager to whom she began to talk in the last step, or null.</summary>
    public VillagerPlace? TalksTo { get; private set; }

    /// <summary>Gets whether she opened a chest or a door in the last step.</summary>
    public bool HasOpened { get; private set; }

    /// <summary>Gets the item that she found in the last step, in a chest or below the ground, or null.</summary>
    public string? Found { get; private set; }

    /// <summary>Gets whether she tried to open a door in the last step, and did not have what it needs.</summary>
    public bool FoundItLocked { get; private set; }

    /// <summary>Gets the villager to whom she can talk now, or null: she is beside one, and nobody is after her.</summary>
    public VillagerPlace? CanTalkTo => HasTime ? Area.FindVillagerNear(Hero.Box, rules.TalksWithinTiles) : null;

    // The same button does all of the following, so only one of them is possible at a time, in this order.

    /// <summary>Gets the closed chest or door that she can open now, or null.</summary>
    public (int Column, int Row)? CanOpen =>
        HasTime && CanTalkTo is null ? Area.FindClosedNear(Hero.Box, rules.Finding.OpensWithinTiles) : null;

    /// <summary>Gets whether she can rest now: she is beside a campfire, and nobody is after her.</summary>
    public bool CanRest =>
        HasTime && Area.IsCampfireNear(Hero.Box, rules.RestsWithinTiles) && CanTalkTo is null && CanOpen is null;

    /// <summary>Gets the tile in which she can dig now, or null. She can also dig while she fights the badger, because only that wins.</summary>
    public (int Column, int Row)? CanDig =>
        CanDigNow && CanTalkTo is null && CanOpen is null && !CanRest ? FindTileToDig() : null;

    private bool CanDigNow => Hero.Action == HeroAction.Walk && !Enemies.IsAnyoneAfterHero;

    private bool HasTime => CanDigNow && Badger?.IsFighting != true;

    /// <summary>Gets whether the last enemy is gone, and there was one when she came. The badger does not count.</summary>
    public bool AreAllBeaten => hadEnemies && Enemies.All.Count == 0;

    /// <summary>Plays one step.</summary>
    public void Step(in HeroInput input)
    {
        Events.BeginStep();
        HasStartedAgain = false;
        HasRested = false;
        TalksTo = null;
        Found = null;
        FoundItLocked = false;
        HasOpened = false;
        StoodStill = stepsOfImpactLeft > 0;

        if (StoodStill)
        {
            stepsOfImpactLeft--;
            Hero.Remember(input);
            return;
        }

        if (Hero.IsBeatenForGood)
        {
            StartAgain();
            return;
        }

        Hero.Step(input);
        FinishDigging();
        bool hasBlowLanded = UseBlade();
        Enemies.Step();
        Badger?.Step();
        Spits.Step();
        Clouds.Step();
        hasBlowLanded |= Enemies.TouchHero();
        hasBlowLanded |= Badger?.TouchHero() ?? false;
        hasBlowLanded |= Spits.TouchHero(Hero);
        hasBlowLanded |= Clouds.TouchHero(Hero);

        if (hasBlowLanded)
        {
            stepsOfImpactLeft = times.Count(rules.Fight.SecondsOfImpact);
        }

        if (input.IsUsePressed)
        {
            UseWhatIsNear();
        }
    }

    /// <summary>Lists the tiles where the beaten ones lived, also those who were beaten before, and the badger when it is driven off.</summary>
    public IReadOnlySet<(int Column, int Row)> ListBeatenHomes()
    {
        IReadOnlySet<(int Column, int Row)> homes = Enemies.ListBeatenHomes();
        return Area.BadgerHome is { } home && Badger is null or { HasGivenUp: true } ? homes.Append(home).ToHashSet() : homes;
    }

    private void UseWhatIsNear()
    {
        if (CanTalkTo is VillagerPlace villager)
        {
            TalksTo = villager;
            Hero.StopAndLookAt(villager.Tile.Middle);
        }
        else if (CanOpen is { } closed)
        {
            Open(closed);
        }
        else if (CanRest)
        {
            Rest();
        }
        else if (CanDig is { } soft)
        {
            diggingAt = soft;
            Hero.Dig();
        }
    }

    private void Open((int Column, int Row) tile)
    {
        Hero.StopAndLookAt(new Vector2(tile.Column + 0.5f, tile.Row + 0.5f));

        if (Area.Doors.TryGetValue(tile, out string? needed) && !HasItem(needed))
        {
            FoundItLocked = true;
            return;
        }

        // Only something closed can be opened, so it opens now.
        HasOpened = true;

        if (Area.Open(tile.Column, tile.Row))
        {
            Enemies.CountWaysAgain();
        }

        Found = Area.Chests.GetValueOrDefault(tile);
    }

    /// <summary>Gives the tile ahead of her when something can be dug there, and otherwise the one below her.</summary>
    private (int Column, int Row)? FindTileToDig()
    {
        Vector2 ahead = Hero.Box.Middle + (Hero.Walker.Facing.GetDirection() * rules.Finding.TilesAheadToDig);
        return FindDiggable(ahead) ?? FindDiggable(Hero.Box.Middle);

        (int Column, int Row)? FindDiggable(Vector2 place)
        {
            (int column, int row) = ((int)MathF.Floor(place.X), (int)MathF.Floor(place.Y));
            return Area.CanDig(column, row) ? (column, row) : null;
        }
    }

    /// <summary>Makes the hole when she has dug long enough. Whatever stopped her before also forgets the tile.</summary>
    private void FinishDigging()
    {
        if (diggingAt is not { } tile)
        {
            return;
        }

        if (Hero.HasJustDug)
        {
            diggingAt = null;

            if (Area.Dig(tile.Column, tile.Row))
            {
                Enemies.CountWaysAgain();
            }

            Found = Area.Buried.GetValueOrDefault(tile);
        }
        else if (Hero.Action != HeroAction.Dig)
        {
            diggingAt = null;
        }
    }

    /// <summary>From now on, the area starts again here, and whoever is beaten now stays beaten.</summary>
    private void Rest()
    {
        HasRested = true;
        Hero.Rest();
        KeepProgress();
    }

    /// <summary>Makes this place and moment the one to come back to, with everything that she has done so far.</summary>
    public void KeepProgress()
    {
        ReturnsTo = new AreaBeginning(Hero.Feet, Hero.Walker.Facing)
        {
            BeatenHomes = ListBeatenHomes(),
            DugTiles = Area.ListDug(),
            OpenedTiles = Area.ListOpened(),
            ExtraHits = Hero.ExtraHits,
        };
    }

    private bool UseBlade()
    {
        if (!Hero.IsBladeHitting)
        {
            return false;
        }

        Spits.SweepAway(Hero.SwingArea);
        bool hasHurtBadger = Badger?.TakeBlow(Hero) ?? false;
        return Enemies.TakeBlows(Hero) || hasHurtBadger;
    }

    private void StartAgain()
    {
        BeatenCount++;
        HasStartedAgain = true;
        Begin(ReturnsTo with { HitsLeft = null });
        Events.Add(FightEventKind.StartedAgain, Hero.Feet);
    }

    [MemberNotNull(nameof(Area), nameof(Hero), nameof(Enemies), nameof(Spits), nameof(Clouds))]
    private void Begin(AreaBeginning beginning)
    {
        stepsOfImpactLeft = 0;
        diggingAt = null;
        Area = Source.Copy(beginning.DugTiles, beginning.OpenedTiles);
        Hero = new Hero(Area.Map, rules.Walk, rules.Fight, rules.Finding, beginning, times, Events);
        Spits = new SpitGroup(rules.Enemies.Toad, Area, times, Events);
        Enemies = new EnemyGroup(rules.Enemies, new EnemySurroundings(Area, Hero, Spits, random, Events, times), beginning.BeatenHomes);
        hadEnemies = Enemies.All.Count > 0;
        Clouds = new StinkClouds(rules.Badger.Cloud, times, Events);
        Badger = Area.BadgerHome is { } home && !beginning.BeatenHomes.Contains(home)
            ? new Badger(home, rules.Badger, new BadgerSurroundings(Area, Hero, Clouds, Events, times))
            : null;
    }
}

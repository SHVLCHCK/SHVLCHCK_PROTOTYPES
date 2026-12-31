// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Animating;
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Graphics;
using Shvlchck.Grids;
using Shvlchck.Particles;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Lets earth, dust, sparks and fireflies fly, and shakes the view.</summary>
/// <remarks>
/// It follows only what the watching side sees, and <see cref="IsSeen"/> says above which tiles it may be drawn. It never changes a
/// battle or lets anybody wait. Its random numbers are its own, so a recorded battle stays the same.
/// </remarks>
internal sealed class BattleEffects
{
    private const int Seed = 1;

    /// <summary>Data files say how much drifts over so many tiles.</summary>
    private const float TilesOfAStream = 100f;

    /// <summary>How high a blow lands, in tiles.</summary>
    private const float BlowHeight = 0.5f;

    private readonly EffectsFile file;
    private readonly FigureLook figure;
    private readonly ParticleMaker maker;
    private readonly RandomNumbers random = new(Seed);
    private readonly ViewShake shake = new();
    private readonly Drift[] drifts;
    private readonly float[] tilesSinceDust;

    /// <summary>The tile to which earth is flying, and for how long it still flies.</summary>
    private GridPlace landingTile;
    private float secondsUntilLanding;

    /// <param name="files">What the game has read, with the battle that is shown.</param>
    public BattleEffects(GameFiles files)
    {
        file = files.Effects;
        figure = files.Look.Figure;
        maker = new ParticleMaker(new ParticleCloud(file.MostAtOnce, ParticleView.FromAbove), Seed);
        tilesSinceDust = new float[files.Battle.Pieces.Count];
        drifts = file.Drifts.TryGetValue(files.Look.GetPlaceName(files.BattleName), out IReadOnlyList<DriftLook>? looks)
            ? [.. looks.Select(look => new Drift(look, [.. look.Over]))]
            : [];
    }

    /// <summary>Everything that flies now.</summary>
    public ParticleCloud Cloud => maker.Cloud;

    /// <summary>True while the view shakes.</summary>
    public bool IsShaking => shake.IsShaking;

    /// <summary>Plays one step.</summary>
    /// <param name="desk">The battle after the step.</param>
    /// <param name="clock">The light. It also knows whether the player wants a calm picture.</param>
    /// <param name="isPlayed">False behind the menu after a battle. Then everything flies on, but nothing new happens.</param>
    /// <param name="seconds">The length of the step.</param>
    public void Step(BattleDesk desk, LightClock clock, bool isPlayed, float seconds)
    {
        Cloud.Step(seconds);
        shake.Step(seconds);
        LetEarthLand(desk, seconds);

        if (isPlayed)
        {
            FollowMoments(desk);
            FollowWays(desk);
        }

        AddDrifts(desk.Commander.View, clock, seconds);

        if (clock.IsCalm)
        {
            shake.Stop();
        }
    }

    /// <summary>Gives how far the view is from where it belongs, in tiles.</summary>
    /// <param name="blend">How far the drawn moment is between the last two steps.</param>
    public Vector2 GetShake(float blend)
    {
        return shake.GetOffset(blend);
    }

    /// <summary>Says whether earth is still flying to a tile. The heap is there only when it has landed.</summary>
    public bool IsEarthFlyingTo(GridPlace tile)
    {
        return secondsUntilLanding > 0f && landingTile == tile;
    }

    /// <summary>Says whether something at a place on the ground may be shown.</summary>
    public static bool IsSeen(SideView view, Vector2 ground)
    {
        GridPlace tile = FindTile(ground);
        return view.Contains(tile) && view.GetTile(tile).Sight == TileSight.Seen;
    }

    private static GridPlace FindTile(Vector2 ground)
    {
        return new GridPlace((int)MathF.Floor(ground.X), (int)MathF.Floor(ground.Y));
    }

    private void LetEarthLand(BattleDesk desk, float seconds)
    {
        if (secondsUntilLanding <= 0f)
        {
            return;
        }

        // The next command ends everything, and then the heap must be there at once.
        secondsUntilLanding = desk.Commander.Done.Count > 0 ? 0f : secondsUntilLanding - seconds;

        if (secondsUntilLanding <= 0f)
        {
            AddBurst(file.Land, new Vector2(landingTile.Column + 0.5f, landingTile.Row + 0.5f));
        }
    }

    private void FollowMoments(BattleDesk desk)
    {
        for (int index = 0; index < desk.Acts.Happened.Count; index++)
        {
            Follow(desk, desk.Acts.Happened[index]);
        }
    }

    private void Follow(BattleDesk desk, in ActMoment moment)
    {
        switch (moment.Kind)
        {
            case ActMomentKind.Struck:
                AddSparks(desk.Commander.Battle, moment);
                break;

            case ActMomentKind.EarthLoosened:
                AddBurst(file.Dig, moment.Place);
                break;

            case ActMomentKind.EarthThrown:
                landingTile = FindTile(moment.OtherPlace);
                secondsUntilLanding = file.ThrowSeconds;
                AddBurst(file.Throw, moment.Place, push: (moment.OtherPlace - moment.Place) / file.ThrowSeconds);
                break;

            case ActMomentKind.BurstUp:
                AddBurst(file.BurstUp, moment.Place);
                Shake(file.BurstUpShake);
                break;

            case ActMomentKind.GotStuck:
                AddBurst(file.Stuck, moment.Place);
                Shake(file.StuckShake);
                break;

            case ActMomentKind.DigsIn or ActMomentKind.ClimbsOut:
                AddBurst(file.DigIn, moment.Place);
                break;
        }
    }

    private void AddSparks(Battle battle, in ActMoment blow)
    {
        if (file.Metal.Contains(battle.GetKind(blow.Piece).Key) && file.Solid.Contains(battle.GetKind(blow.Struck).Key))
        {
            // Between the two, where the metal hits.
            AddBurst(file.Sparks, Vector2.Lerp(blow.Place, blow.OtherPlace, 0.5f), BlowHeight);
        }
    }

    /// <summary>Raises dust behind everybody who is seen on their way.</summary>
    private void FollowWays(BattleDesk desk)
    {
        for (int piece = 0; piece < tilesSinceDust.Length; piece++)
        {
            if (desk.FindShown(piece) is not SeenPiece shown)
            {
                tilesSinceDust[piece] = 0f;
                continue;
            }

            bool isCharging = desk.Acts.GetPose(piece).Movement.StartsWith(MovementNames.Charge, StringComparison.Ordinal);
            tilesSinceDust[piece] += desk.Figures.GetDistance(piece);

            if (tilesSinceDust[piece] >= (isCharging ? file.TilesBetweenCharge : file.TilesBetweenSteps))
            {
                tilesSinceDust[piece] = 0f;
                float feet = shown.Kind.Size > 1 ? figure.LargeFeetHeight : figure.FeetHeight;
                AddBurst(isCharging ? file.Charge : file.Step, desk.Figures.GetPlace(piece, blend: 1f) + new Vector2(shown.Kind.Size / 2f, feet));
            }
        }
    }

    private void AddDrifts(SideView view, LightClock clock, float seconds)
    {
        foreach (Drift drift in drifts)
        {
            float share = view.Columns * view.Rows / TilesOfAStream * (clock.IsCalm ? file.CalmShare : 1f);
            share *= drift.Look.EndsWithVictory == true ? 1f - clock.WonShare : 1f;

            for (int left = maker.CountNew(drift.Look.Look, seconds, share); left > 0; left--)
            {
                // A place where it may not begin gets nothing, and no other place gets more for it.
                Vector2 ground = new(random.NextFloat(0f, view.Columns), random.NextFloat(0f, view.Rows));
                float height = random.NextFloat(drift.Look.LowestHeight, drift.Look.HighestHeight);

                if (IsSeen(view, ground) && view.GetTile(FindTile(ground)).Ground is GroundKind kind && drift.Over.Contains(kind.Key))
                {
                    maker.Add(drift.Look.Look, ParticleCloud.GetPlace(ground, height));
                }
            }
        }
    }

    private void AddBurst(ParticleBurst burst, Vector2 ground, float height = 0f, Vector2 push = default)
    {
        maker.AddBurst(burst, ParticleCloud.GetPlace(ground, height), ParticleCloud.GetPlace(push));
    }

    private void Shake(ShakeLook look)
    {
        shake.Begin(look.Strength, look.Seconds);
    }

    private readonly record struct Drift(DriftLook Look, HashSet<string> Over);
}

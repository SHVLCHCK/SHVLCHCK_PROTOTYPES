// 261227_code
// 261227_documentation
using System.Diagnostics.CodeAnalysis;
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

/// <summary>
/// Draws the map, the marks on it and everybody, as the side knows them that the player leads. <see cref="DrawLayer"/> says what covers
/// what.
/// </summary>
internal sealed class BattlePicture : IDisposable
{
    /// <summary>The most sacks of grain that there is a picture for on one tile.</summary>
    private const int MostSacksOnATile = 3;

    /// <summary>How many tiles behind a tree or the sails of a mill are hidden by them.</summary>
    private const int TilesHidden = 2;

    private static readonly string[] Sacks = ["sacks-1", "sacks-2", "sacks-3"];

    private readonly LookFile look;
    private readonly GroundPainter ground;
    private readonly ThingPainter things;
    private readonly FigurePainter figures;
    private readonly MarkPainter marks;
    private readonly SignPainter signs;
    private readonly LightPainter light;
    private readonly SpriteSheet plainSquare;
    private readonly DrawOrder<Standing> standing = new();
    private PlaceLook place;
    private IReadOnlyList<DecorationLook> decorations;
    private TileMarks tileMarks;

    /// <param name="data">The game's data.</param>
    /// <param name="files">What the game has read from it.</param>
    /// <param name="graphics">The graphics card.</param>
    /// <exception cref="ShvlchckException">Thrown when a picture is missing or has a mistake.</exception>
    public BattlePicture(GameData data, GameFiles files, GraphicsDevice graphics)
    {
        look = files.Look;
        float grayShines = files.Lighting.SeenBeforeShines;
        ground = new GroundPainter(
            data, data.Read(GroundPicturesFile.FileName, GroundPicturesFile.Format), look, look.GetPlace(files.BattleName), grayShines, graphics);
        things = new ThingPainter(data, data.Read(ThingPicturesFile.FileName, ThingPicturesFile.Format), grayShines, graphics);
        light = new LightPainter(files.Lighting, look.GetPlaceName(files.BattleName));
        figures = new FigurePainter(files.Figures, look.Figure, things, light, graphics);
        Image whitePixel = new(1, 1);
        whitePixel.SetPixel(0, 0, Color.White);
        plainSquare = new SpriteSheet(graphics.CreateTexture(whitePixel, TextureFilter.Pixelated), pixelsPerUnit: 1f);
        marks = new MarkPainter(things);
        signs = new SignPainter(things, figures, look.Figure);
        GoTo(files);
    }

    /// <summary>Draws another battle from now on. All pictures stay as they are, so this takes no time.</summary>
    /// <param name="files">The battle. Its look and its light must be the ones from before.</param>
    [MemberNotNull(nameof(place), nameof(decorations), nameof(tileMarks))]
    public void GoTo(GameFiles files)
    {
        place = look.GetPlace(files.BattleName);
        decorations = look.GetDecorations(files.BattleName);
        tileMarks = new TileMarks(files.Battle.Map.Columns, files.Battle.Map.Rows);
        ground.GoTo(place);
        light.GoTo(look.GetPlaceName(files.BattleName));
    }

    /// <summary>Draws a battle. The camera must be in use already.</summary>
    /// <param name="frame">The picture.</param>
    /// <param name="desk">The battle and everything that is chosen in it.</param>
    /// <param name="clock">How the light has changed.</param>
    /// <param name="effects">What flies.</param>
    /// <param name="blend">How far the drawn moment is between the last two steps.</param>
    /// <param name="mound">The middle of a mound that moves away, in tiles, or null.</param>
    public void Draw(Frame frame, BattleDesk desk, LightClock clock, BattleEffects effects, float blend, Vector2? mound = null)
    {
        Commander commander = desk.Commander;
        SideView view = commander.View;
        ground.Use(view);
        tileMarks.Update(commander, desk.Pointer.Tile);
        standing.Clear();
        light.Use(frame, clock);

        DrawTiles(frame, view, desk.Acts, effects);
        DrawCloud(frame, commander, desk.Acts.Seconds);
        marks.DrawAnnounced(frame, view);
        DrawBurst(frame, view, desk.Acts.Seconds);
        marks.Draw(frame, commander, tileMarks, desk.Pointer.Tile);
        AddDecorations(frame, view, clock);
        AddFigures(desk, blend);
        AddParticles(view, effects.Cloud);
        DrawStanding(frame, view, effects.Cloud, blend);
        DrawFlying(frame, desk.Acts);
        DrawSigns(frame, desk, blend);

        if (mound is Vector2 middle)
        {
            string moves = MovementNames.Get(FigureSheets.MoundMoves, GridDirection.Right);
            figures.DrawMoving(frame, FigureSheets.GreatMound, moves, middle, desk.Acts.Seconds, DrawLayer.Flying);
        }
    }

    public void Dispose()
    {
        ground.Dispose();
        things.Dispose();
        figures.Dispose();
        plainSquare.Texture.Dispose();
    }

    private static Vector2 GetCorner(GridPlace tile)
    {
        return new Vector2(tile.Column, tile.Row);
    }

    private static Vector2 GetCorner(GridPlace tile, DecorationLook decoration)
    {
        return GetCorner(tile) + new Vector2(decoration.Right ?? 0f, decoration.Up ?? 0f);
    }

    private void DrawTiles(Frame frame, SideView view, FigureActs acts, BattleEffects effects)
    {
        int waterPicture = (int)(acts.Seconds * look.WaterPicturesPerSecond);
        int grainTilesBefore = 0;

        for (int row = view.Rows - 1; row >= 0; row--)
        {
            for (int column = 0; column < view.Columns; column++)
            {
                GridPlace tile = new(column, row);
                SeenTile seen = view.GetTile(tile);

                if (seen.Ground is not GroundKind kind)
                {
                    things.DrawUnknown(frame, GetCorner(tile), light.UnknownBrightness);
                    continue;
                }

                bool isGray = seen.Sight != TileSight.Seen;
                ground.DrawGround(frame, column, row, waterPicture, isGray);

                bool isEarthComing = acts.IsEarthAwaited(tile) || effects.IsEarthFlyingTo(tile);
                DrawEarth(frame, tile, seen, isGray, isEarthComing);

                if (isGray)
                {
                    things.Draw(frame, "remembered", GetCorner(tile), DrawLayer.Unseen);
                }

                if (ground.IsWall(column, row))
                {
                    standing.Add(new Standing(StandingKind.Wall, tile), row);
                }
                else if (place.Stands.TryGetValue(kind.Key, out string? thing))
                {
                    standing.Add(new Standing(StandingKind.Thing, tile) { Name = thing }, row);
                }
                else if (kind.IsGrain)
                {
                    AddSacks(view, tile, grainTilesBefore);
                    grainTilesBefore++;
                }
            }
        }
    }

    /// <summary>Draws a hole and a heap. A hole stays open and a heap is not there until the thrown earth lands.</summary>
    private void DrawEarth(Frame frame, GridPlace tile, SeenTile seen, bool isGray, bool isEarthComing)
    {
        if (seen.Hole != HoleKind.None)
        {
            things.Draw(frame, seen.Hole == HoleKind.Open || isEarthComing ? "hole-open" : "hole-closed", GetCorner(tile), DrawLayer.Earth, isGray);
        }

        if (seen.Earth == Earth.Heap && !isEarthComing)
        {
            things.Draw(frame, "heap", GetCorner(tile), DrawLayer.Earth, isGray);
        }
    }

    /// <summary>Shares the sacks that are left among the tiles for them, so that the player sees how many there are.</summary>
    private void AddSacks(SideView view, GridPlace tile, int tilesBefore)
    {
        int tiles = CountGrainTiles(view);
        int sacks = Math.Min(MostSacksOnATile, (view.GrainLeft / tiles) + (tilesBefore < view.GrainLeft % tiles ? 1 : 0));

        if (sacks > 0)
        {
            standing.Add(new Standing(StandingKind.Thing, tile) { Name = Sacks[sacks - 1] }, tile.Row);
        }
    }

    private static int CountGrainTiles(SideView view)
    {
        int count = 0;

        for (int row = 0; row < view.Rows; row++)
        {
            for (int column = 0; column < view.Columns; column++)
            {
                count += view.GetTile(new GridPlace(column, row)).Ground is { IsGrain: true } ? 1 : 0;
            }
        }

        return count;
    }

    /// <summary>Draws the stink cloud, also in the dark. A cloud at the edge can be larger than the map.</summary>
    private void DrawCloud(Frame frame, Commander commander, float seconds)
    {
        GridArea cloud = commander.View.Cloud.Area;
        string drifts = MovementNames.Get(FigureSheets.CloudDrifts, GridDirection.Right);
        const float SecondsBetweenTiles = 0.37f;
        const float Opacity = 0.75f;

        for (int index = 0; index < cloud.TileCount; index++)
        {
            GridPlace tile = cloud.GetTile(index);

            if (commander.View.Contains(tile) && commander.Battle.IsInCloud(new GridArea(tile, 1)))
            {
                // Its tiles drift at different times, or it would look like a pattern.
                Vector2 middle = GetCorner(tile) + new Vector2(0.5f, 0.35f);
                int layer = commander.View.GetTile(tile).Sight == TileSight.Seen ? DrawLayer.Marks : DrawLayer.MarksOfUnseen;
                figures.DrawMoving(frame, FigureSheets.Cloud, drifts, middle, seconds + (index * SecondsBetweenTiles), layer, Opacity);
            }
        }
    }

    /// <summary>Draws the mound where the badger bursts up.</summary>
    private void DrawBurst(Frame frame, SideView view, float seconds)
    {
        if (view.Announced.Deed != AnnouncedDeed.Burst)
        {
            return;
        }

        GridArea from = view.Announced.From;
        Vector2 middle = GetCorner(from.Place) + new Vector2(from.Size / 2f, look.Figure.LargeFeetHeight);
        bool isSeen = view.GetTile(from.Place).Sight == TileSight.Seen;
        string moves = MovementNames.Get(FigureSheets.MoundMoves, GridDirection.Down);
        figures.DrawMoving(frame, FigureSheets.Mound, moves, middle, seconds, isSeen ? DrawLayer.Marks : DrawLayer.MarksOfUnseen);
    }

    /// <summary>Adds what is there only for its look, and lights its lamps. A lamp that her side has never seen would betray itself.</summary>
    private void AddDecorations(Frame frame, SideView view, LightClock clock)
    {
        for (int number = 0; number < decorations.Count; number++)
        {
            DecorationLook decoration = decorations[number];
            GridPlace tile = new(decoration.Character - 1, view.Rows - decoration.Line);
            TileSight sight = view.GetTile(tile).Sight;

            if (sight == TileSight.Hidden)
            {
                continue;
            }

            if (decoration.IsFlat == true)
            {
                things.Draw(frame, decoration.Thing, GetCorner(tile), DrawLayer.Ground, sight != TileSight.Seen);
                continue;
            }

            Glow glow = decoration.Light is string lamp ? light.DrawLamp(frame, lamp, things.GetMiddle(lamp, GetCorner(tile, decoration)), number, clock) : default;
            standing.Add(new Standing(StandingKind.Decoration, tile) { Decoration = decoration, Glow = glow }, tile.Row);
        }
    }

    private void AddFigures(BattleDesk desk, float blend)
    {
        for (int number = 0; number < desk.Commander.Battle.PieceCount; number++)
        {
            if (desk.FindShown(number) is SeenPiece piece)
            {
                Vector2 corner = desk.Figures.GetPlace(number, blend);
                float height = GetHeight(desk.Commander.View, piece, corner);
                float feet = piece.Kind.Size == 1 ? look.Figure.FeetHeight : look.Figure.LargeFeetHeight;
                standing.Add(
                    new Standing(StandingKind.Figure, piece.State.Place)
                    {
                        Piece = piece,
                        Corner = corner,
                        Height = height,
                        Pose = desk.Acts.GetPose(number),
                        IsDone = piece.State.IsFinished && IsAtRest(desk, number),
                    },
                    corner.Y + feet);
            }
        }
    }

    /// <summary>Adds what flies above the tiles that are seen, so that somebody hides the dust behind them.</summary>
    private void AddParticles(SideView view, ParticleCloud cloud)
    {
        for (int index = 0; index < cloud.Count; index++)
        {
            Vector2 below = ParticleCloud.GetGround(cloud.Particles[index].Position);

            if (BattleEffects.IsSeen(view, below))
            {
                standing.Add(new Standing(StandingKind.Particle, default) { Index = index }, below.Y);
            }
        }
    }

    /// <summary>Whoever stands on a heap or on the mound of the badger stands higher, so that both can still be seen.</summary>
    private float GetHeight(SideView view, SeenPiece piece, Vector2 corner)
    {
        GridPlace nearest = new((int)MathF.Round(corner.X), (int)MathF.Round(corner.Y));

        if (piece.Kind.Size > 1 || !view.Contains(nearest))
        {
            return 0f;
        }

        return view.Announced.Deed == AnnouncedDeed.Burst && view.Announced.Contains(nearest) ? look.HeightOnMound
            : view.GetTile(nearest).Earth == Earth.Heap ? look.HeightOnHeap
            : 0f;
    }

    private void DrawStanding(Frame frame, SideView view, ParticleCloud cloud, float blend)
    {
        standing.Sort();

        for (int index = 0; index < standing.Count; index++)
        {
            Standing item = standing[index];

            if (item.Kind == StandingKind.Particle)
            {
                frame.Draw(cloud.CreateSprite(item.Index, plainSquare, blend) with { Layer = DrawLayer.Standing });
                continue;
            }

            bool isGray = item.Kind != StandingKind.Figure && view.GetTile(item.Tile).Sight != TileSight.Seen;

            switch (item.Kind)
            {
                case StandingKind.Wall:
                    ground.DrawWall(frame, item.Tile.Column, item.Tile.Row, isGray);
                    break;

                case StandingKind.Thing:
                    things.Draw(frame, item.Name!, GetCorner(item.Tile), DrawLayer.Standing, isGray, FindOpacity(item.Name!, item.Tile));
                    break;

                case StandingKind.Decoration:
                    DrawDecoration(frame, item.Decoration!, item.Tile, item.Glow, isGray);
                    break;

                case StandingKind.Figure:
                    figures.Draw(frame, item.Piece, item.Corner, item.Height, item.Pose, item.IsDone);
                    break;
            }
        }
    }

    private void DrawDecoration(Frame frame, DecorationLook decoration, GridPlace tile, Glow glow, bool isGray)
    {
        Vector2 corner = GetCorner(tile, decoration);
        float opacity = FindOpacity(decoration.Thing, tile);
        things.Draw(frame, decoration.Thing, corner, DrawLayer.Standing, isGray, opacity);

        // A lamp burns on after they have gone, so it is not gray.
        if (decoration.Light is string lamp)
        {
            things.Draw(frame, lamp, corner, DrawLayer.Standing, opacity: opacity, glow: glow);
        }
    }

    /// <summary>Lets something high be seen through when it hides somebody or a mark behind it.</summary>
    private float FindOpacity(string thing, GridPlace tile)
    {
        Vector2 size = things.GetSize(thing);

        if (size.Y < TilesHidden)
        {
            return 1f;
        }

        int side = (int)MathF.Floor(size.X / 2f);

        for (int row = tile.Row + 1; row <= tile.Row + TilesHidden; row++)
        {
            // The crown of a tree covers only a little of the tiles beside it.
            int reach = side > 1 ? side : 0;

            for (int column = tile.Column - reach; column <= tile.Column + reach; column++)
            {
                if (tileMarks.Matters(column, row))
                {
                    return look.TreeOpacity;
                }
            }
        }

        return 1f;
    }

    private void DrawFlying(Frame frame, FigureActs acts)
    {
        foreach (FigureActs.Effect effect in acts.Flying)
        {
            figures.DrawFlying(frame, effect, acts.Seconds);
        }
    }

    private void DrawSigns(Frame frame, BattleDesk desk, float blend)
    {
        Commander commander = desk.Commander;

        foreach (SeenArrival arrival in commander.View.Arrivals)
        {
            signs.DrawArrival(frame, arrival);
        }

        foreach (SeenPiece piece in commander.View.Pieces)
        {
            if (piece.State.IsHere)
            {
                int threatened = commander.Offer.Kind == OfferKind.Strike && commander.Offer.Target == piece.Number ? commander.Offer.Blow.Hearts : 0;
                int hearts = piece.State.Hearts + desk.Acts.GetHeartsStillThere(piece.Number);
                signs.Draw(frame, piece, hearts, desk.Figures.GetPlace(piece.Number, blend), threatened, IsAtRest(desk, piece.Number));
            }
        }
    }

    /// <summary>Says whether the picture of somebody has arrived at what the rules say about them.</summary>
    private static bool IsAtRest(BattleDesk desk, int number)
    {
        return !desk.Acts.IsActing(number) && !desk.Figures.IsGoing(number) && desk.Acts.GetHeartsStillThere(number) == 0;
    }

    private enum StandingKind
    {
        Wall,
        Thing,
        Decoration,
        Figure,
        Particle,
    }

    /// <summary>Something that stands on the ground.</summary>
    private readonly record struct Standing(StandingKind Kind, GridPlace Tile)
    {
        public string? Name { get; init; }

        /// <summary>Which one of the cloud a particle is.</summary>
        public int Index { get; init; }

        public DecorationLook? Decoration { get; init; }

        /// <summary>How the lamp of a decoration shines.</summary>
        public Glow Glow { get; init; }

        public SeenPiece Piece { get; init; }

        public Vector2 Corner { get; init; }

        public float Height { get; init; }

        public FigurePose Pose { get; init; }

        public bool IsDone { get; init; }
    }
}

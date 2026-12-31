// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Games.Roadworks.Racing;
using Shvlchck.Games.Roadworks.Tracks;
using Shvlchck.Graphics;
using Shvlchck.Roads;

namespace Shvlchck.Games.Roadworks.Drawing.Instruments;

/// <summary>A small map of the track at the bottom left, with a dot for each car.</summary>
internal sealed class TrackMap : IDisposable
{
    /// <summary>How far the start line reaches beyond the road on each side, compared with the width of the road.</summary>
    private const float StartLineShare = 1.1f;

    private const float StartLineThickness = 3f;

    /// <summary>How thick the ring around the player's car is.</summary>
    private const float RingWidth = 2f;

    private readonly TrackMapSettings settings;
    private readonly TrackMapLayout layout;
    private readonly ScaledPicture edge;
    private readonly ScaledPicture road;
    private readonly ScaledPicture startLine;
    private readonly ScaledPicture carDot;
    private readonly ScaledPicture playerDot;
    private readonly ScaledPicture playerRing;

    public TrackMap(GraphicsDevice graphics, Track track, TrackMapSettings settings)
    {
        this.settings = settings;
        layout = new TrackMapLayout(track.Line, settings);
        road = CreateRoad(settings.RoadWidth);
        edge = CreateRoad(settings.RoadWidth + (settings.EdgeWidth * 2f));

        RoadPlace start = track.Gates[0].Place;
        Vector2 middle = layout.GetPlace(start.Middle);
        Vector2 toSide = new Vector2(start.ToRight.X, start.ToRight.Z) * settings.RoadWidth * StartLineShare;
        startLine = new ScaledPicture(graphics, layout.Size, (canvas, scale) => canvas.AddLine(
            (middle - toSide) * scale, (middle + toSide) * scale, StartLineThickness * scale));

        carDot = CreateDot(settings.CarSize);
        playerDot = CreateDot(settings.PlayerSize - (RingWidth * 2f));
        playerRing = CreateDot(settings.PlayerSize);

        ScaledPicture CreateRoad(float width)
        {
            Vector2[] places = [.. track.Line.Places.Select(place => layout.GetPlace(place.Middle))];
            return new ScaledPicture(graphics, layout.Size, (canvas, scale) =>
            {
                for (int index = 0; index < places.Length; index++)
                {
                    canvas.AddLine(places[index] * scale, places[(index + 1) % places.Length] * scale, width * scale);
                }
            });
        }

        ScaledPicture CreateDot(float size)
        {
            float half = (MathF.Max(size, 1f) / 2f) + 1f;
            return new ScaledPicture(
                graphics, new Vector2(half * 2f), (canvas, scale) => canvas.AddDisc(new Vector2(half) * scale, (half - 1f) * scale));
        }
    }

    public void Dispose()
    {
        foreach (ScaledPicture picture in new[] { edge, road, startLine, carDot, playerDot, playerRing })
        {
            picture.Dispose();
        }
    }

    /// <param name="frame">The picture.</param>
    /// <param name="scale">How many pixels one unit of the data file has in this window.</param>
    /// <param name="drive">The cars.</param>
    /// <param name="playerColor">The color of the player's car.</param>
    public void Draw(Frame frame, float scale, Drive drive, Color playerColor)
    {
        Vector2 corner = new(settings.Margin * scale, frame.ScreenSize.Height - ((settings.Margin + layout.Size.Y) * scale));
        Vector2 center = corner + (layout.Size * scale / 2f);
        edge.Draw(frame, scale, center, settings.EdgeColor);
        road.Draw(frame, scale, center, settings.RoadColor);
        startLine.Draw(frame, scale, center, settings.StartColor);

        for (int index = 1; drive.Race is Race race && index < race.Racers.Count; index++)
        {
            Racer racer = race.Racers[index];
            carDot.DrawMoving(frame, scale, GetPixel(racer.Car.Body.Position), racer.Color);
        }

        Vector2 player = GetPixel(drive.Car.Body.Position);
        playerRing.DrawMoving(frame, scale, player, settings.PlayerRingColor);
        playerDot.DrawMoving(frame, scale, player, playerColor);

        Vector2 GetPixel(Vector3 position)
        {
            return corner + (layout.GetPlace(position) * scale);
        }
    }
}

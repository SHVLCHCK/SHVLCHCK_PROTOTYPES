// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.PixelArt;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art.Places;

/// <summary>
/// Draws a picture of a place. X goes right from its middle, and Y goes up from its lower edge. Whatever leaves it on one side comes in on
/// the other, so the picture can be repeated.
/// </summary>
internal sealed class PlacePainter(int width, int height)
{
    /// <summary>Between two tones, this part of the way is a pattern of both.</summary>
    private const float PatternPart = 0.3f;

    public PixelPicture Picture { get; } = new(width, height);

    /// <summary>Chooses one of the five colors of a material.</summary>
    /// <param name="ramp">The material.</param>
    /// <param name="light">How bright it is, from 0 for its line to 1 for its shine.</param>
    /// <param name="x">The place, for the pattern between two colors.</param>
    /// <param name="y">The place.</param>
    public static Color ChooseTone(Ramp ramp, float light, int x, int y)
    {
        float place = Math.Clamp(light, 0f, 1f) * 4f;
        int tone = Math.Min((int)place, 3);
        float share = Math.Clamp((place - tone - 0.5f + (PatternPart / 2f)) / PatternPart, 0f, 1f);
        int chosen = Dithering.IsSecond(x, y, share) ? tone + 1 : tone;
        return chosen switch
        {
            0 => ramp.Line,
            1 => ramp.Dark,
            2 => ramp.Middle,
            3 => ramp.Light,
            _ => ramp.Shine,
        };
    }

    /// <summary>Chooses a color for each pixel of a rectangle. A clear color leaves the pixel as it is.</summary>
    public void Paint(int left, int bottom, int areaWidth, int areaHeight, Func<int, int, Color> chooseColor)
    {
        for (int y = Math.Max(0, bottom); y < Math.Min(height, bottom + areaHeight); y++)
        {
            for (int x = left; x < left + areaWidth; x++)
            {
                Color color = chooseColor(x, y);

                if (color.Alpha > 0f)
                {
                    Picture[Noise.Repeat(x + (width / 2), width), height - 1 - y] = color;
                }
            }
        }
    }

    /// <summary>Chooses a color for each pixel of the whole picture.</summary>
    public void PaintAll(Func<int, int, Color> chooseColor)
    {
        Paint(-width / 2, 0, width, height, chooseColor);
    }

    public void Fill(int left, int bottom, int areaWidth, int areaHeight, Color color)
    {
        Paint(left, bottom, areaWidth, areaHeight, (_, _) => color);
    }

    /// <summary>Paints the inside of a shape whose Y goes up, too.</summary>
    /// <param name="shape">The shape.</param>
    /// <param name="area">Where it is at most.</param>
    /// <param name="chooseColor">Gives the color of each pixel.</param>
    public void Paint(Shape shape, PaintArea area, Func<int, int, Color> chooseColor)
    {
        Paint(area.Left, area.Bottom, area.Width, area.Height, (x, y) =>
            shape(new Vector2(x + 0.5f, y + 0.5f)) < 0f ? chooseColor(x, y) : default);
    }

    /// <summary>Paints a shape with a dark line around it. The light falls from the upper left.</summary>
    /// <param name="shape">The shape.</param>
    /// <param name="area">Where it is at most.</param>
    /// <param name="ramp">Its material.</param>
    /// <param name="edge">How wide the bright and the dark edges are.</param>
    public void PaintSolid(Shape shape, PaintArea area, Ramp ramp, float edge = 2f)
    {
        Vector2 toLight = new(-edge * 0.8f, edge);
        Paint(area.Left - 1, area.Bottom - 1, area.Width + 2, area.Height + 2, (x, y) =>
        {
            Vector2 place = new(x + 0.5f, y + 0.5f);
            float distance = shape(place);
            return distance >= 1f ? default
                : distance >= 0f ? ramp.Line
                : shape(place + toLight) >= 0f ? ramp.Light
                : shape(place - toLight) >= 0f ? ramp.Dark
                : ramp.Middle;
        });
    }

    /// <summary>Paints a wooden board or beam with lines along it.</summary>
    public void PaintBeam(int left, int bottom, int beamWidth, int beamHeight, Ramp ramp, int seed = 0)
    {
        bool isLevel = beamWidth > beamHeight;
        int thickness = isLevel ? beamHeight : beamWidth;
        Paint(left, bottom, beamWidth, beamHeight, (x, y) =>
        {
            int across = isLevel ? y - bottom : x - left;
            int along = isLevel ? x : y;

            if (x == left || y == bottom || x == left + beamWidth - 1 || y == bottom + beamHeight - 1)
            {
                return ramp.Line;
            }

            float fromLight = isLevel ? 1f - ((float)across / thickness) : (float)across / thickness;
            float grain = Noise.Get(along / 13, across, seed) < 0.22f ? -0.17f : 0f;
            return ChooseTone(ramp, 0.66f - (0.36f * fromLight) + grain, x, y);
        });
    }

    /// <summary>Makes a number from 0 to 1 that changes softly over the picture, with small details in it.</summary>
    /// <param name="x">The place.</param>
    /// <param name="y">The place.</param>
    /// <param name="step">How large the soft spots are, in pixels. The width of the picture must be a multiple of it.</param>
    /// <param name="seed">Another seed gives other spots.</param>
    public float FindSpots(int x, int y, int step, int seed)
    {
        float large = Noise.GetSmoothArea(x, y, step, width, seed);
        float small = Noise.GetSmoothArea(x, y, Math.Max(1, step / 4), width, seed + 1);
        return (large * 0.7f) + (small * 0.3f);
    }

    /// <summary>Finds the stone of a rough wall at a place.</summary>
    /// <param name="x">The place.</param>
    /// <param name="y">The place.</param>
    /// <param name="stoneWidth">About how wide a stone is. The width of the picture must be a multiple of it.</param>
    /// <param name="stoneHeight">About how high a stone is.</param>
    /// <param name="roughness">0 for stones in rows, and up to 1 for heaps.</param>
    /// <param name="seed">Another seed gives other stones.</param>
    public StonePlace FindStone(float x, float y, int stoneWidth, int stoneHeight, float roughness, int seed)
    {
        Vector2 size = new(stoneWidth, stoneHeight);
        int row = (int)MathF.Floor(y / stoneHeight);
        int column = (int)MathF.Floor(x / stoneWidth);
        float nearest = float.MaxValue;
        float second = float.MaxValue;
        Vector2 way = Vector2.Zero;
        int number = 0;

        for (int nextRow = row - 1; nextRow <= row + 1; nextRow++)
        {
            for (int nextColumn = column - 1; nextColumn <= column + 1; nextColumn++)
            {
                int stone = Noise.Repeat(nextColumn, width / stoneWidth);
                float shift = nextRow % 2 == 0 ? 0f : 0.5f;
                Vector2 middle = new(
                    nextColumn + shift + ((Noise.Get(stone, nextRow, seed) - 0.5f) * 0.7f),
                    nextRow + 0.5f + ((Noise.Get(stone, nextRow, seed + 7) - 0.5f) * roughness));
                Vector2 toPlace = (new Vector2(x, y) / size) - middle;

                // Straight distances make blocks, and round ones make pebbles.
                Vector2 beside = Vector2.Abs(toPlace);
                float distance = float.Lerp(MathF.Max(beside.X * 0.9f, beside.Y), toPlace.Length(), 0.25f + (0.75f * roughness));

                if (distance < nearest)
                {
                    second = nearest;
                    nearest = distance;
                    way = toPlace;
                    number = (stone * 131) + nextRow;
                }
                else if (distance < second)
                {
                    second = distance;
                }
            }
        }

        return new StonePlace((second - nearest) * MathF.Min(stoneWidth, stoneHeight), way, Noise.Get(number, 3, seed));
    }

    /// <summary>Gives the color of a wall of stones.</summary>
    /// <param name="stone">The stone at the place.</param>
    /// <param name="ramp">The material.</param>
    /// <param name="gap">How wide the dark gaps are.</param>
    /// <param name="light">How bright the wall is there. 0.5 is usual.</param>
    /// <param name="x">The place.</param>
    /// <param name="y">The place.</param>
    public Color ChooseStone(in StonePlace stone, Ramp ramp, float gap, float light, int x, int y)
    {
        if (stone.ToGap < gap)
        {
            return ChooseTone(ramp, light - 0.42f, x, y);
        }

        float round = MathF.Min(1f, (stone.ToGap - gap) / 5f);
        float leaning = ((stone.Way.Y * 0.75f) - (stone.Way.X * 0.5f)) * (1.1f - (0.75f * round));
        float own = (stone.Own - 0.5f) * 0.26f;
        float grain = (FindSpots(x, y, 16, 91) - 0.5f) * 0.25f;
        return ChooseTone(ramp, light + leaning + own + grain, x, y);
    }
}

/// <summary>A rectangle for painting.</summary>
/// <param name="Left">Its left edge, from the middle of the picture.</param>
/// <param name="Bottom">Its lower edge, from that of the picture.</param>
/// <param name="Width">Its width.</param>
/// <param name="Height">Its height.</param>
internal readonly record struct PaintArea(int Left, int Bottom, int Width, int Height);

/// <summary>A place on a stone of a wall.</summary>
/// <param name="ToGap">How far it is to the gap beside the stone, about in pixels.</param>
/// <param name="Way">The way there from the middle of the stone, where 1 is a whole stone.</param>
/// <param name="Own">A number from 0 to 1 that is the same for the whole stone.</param>
internal readonly record struct StonePlace(float ToGap, Vector2 Way, float Own);

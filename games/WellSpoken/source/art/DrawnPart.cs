// 261228_code
// 261228_documentation
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>
/// All pictures of one part, cut to the space that they need. Equal ones are kept only once. What a part does as its first number changes is
/// mostly to move sideways, as the mouth does when the head turns. So each step of the first number has a left edge of its own.
/// </summary>
internal sealed class DrawnPart
{
    private DrawnPart(ArtPart part, IReadOnlyList<PixelPicture> pictures, int[] cells, int[] lefts, int top)
    {
        Part = part;
        Pictures = pictures;
        Cells = cells;
        Lefts = lefts;
        Top = top;
    }

    public ArtPart Part { get; }

    /// <summary>The different pictures. All have the same size.</summary>
    public IReadOnlyList<PixelPicture> Pictures { get; }

    /// <summary>For each combination of numbers the picture that shows it.</summary>
    public int[] Cells { get; }

    /// <summary>For each step of the first number the left edge of its pictures, from the middle of the person.</summary>
    public int[] Lefts { get; }

    /// <summary>The height of the upper edge of the pictures above the lower edge of the person.</summary>
    public int Top { get; }

    public int Width => Pictures[0].Width;

    public int Height => Pictures[0].Height;

    public static DrawnPart Create(ArtPart part)
    {
        PixelPicture[] all = new PixelPicture[part.CountPictures()];
        Parallel.For(0, all.Length, index => all[index] = part.DrawPicture(index));
        int perStep = all.Length / part.Axes[0].Count;
        ArtArea[] seen = [.. all.Chunk(perStep).Select(FindSeen)];
        int top = seen.Min(area => area.Top);
        int width = seen.Max(area => area.Width);
        int height = seen.Max(area => area.Top + area.Height) - top;
        List<PixelPicture> different = [];
        Dictionary<PixelPicture, int> known = new(new SamePixels());
        int[] cells = new int[all.Length];

        for (int index = 0; index < all.Length; index++)
        {
            PixelPicture cut = new(width, height);
            cut.Draw(all[index], -seen[index / perStep].Left, -top);

            if (!known.TryGetValue(cut, out int cell))
            {
                cell = different.Count;
                known.Add(cut, cell);
                different.Add(cut);
            }

            cells[index] = cell;
        }

        return new DrawnPart(part, different, cells, [.. seen.Select(area => part.Area.Left + area.Left)], part.Area.Top - top);
    }

    /// <summary>Finds the smallest box around everything that is drawn in any of the pictures, in their own columns and rows.</summary>
    private static ArtArea FindSeen(PixelPicture[] pictures)
    {
        int left = int.MaxValue;
        int top = int.MaxValue;
        int right = -1;
        int bottom = -1;

        foreach (PixelPicture picture in pictures)
        {
            for (int y = 0; y < picture.Height; y++)
            {
                for (int x = 0; x < picture.Width; x++)
                {
                    if (picture.IsDrawn(x, y))
                    {
                        left = Math.Min(left, x);
                        right = Math.Max(right, x);
                        top = Math.Min(top, y);
                        bottom = Math.Max(bottom, y);
                    }
                }
            }
        }

        return new ArtArea(left, top, right - left + 1, bottom - top + 1);
    }

    /// <summary>Compares pictures of the same size pixel by pixel.</summary>
    private sealed class SamePixels : IEqualityComparer<PixelPicture>
    {
        public bool Equals(PixelPicture? one, PixelPicture? other)
        {
            if (one is null || other is null)
            {
                return one == other;
            }

            for (int y = 0; y < one.Height; y++)
            {
                for (int x = 0; x < one.Width; x++)
                {
                    if (one[x, y] != other[x, y])
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public int GetHashCode(PixelPicture picture)
        {
            HashCode code = default;

            for (int y = 0; y < picture.Height; y++)
            {
                for (int x = 0; x < picture.Width; x++)
                {
                    code.Add(picture[x, y]);
                }
            }

            return code.ToHashCode();
        }
    }
}

// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Makes a copy of a picture in gray, for tiles that nobody sees now.</summary>
internal static class GrayCopy
{
    /// <summary>How much of the color stays. A little of it still tells grass from water.</summary>
    private const float ColorLeft = 0.18f;

    /// <summary>All of it gets nearer to this gray, so that it is pale and not dark.</summary>
    private const float Pale = 0.5f;

    private const float PaleShare = 0.3f;

    /// <summary>Copies a picture. What can be seen through stays so.</summary>
    public static Image Create(Image image)
    {
        Image copy = new(image.Width, image.Height);

        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                Color color = image.GetPixel(x, y);

                if (color.Alpha > 0f)
                {
                    copy.SetPixel(x, y, TakeColorAway(color));
                }
            }
        }

        return copy;
    }

    /// <summary>Gives the gray for a color.</summary>
    public static Color TakeColorAway(Color color)
    {
        // The eye sees green as the brightest of the three and blue as the darkest.
        float brightness = (0.3f * color.Red) + (0.59f * color.Green) + (0.11f * color.Blue);
        Color gray = new(brightness, brightness, brightness, color.Alpha);
        return Color.Blend(Color.Blend(gray, color, ColorLeft), new Color(Pale, Pale, Pale, color.Alpha), PaleShare);
    }
}

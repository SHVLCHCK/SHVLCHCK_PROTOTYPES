// 261228_code
// 261228_documentation
using Shvlchck.Graphics;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>Puts many pictures into one image, in rows from the highest pictures to the lowest.</summary>
internal sealed class PictureRows
{
    private const int Width = 1024;

    /// <summary>Between two pictures, so that no edge of one shows at another.</summary>
    private const int Space = 1;

    private readonly Dictionary<PixelPicture, (int Left, int Top)> places = [];
    private readonly int height;

    public PictureRows(IEnumerable<PixelPicture> pictures)
    {
        int left = 0;
        int top = 0;

        foreach (PixelPicture picture in pictures.OrderByDescending(picture => picture.Height))
        {
            if (left + picture.Width > Width)
            {
                left = 0;
                top = height;
            }

            places.Add(picture, (left, top));
            left += picture.Width + Space;
            height = Math.Max(height, top + picture.Height + Space);
        }
    }

    /// <summary>Gets the upper left corner of a picture.</summary>
    public (int Left, int Top) GetPlace(PixelPicture picture)
    {
        return places[picture];
    }

    public Image CreateImage()
    {
        Image image = new(Width, height);

        foreach ((PixelPicture picture, (int left, int top)) in places)
        {
            picture.CopyTo(image, left, top);
        }

        return image;
    }
}

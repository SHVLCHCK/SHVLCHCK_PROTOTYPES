// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>Draws the icon of the game: an open jar in front of the wall of the well, and the voice that comes out of it.</summary>
/// <remarks>It has fewer and larger pixels than the pictures of the game, because it is also shown very small in a list of files.</remarks>
internal static class IconArt
{
    public const string PictureName = "art/icon.png";

    /// <summary>Each pixel of the art is a square of 16 by 16. The export command needs 1024 by 1024.</summary>
    private const int PixelSize = 16;

    private const int Width = 1024 / PixelSize;
    private const float LineWidth = 1.25f;

    private static readonly Color Night = VillageColors.FromHex(0x15121f);
    private static readonly Color Stone = VillageColors.FromHex(0x34384f);
    private static readonly Color StoneLine = VillageColors.FromHex(0x252839);
    private static readonly Color Voice = VillageColors.FromHex(0xffd257);
    private static readonly Color VoiceMiddle = VillageColors.FromHex(0xfff6d0);
    private static readonly Ramp Clay = Ramp.FromHex(0x4e1c10, 0xa04a28, 0xd9774a, 0xf09c6c, 0xffc8a0);

    public static Image Draw()
    {
        PixelPicture picture = new(Width, Width);
        DrawWall(picture);
        DrawVoice(picture);
        DrawJar(picture);

        Image image = new(Width * PixelSize, Width * PixelSize);
        picture.CopyTo(image, 0, 0, PixelSize);
        return image;
    }

    private static void DrawWall(PixelPicture picture)
    {
        Shape wall = Shapes.Box(2f, 2f, Width - 4f, Width - 4f, cornerRadius: 11f);
        Shape inside = Shapes.Grow(wall, -LineWidth);
        picture.Fill(wall, Night);
        picture.Fill(inside, Stone);

        // Four rows of stones. In every other row, the gaps are in other places.
        for (int row = 0; row < 4; row++)
        {
            float top = 3f + (row * 15f);
            picture.Fill(Shapes.Inside(inside, Shapes.Box(0f, top + 14f, Width, 1f)), StoneLine);

            for (float left = row % 2 == 0 ? 20f : 10f; left < Width; left += 22f)
            {
                picture.Fill(Shapes.Inside(inside, Shapes.Box(left, top, 1f, 14f)), StoneLine);
            }
        }
    }

    /// <summary>Draws the voice as a speech bubble that comes out of the opening, with three dots for words.</summary>
    private static void DrawVoice(PixelPicture picture)
    {
        Shape cloud = Shapes.Box(11f, 6f, 42f, 17f, cornerRadius: 6f);
        Shape tip = Shapes.Polygon(new(26f, 21f), new(38f, 21f), new(32f, 30f));
        Shape bubble = Shapes.Together(cloud, tip);
        picture.Fill(Shapes.Grow(bubble, LineWidth), Night);
        picture.Fill(bubble, Voice);
        picture.Fill(Shapes.Box(14f, 8f, 36f, 2f, cornerRadius: 1f), VoiceMiddle);

        foreach (float left in new[] { 19f, 30f, 41f })
        {
            picture.Fill(Shapes.Box(left, 13f, 4f, 4f), Night);
        }
    }

    private static void DrawJar(PixelPicture picture)
    {
        Shape body = Shapes.Ellipse(32f, 46f, 15f, 12f);
        Shape foot = Shapes.Box(24f, 54f, 16f, 5f, cornerRadius: 1.5f);
        Shape neck = Shapes.Box(25f, 32f, 14f, 6f);
        Shape rim = Shapes.Box(22f, 29f, 20f, 5f, cornerRadius: 2f);
        Shape jar = Shapes.Together(body, foot, neck);

        picture.Fill(Shapes.Grow(Shapes.Together(jar, rim), LineWidth), Night);
        picture.FillSolid(jar, Clay);
        picture.FillSolid(rim, Clay);
        picture.Fill(Shapes.Box(25f, 29f, 14f, 2f), VoiceMiddle);
    }
}

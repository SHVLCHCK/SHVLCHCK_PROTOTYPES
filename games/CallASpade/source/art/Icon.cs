// 261228_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.CallASpade.Art;

/// <summary>A picture of several shapes, each in one color. It is 1 high and wide and stands around 0, 0.</summary>
internal sealed class Icon(params (Shape Shape, Color Color)[] parts)
{
    public static Icon Shovel { get; } = CreateShovel(Palette.Shovel);

    public static Icon Pick { get; } = CreatePick(Palette.Pick);

    public static Icon Hoe { get; } = CreateHoe(Palette.Hoe);

    public static Icon Heap { get; } = new(
        (Shapes.Inside(Shapes.Ellipse(0f, 0.36f, 0.5f, 0.62f), Shapes.Box(-0.5f, -0.5f, 1f, 0.86f)), Palette.Earth),
        (Shapes.Inside(Shapes.Ellipse(-0.07f, 0.36f, 0.32f, 0.5f), Shapes.Box(-0.5f, -0.5f, 1f, 0.82f)), Palette.EarthLight),
        (Shapes.Ellipse(-0.14f, 0.14f, 0.06f, 0.05f), Palette.Earth),
        (Shapes.Ellipse(0.06f, 0.02f, 0.05f, 0.04f), Palette.Earth),
        (Shapes.Ellipse(0.3f, 0.2f, 0.06f, 0.05f), Palette.Ink));

    public static Icon HoneyCake { get; } = new(
        (Shapes.Box(-0.44f, -0.12f, 0.88f, 0.46f, 0.12f), Palette.HoneyShade),
        (Shapes.Box(-0.44f, -0.3f, 0.88f, 0.4f, 0.16f), Palette.Honey),
        (Shapes.Line(0.13f, new(-0.24f, 0.02f), new(-0.24f, 0.2f)), Palette.Honey),
        (Shapes.Line(0.13f, new(0.06f, 0.02f), new(0.06f, 0.26f)), Palette.Honey),
        (Shapes.Line(0.11f, new(0.29f, 0.02f), new(0.29f, 0.13f)), Palette.Honey),
        (Shapes.Line(0.05f, new(-0.28f, -0.2f), new(0.02f, -0.2f)), Palette.Paper));

    public static Icon Bees { get; } = new([.. CreateBee(-0.17f, -0.2f, 0.62f), .. CreateBee(0.16f, 0.22f, 0.62f)]);

    public static Icon Hammer { get; } = new(
        (Shapes.Line(0.13f, new(0f, -0.2f), new(0f, 0.44f)), Palette.Handle),
        (Shapes.Box(-0.38f, -0.46f, 0.76f, 0.34f, 0.05f), Palette.Special),
        (Shapes.Box(-0.38f, -0.46f, 0.18f, 0.34f, 0.05f), Palette.Steel));

    public static Icon Spectacles { get; } = new(
        (Shapes.Ellipse(-0.25f, 0.04f, 0.21f, 0.21f), Palette.Wing),
        (Shapes.Ellipse(0.25f, 0.04f, 0.21f, 0.21f), Palette.Wing),
        (Shapes.Outline(Shapes.Ellipse(-0.25f, 0.04f, 0.21f, 0.21f), 0.07f), Palette.Special),
        (Shapes.Outline(Shapes.Ellipse(0.25f, 0.04f, 0.21f, 0.21f), 0.07f), Palette.Special),
        (Shapes.Line(0.06f, new(-0.05f, 0f), new(0f, -0.04f), new(0.05f, 0f)), Palette.Special),
        (Shapes.Line(0.06f, new(-0.45f, 0f), new(-0.4f, -0.24f)), Palette.Special),
        (Shapes.Line(0.06f, new(0.45f, 0f), new(0.4f, -0.24f)), Palette.Special));

    /// <summary>A paw with long claws.</summary>
    public static Icon Claw { get; } = new(
        (Shapes.Together(CreateClaw(-0.36f, -0.04f), CreateClaw(-0.13f, -0.17f), CreateClaw(0.13f, -0.17f), CreateClaw(0.36f, -0.04f)), Palette.Steel),
        (Shapes.Together(
            Shapes.Ellipse(-0.33f, 0f, 0.1f, 0.13f), Shapes.Ellipse(-0.12f, -0.12f, 0.1f, 0.13f),
            Shapes.Ellipse(0.12f, -0.12f, 0.1f, 0.13f), Shapes.Ellipse(0.33f, 0f, 0.1f, 0.13f),
            Shapes.Ellipse(0f, 0.25f, 0.3f, 0.21f)), Palette.Special));

    public static Icon HoneyDrop { get; } = new(
        (Shapes.Together(Shapes.Ellipse(0f, 0.14f, 0.32f, 0.32f), Shapes.Polygon(new(-0.27f, 0f), new(0f, -0.48f), new(0.27f, 0f))), Palette.HoneyShade),
        (Shapes.Together(Shapes.Ellipse(0f, 0.14f, 0.24f, 0.24f), Shapes.Polygon(new(-0.2f, 0.02f), new(0f, -0.34f), new(0.2f, 0.02f))), Palette.Honey),
        (Shapes.Ellipse(-0.09f, 0.08f, 0.05f, 0.08f), Palette.Paper));

    /// <summary>Draws the picture in pixels, with a dark line around it.</summary>
    /// <param name="picture">Where to draw it.</param>
    /// <param name="x">Its middle.</param>
    /// <param name="y">Its middle.</param>
    /// <param name="size">Its height and width in pixels.</param>
    public void Draw(PixelPicture picture, float x, float y, float size)
    {
        Shape[] shapes = [.. parts.Select(part => Shapes.Place(part.Shape, x, y, size))];
        picture.Fill(Shapes.Grow(Shapes.Together(shapes), 1.2f), Palette.Night);

        for (int index = 0; index < shapes.Length; index++)
        {
            picture.FillSolid(shapes[index], Palette.CreateRamp(parts[index].Color));
        }
    }

    private static Icon CreateShovel(Color color)
    {
        return new Icon(
            (Shapes.Line(0.1f, new(0f, -0.42f), new(0f, 0.1f)), Palette.Handle),
            (Shapes.Line(0.11f, new(-0.15f, -0.44f), new(0.15f, -0.44f)), Palette.Handle),
            (Shapes.Polygon(new(-0.25f, 0f), new(0.25f, 0f), new(0.25f, 0.24f), new(0.14f, 0.41f), new(0f, 0.5f), new(-0.14f, 0.41f), new(-0.25f, 0.24f)), color));
    }

    private static Icon CreatePick(Color color)
    {
        return new Icon(
            (Shapes.Line(0.11f, new(0.01f, -0.3f), new(0.01f, 0.5f)), Palette.Handle),
            (Shapes.Polygon(
                new(-0.5f, -0.06f), new(-0.36f, -0.28f), new(-0.14f, -0.42f), new(0.14f, -0.42f), new(0.36f, -0.28f), new(0.5f, -0.06f),
                new(0.3f, -0.17f), new(0.12f, -0.22f), new(-0.12f, -0.22f), new(-0.3f, -0.17f)), color));
    }

    private static Icon CreateHoe(Color color)
    {
        return new Icon(
            (Shapes.Line(0.1f, new(0.2f, -0.45f), new(0.2f, 0.28f)), Palette.Handle),
            (Shapes.Line(0.13f, new(0.2f, 0.24f), new(-0.1f, 0.24f)), color),
            (Shapes.Polygon(new(-0.38f, 0.02f), new(-0.08f, 0.1f), new(-0.08f, 0.38f), new(-0.38f, 0.48f)), color));
    }

    private static (Shape Shape, Color Color)[] CreateBee(float x, float y, float size)
    {
        Shape body = Shapes.Ellipse(0f, 0.1f, 0.42f, 0.27f);
        (Shape Shape, Color Color)[] parts =
        [
            (Shapes.Ellipse(-0.12f, -0.22f, 0.15f, 0.24f), Palette.Steel),
            (Shapes.Ellipse(0.14f, -0.22f, 0.15f, 0.24f), Palette.Steel),
            (Shapes.Ellipse(-0.12f, -0.22f, 0.11f, 0.2f), Palette.Wing),
            (Shapes.Ellipse(0.14f, -0.22f, 0.11f, 0.2f), Palette.Wing),
            (body, Palette.Ink),
            (Shapes.Ellipse(0f, 0.1f, 0.37f, 0.22f), Palette.Honey),
            (Shapes.Inside(body, Shapes.Box(-0.17f, -0.3f, 0.1f, 0.8f)), Palette.Ink),
            (Shapes.Inside(body, Shapes.Box(0.03f, -0.3f, 0.1f, 0.8f)), Palette.Ink),
            (Shapes.Inside(body, Shapes.Box(0.23f, -0.3f, 0.3f, 0.8f)), Palette.Ink),
        ];
        return [.. parts.Select(part => (Shapes.Place(part.Shape, x, y, size), part.Color))];
    }

    private static Shape CreateClaw(float x, float y)
    {
        return Shapes.Polygon(new(x - 0.07f, y), new(x - 0.03f, y - 0.2f), new(x + 0.03f, y - 0.3f), new(x + 0.06f, y - 0.15f), new(x + 0.07f, y));
    }
}

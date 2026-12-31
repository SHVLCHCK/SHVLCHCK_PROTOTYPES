// 261228_code
// 261228_documentation
using System.Globalization;
using System.Text;
using Shvlchck.Games.WellSpoken.Art.Jars;
using Shvlchck.Games.WellSpoken.Art.Places;
using Shvlchck.Graphics;
using Shvlchck.PixelArt;
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>All pictures of the places, their things and the jars, and the text file that says where each one is.</summary>
internal sealed class ScenerySheet
{
    public const string TextName = "scenery.json";
    private const string ThingsName = "art/things.png";
    private const string JarsName = "art/jars.png";

    private readonly IReadOnlyList<DrawnPlace> places;
    private readonly IReadOnlyList<DrawnJar> jars;
    private readonly PictureRows thingRows;
    private readonly PictureRows jarRows;

    private ScenerySheet(IReadOnlyList<DrawnPlace> places, IReadOnlyList<DrawnJar> jars)
    {
        this.places = places;
        this.jars = jars;
        thingRows = new PictureRows(places.SelectMany(place => place.Things).SelectMany(thing => thing.Frames));
        jarRows = new PictureRows(jars.SelectMany(ListPictures));
    }

    public static ScenerySheet Create()
    {
        // Each place takes a moment, and none needs another one.
        Func<DrawnPlace>[] draws = [VillageArt.Draw, WellArt.Draw, RoomArt.Draw, DenArt.Draw];
        return new ScenerySheet(
            [.. draws.AsParallel().AsOrdered().Select(draw => draw())],
            [.. JarArt.All.AsParallel().AsOrdered().Select(JarArt.Draw)]);
    }

    /// <summary>Makes every image, with its name in the data folder.</summary>
    public IEnumerable<(string Name, Image Image)> CreateImages()
    {
        foreach (DrawnPlace place in places)
        {
            foreach (DrawnLayer layer in place.Layers)
            {
                yield return (GetName(place, layer), Roll(layer.Picture));
            }
        }

        yield return (ThingsName, thingRows.CreateImage());
        yield return (JarsName, jarRows.CreateImage());
    }

    /// <summary>Writes the text file.</summary>
    public string CreateText()
    {
        StringBuilder text = new();
        text.Append("{\n  \"$schema\": \"../schemas/scenery.schema.json\",\n  \"formatVersion\": 1,\n");
        text.Append(CultureInfo.InvariantCulture, $"  \"thingsPicture\": \"{ThingsName}\",\n  \"jarsPicture\": \"{JarsName}\",\n");
        text.Append("  \"pictures\": {\n");
        text.AppendJoin(",\n", places.Select(DescribePlace));
        text.Append("\n  },\n  \"things\": {\n");
        text.AppendJoin(",\n", places.SelectMany(place => place.Things.Select(thing => DescribeThing(place, thing))));
        text.Append("\n  },\n  \"jars\": {\n");
        text.AppendJoin(",\n", jars.Select(DescribeJar));
        text.Append("\n  }\n}\n");
        return text.ToString();
    }

    private static string GetName(DrawnPlace place, DrawnLayer layer)
    {
        return $"art/places/{place.Name}-{layer.Name}.png";
    }

    /// <summary>
    /// A picture was drawn around its middle. In the game the left edge of the first one is at the middle of the stage, so its two halves change
    /// places. The sides fit together, and nobody sees a difference.
    /// </summary>
    private static Image Roll(PixelPicture picture)
    {
        Image image = new(picture.Width, picture.Height);

        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                image.SetPixel(x, y, picture[Noise.Repeat(x + (picture.Width / 2), picture.Width), y]);
            }
        }

        return image;
    }

    private static IEnumerable<PixelPicture> ListPictures(DrawnJar jar)
    {
        return [jar.Body, jar.Seal, jar.Glow, jar.Left, jar.Right];
    }

    private static string DescribePlace(DrawnPlace place)
    {
        IEnumerable<string> layers = place.Layers.Select(layer => string.Create(
            CultureInfo.InvariantCulture,
            $"        {{ \"picture\": \"{GetName(place, layer)}\", \"speed\": {layer.Speed}, \"isInFront\": {(layer.IsInFront ? "true" : "false")} }}"));
        return $"    \"{place.Name}\": {{\n      \"layers\": [\n{string.Join(",\n", layers)}\n      ]\n    }}";
    }

    private string DescribeThing(DrawnPlace place, DrawnThing thing)
    {
        PixelPicture first = thing.Frames[0];
        IEnumerable<string> frames = thing.Frames.Select(frame => Describe(thingRows, frame));
        return string.Create(
            CultureInfo.InvariantCulture,
            $"    \"{thing.Name}\": {{\n      \"picture\": \"{place.Name}\", \"layer\": {thing.Layer}, \"x\": {thing.X}, \"y\": {thing.Y},\n"
            + $"      \"width\": {first.Width}, \"height\": {first.Height}, \"secondsPerFrame\": {thing.SecondsPerFrame},\n"
            + $"      \"frames\": [{string.Join(", ", frames)}]\n    }}");
    }

    private string DescribeJar(DrawnJar jar)
    {
        return $"    \"{jar.Look.Name}\": {{\n      \"width\": {jar.Body.Width}, \"height\": {jar.Body.Height}, \"openingY\": {jar.Look.Height},\n"
            + $"      \"body\": {Describe(jarRows, jar.Body)}, \"seal\": {Describe(jarRows, jar.Seal)}, \"glow\": {Describe(jarRows, jar.Glow)},\n"
            + $"      \"leftHalf\": {Describe(jarRows, jar.Left)}, \"rightHalf\": {Describe(jarRows, jar.Right)}\n    }}";
    }

    private static string Describe(PictureRows rows, PixelPicture picture)
    {
        (int left, int top) = rows.GetPlace(picture);
        return $"{{ \"x\": {left}, \"y\": {top} }}";
    }
}

// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Graphics;
using Shvlchck.Particles;

namespace Shvlchck.Games.WellSpoken.Showing;

/// <summary>Shows a place as it is now: its light, its things, its air, and where the view is in the picture. The light of one place turns softly into that of the next.</summary>
internal sealed class PlaceShow
{
    /// <summary>A calm place has this part of the snow and the dust, because much that moves is not calm.</summary>
    private const float CalmPart = 0.3f;

    /// <summary>When a place comes into sight, it has rained or snowed there for this long already.</summary>
    private const float SecondsBeforehand = 6f;
    private const float BeforehandStep = 0.1f;

    private readonly GameFiles files;
    private readonly int stepsPerSecond;
    private readonly List<ShownThing> things = [];
    private readonly ShownAir[] air;
    private readonly RandomNumbers random = new(77);
    private readonly ViewShake shake = new();
    private readonly BlendedValue lightShare;
    private readonly BlendedValue hush;
    private readonly ParticleMaker bursts = new(new ParticleCloud(400, ParticleView.Flat), seed: 7);
    private ShownLight lightBefore;
    private ShownLight light;
    private long steps;

    public PlaceShow(GameFiles files, int stepsPerSecond)
    {
        this.files = files;
        this.stepsPerSecond = stepsPerSecond;
        lightShare = new BlendedValue(files.Stage.SecondsOfLightChange, stepsPerSecond);
        hush = new BlendedValue(files.Jars.VoiceLight.SecondsOfPlaceLight, stepsPerSecond);
        Up = new BlendedValue(files.Stage.SecondsOfViewTravel, stepsPerSecond);
        Sway = new BlendedValue(files.Stage.SecondsOfViewSway, stepsPerSecond);
        air = [.. files.Places.Air.Select((stream, index) => new ShownAir(stream.Key, stream.Value, seed: index + 1))];
    }

    /// <summary>The name of the place in <c>places.json</c> that shows, or null before the first one.</summary>
    public string? Name { get; private set; }

    public StoryPlace? Place { get; private set; }

    /// <summary>How high the lower edge of the view is, in pixels of the nearest layer.</summary>
    public BlendedValue Up { get; }

    /// <summary>How far the view is from the middle, in pixels. It goes a little toward whoever speaks.</summary>
    public BlendedValue Sway { get; }

    /// <summary>The things that can be seen, also those that fade away.</summary>
    public IReadOnlyList<ShownThing> Things => things;

    /// <summary>Everything that can fly through the air. Most of it is empty most of the time.</summary>
    public IReadOnlyList<ShownAir> Air => air;

    /// <summary>Pieces and crumbs. Their places are in the view.</summary>
    public ParticleCloud Pieces => bursts.Cloud;

    /// <summary>Whether lamps burn steadily, and the view neither shakes nor follows anybody.</summary>
    public bool IsCalm { get; private set; }

    /// <summary>How long this has been shown, for everything that moves all the time.</summary>
    public double Seconds => steps / (double)stepsPerSecond;

    /// <summary>Goes to a place.</summary>
    /// <param name="name">The name of the place that shows.</param>
    /// <param name="isAtOnce">True to be there at once, as if the story had been there for a while.</param>
    /// <returns>True when it is another picture, so that the eye needs a moment of darkness.</returns>
    public bool GoTo(string name, bool isAtOnce)
    {
        StoryPlace next = files.Places.Places[name];
        bool isNewPicture = next.Picture != Place?.Picture;
        bool isSudden = isAtOnce || isNewPicture;
        lightBefore = GetLight(blend: 1f);
        light = ShownLight.From(files.Places.Lights[next.Light]);
        lightShare.JumpTo(isSudden ? 1f : 0f);
        Name = name;
        Place = next;

        if (isSudden)
        {
            things.Clear();
            Pieces.Clear();
            Up.JumpTo(FindUp(next, isAtOnce || IsCalm ? next.Up ?? 0 : next.UpAtFirst ?? next.Up ?? 0));
            shake.Stop();
        }

        ChangeThings(next, isSudden);

        if (isSudden)
        {
            FillAir();
        }

        if (!isAtOnce && next.Arrival is PlaceArrival arrival)
        {
            Shake(arrival.Shake, arrival.SecondsOfShake);
            AddBurst(arrival.Burst, arrival.From);
        }

        return isNewPicture;
    }

    /// <summary>Moves everything for one step.</summary>
    /// <param name="aside">Where whoever speaks is, from -1 for left to 1 for right.</param>
    /// <param name="isJarOpen">Whether a jar speaks, so that everything else gets darker.</param>
    /// <param name="isCalm">Whether the player wants calm movements.</param>
    /// <param name="isAtOnce">True to be at every goal at once.</param>
    public void Step(float aside, bool isJarOpen, bool isCalm, bool isAtOnce)
    {
        IsCalm = isCalm;
        steps++;
        float seconds = 1f / stepsPerSecond;
        lightShare.MoveTo(1f, isAtOnce);
        hush.MoveTo(isJarOpen ? 1f : 0f, isAtOnce);
        Sway.MoveTo(isCalm ? 0f : aside * files.Stage.ViewSway, isAtOnce);
        shake.Step(seconds);
        Pieces.Step(seconds);

        if (Place is StoryPlace place)
        {
            Up.MoveTo(FindUp(place, place.Up ?? 0), isAtOnce || isCalm);
        }

        for (int index = things.Count - 1; index >= 0; index--)
        {
            things[index].Step();

            if (things[index].IsAway)
            {
                things.RemoveAt(index);
            }
        }

        StepAir(seconds);
    }

    /// <summary>Gets the light for a picture.</summary>
    /// <param name="blend">How far the picture is from the step before to the last one, from 0 to 1.</param>
    public ShownLight GetLight(float blend)
    {
        JarVoiceLight voice = files.Jars.VoiceLight;
        ShownLight now = ShownLight.Blend(lightBefore, light, lightShare.Get(blend));
        return now.Darken(float.Lerp(1f, voice.PlaceLightLeft, hush.Get(blend)), voice.DarkerCorners * hush.Get(blend));
    }

    /// <summary>Gets the brightness of a lamp that flickers.</summary>
    /// <param name="flicker">Which part of the brightness comes and goes.</param>
    /// <param name="number">Another number gives another flicker.</param>
    public float GetFlicker(float flicker, int number)
    {
        const float changesPerSecond = 4f;
        return IsCalm || flicker == 0f ? 1f : new LampFlicker(flicker, changesPerSecond).GetBrightness(Seconds, number);
    }

    /// <summary>Gets how far the view is away from its place because something heavy fell.</summary>
    public Vector2 GetShake(float blend)
    {
        return shake.GetOffset(blend);
    }

    public void Shake(float strength, float seconds)
    {
        if (!IsCalm)
        {
            shake.Begin(strength, seconds);
        }
    }

    /// <summary>Lets pieces fly.</summary>
    /// <param name="burst">The pieces.</param>
    /// <param name="from">Where they begin, from the middle of the lower edge of the view.</param>
    public void AddBurst(ParticleBurst burst, AirArea from)
    {
        for (int piece = 0; piece < burst.Count; piece++)
        {
            bursts.Add(burst, ShownAir.ChoosePlace(from, random));
        }
    }

    /// <summary>The view is in the pixels of the nearest layer, and a place says where it is on the farthest one.</summary>
    private float FindUp(StoryPlace place, int up)
    {
        return up / files.Scenery.Pictures[place.Picture].Layers[0].Speed;
    }

    private void ChangeThings(StoryPlace next, bool isSudden)
    {
        IReadOnlyList<ThingOnPlace> wanted = next.Things ?? [];

        foreach (ShownThing thing in things)
        {
            thing.Use = wanted.FirstOrDefault(use => use.Thing == thing.Name) ?? thing.Use;
            thing.IsLeaving = !wanted.Any(use => use.Thing == thing.Name);
        }

        foreach (ThingOnPlace use in wanted.Where(use => things.All(thing => thing.Name != use.Thing)))
        {
            things.Add(new ShownThing(use, files.Scenery.Things[use.Thing], files.Stage, stepsPerSecond, isSudden));
        }
    }

    private void FillAir()
    {
        foreach (ShownAir stream in air)
        {
            stream.Cloud.Clear();
        }

        for (float seconds = 0f; seconds < SecondsBeforehand; seconds += BeforehandStep)
        {
            StepAir(BeforehandStep);
        }
    }

    private void StepAir(float seconds)
    {
        foreach (ShownAir stream in air)
        {
            bool isWanted = Place?.Air is IReadOnlyList<string> wanted && Contains(wanted, stream.Name);
            stream.Step(seconds, isWanted ? IsCalm ? CalmPart : 1f : 0f);
        }
    }

    private static bool Contains(IReadOnlyList<string> names, string name)
    {
        for (int index = 0; index < names.Count; index++)
        {
            if (names[index] == name)
            {
                return true;
            }
        }

        return false;
    }
}

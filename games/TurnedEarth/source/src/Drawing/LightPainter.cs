// 261227_code
// 261227_documentation
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>Makes it evening, night or dark under the ground, and lights the lamps. See <see cref="DrawLayer"/> for what it leaves alone.</summary>
internal sealed class LightPainter
{
    private readonly LightingFile file;
    private readonly Dictionary<string, ReadyLamp> lamps = [];
    private readonly WorldEffects effects = new() { LastLayer = DrawLayer.Flying };
    private PlaceLighting place;

    /// <summary>How strongly the lamps shine now, from 0 to 1.</summary>
    private float lampShare;

    /// <param name="file">The light of all places.</param>
    /// <param name="firstPlace">The name of the place of the first battle.</param>
    public LightPainter(LightingFile file, string firstPlace)
    {
        this.file = file;
        effects.HaloStrength = file.HaloStrength;
        effects.HaloReach = file.HaloReach;
        People = new Glow(file.PeopleShine);

        foreach ((string name, LampLook look) in file.Lamps)
        {
            lamps.Add(name, new ReadyLamp(look, new LampFlicker(look.Flicker, look.ChangesPerSecond)));
        }

        GoTo(firstPlace);
    }

    /// <summary>For marks on the ground: they look the same by day and by night, and light nothing.</summary>
    public static Glow Marks => new(1f);

    /// <summary>For everybody, so that they can be told apart from the ground in the darkest place.</summary>
    public Glow People { get; }

    /// <summary>How bright areas are that nobody knows. No light falls on them, so that they never look like night.</summary>
    public float UnknownBrightness { get; private set; }

    /// <summary>Lights another place from now on.</summary>
    [MemberNotNull(nameof(place))]
    public void GoTo(string placeName)
    {
        place = file.Places[placeName];
    }

    /// <summary>Uses the light of the place for the whole picture. It must come before the lamps.</summary>
    public void Use(Frame frame, LightClock clock)
    {
        LightLook from = place.Battle;
        LightLook to = place.Won;
        float share = clock.WonShare;

        lampShare = float.Lerp(from.Lamps, to.Lamps, share);
        UnknownBrightness = float.Lerp(from.Unknown, to.Unknown, share);
        effects.LightColor = Color.Blend(from.Light, to.Light, share);
        effects.Mood = ColorMood.Blend(GetMood(from), GetMood(to), share);
        effects.DarkCorners = float.Lerp(from.DarkCorners, to.DarkCorners, share);
        effects.Flash = file.BurstFlash.Color with { Alpha = file.BurstFlash.Strength * clock.FlashShare };
        frame.UseEffects(effects);
    }

    /// <summary>Lights the ground around a lamp.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="name">The kind of lamp.</param>
    /// <param name="middle">The middle of the lamp itself, in tiles.</param>
    /// <param name="number">A number of its own, so that it does not flicker like the others.</param>
    /// <param name="clock">The time.</param>
    /// <returns>How the lamp itself shines.</returns>
    public Glow DrawLamp(Frame frame, string name, Vector2 middle, int number, LightClock clock)
    {
        (LampLook look, LampFlicker flicker) = lamps[name];
        float brightness = lampShare * (clock.IsCalm ? 1f : flicker.GetBrightness(clock.Seconds, number));
        frame.Draw(new Lamp(look.Reach)
        {
            Position = new Vector3(middle.X, middle.Y - look.Below, 0f),
            Color = look.Color,
            Strength = look.Strength * brightness,
            HeightForWidth = look.HeightForWidth,
        });
        return new Glow(lampShare, look.Halo * brightness);
    }

    private static ColorMood GetMood(LightLook look)
    {
        return new ColorMood(look.Tint, look.Colorfulness, look.Contrast);
    }

    private readonly record struct ReadyLamp(LampLook Look, LampFlicker Flicker);
}

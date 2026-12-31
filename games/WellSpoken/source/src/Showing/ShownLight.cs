// 261228_code
// 261228_documentation
using Shvlchck.Core;
using Shvlchck.Games.WellSpoken.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.WellSpoken.Showing;

/// <summary>The light of a place, also on its way to another one.</summary>
/// <param name="Light">The light that is everywhere.</param>
/// <param name="Mood">The color over the finished picture.</param>
/// <param name="DarkCorners">How dark the corners are, from 0 to 1.</param>
internal readonly record struct ShownLight(Color Light, ColorMood Mood, float DarkCorners)
{
    public static ShownLight From(PlaceLight light)
    {
        return new ShownLight(light.Light, new ColorMood(light.Tint ?? Color.White, light.Colorfulness ?? 1f, light.Contrast ?? 1f), light.DarkCorners ?? 0f);
    }

    public static ShownLight Blend(in ShownLight from, in ShownLight to, float amount)
    {
        return new ShownLight(
            Color.Blend(from.Light, to.Light, amount),
            ColorMood.Blend(from.Mood, to.Mood, amount),
            float.Lerp(from.DarkCorners, to.DarkCorners, amount));
    }

    /// <summary>Gives the same light with less of it.</summary>
    /// <param name="left">The part that is left.</param>
    /// <param name="darkerCorners">How much darker the corners are.</param>
    public ShownLight Darken(float left, float darkerCorners)
    {
        Color darker = new(Light.Red * left, Light.Green * left, Light.Blue * left, Light.Alpha);
        return this with { Light = darker, DarkCorners = Math.Clamp(DarkCorners + darkerCorners, 0f, 1f) };
    }
}

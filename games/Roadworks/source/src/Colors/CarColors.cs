// 261227_code
// 261227_documentation
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Files;

namespace Shvlchck.Games.Roadworks.Colors;

/// <summary>Gives every car in a race a color of its own.</summary>
internal static class CarColors
{
    /// <summary>
    /// Gives each driver the color from the file, except for the one whose color the player took. That driver gets the first color
    /// that nobody has.
    /// </summary>
    /// <param name="colors">All colors. There have to be more than drivers.</param>
    /// <param name="playersColor">The color that the player chose.</param>
    /// <param name="drivers">The computer drivers.</param>
    /// <returns>The color of the player and then of each driver.</returns>
    public static IReadOnlyList<Color> Share(
        IReadOnlyList<CarColor> colors, CarColor playersColor, IReadOnlyList<Racing.DriverSettings> drivers)
    {
        HashSet<string> taken = [playersColor.Id, .. drivers.Select(driver => driver.Color)];
        HashSet<string> given = [playersColor.Id];
        List<Color> shared = [playersColor.Color];

        foreach (string wanted in drivers.Select(driver => driver.Color))
        {
            string id = wanted;

            if (!given.Add(wanted))
            {
                id = colors.First(color => !taken.Contains(color.Id)).Id;
                taken.Add(id);
                given.Add(id);
            }

            shared.Add(colors.First(color => color.Id == id).Color);
        }

        return shared;
    }
}

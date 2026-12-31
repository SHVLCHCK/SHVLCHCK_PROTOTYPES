// 261230_code
// 261230_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Fights;
using Shvlchck.TopDown;

namespace Shvlchck.Games.CommonGround.Shared;

/// <summary>Reads how the player wants to go, and moves the heroine that way for as long as the fight lets her.</summary>
internal static class HeroineWalk
{
    /// <summary>Reads the way from the keys or the stick. It is at most one long, and Y points up.</summary>
    public static Vector2 Read(InputState input)
    {
        Vector2 way = new(
            input.GetStrength("move-right") - input.GetStrength("move-left"),
            input.GetStrength("move-up") - input.GetStrength("move-down"));
        return way.Length() > 1f ? Vector2.Normalize(way) : way;
    }

    /// <summary>Goes on by one step. A dash or a push carries her, and during some moves she is slower and keeps her aim.</summary>
    public static void Step(Walker walker, Fighter heroine, Vector2 way)
    {
        if (heroine.IsCarried)
        {
            walker.Glide(heroine.Velocity, helpsAroundCorners: true);
        }
        else if (heroine.SpeedShare < 1f)
        {
            walker.StepWithoutTurning(way, heroine.SpeedShare);
        }
        else
        {
            walker.Step(way);
        }

        heroine.MoveTo(walker.Feet);
    }
}

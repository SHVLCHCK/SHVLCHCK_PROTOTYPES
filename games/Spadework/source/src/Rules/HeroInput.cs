// 261230_code
// 261226_documentation
using Shvlchck.Platforming;

namespace Shvlchck.Games.Spadework.Rules;

/// <summary>What the player wants the hero to do in one step.</summary>
/// <param name="Movement">How she should move.</param>
/// <param name="IsDigPressed">Whether the button for digging went down in this step.</param>
/// <param name="IsDigHeld">Whether the button for digging is down. She then goes on as long as there is something to dig.</param>
internal readonly record struct HeroInput(PlatformerInput Movement, bool IsDigPressed = false, bool IsDigHeld = false);

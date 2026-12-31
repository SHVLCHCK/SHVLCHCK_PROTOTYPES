// 261226_code
// 261226_documentation
namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>What the badger can see and do something to.</summary>
/// <param name="Area">The area, with the holes that she has dug.</param>
/// <param name="Hero">The hero.</param>
/// <param name="Clouds">Where it leaves its stink clouds.</param>
/// <param name="Events">Where to note what happens.</param>
/// <param name="Times">How many steps make one second.</param>
internal sealed record BadgerSurroundings(Area Area, Hero Hero, StinkClouds Clouds, FightEvents Events, StepTimes Times);
